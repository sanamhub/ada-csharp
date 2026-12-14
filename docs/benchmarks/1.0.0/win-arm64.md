# win-arm64

Hardware: arm64, Windows, GitHub hosted.

Ratios are comparable within this file. Absolute nanoseconds are not comparable
with another platform's file, because the hardware differs.


BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2) (Hyper-V)
Cobalt 100 3.40GHz, 1 CPU, 4 logical and 4 physical cores
Memory: 15.99 GB Total, 12.93 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a


 Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error    | StdDev   | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
------------------------- |---------------------------------- |------------- |------- |----------- |------------:|---------:|---------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    47.61 ns | 0.072 ns | 0.060 ns |    47.63 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    63.56 ns | 0.061 ns | 0.054 ns |    63.57 ns |  1.34 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    63.77 ns | 0.078 ns | 0.069 ns |    63.79 ns |  1.34 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    68.75 ns | 0.064 ns | 0.056 ns |    68.76 ns |  1.44 |    0.00 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    47.05 ns | 0.109 ns | 0.102 ns |    47.03 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    61.78 ns | 0.068 ns | 0.061 ns |    61.78 ns |  1.31 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    69.90 ns | 0.048 ns | 0.042 ns |    69.90 ns |  1.49 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    76.40 ns | 0.068 ns | 0.060 ns |    76.39 ns |  1.62 |    0.00 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    47.01 ns | 0.081 ns | 0.076 ns |    47.01 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    69.84 ns | 0.109 ns | 0.102 ns |    69.80 ns |  1.49 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    75.75 ns | 0.072 ns | 0.068 ns |    75.76 ns |  1.61 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   114.40 ns | 0.076 ns | 0.071 ns |   114.38 ns |  2.43 |    0.00 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    47.17 ns | 0.050 ns | 0.047 ns |    47.17 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    79.80 ns | 0.091 ns | 0.081 ns |    79.78 ns |  1.69 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    91.58 ns | 0.083 ns | 0.069 ns |    91.58 ns |  1.94 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   145.84 ns | 0.065 ns | 0.061 ns |   145.84 ns |  3.09 |    0.00 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    47.02 ns | 0.035 ns | 0.031 ns |    47.01 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |   121.95 ns | 0.066 ns | 0.062 ns |   121.96 ns |  2.59 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   129.95 ns | 0.042 ns | 0.035 ns |   129.95 ns |  2.76 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   439.51 ns | 0.163 ns | 0.152 ns |   439.55 ns |  9.35 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    47.05 ns | 0.033 ns | 0.031 ns |    47.06 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   279.28 ns | 0.126 ns | 0.118 ns |   279.29 ns |  5.94 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   300.29 ns | 0.155 ns | 0.137 ns |   300.29 ns |  6.38 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,547.35 ns | 0.307 ns | 0.287 ns | 1,547.22 ns | 32.89 |    0.02 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    47.00 ns | 0.044 ns | 0.039 ns |    47.00 ns |  0.84 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    56.22 ns | 0.086 ns | 0.072 ns |    56.19 ns |  1.00 |    0.00 | Yes      | 0.0268 |      56 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   149.85 ns | 0.089 ns | 0.079 ns |   149.87 ns |  0.84 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   166.55 ns | 0.397 ns | 0.372 ns |   166.56 ns |  0.93 |    0.00 | No       | 0.0343 |      72 B |        0.25 |
 UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   169.52 ns | 0.095 ns | 0.084 ns |   169.50 ns |  0.95 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   179.24 ns | 0.381 ns | 0.356 ns |   179.36 ns |  1.00 |    0.00 | Yes      | 0.1376 |     288 B |        1.00 |
 UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   185.57 ns | 0.153 ns | 0.127 ns |   185.57 ns |  1.04 |    0.00 | No       | 0.0343 |      72 B |        0.25 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,262.75 ns | 1.415 ns | 1.324 ns | 1,262.88 ns |  1.00 |    0.00 | Yes      | 0.6256 |    1312 B |        1.00 |
 UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,406.60 ns | 1.134 ns | 0.947 ns | 1,406.92 ns |  1.11 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,407.17 ns | 0.899 ns | 0.797 ns | 1,407.20 ns |  1.11 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,565.15 ns | 1.707 ns | 1.596 ns | 1,565.95 ns |  1.24 |    0.00 | No       | 0.1869 |     392 B |        0.30 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   284.66 ns | 0.337 ns | 0.299 ns |   284.70 ns |  1.00 |    0.00 | Yes      | 0.1753 |     367 B |        1.00 |
 BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   335.15 ns | 0.133 ns | 0.118 ns |   335.16 ns |  1.18 |    0.00 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   223.44 ns | 0.439 ns | 0.389 ns |   223.55 ns |  1.00 |    0.00 | Yes      | 0.1023 |     214 B |        1.00 |
 BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   333.09 ns | 0.239 ns | 0.224 ns |   333.02 ns |  1.49 |    0.00 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |    97.40 ns | 0.157 ns | 0.139 ns |    97.37 ns |  1.00 |    0.00 | Yes      | 0.0415 |      87 B |        1.00 |
 BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   167.51 ns | 0.125 ns | 0.117 ns |   167.50 ns |  1.72 |    0.00 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   115.52 ns | 0.286 ns | 0.253 ns |   115.46 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   297.89 ns | 0.420 ns | 0.393 ns |   297.75 ns |  2.58 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   326.31 ns | 0.498 ns | 0.466 ns |   326.32 ns |  2.82 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   329.94 ns | 0.332 ns | 0.277 ns |   329.91 ns |  2.86 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   338.78 ns | 0.349 ns | 0.309 ns |   338.79 ns |  2.93 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   112.70 ns | 0.567 ns | 0.531 ns |   112.60 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   304.23 ns | 0.192 ns | 0.171 ns |   304.28 ns |  2.70 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   330.71 ns | 0.406 ns | 0.380 ns |   330.74 ns |  2.93 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   333.94 ns | 0.145 ns | 0.113 ns |   333.94 ns |  2.96 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   345.64 ns | 0.214 ns | 0.167 ns |   345.68 ns |  3.07 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   111.71 ns | 0.229 ns | 0.214 ns |   111.75 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   306.38 ns | 0.213 ns | 0.166 ns |   306.42 ns |  2.74 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   332.36 ns | 0.182 ns | 0.152 ns |   332.42 ns |  2.98 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   335.81 ns | 0.276 ns | 0.230 ns |   335.75 ns |  3.01 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   347.32 ns | 0.296 ns | 0.277 ns |   347.30 ns |  3.11 |    0.01 | No       |      - |         - |          NA |

