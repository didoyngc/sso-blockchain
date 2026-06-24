const { Pool } = require('pg');
const { authenticator } = require('otplib');
const crypto = require('crypto');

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
    console.log("Database schema initialized.");
  } finally {
    client.release();
  }
}

async function ensureDatabase() {
  const adminPool = new Pool({
    ...pgConfig,
    database: process.env.PGMAINTENANCE_DB || 'postgres',
  });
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

async function simulateVerification(email, token) {
  const emailHash = crypto.createHash('sha256').update(email).digest('hex');
  const client = await pool.connect();
  try {
    // 1. Check rate limit
    const userRes = await client.query('SELECT * FROM users WHERE email_hash = $1', [emailHash]);
    if (userRes.rows.length === 0) return false;
    
    const user = userRes.rows[0];
    if (user.lockout_until && new Date() < user.lockout_until) {
      return false; // Locked out
    }

    // 2. Verify TOTP
    const isValid = authenticator.check(token, user.totp_secret);

    // 3. Update state and log
    await client.query('BEGIN');
    if (isValid) {
      await client.query('UPDATE users SET failed_attempts = 0, lockout_until = NULL WHERE email_hash = $1', [emailHash]);
      await client.query('INSERT INTO auth_logs (email_hash, success) VALUES ($1, $2)', [emailHash, true]);
    } else {
      const attempts = user.failed_attempts + 1;
      let lockout = null;
      if (attempts >= 5) {
        lockout = new Date(Date.now() + 15 * 60000); // 15 mins
      }
      await client.query('UPDATE users SET failed_attempts = $1, lockout_until = $2 WHERE email_hash = $3', [attempts, lockout, emailHash]);
      await client.query('INSERT INTO auth_logs (email_hash, success) VALUES ($1, $2)', [emailHash, false]);
    }
    await client.query('COMMIT');
    
    return isValid;
  } catch (e) {
    await client.query('ROLLBACK');
    throw e;
  } finally {
    client.release();
  }
}

// Simple runner
async function run() {
  await setup();
  console.log("Baseline infrastructure ready. Running benchmark...");
  
  const totalUsers = 20;
  const totalRequests = 1000;
  const tokens = [];

  // 1. Setup users
  console.log(`Registering ${totalUsers} users...`);
  const client = await pool.connect();
  try {
    for (let i=0; i<totalUsers; i++) {
      const email = `user${i}@test.com`;
      const emailHash = crypto.createHash('sha256').update(email).digest('hex');
      const secret = authenticator.generateSecret();
      await client.query('INSERT INTO users (email_hash, totp_secret) VALUES ($1, $2) ON CONFLICT DO NOTHING', [emailHash, secret]);
      tokens.push({ email, secret });
    }
  } finally {
    client.release();
  }

  // 2. Run benchmark
  console.log(`Starting ${totalRequests} TOTP verification requests...`);
  const start = Date.now();
  
  const promises = [];
  for (let i=0; i<totalRequests; i++) {
    const user = tokens[i % totalUsers];
    const code = authenticator.generate(user.secret);
    promises.push(simulateVerification(user.email, code));
  }

  await Promise.all(promises);
  const end = Date.now();
  
  const elapsedSecs = (end - start) / 1000;
  console.log(`Benchmark completed in ${elapsedSecs} seconds.`);
  console.log(`Throughput: ${(totalRequests / elapsedSecs).toFixed(2)} TPS`);
  
  pool.end();
}

if (require.main === module) {
  run().catch(error => {
    console.error(error);
    process.exit(1);
  });
}

module.exports = { setup, simulateVerification };
