# win-x64

Hardware: x64, Windows, GitHub hosted.

Ratios are comparable within this file. Absolute nanoseconds are not comparable
with another platform's file, because the hardware differs.


BenchmarkDotNet v0.16.0-preview.2, Windows 10 (10.0.20348.5870) (Hyper-V)
AMD EPYC 7763 2.44GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.99 GB Total, 13.76 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3


 Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error    | StdDev    | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
------------------------- |---------------------------------- |------------- |------- |----------- |------------:|---------:|----------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    53.68 ns | 0.226 ns |  0.211 ns |    53.66 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    64.71 ns | 0.203 ns |  0.180 ns |    64.66 ns |  1.21 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    65.07 ns | 0.329 ns |  0.308 ns |    65.03 ns |  1.21 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    73.26 ns | 0.377 ns |  0.334 ns |    73.22 ns |  1.36 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    53.25 ns | 0.201 ns |  0.188 ns |    53.24 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    71.44 ns | 0.340 ns |  0.318 ns |    71.39 ns |  1.34 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    77.17 ns | 0.246 ns |  0.218 ns |    77.15 ns |  1.45 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    81.15 ns | 0.420 ns |  0.372 ns |    81.12 ns |  1.52 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    53.63 ns | 0.208 ns |  0.194 ns |    53.57 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    70.28 ns | 0.428 ns |  0.400 ns |    70.36 ns |  1.31 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    78.80 ns | 0.199 ns |  0.176 ns |    78.79 ns |  1.47 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   111.39 ns | 0.179 ns |  0.159 ns |   111.40 ns |  2.08 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    56.36 ns | 0.401 ns |  0.375 ns |    56.36 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    79.43 ns | 0.269 ns |  0.239 ns |    79.43 ns |  1.41 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    92.85 ns | 0.606 ns |  0.506 ns |    92.80 ns |  1.65 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   136.33 ns | 0.159 ns |  0.149 ns |   136.37 ns |  2.42 |    0.02 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    55.42 ns | 0.253 ns |  0.236 ns |    55.41 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |    99.94 ns | 0.279 ns |  0.247 ns |    99.91 ns |  1.80 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   109.35 ns | 0.472 ns |  0.442 ns |   109.38 ns |  1.97 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   392.36 ns | 0.253 ns |  0.237 ns |   392.40 ns |  7.08 |    0.03 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    53.12 ns | 0.239 ns |  0.223 ns |    53.11 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   172.71 ns | 0.364 ns |  0.323 ns |   172.75 ns |  3.25 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   191.47 ns | 0.573 ns |  0.536 ns |   191.51 ns |  3.60 |    0.02 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,349.20 ns | 1.217 ns |  1.079 ns | 1,349.05 ns | 25.40 |    0.10 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    53.62 ns | 0.198 ns |  0.175 ns |    53.64 ns |  0.94 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    57.08 ns | 0.149 ns |  0.140 ns |    57.03 ns |  1.00 |    0.00 | Yes      | 0.0033 |      56 B |        1.00 |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   155.87 ns | 0.267 ns |  0.223 ns |   155.86 ns |  1.00 |    0.00 | Yes      | 0.0172 |     288 B |        1.00 |
 UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   185.69 ns | 0.512 ns |  0.479 ns |   185.76 ns |  1.19 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   201.20 ns | 0.494 ns |  0.462 ns |   201.25 ns |  1.29 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   206.05 ns | 0.794 ns |  0.704 ns |   206.12 ns |  1.32 |    0.00 | No       | 0.0043 |      72 B |        0.25 |
 UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   225.59 ns | 0.862 ns |  0.764 ns |   225.32 ns |  1.45 |    0.01 | No       | 0.0043 |      72 B |        0.25 |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,348.85 ns | 3.788 ns |  2.958 ns | 1,348.26 ns |  1.00 |    0.00 | Yes      | 0.0782 |    1312 B |        1.00 |
 UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,880.73 ns | 5.205 ns |  4.869 ns | 1,881.86 ns |  1.39 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 2,105.47 ns | 5.726 ns |  5.356 ns | 2,106.76 ns |  1.56 |    0.01 | No       | 0.0229 |     392 B |        0.30 |
 UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 2,191.06 ns | 9.964 ns |  8.833 ns | 2,192.64 ns |  1.62 |    0.01 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   309.69 ns | 2.310 ns |  2.161 ns |   310.01 ns |  1.00 |    0.00 | Yes      | 0.0215 |     367 B |        1.00 |
 BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   438.94 ns | 1.200 ns |  1.064 ns |   439.04 ns |  1.42 |    0.01 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   243.35 ns | 0.891 ns |  0.695 ns |   243.27 ns |  1.00 |    0.00 | Yes      | 0.0127 |     214 B |        1.00 |
 BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   436.87 ns | 0.935 ns |  0.781 ns |   437.08 ns |  1.80 |    0.01 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |   103.72 ns | 0.438 ns |  0.409 ns |   103.68 ns |  1.00 |    0.00 | Yes      | 0.0051 |      87 B |        1.00 |
 BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   219.59 ns | 0.749 ns |  0.701 ns |   219.55 ns |  2.12 |    0.01 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   138.56 ns | 1.033 ns |  0.863 ns |   138.59 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   390.14 ns | 8.819 ns | 25.161 ns |   375.83 ns |  2.82 |    0.18 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   408.17 ns | 1.040 ns |  0.922 ns |   408.20 ns |  2.95 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   417.40 ns | 0.929 ns |  0.823 ns |   417.44 ns |  3.01 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   431.84 ns | 0.991 ns |  0.927 ns |   432.06 ns |  3.12 |    0.02 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   134.38 ns | 0.916 ns |  0.812 ns |   134.27 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   402.25 ns | 0.889 ns |  0.742 ns |   402.39 ns |  2.99 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   439.24 ns | 1.183 ns |  0.988 ns |   439.12 ns |  3.27 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   444.56 ns | 1.131 ns |  1.058 ns |   444.22 ns |  3.31 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   458.42 ns | 1.293 ns |  1.080 ns |   458.04 ns |  3.41 |    0.02 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   135.18 ns | 0.844 ns |  0.790 ns |   135.41 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   406.58 ns | 0.688 ns |  0.574 ns |   406.59 ns |  3.01 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   441.19 ns | 0.839 ns |  0.744 ns |   441.15 ns |  3.26 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   445.94 ns | 0.451 ns |  0.352 ns |   445.97 ns |  3.30 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   465.00 ns | 0.356 ns |  0.278 ns |   465.00 ns |  3.44 |    0.02 | No       |      - |         - |          NA |