```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2) (Hyper-V)
Cobalt 100 3.40GHz, 1 CPU, 4 logical and 4 physical cores
Memory: 15.99 GB Total, 12.93 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a


```
| Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error    | StdDev   | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
|------------------------- |---------------------------------- |------------- |------- |----------- |------------:|---------:|---------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    47.61 ns | 0.072 ns | 0.060 ns |    47.63 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    63.56 ns | 0.061 ns | 0.054 ns |    63.57 ns |  1.34 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    63.77 ns | 0.078 ns | 0.069 ns |    63.79 ns |  1.34 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    68.75 ns | 0.064 ns | 0.056 ns |    68.76 ns |  1.44 |    0.00 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    47.05 ns | 0.109 ns | 0.102 ns |    47.03 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    61.78 ns | 0.068 ns | 0.061 ns |    61.78 ns |  1.31 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    69.90 ns | 0.048 ns | 0.042 ns |    69.90 ns |  1.49 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    76.40 ns | 0.068 ns | 0.060 ns |    76.39 ns |  1.62 |    0.00 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    47.01 ns | 0.081 ns | 0.076 ns |    47.01 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    69.84 ns | 0.109 ns | 0.102 ns |    69.80 ns |  1.49 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    75.75 ns | 0.072 ns | 0.068 ns |    75.76 ns |  1.61 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   114.40 ns | 0.076 ns | 0.071 ns |   114.38 ns |  2.43 |    0.00 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    47.17 ns | 0.050 ns | 0.047 ns |    47.17 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    79.80 ns | 0.091 ns | 0.081 ns |    79.78 ns |  1.69 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    91.58 ns | 0.083 ns | 0.069 ns |    91.58 ns |  1.94 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   145.84 ns | 0.065 ns | 0.061 ns |   145.84 ns |  3.09 |    0.00 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    47.02 ns | 0.035 ns | 0.031 ns |    47.01 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |   121.95 ns | 0.066 ns | 0.062 ns |   121.96 ns |  2.59 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   129.95 ns | 0.042 ns | 0.035 ns |   129.95 ns |  2.76 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   439.51 ns | 0.163 ns | 0.152 ns |   439.55 ns |  9.35 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    47.05 ns | 0.033 ns | 0.031 ns |    47.06 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   279.28 ns | 0.126 ns | 0.118 ns |   279.29 ns |  5.94 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   300.29 ns | 0.155 ns | 0.137 ns |   300.29 ns |  6.38 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,547.35 ns | 0.307 ns | 0.287 ns | 1,547.22 ns | 32.89 |    0.02 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    47.00 ns | 0.044 ns | 0.039 ns |    47.00 ns |  0.84 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    56.22 ns | 0.086 ns | 0.072 ns |    56.19 ns |  1.00 |    0.00 | Yes      | 0.0268 |      56 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   149.85 ns | 0.089 ns | 0.079 ns |   149.87 ns |  0.84 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   166.55 ns | 0.397 ns | 0.372 ns |   166.56 ns |  0.93 |    0.00 | No       | 0.0343 |      72 B |        0.25 |
| UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   169.52 ns | 0.095 ns | 0.084 ns |   169.50 ns |  0.95 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   179.24 ns | 0.381 ns | 0.356 ns |   179.36 ns |  1.00 |    0.00 | Yes      | 0.1376 |     288 B |        1.00 |
| UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   185.57 ns | 0.153 ns | 0.127 ns |   185.57 ns |  1.04 |    0.00 | No       | 0.0343 |      72 B |        0.25 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,262.75 ns | 1.415 ns | 1.324 ns | 1,262.88 ns |  1.00 |    0.00 | Yes      | 0.6256 |    1312 B |        1.00 |
| UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,406.60 ns | 1.134 ns | 0.947 ns | 1,406.92 ns |  1.11 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,407.17 ns | 0.899 ns | 0.797 ns | 1,407.20 ns |  1.11 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,565.15 ns | 1.707 ns | 1.596 ns | 1,565.95 ns |  1.24 |    0.00 | No       | 0.1869 |     392 B |        0.30 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   284.66 ns | 0.337 ns | 0.299 ns |   284.70 ns |  1.00 |    0.00 | Yes      | 0.1753 |     367 B |        1.00 |
| BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   335.15 ns | 0.133 ns | 0.118 ns |   335.16 ns |  1.18 |    0.00 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   223.44 ns | 0.439 ns | 0.389 ns |   223.55 ns |  1.00 |    0.00 | Yes      | 0.1023 |     214 B |        1.00 |
| BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   333.09 ns | 0.239 ns | 0.224 ns |   333.02 ns |  1.49 |    0.00 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |    97.40 ns | 0.157 ns | 0.139 ns |    97.37 ns |  1.00 |    0.00 | Yes      | 0.0415 |      87 B |        1.00 |
| BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   167.51 ns | 0.125 ns | 0.117 ns |   167.50 ns |  1.72 |    0.00 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   115.52 ns | 0.286 ns | 0.253 ns |   115.46 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   297.89 ns | 0.420 ns | 0.393 ns |   297.75 ns |  2.58 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   326.31 ns | 0.498 ns | 0.466 ns |   326.32 ns |  2.82 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   329.94 ns | 0.332 ns | 0.277 ns |   329.91 ns |  2.86 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   338.78 ns | 0.349 ns | 0.309 ns |   338.79 ns |  2.93 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   112.70 ns | 0.567 ns | 0.531 ns |   112.60 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   304.23 ns | 0.192 ns | 0.171 ns |   304.28 ns |  2.70 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   330.71 ns | 0.406 ns | 0.380 ns |   330.74 ns |  2.93 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   333.94 ns | 0.145 ns | 0.113 ns |   333.94 ns |  2.96 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   345.64 ns | 0.214 ns | 0.167 ns |   345.68 ns |  3.07 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   111.71 ns | 0.229 ns | 0.214 ns |   111.75 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   306.38 ns | 0.213 ns | 0.166 ns |   306.42 ns |  2.74 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   332.36 ns | 0.182 ns | 0.152 ns |   332.42 ns |  2.98 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   335.81 ns | 0.276 ns | 0.230 ns |   335.75 ns |  3.01 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   347.32 ns | 0.296 ns | 0.277 ns |   347.30 ns |  3.11 |    0.01 | No       |      - |         - |          NA |

