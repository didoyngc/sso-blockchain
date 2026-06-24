'use strict';

const http = require('http');
const fs = require('fs');
const path = require('path');
const { execFileSync } = require('child_process');
const { Pool } = require('pg');
const { authenticator } = require('otplib');
const crypto = require('crypto');

const PORT = Number(process.env.REST_POSTGRES_PORT || 3100);
const RUNS = Number(process.env.RUNS || 3);
const REGISTER_CONCURRENCY = Number(process.env.REGISTER_CONCURRENCY || 25);
const SCENARIOS = [
  { name: '250 TPS REST/PostgreSQL', tps: 250, requests: Number(process.env.REQUESTS_250 || 500) },
  { name: '1000 TPS REST/PostgreSQL', tps: 1000, requests: Number(process.env.REQUESTS_1000 || 1000) }
];

const pgConfig = {
  user: process.env.PGUSER || 'postgres',
  host: process.env.PGHOST || 'localhost',
  database: process.env.PGDATABASE || 'sso_baseline',
  port: Number(process.env.PGPORT || 5432),
  connectionTimeoutMillis: Number(process.env.PGCONNECT_TIMEOUT_MS || 5000),
};

if (Object.prototype.hasOwnProperty.call(process.env, 'PGPASSWORD')) {
  pgConfig.password = process.env.PGPASSWORD;
} else {
  pgConfig.password = 'postgres';
}

const pool = new Pool(pgConfig);
let lastProcessCpu = process.cpuUsage();
let lastProcessCpuSampleAt = process.hrtime.bigint();

function sleep(ms) {
  return new Promise(resolve => setTimeout(resolve, ms));
}

function mean(values) {
  return values.reduce((sum, value) => sum + value, 0) / values.length;
}

function percentile(values, p) {
  if (!values.length) return 0;
  const sorted = [...values].sort((a, b) => a - b);
  const index = Math.ceil((p / 100) * sorted.length) - 1;
  return sorted[Math.max(0, Math.min(index, sorted.length - 1))];
}

function sampleStd(values) {
  if (values.length < 2) return 0;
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
  return { mean: avg, halfWidth, lower: avg - halfWidth, upper: avg + halfWidth };
}

function hashEmail(email) {
  return crypto.createHash('sha256').update(email).digest('hex');
}

async function setup() {
  await ensureDatabase();
  const client = await pool.connect();
  try {
    await client.query(`
      CREATE TABLE IF NOT EXISTS users (
        email_hash VARCHAR(64) PRIMARY KEY,
        totp_secret VARCHAR(64) NOT NULL,
        failed_attempts INT DEFAULT 0,
        lockout_until TIMESTAMP
      );
      CREATE TABLE IF NOT EXISTS auth_logs (
        id SERIAL PRIMARY KEY,
        email_hash VARCHAR(64),
        timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
        success BOOLEAN
      );
    `);
  } finally {
    client.release();
  }
}

async function ensureDatabase() {
  const adminConfig = {
    ...pgConfig,
    database: process.env.PGMAINTENANCE_DB || 'postgres',
  };
  const adminPool = new Pool(adminConfig);
  try {
    const result = await adminPool.query('SELECT 1 FROM pg_database WHERE datname = $1', [pgConfig.database]);
    if (result.rowCount === 0) {
      await adminPool.query(`CREATE DATABASE ${quoteIdentifier(pgConfig.database)}`);
    }
  } finally {
    await adminPool.end();
  }
}

function quoteIdentifier(value) {
  return `"${String(value).replace(/"/g, '""')}"`;
}

async function registerUser(email, secret) {
  await pool.query(
    'INSERT INTO users (email_hash, totp_secret, failed_attempts, lockout_until) VALUES ($1, $2, 0, NULL) ON CONFLICT (email_hash) DO UPDATE SET totp_secret = EXCLUDED.totp_secret, failed_attempts = 0, lockout_until = NULL',
    [hashEmail(email), secret]
  );
}

