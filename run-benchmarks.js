#!/usr/bin/env node
'use strict';

const fs = require('fs');
const net = require('net');
const path = require('path');
const { spawn } = require('child_process');

const rootDir = __dirname;
const fabricDir = process.env.FABRIC_TEST_NETWORK || path.resolve(rootDir, '..', 'fabric-samples', 'test-network');
const restDir = path.join(rootDir, 'rest-api-go');
const caliperDir = path.join(rootDir, 'caliper-workspace');
const chaincodeDir = path.join(rootDir, 'chaincode-go');
const collectionsConfig = path.join(chaincodeDir, 'collections_config.json');

const args = new Set(process.argv.slice(2));
const skipNetwork = args.has('--skip-network');
const skipCaliper = args.has('--skip-caliper');
const skipDetailed = args.has('--skip-detailed');
const skipPostgres = args.has('--skip-postgres');

const isWindows = process.platform === 'win32';
const networkSh = path.join(fabricDir, 'network.sh');
const networkBat = path.join(fabricDir, 'network.bat');
const networkScript = isWindows && fs.existsSync(networkBat) ? networkBat : networkSh;
const restBinary = path.join(restDir, isWindows ? 'api.exe' : 'api');

let restProcess = null;

function log(message) {
    console.log(`[benchmark] ${message}`);
}

function commandName(command) {
    return isWindows && !command.endsWith('.bat') && !command.endsWith('.cmd') && !command.endsWith('.exe')
        ? `${command}.cmd`
        : command;
}

function run(command, commandArgs, options = {}) {
    return new Promise((resolve, reject) => {
        log(`${command} ${commandArgs.join(' ')}`);
        const child = spawn(command, commandArgs, {
            cwd: options.cwd || rootDir,
            env: { ...process.env, ...(options.env || {}) },
            stdio: options.stdio || 'inherit',
            shell: false
        });

        child.on('error', reject);
        child.on('exit', code => {
            if (code === 0) {
                resolve();
            } else {
                reject(new Error(`${command} exited with code ${code}`));
            }
        });
    });
}

function runCapture(command, commandArgs, options = {}) {
    return new Promise((resolve, reject) => {
        const child = spawn(command, commandArgs, {
            cwd: options.cwd || rootDir,
            env: { ...process.env, ...(options.env || {}) },
            stdio: ['ignore', 'pipe', 'pipe'],
            shell: false
        });

        let stdout = '';
        let stderr = '';
        child.stdout.on('data', chunk => { stdout += chunk.toString(); });
        child.stderr.on('data', chunk => { stderr += chunk.toString(); });
        child.on('error', reject);
        child.on('exit', code => {
            if (code === 0) {
                resolve(stdout);
            } else {
                reject(new Error(`${command} exited with code ${code}\n${stderr}`));
            }
        });
    });
}

function waitForPort(port, timeoutMs = 60000) {
    const deadline = Date.now() + timeoutMs;
    return new Promise((resolve, reject) => {
        function attempt() {
            const socket = net.createConnection({ host: '127.0.0.1', port }, () => {
                socket.end();
                resolve();
            });
            socket.on('error', () => {
                socket.destroy();
                if (Date.now() > deadline) {
                    reject(new Error(`Timed out waiting for port ${port}`));
                } else {
                    setTimeout(attempt, 1000);
                }
            });
        }
        attempt();
    });
}

async function ensureTool(command, versionArgs = ['--version']) {
    try {
        const output = await runCapture(commandName(command), versionArgs);
        log(`${command}: ${output.split('\n')[0]}`);
    } catch (error) {
        throw new Error(`Missing or unusable tool: ${command}. ${error.message}`);
    }
}

async function findSingleFile(dir) {
    const entries = await fs.promises.readdir(dir);
    const files = entries.filter(entry => !entry.startsWith('.'));
    if (files.length !== 1) {
        throw new Error(`Expected exactly one key file in ${dir}, found ${files.length}`);
    }
    return path.join(dir, files[0]);
}

function toPosixRelativeFromCaliper(filePath) {
    return path.relative(caliperDir, filePath).split(path.sep).join('/');
}

async function updateCaliperNetworkConfig() {
    const org1Key = await findSingleFile(path.join(
        fabricDir,
        'organizations',
        'peerOrganizations',
        'org1.example.com',
        'users',
        'User1@org1.example.com',
        'msp',
        'keystore'
    ));
    const org2Key = await findSingleFile(path.join(
        fabricDir,
        'organizations',
        'peerOrganizations',
        'org2.example.com',
        'users',
        'User1@org2.example.com',
        'msp',
        'keystore'
    ));

    const networkConfigPath = path.join(caliperDir, 'networkConfig.yaml');
    let yaml = await fs.promises.readFile(networkConfigPath, 'utf8');
    yaml = yaml.replace(/path: ['"]?\.\.\/\.\.\/fabric-samples\/test-network\/organizations\/peerOrganizations\/org1\.example\.com\/users\/User1@org1\.example\.com\/msp\/keystore\/[^'"\n]+['"]?/,
        `path: '${toPosixRelativeFromCaliper(org1Key)}'`);
    yaml = yaml.replace(/path: ['"]?\.\.\/\.\.\/fabric-samples\/test-network\/organizations\/peerOrganizations\/org2\.example\.com\/users\/User1@org2\.example\.com\/msp\/keystore\/[^'"\n]+['"]?/,
        `path: '${toPosixRelativeFromCaliper(org2Key)}'`);
    await fs.promises.writeFile(networkConfigPath, yaml);
    log('Updated caliper-workspace/networkConfig.yaml with current Fabric CA key files.');
}

