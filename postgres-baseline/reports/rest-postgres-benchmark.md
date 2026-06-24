# REST/PostgreSQL Benchmark Results

Date: 2026-06-23T15:36:28.886Z

This benchmark adds an endpoint-level PostgreSQL baseline using /api/register and /api/verify semantics comparable to the REST/Fabric benchmark.

## Summary

| Scenario | Runs | Requests/Run | Success | Fail | Throughput Mean (95% CI) | Avg Latency Mean (95% CI) | p95 Latency | p99 Latency | Max Latency | Avg CPU | Max CPU | Avg Memory | Max Memory |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 250 TPS REST/PostgreSQL | 3 | 500 | 1500 | 0 | 248.55 ± 0.94 TPS | 2.79 ± 3.31 ms | 2.76 ms | 29.86 ms | 47.79 ms | 23.25% | 150.50% | 126.59 MiB | 131.25 MiB |
| 1000 TPS REST/PostgreSQL | 3 | 1000 | 3000 | 0 | 924.79 ± 6.82 TPS | 1.68 ± 0.29 ms | 3.69 ms | 23.71 ms | 28.73 ms | 33.90% | 108.50% | 148.74 MiB | 158.67 MiB |

## Per-Run Details

### 250 TPS REST/PostgreSQL

| Run | Requests | Success | Fail | Throughput | Avg Latency | p95 | p99 | Max | Avg CPU | Max CPU | Avg Memory | Max Memory |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 500 | 500 | 0 | 248.88 TPS | 4.33 ms | 25.10 ms | 40.65 ms | 47.79 ms | 30.08% | 150.50% | 118.48 MiB | 128.26 MiB |
| 2 | 500 | 500 | 0 | 248.14 TPS | 1.97 ms | 2.19 ms | 29.64 ms | 30.33 ms | 21.38% | 90.70% | 130.07 MiB | 130.98 MiB |
| 3 | 500 | 500 | 0 | 248.63 TPS | 2.06 ms | 2.76 ms | 29.86 ms | 31.83 ms | 18.28% | 74.75% | 131.22 MiB | 131.25 MiB |

### 1000 TPS REST/PostgreSQL

| Run | Requests | Success | Fail | Throughput | Avg Latency | p95 | p99 | Max | Avg CPU | Max CPU | Avg Memory | Max Memory |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 1000 | 1000 | 0 | 921.66 TPS | 1.81 ms | 4.70 ms | 23.94 ms | 28.73 ms | 39.81% | 108.50% | 135.35 MiB | 135.49 MiB |
| 2 | 1000 | 1000 | 0 | 926.78 TPS | 1.65 ms | 3.69 ms | 23.71 ms | 25.53 ms | 32.46% | 78.31% | 152.26 MiB | 152.35 MiB |
| 3 | 1000 | 1000 | 0 | 925.93 TPS | 1.59 ms | 3.61 ms | 23.26 ms | 25.86 ms | 29.42% | 76.48% | 158.60 MiB | 158.67 MiB |
