# linux-x64

Hardware: x64, Linux, GitHub hosted.

Ratios are comparable within this file. Absolute nanoseconds are not comparable
with another platform's file, because the hardware differs.


BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon 6975P-C 3.50GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.33 GB Total, 11.74 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4


 Type                     | Method                            | Categories   | Length | WorkingSet | Mean      | Error    | StdDev   | Median    | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
------------------------- |---------------------------------- |------------- |------- |----------- |----------:|---------:|---------:|----------:|------:|--------:|--------- |-------:|----------:|------------:|
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |  30.25 ns | 0.140 ns | 0.124 ns |  30.25 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |  37.40 ns | 0.148 ns | 0.139 ns |  37.40 ns |  1.24 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |  38.08 ns | 0.124 ns | 0.116 ns |  38.11 ns |  1.26 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |  43.54 ns | 0.096 ns | 0.080 ns |  43.52 ns |  1.44 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |  30.74 ns | 0.193 ns | 0.180 ns |  30.72 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |  38.31 ns | 0.125 ns | 0.117 ns |  38.30 ns |  1.25 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |  46.89 ns | 0.103 ns | 0.086 ns |  46.87 ns |  1.53 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |  47.16 ns | 0.164 ns | 0.154 ns |  47.08 ns |  1.53 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |  30.67 ns | 0.124 ns | 0.110 ns |  30.68 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |  40.32 ns | 0.198 ns | 0.185 ns |  40.25 ns |  1.31 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |  51.08 ns | 0.098 ns | 0.092 ns |  51.10 ns |  1.67 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |  78.30 ns | 0.093 ns | 0.078 ns |  78.32 ns |  2.55 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |  30.87 ns | 0.105 ns | 0.098 ns |  30.87 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |  49.00 ns | 0.082 ns | 0.076 ns |  48.97 ns |  1.59 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |  49.23 ns | 0.151 ns | 0.141 ns |  49.21 ns |  1.60 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |  92.89 ns | 0.629 ns | 0.588 ns |  93.07 ns |  3.01 |    0.02 | No       |      - |         - |          NA |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |  30.72 ns | 0.090 ns | 0.080 ns |  30.71 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |  66.04 ns | 0.055 ns | 0.049 ns |  66.03 ns |  2.15 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |  66.63 ns | 0.117 ns | 0.103 ns |  66.61 ns |  2.17 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          | 262.37 ns | 0.870 ns | 0.814 ns | 262.27 ns |  8.54 |    0.03 | No       |      - |         - |          NA |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |  30.82 ns | 0.112 ns | 0.104 ns |  30.83 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          | 109.42 ns | 0.286 ns | 0.268 ns | 109.36 ns |  3.55 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          | 113.07 ns | 0.153 ns | 0.136 ns | 113.06 ns |  3.67 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 864.81 ns | 1.985 ns | 1.856 ns | 864.76 ns | 28.06 |    0.11 | No       |      - |         - |          NA |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |  30.58 ns | 0.097 ns | 0.090 ns |  30.55 ns |  0.83 |    0.01 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |  36.75 ns | 0.302 ns | 0.282 ns |  36.74 ns |  1.00 |    0.00 | Yes      | 0.0007 |      56 B |        1.00 |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |  62.41 ns | 0.199 ns | 0.186 ns |  62.36 ns |  0.51 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |  72.56 ns | 0.182 ns | 0.170 ns |  72.50 ns |  0.60 |    0.01 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |  76.33 ns | 0.594 ns | 0.556 ns |  76.38 ns |  0.63 |    0.01 | No       | 0.0008 |      72 B |        0.25 |
 UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |  82.86 ns | 0.865 ns | 0.809 ns |  82.64 ns |  0.68 |    0.01 | No       | 0.0008 |      72 B |        0.25 |
 UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          | 121.54 ns | 1.210 ns | 1.132 ns | 121.26 ns |  1.00 |    0.00 | Yes      | 0.0033 |     288 B |        1.00 |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 794.65 ns | 2.159 ns | 2.020 ns | 794.86 ns |  0.87 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 795.52 ns | 1.073 ns | 0.951 ns | 795.68 ns |  0.87 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 891.40 ns | 5.987 ns | 5.600 ns | 890.50 ns |  0.98 |    0.01 | No       | 0.0038 |     392 B |        0.30 |
 UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 912.23 ns | 4.394 ns | 3.669 ns | 912.72 ns |  1.00 |    0.00 | Yes      | 0.0153 |    1312 B |        1.00 |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          | 176.64 ns | 0.610 ns | 0.570 ns | 176.49 ns |  0.78 |    0.01 | No       |      - |         - |        0.00 |
 BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          | 226.94 ns | 2.553 ns | 2.263 ns | 226.55 ns |  1.00 |    0.00 | Yes      | 0.0042 |     367 B |        1.00 |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          | 173.78 ns | 0.920 ns | 0.861 ns | 173.59 ns |  0.99 |    0.01 | No       |      - |         - |        0.00 |
 BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          | 175.48 ns | 1.673 ns | 1.565 ns | 175.56 ns |  1.00 |    0.00 | Yes      | 0.0024 |     214 B |        1.00 |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |  70.63 ns | 0.850 ns | 0.795 ns |  70.88 ns |  1.00 |    0.00 | Yes      | 0.0010 |      87 B |        1.00 |
 BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |  96.82 ns | 0.457 ns | 0.428 ns |  96.60 ns |  1.37 |    0.02 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |  61.10 ns | 0.565 ns | 0.500 ns |  60.93 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        | 138.97 ns | 0.831 ns | 0.737 ns | 138.66 ns |  2.27 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        | 148.03 ns | 0.824 ns | 0.771 ns | 147.87 ns |  2.42 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        | 149.68 ns | 0.990 ns | 0.926 ns | 149.48 ns |  2.45 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        | 156.13 ns | 0.966 ns | 0.904 ns | 155.71 ns |  2.56 |    0.02 | No       |      - |         - |          NA |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |  78.34 ns | 0.543 ns | 0.508 ns |  78.24 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      | 190.76 ns | 0.575 ns | 0.538 ns | 190.62 ns |  2.44 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      | 197.73 ns | 0.782 ns | 0.693 ns | 197.63 ns |  2.52 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      | 198.16 ns | 0.554 ns | 0.518 ns | 198.04 ns |  2.53 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      | 206.82 ns | 0.743 ns | 0.695 ns | 206.70 ns |  2.64 |    0.02 | No       |      - |         - |          NA |
                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |  80.45 ns | 0.447 ns | 0.418 ns |  80.56 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     | 192.78 ns | 0.601 ns | 0.533 ns | 192.68 ns |  2.40 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     | 198.52 ns | 0.863 ns | 0.807 ns | 198.36 ns |  2.47 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     | 200.38 ns | 0.530 ns | 0.442 ns | 200.45 ns |  2.49 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     | 211.44 ns | 0.780 ns | 0.730 ns | 211.46 ns |  2.63 |    0.02 | No       |      - |         - |          NA |