async function startFabricNetwork() {
    if (!fs.existsSync(networkScript)) {
        throw new Error(`Fabric test-network script not found: ${networkScript}`);
    }

    const networkCommand = isWindows && networkScript.endsWith('.sh') ? 'bash' : networkScript;
    const networkPrefix = isWindows && networkScript.endsWith('.sh') ? [networkScript] : [];

    await run(networkCommand, [...networkPrefix, 'down'], { cwd: fabricDir });
    await run(networkCommand, [...networkPrefix, 'up', 'createChannel', '-c', 'mychannel', '-ca'], { cwd: fabricDir });
    await run(networkCommand, [...networkPrefix,
        'deployCC',
        '-ccn', 'sso_smartcontract',
        '-ccp', chaincodeDir,
        '-ccl', 'go',
        '-cccg', collectionsConfig
    ], { cwd: fabricDir });
    await updateCaliperNetworkConfig();
}

async function assertFabricNetworkRunning() {
    try {
        const output = await runCapture(commandName('docker'), ['ps', '--format', '{{.Names}}']);
        if (!output.includes('peer0.org1.example.com') || !output.includes('orderer.example.com')) {
            throw new Error('peer0.org1.example.com/orderer.example.com not found in running containers');
        }
    } catch (error) {
        throw new Error(`--skip-network requires an already running Fabric test network. Run "npm run benchmark" first, or start Fabric manually. ${error.message}`);
    }
}

async function startRestApi() {
    await run(commandName('go'), ['build', '-o', restBinary, 'main.go'], { cwd: restDir });
    restProcess = spawn(restBinary, [], {
        cwd: restDir,
        env: process.env,
        stdio: ['ignore', 'pipe', 'pipe']
    });
    restProcess.stdout.on('data', chunk => process.stdout.write(`[rest] ${chunk}`));
    restProcess.stderr.on('data', chunk => process.stderr.write(`[rest] ${chunk}`));
    restProcess.on('exit', code => log(`REST API exited with code ${code}`));
    await waitForPort(3000);
}

async function runSmokeTest() {
    const script = `
const { generateSecret, generateSync } = require('otplib');
const email = 'runner_' + Date.now() + '@bench.test';
const secret = generateSecret();
const code = generateSync({ secret });
async function post(path, body) {
  const response = await fetch('http://localhost:3000' + path, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body)
  });
  const payload = await response.json();
  if (!response.ok || payload.success === false) {
    throw new Error(path + ' failed: ' + (payload.error || response.statusText));
  }
}
(async () => {
  await post('/api/register', { email, totpSecret: secret });
  await post('/api/verify', { email, totpCode: code });
  console.log('Smoke test passed for ' + email);
})().catch(error => { console.error(error); process.exit(1); });
`;
    await run(commandName('node'), ['-e', script], { cwd: caliperDir });
}

async function runPostgresBaseline() {
    log('Running PostgreSQL baselines against local PostgreSQL.');
    await run(commandName('node'), ['baseline_test.js'], { cwd: path.join(rootDir, 'postgres-baseline') });
    await run(commandName('node'), ['rest_baseline_benchmark.js'], { cwd: path.join(rootDir, 'postgres-baseline') });
}

async function runCaliperBenchmarks() {
    await run(commandName('npx'), [
        'caliper',
        'launch',
        'manager',
        '--caliper-workspace', '.',
        '--caliper-networkconfig', 'networkConfig.yaml',
        '--caliper-benchconfig', 'benchmarks/totp-benchmark.yaml'
    ], { cwd: caliperDir });

    await run(commandName('npx'), [
        'caliper',
        'launch',
        'manager',
        '--caliper-workspace', '.',
        '--caliper-networkconfig', 'networkConfig.yaml',
        '--caliper-benchconfig', 'benchmarks/totp-extreme-benchmark.yaml'
    ], { cwd: caliperDir });
}

async function main() {
    await ensureTool('node');
    await ensureTool('npm');
    await ensureTool('npx');
    await ensureTool('go', ['version']);
    await ensureTool('docker', ['--version']);
    await ensureTool('dotnet', ['--version']);

    await run(commandName('go'), ['test', './...'], { cwd: chaincodeDir });
    await run(commandName('go'), ['test', './...'], { cwd: restDir });
    await run(commandName('dotnet'), ['build'], { cwd: path.join(rootDir, 'IdentityServer', 'IdentityServer') });

    if (!skipNetwork) {
        await startFabricNetwork();
    } else {
        await assertFabricNetworkRunning();
        await updateCaliperNetworkConfig();
    }

    await startRestApi();
    await runSmokeTest();

    if (!skipPostgres) {
        await runPostgresBaseline();
    }
    if (!skipCaliper) {
        await runCaliperBenchmarks();
    }
    if (!skipDetailed) {
        await run(commandName('node'), ['benchmarks/detailed-rest-benchmark.js'], { cwd: caliperDir });
    }

    log('Benchmark workflow completed.');
}

main()
    .catch(error => {
        console.error(error);
        process.exitCode = 1;
    })
    .finally(() => {
        if (restProcess && !restProcess.killed) {
            restProcess.kill();
        }
    });
