# osx-arm64

Hardware: arm64, Apple Silicon, GitHub hosted.

Ratios are comparable within this file. Absolute nanoseconds are not comparable
with another platform's file, because the hardware differs.


BenchmarkDotNet v0.16.0-preview.2, macOS Sequoia 15.8.3 (24H241) [Darwin 24.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.45 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a


 Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error     | StdDev     | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
------------------------- |---------------------------------- |------------- |------- |----------- |------------:|----------:|-----------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    42.89 ns |  0.909 ns |   2.504 ns |    42.12 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    60.06 ns |  1.745 ns |   5.090 ns |    59.37 ns |  1.40 |    0.14 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    62.82 ns |  1.860 ns |   5.367 ns |    62.76 ns |  1.47 |    0.15 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    67.46 ns |  2.142 ns |   6.282 ns |    67.16 ns |  1.58 |    0.17 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    49.27 ns |  1.462 ns |   4.218 ns |    49.54 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    60.51 ns |  1.730 ns |   5.074 ns |    60.32 ns |  1.24 |    0.15 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    67.08 ns |  1.713 ns |   5.051 ns |    67.73 ns |  1.37 |    0.16 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    70.73 ns |  1.400 ns |   1.557 ns |    70.76 ns |  1.45 |    0.13 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    43.51 ns |  0.868 ns |   1.401 ns |    43.46 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    65.80 ns |  1.747 ns |   5.097 ns |    65.98 ns |  1.51 |    0.13 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    70.13 ns |  1.924 ns |   5.644 ns |    71.17 ns |  1.61 |    0.14 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   105.70 ns |  2.698 ns |   7.955 ns |   107.77 ns |  2.43 |    0.20 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    46.28 ns |  0.915 ns |   2.611 ns |    47.19 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    73.07 ns |  1.591 ns |   4.642 ns |    75.00 ns |  1.58 |    0.14 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    81.11 ns |  2.081 ns |   6.136 ns |    82.34 ns |  1.76 |    0.17 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   134.11 ns |  3.294 ns |   9.660 ns |   137.08 ns |  2.91 |    0.27 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    45.97 ns |  1.111 ns |   3.275 ns |    47.18 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |   116.32 ns |  3.659 ns |  10.789 ns |   118.01 ns |  2.54 |    0.30 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   119.61 ns |  2.894 ns |   8.534 ns |   121.40 ns |  2.62 |    0.27 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   405.03 ns |  8.890 ns |  26.212 ns |   412.98 ns |  8.86 |    0.86 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    48.22 ns |  1.392 ns |   4.061 ns |    48.48 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   271.04 ns |  6.033 ns |  17.787 ns |   274.15 ns |  5.66 |    0.59 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   288.57 ns |  7.095 ns |  20.696 ns |   288.53 ns |  6.03 |    0.65 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,370.74 ns | 33.262 ns |  97.550 ns | 1,389.04 ns | 28.62 |    3.10 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    47.04 ns |  1.050 ns |   3.014 ns |    47.19 ns |  0.84 |    0.08 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    56.31 ns |  1.374 ns |   4.028 ns |    56.93 ns |  1.00 |    0.00 | Yes      | 0.0089 |      56 B |        1.00 |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   113.84 ns |  2.600 ns |   7.586 ns |   113.21 ns |  0.75 |    0.07 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   141.40 ns |  3.986 ns |  11.754 ns |   142.80 ns |  0.94 |    0.10 | No       | 0.0114 |      72 B |        0.25 |
 UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   142.47 ns |  4.206 ns |  12.269 ns |   139.70 ns |  0.94 |    0.10 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   144.17 ns |  4.207 ns |  12.205 ns |   144.47 ns |  0.96 |    0.10 | No       | 0.0114 |      72 B |        0.25 |
 UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   151.50 ns |  3.571 ns |  10.415 ns |   152.16 ns |  1.00 |    0.00 | Yes      | 0.0458 |     288 B |        1.00 |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          |   959.39 ns | 24.565 ns |  71.267 ns |   950.32 ns |  1.00 |    0.00 | Yes      | 0.2089 |    1312 B |        1.00 |
 UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,148.32 ns | 37.942 ns | 111.279 ns | 1,147.25 ns |  1.20 |    0.14 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,148.46 ns | 27.797 ns |  79.307 ns | 1,159.59 ns |  1.20 |    0.12 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,262.37 ns | 34.716 ns | 101.815 ns | 1,281.91 ns |  1.32 |    0.14 | No       | 0.0610 |     392 B |        0.30 |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   236.15 ns |  5.578 ns |  16.184 ns |   233.95 ns |  1.00 |    0.00 | Yes      | 0.0583 |     367 B |        1.00 |
 BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   279.76 ns |  7.432 ns |  21.678 ns |   279.60 ns |  1.19 |    0.12 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   214.30 ns |  6.866 ns |  19.810 ns |   215.98 ns |  1.00 |    0.00 | Yes      | 0.0339 |     214 B |        1.00 |
 BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   282.46 ns |  9.790 ns |  28.090 ns |   278.06 ns |  1.33 |    0.18 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |    84.01 ns |  1.674 ns |   1.566 ns |    84.30 ns |  1.00 |    0.00 | Yes      | 0.0138 |      87 B |        1.00 |
 BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   138.57 ns |  4.371 ns |  12.819 ns |   141.36 ns |  1.65 |    0.15 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   104.02 ns |  3.180 ns |   9.226 ns |   104.10 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   262.62 ns |  8.329 ns |  24.296 ns |   261.02 ns |  2.54 |    0.32 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   270.43 ns |  9.432 ns |  27.513 ns |   264.39 ns |  2.62 |    0.35 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   306.00 ns |  8.933 ns |  26.199 ns |   305.19 ns |  2.96 |    0.36 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   330.78 ns |  8.046 ns |  23.214 ns |   330.96 ns |  3.20 |    0.36 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   104.18 ns |  2.135 ns |   6.262 ns |   103.54 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   265.30 ns |  4.887 ns |   5.817 ns |   263.97 ns |  2.56 |    0.16 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   276.61 ns |  5.500 ns |  10.464 ns |   276.52 ns |  2.66 |    0.18 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   296.62 ns | 13.626 ns |  39.963 ns |   297.40 ns |  2.86 |    0.42 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   315.80 ns | 11.562 ns |  33.727 ns |   314.98 ns |  3.04 |    0.37 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   112.76 ns |  4.570 ns |  13.404 ns |   110.11 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   277.27 ns |  8.762 ns |  25.558 ns |   271.95 ns |  2.49 |    0.36 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   282.05 ns |  5.795 ns |  16.905 ns |   277.98 ns |  2.53 |    0.32 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   304.90 ns | 10.873 ns |  31.889 ns |   302.25 ns |  2.74 |    0.42 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   314.62 ns | 13.244 ns |  38.842 ns |   313.75 ns |  2.83 |    0.47 | No       |      - |         - |          NA |

```

BenchmarkDotNet v0.16.0-preview.2, macOS Sequoia 15.8.3 (24H241) [Darwin 24.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
Memory: 7 GB Total, 0.45 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a


```
| Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error     | StdDev     | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
|------------------------- |---------------------------------- |------------- |------- |----------- |------------:|----------:|-----------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    42.89 ns |  0.909 ns |   2.504 ns |    42.12 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    60.06 ns |  1.745 ns |   5.090 ns |    59.37 ns |  1.40 |    0.14 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    62.82 ns |  1.860 ns |   5.367 ns |    62.76 ns |  1.47 |    0.15 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    67.46 ns |  2.142 ns |   6.282 ns |    67.16 ns |  1.58 |    0.17 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    49.27 ns |  1.462 ns |   4.218 ns |    49.54 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    60.51 ns |  1.730 ns |   5.074 ns |    60.32 ns |  1.24 |    0.15 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    67.08 ns |  1.713 ns |   5.051 ns |    67.73 ns |  1.37 |    0.16 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    70.73 ns |  1.400 ns |   1.557 ns |    70.76 ns |  1.45 |    0.13 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    43.51 ns |  0.868 ns |   1.401 ns |    43.46 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    65.80 ns |  1.747 ns |   5.097 ns |    65.98 ns |  1.51 |    0.13 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    70.13 ns |  1.924 ns |   5.644 ns |    71.17 ns |  1.61 |    0.14 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   105.70 ns |  2.698 ns |   7.955 ns |   107.77 ns |  2.43 |    0.20 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    46.28 ns |  0.915 ns |   2.611 ns |    47.19 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    73.07 ns |  1.591 ns |   4.642 ns |    75.00 ns |  1.58 |    0.14 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    81.11 ns |  2.081 ns |   6.136 ns |    82.34 ns |  1.76 |    0.17 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   134.11 ns |  3.294 ns |   9.660 ns |   137.08 ns |  2.91 |    0.27 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    45.97 ns |  1.111 ns |   3.275 ns |    47.18 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |   116.32 ns |  3.659 ns |  10.789 ns |   118.01 ns |  2.54 |    0.30 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   119.61 ns |  2.894 ns |   8.534 ns |   121.40 ns |  2.62 |    0.27 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   405.03 ns |  8.890 ns |  26.212 ns |   412.98 ns |  8.86 |    0.86 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    48.22 ns |  1.392 ns |   4.061 ns |    48.48 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   271.04 ns |  6.033 ns |  17.787 ns |   274.15 ns |  5.66 |    0.59 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   288.57 ns |  7.095 ns |  20.696 ns |   288.53 ns |  6.03 |    0.65 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,370.74 ns | 33.262 ns |  97.550 ns | 1,389.04 ns | 28.62 |    3.10 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    47.04 ns |  1.050 ns |   3.014 ns |    47.19 ns |  0.84 |    0.08 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    56.31 ns |  1.374 ns |   4.028 ns |    56.93 ns |  1.00 |    0.00 | Yes      | 0.0089 |      56 B |        1.00 |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   113.84 ns |  2.600 ns |   7.586 ns |   113.21 ns |  0.75 |    0.07 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   141.40 ns |  3.986 ns |  11.754 ns |   142.80 ns |  0.94 |    0.10 | No       | 0.0114 |      72 B |        0.25 |
| UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   142.47 ns |  4.206 ns |  12.269 ns |   139.70 ns |  0.94 |    0.10 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   144.17 ns |  4.207 ns |  12.205 ns |   144.47 ns |  0.96 |    0.10 | No       | 0.0114 |      72 B |        0.25 |
| UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   151.50 ns |  3.571 ns |  10.415 ns |   152.16 ns |  1.00 |    0.00 | Yes      | 0.0458 |     288 B |        1.00 |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          |   959.39 ns | 24.565 ns |  71.267 ns |   950.32 ns |  1.00 |    0.00 | Yes      | 0.2089 |    1312 B |        1.00 |
| UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,148.32 ns | 37.942 ns | 111.279 ns | 1,147.25 ns |  1.20 |    0.14 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,148.46 ns | 27.797 ns |  79.307 ns | 1,159.59 ns |  1.20 |    0.12 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,262.37 ns | 34.716 ns | 101.815 ns | 1,281.91 ns |  1.32 |    0.14 | No       | 0.0610 |     392 B |        0.30 |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   236.15 ns |  5.578 ns |  16.184 ns |   233.95 ns |  1.00 |    0.00 | Yes      | 0.0583 |     367 B |        1.00 |
| BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   279.76 ns |  7.432 ns |  21.678 ns |   279.60 ns |  1.19 |    0.12 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   214.30 ns |  6.866 ns |  19.810 ns |   215.98 ns |  1.00 |    0.00 | Yes      | 0.0339 |     214 B |        1.00 |
| BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   282.46 ns |  9.790 ns |  28.090 ns |   278.06 ns |  1.33 |    0.18 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |    84.01 ns |  1.674 ns |   1.566 ns |    84.30 ns |  1.00 |    0.00 | Yes      | 0.0138 |      87 B |        1.00 |
| BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   138.57 ns |  4.371 ns |  12.819 ns |   141.36 ns |  1.65 |    0.15 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   104.02 ns |  3.180 ns |   9.226 ns |   104.10 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   262.62 ns |  8.329 ns |  24.296 ns |   261.02 ns |  2.54 |    0.32 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   270.43 ns |  9.432 ns |  27.513 ns |   264.39 ns |  2.62 |    0.35 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   306.00 ns |  8.933 ns |  26.199 ns |   305.19 ns |  2.96 |    0.36 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   330.78 ns |  8.046 ns |  23.214 ns |   330.96 ns |  3.20 |    0.36 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   104.18 ns |  2.135 ns |   6.262 ns |   103.54 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   265.30 ns |  4.887 ns |   5.817 ns |   263.97 ns |  2.56 |    0.16 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   276.61 ns |  5.500 ns |  10.464 ns |   276.52 ns |  2.66 |    0.18 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   296.62 ns | 13.626 ns |  39.963 ns |   297.40 ns |  2.86 |    0.42 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   315.80 ns | 11.562 ns |  33.727 ns |   314.98 ns |  3.04 |    0.37 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   112.76 ns |  4.570 ns |  13.404 ns |   110.11 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   277.27 ns |  8.762 ns |  25.558 ns |   271.95 ns |  2.49 |    0.36 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   282.05 ns |  5.795 ns |  16.905 ns |   277.98 ns |  2.53 |    0.32 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   304.90 ns | 10.873 ns |  31.889 ns |   302.25 ns |  2.74 |    0.42 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   314.62 ns | 13.244 ns |  38.842 ns |   313.75 ns |  2.83 |    0.47 | No       |      - |         - |          NA |