```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon 6975P-C 3.50GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.33 GB Total, 11.74 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4


```
| Type                     | Method                            | Categories   | Length | WorkingSet | Mean      | Error    | StdDev   | Median    | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
|------------------------- |---------------------------------- |------------- |------- |----------- |----------:|---------:|---------:|----------:|------:|--------:|--------- |-------:|----------:|------------:|
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |  30.25 ns | 0.140 ns | 0.124 ns |  30.25 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |  37.40 ns | 0.148 ns | 0.139 ns |  37.40 ns |  1.24 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |  38.08 ns | 0.124 ns | 0.116 ns |  38.11 ns |  1.26 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |  43.54 ns | 0.096 ns | 0.080 ns |  43.52 ns |  1.44 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |  30.74 ns | 0.193 ns | 0.180 ns |  30.72 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |  38.31 ns | 0.125 ns | 0.117 ns |  38.30 ns |  1.25 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |  46.89 ns | 0.103 ns | 0.086 ns |  46.87 ns |  1.53 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |  47.16 ns | 0.164 ns | 0.154 ns |  47.08 ns |  1.53 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |  30.67 ns | 0.124 ns | 0.110 ns |  30.68 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |  40.32 ns | 0.198 ns | 0.185 ns |  40.25 ns |  1.31 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |  51.08 ns | 0.098 ns | 0.092 ns |  51.10 ns |  1.67 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |  78.30 ns | 0.093 ns | 0.078 ns |  78.32 ns |  2.55 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |  30.87 ns | 0.105 ns | 0.098 ns |  30.87 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |  49.00 ns | 0.082 ns | 0.076 ns |  48.97 ns |  1.59 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |  49.23 ns | 0.151 ns | 0.141 ns |  49.21 ns |  1.60 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |  92.89 ns | 0.629 ns | 0.588 ns |  93.07 ns |  3.01 |    0.02 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |  30.72 ns | 0.090 ns | 0.080 ns |  30.71 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |  66.04 ns | 0.055 ns | 0.049 ns |  66.03 ns |  2.15 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |  66.63 ns | 0.117 ns | 0.103 ns |  66.61 ns |  2.17 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          | 262.37 ns | 0.870 ns | 0.814 ns | 262.27 ns |  8.54 |    0.03 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |  30.82 ns | 0.112 ns | 0.104 ns |  30.83 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          | 109.42 ns | 0.286 ns | 0.268 ns | 109.36 ns |  3.55 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          | 113.07 ns | 0.153 ns | 0.136 ns | 113.06 ns |  3.67 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 864.81 ns | 1.985 ns | 1.856 ns | 864.76 ns | 28.06 |    0.11 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |  30.58 ns | 0.097 ns | 0.090 ns |  30.55 ns |  0.83 |    0.01 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |  36.75 ns | 0.302 ns | 0.282 ns |  36.74 ns |  1.00 |    0.00 | Yes      | 0.0007 |      56 B |        1.00 |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |  62.41 ns | 0.199 ns | 0.186 ns |  62.36 ns |  0.51 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |  72.56 ns | 0.182 ns | 0.170 ns |  72.50 ns |  0.60 |    0.01 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |  76.33 ns | 0.594 ns | 0.556 ns |  76.38 ns |  0.63 |    0.01 | No       | 0.0008 |      72 B |        0.25 |
| UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |  82.86 ns | 0.865 ns | 0.809 ns |  82.64 ns |  0.68 |    0.01 | No       | 0.0008 |      72 B |        0.25 |
| UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          | 121.54 ns | 1.210 ns | 1.132 ns | 121.26 ns |  1.00 |    0.00 | Yes      | 0.0033 |     288 B |        1.00 |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 794.65 ns | 2.159 ns | 2.020 ns | 794.86 ns |  0.87 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 795.52 ns | 1.073 ns | 0.951 ns | 795.68 ns |  0.87 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 891.40 ns | 5.987 ns | 5.600 ns | 890.50 ns |  0.98 |    0.01 | No       | 0.0038 |     392 B |        0.30 |
| UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 912.23 ns | 4.394 ns | 3.669 ns | 912.72 ns |  1.00 |    0.00 | Yes      | 0.0153 |    1312 B |        1.00 |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          | 176.64 ns | 0.610 ns | 0.570 ns | 176.49 ns |  0.78 |    0.01 | No       |      - |         - |        0.00 |
| BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          | 226.94 ns | 2.553 ns | 2.263 ns | 226.55 ns |  1.00 |    0.00 | Yes      | 0.0042 |     367 B |        1.00 |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          | 173.78 ns | 0.920 ns | 0.861 ns | 173.59 ns |  0.99 |    0.01 | No       |      - |         - |        0.00 |
| BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          | 175.48 ns | 1.673 ns | 1.565 ns | 175.56 ns |  1.00 |    0.00 | Yes      | 0.0024 |     214 B |        1.00 |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |  70.63 ns | 0.850 ns | 0.795 ns |  70.88 ns |  1.00 |    0.00 | Yes      | 0.0010 |      87 B |        1.00 |
| BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |  96.82 ns | 0.457 ns | 0.428 ns |  96.60 ns |  1.37 |    0.02 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |  61.10 ns | 0.565 ns | 0.500 ns |  60.93 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        | 138.97 ns | 0.831 ns | 0.737 ns | 138.66 ns |  2.27 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        | 148.03 ns | 0.824 ns | 0.771 ns | 147.87 ns |  2.42 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        | 149.68 ns | 0.990 ns | 0.926 ns | 149.48 ns |  2.45 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        | 156.13 ns | 0.966 ns | 0.904 ns | 155.71 ns |  2.56 |    0.02 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |  78.34 ns | 0.543 ns | 0.508 ns |  78.24 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      | 190.76 ns | 0.575 ns | 0.538 ns | 190.62 ns |  2.44 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      | 197.73 ns | 0.782 ns | 0.693 ns | 197.63 ns |  2.52 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      | 198.16 ns | 0.554 ns | 0.518 ns | 198.04 ns |  2.53 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      | 206.82 ns | 0.743 ns | 0.695 ns | 206.70 ns |  2.64 |    0.02 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |           |          |          |           |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |  80.45 ns | 0.447 ns | 0.418 ns |  80.56 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     | 192.78 ns | 0.601 ns | 0.533 ns | 192.68 ns |  2.40 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     | 198.52 ns | 0.863 ns | 0.807 ns | 198.36 ns |  2.47 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     | 200.38 ns | 0.530 ns | 0.442 ns | 200.45 ns |  2.49 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     | 211.44 ns | 0.780 ns | 0.730 ns | 211.46 ns |  2.63 |    0.02 | No       |      - |         - |          NA |