async function verifyUser(email, token) {
  const emailHash = hashEmail(email);
  const client = await pool.connect();
  try {
    const userRes = await client.query('SELECT * FROM users WHERE email_hash = $1', [emailHash]);
    if (userRes.rows.length === 0) return false;

    const user = userRes.rows[0];
    if (user.lockout_until && new Date() < user.lockout_until) return false;

    const isValid = authenticator.check(token, user.totp_secret);

    await client.query('BEGIN');
    if (isValid) {
      await client.query('UPDATE users SET failed_attempts = 0, lockout_until = NULL WHERE email_hash = $1', [emailHash]);
      await client.query('INSERT INTO auth_logs (email_hash, success) VALUES ($1, true)', [emailHash]);
    } else {
      const attempts = user.failed_attempts + 1;
      const lockout = attempts >= 5 ? new Date(Date.now() + 15 * 60000) : null;
      await client.query('UPDATE users SET failed_attempts = $1, lockout_until = $2 WHERE email_hash = $3', [attempts, lockout, emailHash]);
      await client.query('INSERT INTO auth_logs (email_hash, success) VALUES ($1, false)', [emailHash]);
    }
    await client.query('COMMIT');
    return isValid;
  } catch (error) {
    await client.query('ROLLBACK');
    throw error;
  } finally {
    client.release();
  }
}

function readJsonRequest(request) {
  return new Promise((resolve, reject) => {
    let data = '';
    request.on('data', chunk => { data += chunk; });
    request.on('end', () => {
      try {
        resolve(data ? JSON.parse(data) : {});
      } catch (error) {
        reject(error);
      }
    });
    request.on('error', reject);
  });
}

function writeJson(response, status, payload) {
  response.writeHead(status, { 'Content-Type': 'application/json' });
  response.end(JSON.stringify(payload));
}

function createServer() {
  return http.createServer(async (request, response) => {
    try {
      if (request.method !== 'POST') {
        writeJson(response, 405, { success: false, error: 'method not allowed' });
        return;
      }

      const body = await readJsonRequest(request);
      if (request.url === '/api/register') {
        await registerUser(body.email, body.totpSecret);
        writeJson(response, 200, { success: true });
        return;
      }

      if (request.url === '/api/verify') {
        const success = await verifyUser(body.email, body.totpCode);
        writeJson(response, success ? 200 : 401, { success });
        return;
      }

      writeJson(response, 404, { success: false, error: 'not found' });
    } catch (error) {
      writeJson(response, 500, { success: false, error: error.message });
    }
  });
}

