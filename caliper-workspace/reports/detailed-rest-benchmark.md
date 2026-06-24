# Detailed REST/Fabric Benchmark Results

Date: 2026-06-23T10:28:55.032Z

This benchmark supplements Hyperledger Caliper by collecting per-run latency percentiles, repeated-run 95% confidence intervals, and Docker CPU/memory samples for the Fabric containers.

## Summary

| Scenario | Runs | Requests/Run | Success | Fail | Throughput Mean (95% CI) | Avg Latency Mean (95% CI) | p95 Latency | p99 Latency | Max Latency | Avg CPU | Max CPU | Avg Memory | Max Memory |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 250 TPS REST/Fabric | 3 | 500 | 1500 | 0 | 109.50 ± 0.35 TPS | 407.62 ± 42.28 ms | 1595.10 ms | 2004.82 ms | 2024.55 ms | 5.16% | 6.91% | 1081.69 MiB | 1146.26 MiB |
| 1000 TPS REST/Fabric | 3 | 1000 | 3000 | 0 | 219.23 ± 0.38 TPS | 680.04 ± 353.00 ms | 1997.41 ms | 2004.10 ms | 2016.74 ms | 10.25% | 22.87% | 1099.04 MiB | 1207.02 MiB |

## Per-Run Details

### 250 TPS REST/Fabric

| Run | Requests | Success | Fail | Throughput | Avg Latency | p95 | p99 | Max | Avg CPU | Max CPU | Avg Memory | Max Memory |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 500 | 500 | 0 | 109.55 TPS | 426.82 ms | 1601.17 ms | 1986.64 ms | 1993.66 ms | 5.00% | 6.91% | 1064.80 MiB | 1119.35 MiB |
| 2 | 500 | 500 | 0 | 109.34 TPS | 401.62 ms | 1592.27 ms | 2015.52 ms | 2024.55 ms | 4.86% | 6.36% | 1106.32 MiB | 1146.26 MiB |
| 3 | 500 | 500 | 0 | 109.60 TPS | 394.41 ms | 1595.10 ms | 2004.82 ms | 2016.18 ms | 5.64% | 5.99% | 1073.96 MiB | 1115.45 MiB |

### 1000 TPS REST/Fabric

| Run | Requests | Success | Fail | Throughput | Avg Latency | p95 | p99 | Max | Avg CPU | Max CPU | Avg Memory | Max Memory |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 1000 | 1000 | 0 | 219.35 TPS | 814.72 ms | 1997.41 ms | 2002.03 ms | 2005.81 ms | 12.77% | 22.87% | 1105.83 MiB | 1207.02 MiB |
| 2 | 1000 | 1000 | 0 | 219.06 TPS | 693.84 ms | 2004.17 ms | 2008.77 ms | 2016.74 ms | 8.15% | 9.63% | 1086.67 MiB | 1129.61 MiB |
| 3 | 1000 | 1000 | 0 | 219.30 TPS | 531.55 ms | 1659.03 ms | 2004.10 ms | 2008.43 ms | 9.82% | 12.56% | 1104.62 MiB | 1149.02 MiB |
