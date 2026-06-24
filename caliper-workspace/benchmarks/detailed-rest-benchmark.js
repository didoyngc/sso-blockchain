'use strict';

const fs = require('fs');
const { execFileSync } = require('child_process');
const { generateSecret, generateSync } = require('otplib');

const API_BASE = process.env.API_BASE || 'http://localhost:3000';
const RUNS = Number(process.env.RUNS || 3);
const REGISTER_CONCURRENCY = Number(process.env.REGISTER_CONCURRENCY || 25);
const SCENARIOS = [
    { name: '250 TPS REST/Fabric', tps: 250, requests: Number(process.env.REQUESTS_250 || 500) },
    { name: '1000 TPS REST/Fabric', tps: 1000, requests: Number(process.env.REQUESTS_1000 || 1000) }
];

function sleep(ms) {
    return new Promise(resolve => setTimeout(resolve, ms));
}

function percentile(values, p) {
    if (!values.length) {
        return 0;
    }
    const sorted = [...values].sort((a, b) => a - b);
    const index = Math.ceil((p / 100) * sorted.length) - 1;
    return sorted[Math.max(0, Math.min(index, sorted.length - 1))];
}

function mean(values) {
    return values.reduce((sum, value) => sum + value, 0) / values.length;
}

function sampleStd(values) {
    if (values.length < 2) {
        return 0;
    }
    const avg = mean(values);
    const variance = values.reduce((sum, value) => sum + Math.pow(value - avg, 2), 0) / (values.length - 1);
    return Math.sqrt(variance);
}

function tCritical95(df) {
    const table = {
        1: 12.706,
        2: 4.303,
        3: 3.182,
        4: 2.776,
        5: 2.571,
        6: 2.447,
        7: 2.365,
        8: 2.306,
        9: 2.262,
        10: 2.228
    };
    return table[df] || 1.96;
}

function confidenceInterval95(values) {
    const avg = mean(values);
    if (values.length < 2) {
        return { mean: avg, halfWidth: 0, lower: avg, upper: avg };
    }
    const halfWidth = tCritical95(values.length - 1) * sampleStd(values) / Math.sqrt(values.length);
    return {
        mean: avg,
        halfWidth,
        lower: avg - halfWidth,
        upper: avg + halfWidth
    };
}

function parseMemoryMiB(value) {
    const used = value.split('/')[0].trim();
    const match = used.match(/^([\d.]+)([KMG]iB)$/);
    if (!match) {
        return 0;
    }
    const number = Number(match[1]);
    const unit = match[2];
    if (unit === 'KiB') {
        return number / 1024;
    }
    if (unit === 'GiB') {
        return number * 1024;
    }
    return number;
}

function getFabricContainers() {
    const output = execFileSync('docker', ['ps', '--format', '{{.Names}}'], { encoding: 'utf8' });
    return output
        .split('\n')
        .map(line => line.trim())
        .filter(Boolean)
        .filter(name => (
            name.includes('peer0.org') ||
            name.includes('orderer.example.com') ||
            name.startsWith('dev-peer0.org')
        ));
}

function sampleDockerStats(containers) {
    if (!containers.length) {
        return null;
    }
    const output = execFileSync('docker', [
        'stats',
        '--no-stream',
        '--format',
        '{{.Name}},{{.CPUPerc}},{{.MemUsage}}',
        ...containers
    ], { encoding: 'utf8' });

    let cpuPercent = 0;
    let memoryMiB = 0;
    for (const line of output.split('\n')) {
        const parts = line.trim().split(',');
        if (parts.length < 3) {
            continue;
        }
        cpuPercent += Number(parts[1].replace('%', '').trim()) || 0;
        memoryMiB += parseMemoryMiB(parts[2]);
    }
    return { cpuPercent, memoryMiB };
}

async function postJson(path, body) {
    const response = await fetch(`${API_BASE}${path}`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(body)
    });
    const text = await response.text();
    let payload = {};
    try {
        payload = JSON.parse(text);
    } catch {
        payload = { success: false, error: text };
    }
    if (!response.ok || payload.success === false) {
        throw new Error(payload.error || response.statusText);
    }
    return payload;
}