async function postJson(pathname, body) {
  const response = await fetch(`http://localhost:${PORT}${pathname}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body)
  });
  const payload = await response.json();
  if (!response.ok || payload.success === false) {
    throw new Error(payload.error || response.statusText);
  }
  return payload;
}

async function registerUsers(prefix, count) {
  const users = Array.from({ length: count }, (_, index) => ({
    email: `${prefix}_${index}@bench.test`,
    secret: authenticator.generateSecret()
  }));

  let next = 0;
  async function worker() {
    while (next < users.length) {
      const index = next++;
      const user = users[index];
      await postJson('/api/register', { email: user.email, totpSecret: user.secret });
    }
  }

  await Promise.all(Array.from({ length: REGISTER_CONCURRENCY }, worker));
  return users;
}

function sampleLocalStats() {
  const processStats = sampleProcessStats();
  const postgresStats = samplePostgresStats();
  return {
    cpuPercent: processStats.cpuPercent + postgresStats.cpuPercent,
    memoryMiB: processStats.memoryMiB + postgresStats.memoryMiB
  };
}

function sampleProcessStats() {
  const now = process.hrtime.bigint();
  const currentCpu = process.cpuUsage();
  const elapsedMicros = Number(now - lastProcessCpuSampleAt) / 1000;
  const cpuMicros = (currentCpu.user - lastProcessCpu.user) + (currentCpu.system - lastProcessCpu.system);
  lastProcessCpu = currentCpu;
  lastProcessCpuSampleAt = now;

  return {
    cpuPercent: elapsedMicros > 0 ? (cpuMicros / elapsedMicros) * 100 : 0,
    memoryMiB: process.memoryUsage().rss / 1024 / 1024
  };
}

function samplePostgresStats() {
  try {
    const output = execFileSync('ps', ['-axo', 'comm,%cpu,rss'], { encoding: 'utf8' });
    const postgresRows = output
      .split('\n')
      .slice(1)
      .map(line => line.trim().split(/\s+/))
      .filter(parts => parts.length >= 3 && parts[0].includes('postgres'));
    if (!postgresRows.length) return null;

    let cpuPercent = 0;
    let memoryMiB = 0;
    for (const parts of postgresRows) {
      cpuPercent += Number(parts[1]) || 0;
      memoryMiB += (Number(parts[2]) || 0) / 1024;
    }

    return {
      cpuPercent,
      memoryMiB
    };
  } catch {
    return { cpuPercent: 0, memoryMiB: 0 };
  }
}

async function runScenarioRun(scenario, runNumber) {
  const prefix = `pgrest_${Date.now()}_${scenario.tps}_${runNumber}`;
  const users = await registerUsers(prefix, scenario.requests);
  const latencies = [];
  let success = 0;
  let fail = 0;
  const errors = {};
  const resourceSamples = [];
  let sampling = true;

  const sampler = (async () => {
    while (sampling) {
      const sample = sampleLocalStats();
      if (sample) resourceSamples.push(sample);
      await sleep(100);
    }
  })();

  const startedAt = Date.now();
  const promises = users.map((user, index) => new Promise(resolve => {
    setTimeout(async () => {
      const code = authenticator.generate(user.secret);
      const requestStartedAt = process.hrtime.bigint();
      try {
        await postJson('/api/verify', { email: user.email, totpCode: code });
        success++;
      } catch (error) {
        fail++;
        const key = error.message || 'unknown';
        errors[key] = (errors[key] || 0) + 1;
      } finally {
        latencies.push(Number(process.hrtime.bigint() - requestStartedAt) / 1e6);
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
    p95LatencyMs: percentile(runs.map(run => run.latencyMs.p95), 50),
    p99LatencyMs: percentile(runs.map(run => run.latencyMs.p99), 50),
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
    '# REST/PostgreSQL Benchmark Results',
    '',
    `Date: ${new Date().toISOString()}`,
    '',
    'This benchmark adds an endpoint-level PostgreSQL baseline using /api/register and /api/verify semantics comparable to the REST/Fabric benchmark.',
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
  await setup();

  const server = createServer();
  await new Promise(resolve => server.listen(PORT, resolve));
  console.log(`REST/PostgreSQL baseline listening on ${PORT}`);

  const results = { port: PORT, runs: RUNS, scenarios: [] };
  try {
    for (const scenario of SCENARIOS) {
      const runs = [];
      for (let run = 1; run <= RUNS; run++) {
        console.log(`Running ${scenario.name}, repeat ${run}/${RUNS}`);
        runs.push(await runScenarioRun(scenario, run));
      }
      results.scenarios.push({ ...scenario, runs, summary: summarizeScenario(scenario, runs) });
    }

    fs.mkdirSync(path.join(__dirname, 'reports'), { recursive: true });
    fs.writeFileSync(path.join(__dirname, 'reports', 'rest-postgres-benchmark.json'), JSON.stringify(results, null, 2));
    writeMarkdown(results, path.join(__dirname, 'reports', 'rest-postgres-benchmark.md'));
    console.log('Wrote reports/rest-postgres-benchmark.json');
    console.log('Wrote reports/rest-postgres-benchmark.md');
  } finally {
    server.close();
    await pool.end();
  }
}

if (require.main === module) {
  main().catch(error => {
    console.error(error);
    process.exit(1);
  });
}
