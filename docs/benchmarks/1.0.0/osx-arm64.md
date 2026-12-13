# osx-arm64

Hardware: arm64, Apple Silicon, GitHub hosted.

Ratios are comparable within this file. Absolute nanoseconds are not comparable
with another platform's file, because the hardware differs.


BenchmarkDotNet v0.15.8, macOS Sequoia 15.8.3 (24H241) [Darwin 24.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
.NET SDK 10.0.405
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a


 Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error     | StdDev     | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
------------------------- |---------------------------------- |------------- |------- |----------- |------------:|----------:|-----------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    38.48 ns |  0.811 ns |   0.965 ns |    38.26 ns |  1.00 |    0.03 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    51.23 ns |  0.961 ns |   1.144 ns |    51.36 ns |  1.33 |    0.04 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    56.04 ns |  1.157 ns |   1.188 ns |    56.33 ns |  1.46 |    0.05 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    57.16 ns |  1.155 ns |   1.330 ns |    57.34 ns |  1.49 |    0.05 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    38.86 ns |  0.797 ns |   0.949 ns |    39.12 ns |  1.00 |    0.03 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    54.79 ns |  1.106 ns |   1.087 ns |    55.03 ns |  1.41 |    0.04 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    57.84 ns |  1.158 ns |   1.464 ns |    58.33 ns |  1.49 |    0.05 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    68.48 ns |  1.350 ns |   1.755 ns |    69.01 ns |  1.76 |    0.06 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    39.76 ns |  0.783 ns |   0.962 ns |    40.05 ns |  1.00 |    0.03 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    58.99 ns |  1.175 ns |   1.398 ns |    59.21 ns |  1.48 |    0.05 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    61.79 ns |  1.240 ns |   1.778 ns |    62.17 ns |  1.55 |    0.06 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |    95.60 ns |  1.872 ns |   2.081 ns |    95.87 ns |  2.41 |    0.08 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    39.70 ns |  0.829 ns |   1.407 ns |    39.59 ns |  1.00 |    0.05 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    66.00 ns |  1.353 ns |   3.750 ns |    64.58 ns |  1.66 |    0.11 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    73.91 ns |  1.519 ns |   1.975 ns |    74.55 ns |  1.86 |    0.08 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   123.54 ns |  2.507 ns |   4.189 ns |   123.30 ns |  3.12 |    0.15 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    43.31 ns |  0.957 ns |   2.808 ns |    42.77 ns |  1.00 |    0.09 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |   109.61 ns |  2.740 ns |   7.906 ns |   108.50 ns |  2.54 |    0.24 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   114.71 ns |  2.314 ns |   5.545 ns |   113.73 ns |  2.66 |    0.21 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   380.05 ns | 11.639 ns |  33.951 ns |   374.16 ns |  8.81 |    0.96 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    44.64 ns |  1.336 ns |   3.875 ns |    44.27 ns |  1.01 |    0.12 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   263.67 ns |  6.018 ns |  16.974 ns |   261.62 ns |  5.95 |    0.63 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   277.08 ns |  6.410 ns |  18.288 ns |   274.05 ns |  6.25 |    0.67 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,386.83 ns | 41.655 ns | 122.167 ns | 1,368.37 ns | 31.30 |    3.80 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    46.36 ns |  1.579 ns |   4.454 ns |    45.30 ns |  0.68 |    0.09 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    68.38 ns |  2.135 ns |   6.294 ns |    67.41 ns |  1.01 |    0.13 | Yes      | 0.0088 |      56 B |        1.00 |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   102.75 ns |  2.067 ns |   2.614 ns |   102.80 ns |  0.68 |    0.06 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   115.24 ns |  1.084 ns |   0.905 ns |   115.38 ns |  0.76 |    0.06 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   128.44 ns |  2.782 ns |   7.982 ns |   127.79 ns |  0.85 |    0.08 | No       | 0.0114 |      72 B |        0.25 |
 UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   145.64 ns |  3.122 ns |   9.155 ns |   144.46 ns |  0.97 |    0.10 | No       | 0.0114 |      72 B |        0.25 |
 UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   151.70 ns |  4.279 ns |  12.549 ns |   148.73 ns |  1.01 |    0.11 | Yes      | 0.0458 |     288 B |        1.00 |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,034.66 ns | 19.881 ns |  48.768 ns | 1,023.91 ns |  0.82 |    0.07 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,077.04 ns | 27.015 ns |  77.074 ns | 1,068.77 ns |  0.85 |    0.09 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,171.38 ns | 32.695 ns |  95.889 ns | 1,185.80 ns |  0.93 |    0.10 | No       | 0.0610 |     392 B |        0.18 |
 UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,266.84 ns | 32.110 ns |  93.666 ns | 1,249.90 ns |  1.01 |    0.10 | Yes      | 0.3433 |    2160 B |        1.00 |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   238.12 ns |  4.365 ns |   6.261 ns |   239.11 ns |  0.85 |    0.03 | No       |      - |         - |        0.00 |
 BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   281.66 ns |  5.471 ns |   6.081 ns |   283.53 ns |  1.00 |    0.03 | Yes      | 0.0591 |     371 B |        1.00 |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   235.19 ns |  4.653 ns |   4.125 ns |   235.85 ns |  0.95 |    0.03 | No       |      - |         - |        0.00 |
 BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   247.55 ns |  4.857 ns |   7.418 ns |   247.48 ns |  1.00 |    0.04 | Yes      | 0.0347 |     218 B |        1.00 |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |    94.49 ns |  1.815 ns |   1.609 ns |    94.90 ns |  1.00 |    0.02 | Yes      | 0.0144 |      91 B |        1.00 |
 BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   118.84 ns |  2.324 ns |   2.486 ns |   119.80 ns |  1.26 |    0.03 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   106.71 ns |  3.511 ns |  10.296 ns |   105.49 ns |  1.01 |    0.14 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   279.50 ns | 12.567 ns |  36.858 ns |   274.17 ns |  2.64 |    0.43 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   319.31 ns | 15.712 ns |  45.833 ns |   315.34 ns |  3.02 |    0.52 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   337.69 ns |  7.700 ns |  22.340 ns |   336.27 ns |  3.19 |    0.37 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   342.08 ns | 15.179 ns |  44.517 ns |   340.37 ns |  3.24 |    0.52 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   111.61 ns |  5.041 ns |  14.546 ns |   107.02 ns |  1.02 |    0.18 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   262.51 ns |  5.204 ns |  11.957 ns |   262.17 ns |  2.39 |    0.30 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   265.94 ns |  6.501 ns |  18.860 ns |   263.43 ns |  2.42 |    0.33 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   272.18 ns |  5.435 ns |  13.834 ns |   270.50 ns |  2.48 |    0.32 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   273.88 ns |  6.527 ns |  19.039 ns |   272.72 ns |  2.49 |    0.34 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   102.83 ns |  2.020 ns |   4.954 ns |   102.99 ns |  1.00 |    0.07 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   245.59 ns |  4.898 ns |   8.957 ns |   244.41 ns |  2.39 |    0.14 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   254.71 ns |  4.950 ns |   6.436 ns |   257.90 ns |  2.48 |    0.13 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   273.81 ns |  6.376 ns |  18.699 ns |   266.22 ns |  2.67 |    0.22 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   277.97 ns |  6.131 ns |  17.884 ns |   275.47 ns |  2.71 |    0.22 | No       |      - |         - |          NA |

```

BenchmarkDotNet v0.15.8, macOS Sequoia 15.8.3 (24H241) [Darwin 24.6.0]
Apple M1 (Virtual), 1 CPU, 3 logical and 3 physical cores
.NET SDK 10.0.405
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a


```
| Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error     | StdDev     | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
|------------------------- |---------------------------------- |------------- |------- |----------- |------------:|----------:|-----------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    38.48 ns |  0.811 ns |   0.965 ns |    38.26 ns |  1.00 |    0.03 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    51.23 ns |  0.961 ns |   1.144 ns |    51.36 ns |  1.33 |    0.04 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    56.04 ns |  1.157 ns |   1.188 ns |    56.33 ns |  1.46 |    0.05 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    57.16 ns |  1.155 ns |   1.330 ns |    57.34 ns |  1.49 |    0.05 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    38.86 ns |  0.797 ns |   0.949 ns |    39.12 ns |  1.00 |    0.03 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    54.79 ns |  1.106 ns |   1.087 ns |    55.03 ns |  1.41 |    0.04 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    57.84 ns |  1.158 ns |   1.464 ns |    58.33 ns |  1.49 |    0.05 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    68.48 ns |  1.350 ns |   1.755 ns |    69.01 ns |  1.76 |    0.06 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    39.76 ns |  0.783 ns |   0.962 ns |    40.05 ns |  1.00 |    0.03 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    58.99 ns |  1.175 ns |   1.398 ns |    59.21 ns |  1.48 |    0.05 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    61.79 ns |  1.240 ns |   1.778 ns |    62.17 ns |  1.55 |    0.06 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |    95.60 ns |  1.872 ns |   2.081 ns |    95.87 ns |  2.41 |    0.08 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    39.70 ns |  0.829 ns |   1.407 ns |    39.59 ns |  1.00 |    0.05 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    66.00 ns |  1.353 ns |   3.750 ns |    64.58 ns |  1.66 |    0.11 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    73.91 ns |  1.519 ns |   1.975 ns |    74.55 ns |  1.86 |    0.08 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   123.54 ns |  2.507 ns |   4.189 ns |   123.30 ns |  3.12 |    0.15 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    43.31 ns |  0.957 ns |   2.808 ns |    42.77 ns |  1.00 |    0.09 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |   109.61 ns |  2.740 ns |   7.906 ns |   108.50 ns |  2.54 |    0.24 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   114.71 ns |  2.314 ns |   5.545 ns |   113.73 ns |  2.66 |    0.21 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   380.05 ns | 11.639 ns |  33.951 ns |   374.16 ns |  8.81 |    0.96 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    44.64 ns |  1.336 ns |   3.875 ns |    44.27 ns |  1.01 |    0.12 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   263.67 ns |  6.018 ns |  16.974 ns |   261.62 ns |  5.95 |    0.63 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   277.08 ns |  6.410 ns |  18.288 ns |   274.05 ns |  6.25 |    0.67 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,386.83 ns | 41.655 ns | 122.167 ns | 1,368.37 ns | 31.30 |    3.80 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    46.36 ns |  1.579 ns |   4.454 ns |    45.30 ns |  0.68 |    0.09 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    68.38 ns |  2.135 ns |   6.294 ns |    67.41 ns |  1.01 |    0.13 | Yes      | 0.0088 |      56 B |        1.00 |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   102.75 ns |  2.067 ns |   2.614 ns |   102.80 ns |  0.68 |    0.06 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   115.24 ns |  1.084 ns |   0.905 ns |   115.38 ns |  0.76 |    0.06 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   128.44 ns |  2.782 ns |   7.982 ns |   127.79 ns |  0.85 |    0.08 | No       | 0.0114 |      72 B |        0.25 |
| UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   145.64 ns |  3.122 ns |   9.155 ns |   144.46 ns |  0.97 |    0.10 | No       | 0.0114 |      72 B |        0.25 |
| UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   151.70 ns |  4.279 ns |  12.549 ns |   148.73 ns |  1.01 |    0.11 | Yes      | 0.0458 |     288 B |        1.00 |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,034.66 ns | 19.881 ns |  48.768 ns | 1,023.91 ns |  0.82 |    0.07 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,077.04 ns | 27.015 ns |  77.074 ns | 1,068.77 ns |  0.85 |    0.09 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,171.38 ns | 32.695 ns |  95.889 ns | 1,185.80 ns |  0.93 |    0.10 | No       | 0.0610 |     392 B |        0.18 |
| UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,266.84 ns | 32.110 ns |  93.666 ns | 1,249.90 ns |  1.01 |    0.10 | Yes      | 0.3433 |    2160 B |        1.00 |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   238.12 ns |  4.365 ns |   6.261 ns |   239.11 ns |  0.85 |    0.03 | No       |      - |         - |        0.00 |
| BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   281.66 ns |  5.471 ns |   6.081 ns |   283.53 ns |  1.00 |    0.03 | Yes      | 0.0591 |     371 B |        1.00 |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   235.19 ns |  4.653 ns |   4.125 ns |   235.85 ns |  0.95 |    0.03 | No       |      - |         - |        0.00 |
| BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   247.55 ns |  4.857 ns |   7.418 ns |   247.48 ns |  1.00 |    0.04 | Yes      | 0.0347 |     218 B |        1.00 |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |    94.49 ns |  1.815 ns |   1.609 ns |    94.90 ns |  1.00 |    0.02 | Yes      | 0.0144 |      91 B |        1.00 |
| BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   118.84 ns |  2.324 ns |   2.486 ns |   119.80 ns |  1.26 |    0.03 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   106.71 ns |  3.511 ns |  10.296 ns |   105.49 ns |  1.01 |    0.14 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   279.50 ns | 12.567 ns |  36.858 ns |   274.17 ns |  2.64 |    0.43 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   319.31 ns | 15.712 ns |  45.833 ns |   315.34 ns |  3.02 |    0.52 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   337.69 ns |  7.700 ns |  22.340 ns |   336.27 ns |  3.19 |    0.37 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   342.08 ns | 15.179 ns |  44.517 ns |   340.37 ns |  3.24 |    0.52 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   111.61 ns |  5.041 ns |  14.546 ns |   107.02 ns |  1.02 |    0.18 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   262.51 ns |  5.204 ns |  11.957 ns |   262.17 ns |  2.39 |    0.30 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   265.94 ns |  6.501 ns |  18.860 ns |   263.43 ns |  2.42 |    0.33 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   272.18 ns |  5.435 ns |  13.834 ns |   270.50 ns |  2.48 |    0.32 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   273.88 ns |  6.527 ns |  19.039 ns |   272.72 ns |  2.49 |    0.34 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |            |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   102.83 ns |  2.020 ns |   4.954 ns |   102.99 ns |  1.00 |    0.07 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   245.59 ns |  4.898 ns |   8.957 ns |   244.41 ns |  2.39 |    0.14 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   254.71 ns |  4.950 ns |   6.436 ns |   257.90 ns |  2.48 |    0.13 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   273.81 ns |  6.376 ns |  18.699 ns |   266.22 ns |  2.67 |    0.22 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   277.97 ns |  6.131 ns |  17.884 ns |   275.47 ns |  2.71 |    0.22 | No       |      - |         - |          NA |