async function registerUsers(prefix, count) {
    const users = Array.from({ length: count }, (_, index) => ({
        email: `${prefix}_${index}@bench.test`,
        secret: generateSecret()
    }));

    let next = 0;
    async function worker() {
        while (next < users.length) {
            const index = next++;
            const user = users[index];
            await postJson('/api/register', {
                email: user.email,
                totpSecret: user.secret
            });
        }
    }

    await Promise.all(Array.from({ length: REGISTER_CONCURRENCY }, worker));
    return users;
}

async function runScenarioRun(scenario, runNumber, containers) {
    const prefix = `detail_${Date.now()}_${scenario.tps}_${runNumber}`;
    const users = await registerUsers(prefix, scenario.requests);

    const latencies = [];
    let success = 0;
    let fail = 0;
    const errors = {};
    const resourceSamples = [];
    let sampling = true;
    const sampler = (async () => {
        while (sampling) {
            try {
                const sample = sampleDockerStats(containers);
                if (sample) {
                    resourceSamples.push(sample);
                }
            } catch (error) {
                errors[`docker_stats:${error.message}`] = (errors[`docker_stats:${error.message}`] || 0) + 1;
            }
            await sleep(500);
        }
    })();

    const startedAt = Date.now();
    const promises = users.map((user, index) => new Promise(resolve => {
        setTimeout(async () => {
            const code = generateSync({ secret: user.secret });
            const requestStartedAt = process.hrtime.bigint();
            try {
                await postJson('/api/verify', {
                    email: user.email,
                    totpCode: code
                });
                success++;
            } catch (error) {
                fail++;
                const key = error.message || 'unknown';
                errors[key] = (errors[key] || 0) + 1;
            } finally {
                const elapsedMs = Number(process.hrtime.bigint() - requestStartedAt) / 1e6;
                latencies.push(elapsedMs);
                resolve();
            }
        }, Math.floor(index * 1000 / scenario.tps));
    }));

    await Promise.all(promises);
    sampling = false;
    await sampler;
    const elapsedSeconds = (Date.now() - startedAt) / 1000;

    return {
        run: runNumber,
        tpsTarget: scenario.tps,
        requests: scenario.requests,
        success,
        fail,
        throughput: success / elapsedSeconds,
        elapsedSeconds,
        latencyMs: {
            average: mean(latencies),
            min: Math.min(...latencies),
            max: Math.max(...latencies),
            p95: percentile(latencies, 95),
            p99: percentile(latencies, 99)
        },
        resources: {
            samples: resourceSamples.length,
            averageCpuPercent: resourceSamples.length ? mean(resourceSamples.map(sample => sample.cpuPercent)) : 0,
            maxCpuPercent: resourceSamples.length ? Math.max(...resourceSamples.map(sample => sample.cpuPercent)) : 0,
            averageMemoryMiB: resourceSamples.length ? mean(resourceSamples.map(sample => sample.memoryMiB)) : 0,
            maxMemoryMiB: resourceSamples.length ? Math.max(...resourceSamples.map(sample => sample.memoryMiB)) : 0
        },
        errors
    };
}

function summarizeScenario(scenario, runs) {
    const allLatencies = runs.flatMap(run => [
        ...Array(run.success + run.fail).fill(run.latencyMs.average)
    ]);
    return {
        name: scenario.name,
        tpsTarget: scenario.tps,
        requestsPerRun: scenario.requests,
        runs: runs.length,
        totalRequests: runs.reduce((sum, run) => sum + run.requests, 0),
        totalSuccess: runs.reduce((sum, run) => sum + run.success, 0),
        totalFail: runs.reduce((sum, run) => sum + run.fail, 0),
        throughputCI95: confidenceInterval95(runs.map(run => run.throughput)),
        avgLatencyCI95: confidenceInterval95(runs.map(run => run.latencyMs.average)),
        p95LatencyMs: percentile(runs.flatMap(run => [run.latencyMs.p95]), 50),
        p99LatencyMs: percentile(runs.flatMap(run => [run.latencyMs.p99]), 50),
        maxLatencyMs: Math.max(...runs.map(run => run.latencyMs.max)),
        avgCpuPercent: mean(runs.map(run => run.resources.averageCpuPercent)),
        maxCpuPercent: Math.max(...runs.map(run => run.resources.maxCpuPercent)),
        avgMemoryMiB: mean(runs.map(run => run.resources.averageMemoryMiB)),
        maxMemoryMiB: Math.max(...runs.map(run => run.resources.maxMemoryMiB))
    };
}

