# linux-x64

Hardware: x64, Linux, GitHub hosted.

Ratios are comparable within this file. Absolute nanoseconds are not comparable
with another platform's file, because the hardware differs.


BenchmarkDotNet v0.15.8, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
AMD EPYC 7763 2.61GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 10.0.405
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


 Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error    | StdDev   | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
------------------------- |---------------------------------- |------------- |------- |----------- |------------:|---------:|---------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    45.73 ns | 0.241 ns | 0.226 ns |    45.62 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    58.30 ns | 0.156 ns | 0.130 ns |    58.26 ns |  1.27 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    59.19 ns | 0.161 ns | 0.143 ns |    59.12 ns |  1.29 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    63.44 ns | 0.114 ns | 0.095 ns |    63.40 ns |  1.39 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    45.52 ns | 0.073 ns | 0.057 ns |    45.50 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    60.29 ns | 0.531 ns | 0.497 ns |    60.03 ns |  1.32 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    68.75 ns | 0.127 ns | 0.106 ns |    68.75 ns |  1.51 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    73.16 ns | 0.400 ns | 0.374 ns |    73.03 ns |  1.61 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    45.78 ns | 0.286 ns | 0.267 ns |    45.77 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    62.93 ns | 0.121 ns | 0.094 ns |    62.90 ns |  1.37 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    70.50 ns | 0.077 ns | 0.064 ns |    70.52 ns |  1.54 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   103.10 ns | 0.483 ns | 0.452 ns |   102.98 ns |  2.25 |    0.02 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    45.56 ns | 0.034 ns | 0.029 ns |    45.56 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    71.98 ns | 0.125 ns | 0.105 ns |    71.94 ns |  1.58 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    77.03 ns | 0.408 ns | 0.382 ns |    77.09 ns |  1.69 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   128.06 ns | 0.569 ns | 0.532 ns |   127.81 ns |  2.81 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    45.71 ns | 0.169 ns | 0.158 ns |    45.66 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |    93.03 ns | 0.369 ns | 0.345 ns |    93.03 ns |  2.04 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |    94.82 ns | 0.390 ns | 0.346 ns |    94.81 ns |  2.07 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   387.83 ns | 0.543 ns | 0.481 ns |   387.78 ns |  8.49 |    0.03 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    45.58 ns | 0.158 ns | 0.148 ns |    45.49 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   168.17 ns | 0.741 ns | 0.693 ns |   168.24 ns |  3.69 |    0.02 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   169.49 ns | 0.512 ns | 0.454 ns |   169.55 ns |  3.72 |    0.02 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,339.44 ns | 6.801 ns | 6.362 ns | 1,335.65 ns | 29.39 |    0.16 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    45.59 ns | 0.060 ns | 0.047 ns |    45.60 ns |  0.57 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    80.35 ns | 0.243 ns | 0.227 ns |    80.30 ns |  1.00 |    0.00 | Yes      | 0.0033 |      56 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |    95.84 ns | 0.430 ns | 0.402 ns |    95.88 ns |  0.47 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   104.25 ns | 0.235 ns | 0.208 ns |   104.33 ns |  0.51 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   111.39 ns | 0.807 ns | 0.715 ns |   111.45 ns |  0.54 |    0.01 | No       | 0.0043 |      72 B |        0.25 |
 UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   122.48 ns | 1.135 ns | 1.061 ns |   122.25 ns |  0.60 |    0.01 | No       | 0.0043 |      72 B |        0.25 |
 UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   204.98 ns | 1.607 ns | 1.503 ns |   204.85 ns |  1.00 |    0.01 | Yes      | 0.0172 |     288 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,228.44 ns | 3.393 ns | 3.008 ns | 1,227.34 ns |  0.70 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,235.74 ns | 2.986 ns | 2.647 ns | 1,235.26 ns |  0.70 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,403.79 ns | 5.706 ns | 5.338 ns | 1,401.24 ns |  0.80 |    0.00 | No       | 0.0229 |     392 B |        0.18 |
 UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,757.69 ns | 9.910 ns | 8.785 ns | 1,755.08 ns |  1.00 |    0.01 | Yes      | 0.1278 |    2160 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   264.14 ns | 0.356 ns | 0.297 ns |   264.14 ns |  0.69 |    0.00 | No       |      - |         - |        0.00 |
 BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   381.75 ns | 1.982 ns | 1.757 ns |   381.33 ns |  1.00 |    0.01 | Yes      | 0.0220 |     371 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   265.98 ns | 1.854 ns | 1.734 ns |   265.00 ns |  0.83 |    0.01 | No       |      - |         - |        0.00 |
 BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   318.80 ns | 1.260 ns | 1.117 ns |   318.62 ns |  1.00 |    0.00 | Yes      | 0.0127 |     218 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |   132.77 ns | 0.733 ns | 0.650 ns |   132.69 ns |  1.00 |    0.01 | Yes      | 0.0054 |      91 B |        1.00 |
 BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   148.56 ns | 0.161 ns | 0.134 ns |   148.55 ns |  1.12 |    0.01 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |    96.32 ns | 0.656 ns | 0.548 ns |    96.26 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   222.98 ns | 1.605 ns | 1.501 ns |   222.45 ns |  2.32 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   227.93 ns | 1.059 ns | 0.990 ns |   227.53 ns |  2.37 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   233.61 ns | 1.403 ns | 1.312 ns |   232.84 ns |  2.43 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   246.76 ns | 2.802 ns | 2.621 ns |   245.77 ns |  2.56 |    0.03 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   103.57 ns | 0.316 ns | 0.264 ns |   103.45 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   254.94 ns | 2.443 ns | 2.285 ns |   253.76 ns |  2.46 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   264.36 ns | 0.725 ns | 0.605 ns |   264.28 ns |  2.55 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   265.78 ns | 0.681 ns | 0.569 ns |   265.62 ns |  2.57 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   281.45 ns | 1.072 ns | 0.950 ns |   281.24 ns |  2.72 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   104.12 ns | 0.544 ns | 0.482 ns |   104.04 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   258.94 ns | 1.116 ns | 0.990 ns |   258.49 ns |  2.49 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   265.11 ns | 0.552 ns | 0.490 ns |   265.16 ns |  2.55 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   274.33 ns | 2.679 ns | 2.506 ns |   273.37 ns |  2.63 |    0.03 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   284.35 ns | 0.539 ns | 0.421 ns |   284.33 ns |  2.73 |    0.01 | No       |      - |         - |          NA |