```

BenchmarkDotNet v0.16.0-preview.2, Windows 10 (10.0.20348.5870) (Hyper-V)
AMD EPYC 7763 2.44GHz, 1 CPU, 4 logical and 2 physical cores
Memory: 15.99 GB Total, 13.76 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3


```
| Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error    | StdDev    | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
|------------------------- |---------------------------------- |------------- |------- |----------- |------------:|---------:|----------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    53.68 ns | 0.226 ns |  0.211 ns |    53.66 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    64.71 ns | 0.203 ns |  0.180 ns |    64.66 ns |  1.21 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    65.07 ns | 0.329 ns |  0.308 ns |    65.03 ns |  1.21 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    73.26 ns | 0.377 ns |  0.334 ns |    73.22 ns |  1.36 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    53.25 ns | 0.201 ns |  0.188 ns |    53.24 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    71.44 ns | 0.340 ns |  0.318 ns |    71.39 ns |  1.34 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    77.17 ns | 0.246 ns |  0.218 ns |    77.15 ns |  1.45 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    81.15 ns | 0.420 ns |  0.372 ns |    81.12 ns |  1.52 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    53.63 ns | 0.208 ns |  0.194 ns |    53.57 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    70.28 ns | 0.428 ns |  0.400 ns |    70.36 ns |  1.31 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    78.80 ns | 0.199 ns |  0.176 ns |    78.79 ns |  1.47 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   111.39 ns | 0.179 ns |  0.159 ns |   111.40 ns |  2.08 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    56.36 ns | 0.401 ns |  0.375 ns |    56.36 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    79.43 ns | 0.269 ns |  0.239 ns |    79.43 ns |  1.41 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    92.85 ns | 0.606 ns |  0.506 ns |    92.80 ns |  1.65 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   136.33 ns | 0.159 ns |  0.149 ns |   136.37 ns |  2.42 |    0.02 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    55.42 ns | 0.253 ns |  0.236 ns |    55.41 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |    99.94 ns | 0.279 ns |  0.247 ns |    99.91 ns |  1.80 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   109.35 ns | 0.472 ns |  0.442 ns |   109.38 ns |  1.97 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   392.36 ns | 0.253 ns |  0.237 ns |   392.40 ns |  7.08 |    0.03 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    53.12 ns | 0.239 ns |  0.223 ns |    53.11 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   172.71 ns | 0.364 ns |  0.323 ns |   172.75 ns |  3.25 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   191.47 ns | 0.573 ns |  0.536 ns |   191.51 ns |  3.60 |    0.02 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,349.20 ns | 1.217 ns |  1.079 ns | 1,349.05 ns | 25.40 |    0.10 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    53.62 ns | 0.198 ns |  0.175 ns |    53.64 ns |  0.94 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    57.08 ns | 0.149 ns |  0.140 ns |    57.03 ns |  1.00 |    0.00 | Yes      | 0.0033 |      56 B |        1.00 |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   155.87 ns | 0.267 ns |  0.223 ns |   155.86 ns |  1.00 |    0.00 | Yes      | 0.0172 |     288 B |        1.00 |
| UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   185.69 ns | 0.512 ns |  0.479 ns |   185.76 ns |  1.19 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   201.20 ns | 0.494 ns |  0.462 ns |   201.25 ns |  1.29 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   206.05 ns | 0.794 ns |  0.704 ns |   206.12 ns |  1.32 |    0.00 | No       | 0.0043 |      72 B |        0.25 |
| UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   225.59 ns | 0.862 ns |  0.764 ns |   225.32 ns |  1.45 |    0.01 | No       | 0.0043 |      72 B |        0.25 |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,348.85 ns | 3.788 ns |  2.958 ns | 1,348.26 ns |  1.00 |    0.00 | Yes      | 0.0782 |    1312 B |        1.00 |
| UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,880.73 ns | 5.205 ns |  4.869 ns | 1,881.86 ns |  1.39 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 2,105.47 ns | 5.726 ns |  5.356 ns | 2,106.76 ns |  1.56 |    0.01 | No       | 0.0229 |     392 B |        0.30 |
| UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 2,191.06 ns | 9.964 ns |  8.833 ns | 2,192.64 ns |  1.62 |    0.01 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   309.69 ns | 2.310 ns |  2.161 ns |   310.01 ns |  1.00 |    0.00 | Yes      | 0.0215 |     367 B |        1.00 |
| BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   438.94 ns | 1.200 ns |  1.064 ns |   439.04 ns |  1.42 |    0.01 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   243.35 ns | 0.891 ns |  0.695 ns |   243.27 ns |  1.00 |    0.00 | Yes      | 0.0127 |     214 B |        1.00 |
| BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   436.87 ns | 0.935 ns |  0.781 ns |   437.08 ns |  1.80 |    0.01 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |   103.72 ns | 0.438 ns |  0.409 ns |   103.68 ns |  1.00 |    0.00 | Yes      | 0.0051 |      87 B |        1.00 |
| BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   219.59 ns | 0.749 ns |  0.701 ns |   219.55 ns |  2.12 |    0.01 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   138.56 ns | 1.033 ns |  0.863 ns |   138.59 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   390.14 ns | 8.819 ns | 25.161 ns |   375.83 ns |  2.82 |    0.18 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   408.17 ns | 1.040 ns |  0.922 ns |   408.20 ns |  2.95 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   417.40 ns | 0.929 ns |  0.823 ns |   417.44 ns |  3.01 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   431.84 ns | 0.991 ns |  0.927 ns |   432.06 ns |  3.12 |    0.02 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   134.38 ns | 0.916 ns |  0.812 ns |   134.27 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   402.25 ns | 0.889 ns |  0.742 ns |   402.39 ns |  2.99 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   439.24 ns | 1.183 ns |  0.988 ns |   439.12 ns |  3.27 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   444.56 ns | 1.131 ns |  1.058 ns |   444.22 ns |  3.31 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   458.42 ns | 1.293 ns |  1.080 ns |   458.04 ns |  3.41 |    0.02 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |           |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   135.18 ns | 0.844 ns |  0.790 ns |   135.41 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   406.58 ns | 0.688 ns |  0.574 ns |   406.59 ns |  3.01 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   441.19 ns | 0.839 ns |  0.744 ns |   441.15 ns |  3.26 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   445.94 ns | 0.451 ns |  0.352 ns |   445.97 ns |  3.30 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   465.00 ns | 0.356 ns |  0.278 ns |   465.00 ns |  3.44 |    0.02 | No       |      - |         - |          NA |