function formatNumber(value, digits = 2) {
    return Number(value).toFixed(digits);
}

function writeMarkdown(results, outputPath) {
    const lines = [
        '# Detailed REST/Fabric Benchmark Results',
        '',
        `Date: ${new Date().toISOString()}`,
        '',
        'This benchmark supplements Hyperledger Caliper by collecting per-run latency percentiles, repeated-run 95% confidence intervals, and Docker CPU/memory samples for the Fabric containers.',
        '',
        '## Summary',
        '',
        '| Scenario | Runs | Requests/Run | Success | Fail | Throughput Mean (95% CI) | Avg Latency Mean (95% CI) | p95 Latency | p99 Latency | Max Latency | Avg CPU | Max CPU | Avg Memory | Max Memory |',
        '|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|'
    ];

    for (const scenario of results.scenarios) {
        const summary = scenario.summary;
        lines.push(`| ${summary.name} | ${summary.runs} | ${summary.requestsPerRun} | ${summary.totalSuccess} | ${summary.totalFail} | ${formatNumber(summary.throughputCI95.mean)} ± ${formatNumber(summary.throughputCI95.halfWidth)} TPS | ${formatNumber(summary.avgLatencyCI95.mean)} ± ${formatNumber(summary.avgLatencyCI95.halfWidth)} ms | ${formatNumber(summary.p95LatencyMs)} ms | ${formatNumber(summary.p99LatencyMs)} ms | ${formatNumber(summary.maxLatencyMs)} ms | ${formatNumber(summary.avgCpuPercent)}% | ${formatNumber(summary.maxCpuPercent)}% | ${formatNumber(summary.avgMemoryMiB)} MiB | ${formatNumber(summary.maxMemoryMiB)} MiB |`);
    }

    lines.push('', '## Per-Run Details', '');
    for (const scenario of results.scenarios) {
        lines.push(`### ${scenario.name}`, '');
        lines.push('| Run | Requests | Success | Fail | Throughput | Avg Latency | p95 | p99 | Max | Avg CPU | Max CPU | Avg Memory | Max Memory |');
        lines.push('|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|');
        for (const run of scenario.runs) {
            lines.push(`| ${run.run} | ${run.requests} | ${run.success} | ${run.fail} | ${formatNumber(run.throughput)} TPS | ${formatNumber(run.latencyMs.average)} ms | ${formatNumber(run.latencyMs.p95)} ms | ${formatNumber(run.latencyMs.p99)} ms | ${formatNumber(run.latencyMs.max)} ms | ${formatNumber(run.resources.averageCpuPercent)}% | ${formatNumber(run.resources.maxCpuPercent)}% | ${formatNumber(run.resources.averageMemoryMiB)} MiB | ${formatNumber(run.resources.maxMemoryMiB)} MiB |`);
        }
        lines.push('');
    }

    fs.writeFileSync(outputPath, lines.join('\n'));
}

async function main() {
    const containers = getFabricContainers();
    const results = {
        apiBase: API_BASE,
        runs: RUNS,
        registerConcurrency: REGISTER_CONCURRENCY,
        containers,
        scenarios: []
    };

    for (const scenario of SCENARIOS) {
        const runs = [];
        for (let run = 1; run <= RUNS; run++) {
            console.log(`Running ${scenario.name}, repeat ${run}/${RUNS}`);
            runs.push(await runScenarioRun(scenario, run, containers));
        }
        results.scenarios.push({
            ...scenario,
            runs,
            summary: summarizeScenario(scenario, runs)
        });
    }

    fs.mkdirSync('reports', { recursive: true });
    fs.writeFileSync('reports/detailed-rest-benchmark.json', JSON.stringify(results, null, 2));
    writeMarkdown(results, 'reports/detailed-rest-benchmark.md');
    console.log('Wrote reports/detailed-rest-benchmark.json');
    console.log('Wrote reports/detailed-rest-benchmark.md');
}

main().catch(error => {
    console.error(error);
    process.exit(1);
});