```

BenchmarkDotNet v0.15.8, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
AMD EPYC 7763 2.61GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 10.0.405
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error    | StdDev   | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
|------------------------- |---------------------------------- |------------- |------- |----------- |------------:|---------:|---------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    45.73 ns | 0.241 ns | 0.226 ns |    45.62 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    58.30 ns | 0.156 ns | 0.130 ns |    58.26 ns |  1.27 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    59.19 ns | 0.161 ns | 0.143 ns |    59.12 ns |  1.29 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    63.44 ns | 0.114 ns | 0.095 ns |    63.40 ns |  1.39 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    45.52 ns | 0.073 ns | 0.057 ns |    45.50 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    60.29 ns | 0.531 ns | 0.497 ns |    60.03 ns |  1.32 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    68.75 ns | 0.127 ns | 0.106 ns |    68.75 ns |  1.51 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    73.16 ns | 0.400 ns | 0.374 ns |    73.03 ns |  1.61 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    45.78 ns | 0.286 ns | 0.267 ns |    45.77 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    62.93 ns | 0.121 ns | 0.094 ns |    62.90 ns |  1.37 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    70.50 ns | 0.077 ns | 0.064 ns |    70.52 ns |  1.54 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   103.10 ns | 0.483 ns | 0.452 ns |   102.98 ns |  2.25 |    0.02 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    45.56 ns | 0.034 ns | 0.029 ns |    45.56 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    71.98 ns | 0.125 ns | 0.105 ns |    71.94 ns |  1.58 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    77.03 ns | 0.408 ns | 0.382 ns |    77.09 ns |  1.69 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   128.06 ns | 0.569 ns | 0.532 ns |   127.81 ns |  2.81 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    45.71 ns | 0.169 ns | 0.158 ns |    45.66 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |    93.03 ns | 0.369 ns | 0.345 ns |    93.03 ns |  2.04 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |    94.82 ns | 0.390 ns | 0.346 ns |    94.81 ns |  2.07 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   387.83 ns | 0.543 ns | 0.481 ns |   387.78 ns |  8.49 |    0.03 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    45.58 ns | 0.158 ns | 0.148 ns |    45.49 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   168.17 ns | 0.741 ns | 0.693 ns |   168.24 ns |  3.69 |    0.02 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   169.49 ns | 0.512 ns | 0.454 ns |   169.55 ns |  3.72 |    0.02 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,339.44 ns | 6.801 ns | 6.362 ns | 1,335.65 ns | 29.39 |    0.16 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    45.59 ns | 0.060 ns | 0.047 ns |    45.60 ns |  0.57 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    80.35 ns | 0.243 ns | 0.227 ns |    80.30 ns |  1.00 |    0.00 | Yes      | 0.0033 |      56 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |    95.84 ns | 0.430 ns | 0.402 ns |    95.88 ns |  0.47 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   104.25 ns | 0.235 ns | 0.208 ns |   104.33 ns |  0.51 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   111.39 ns | 0.807 ns | 0.715 ns |   111.45 ns |  0.54 |    0.01 | No       | 0.0043 |      72 B |        0.25 |
| UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   122.48 ns | 1.135 ns | 1.061 ns |   122.25 ns |  0.60 |    0.01 | No       | 0.0043 |      72 B |        0.25 |
| UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   204.98 ns | 1.607 ns | 1.503 ns |   204.85 ns |  1.00 |    0.01 | Yes      | 0.0172 |     288 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,228.44 ns | 3.393 ns | 3.008 ns | 1,227.34 ns |  0.70 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,235.74 ns | 2.986 ns | 2.647 ns | 1,235.26 ns |  0.70 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,403.79 ns | 5.706 ns | 5.338 ns | 1,401.24 ns |  0.80 |    0.00 | No       | 0.0229 |     392 B |        0.18 |
| UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,757.69 ns | 9.910 ns | 8.785 ns | 1,755.08 ns |  1.00 |    0.01 | Yes      | 0.1278 |    2160 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   264.14 ns | 0.356 ns | 0.297 ns |   264.14 ns |  0.69 |    0.00 | No       |      - |         - |        0.00 |
| BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   381.75 ns | 1.982 ns | 1.757 ns |   381.33 ns |  1.00 |    0.01 | Yes      | 0.0220 |     371 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   265.98 ns | 1.854 ns | 1.734 ns |   265.00 ns |  0.83 |    0.01 | No       |      - |         - |        0.00 |
| BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   318.80 ns | 1.260 ns | 1.117 ns |   318.62 ns |  1.00 |    0.00 | Yes      | 0.0127 |     218 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |   132.77 ns | 0.733 ns | 0.650 ns |   132.69 ns |  1.00 |    0.01 | Yes      | 0.0054 |      91 B |        1.00 |
| BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   148.56 ns | 0.161 ns | 0.134 ns |   148.55 ns |  1.12 |    0.01 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |    96.32 ns | 0.656 ns | 0.548 ns |    96.26 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   222.98 ns | 1.605 ns | 1.501 ns |   222.45 ns |  2.32 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   227.93 ns | 1.059 ns | 0.990 ns |   227.53 ns |  2.37 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   233.61 ns | 1.403 ns | 1.312 ns |   232.84 ns |  2.43 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   246.76 ns | 2.802 ns | 2.621 ns |   245.77 ns |  2.56 |    0.03 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   103.57 ns | 0.316 ns | 0.264 ns |   103.45 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   254.94 ns | 2.443 ns | 2.285 ns |   253.76 ns |  2.46 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   264.36 ns | 0.725 ns | 0.605 ns |   264.28 ns |  2.55 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   265.78 ns | 0.681 ns | 0.569 ns |   265.62 ns |  2.57 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   281.45 ns | 1.072 ns | 0.950 ns |   281.24 ns |  2.72 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   104.12 ns | 0.544 ns | 0.482 ns |   104.04 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   258.94 ns | 1.116 ns | 0.990 ns |   258.49 ns |  2.49 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   265.11 ns | 0.552 ns | 0.490 ns |   265.16 ns |  2.55 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   274.33 ns | 2.679 ns | 2.506 ns |   273.37 ns |  2.63 |    0.03 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   284.35 ns | 0.539 ns | 0.421 ns |   284.33 ns |  2.73 |    0.01 | No       |      - |         - |          NA |

