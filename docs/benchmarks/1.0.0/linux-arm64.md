# linux-arm64

Hardware: arm64, Linux, GitHub hosted.

Ratios are comparable within this file. Absolute nanoseconds are not comparable
with another platform's file, because the hardware differs.


BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-N2, 4 physical cores
Memory: 15.57 GB Total, 11.56 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a


 Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error    | StdDev   | Median      | Ratio | Baseline | Gen0   | Allocated | Alloc Ratio |
------------------------- |---------------------------------- |------------- |------- |----------- |------------:|---------:|---------:|------------:|------:|--------- |-------:|----------:|------------:|
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    54.00 ns | 0.015 ns | 0.013 ns |    54.01 ns |  1.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    69.80 ns | 0.024 ns | 0.020 ns |    69.79 ns |  1.29 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    70.05 ns | 0.033 ns | 0.030 ns |    70.06 ns |  1.30 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    85.70 ns | 0.033 ns | 0.031 ns |    85.70 ns |  1.59 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    54.31 ns | 0.011 ns | 0.011 ns |    54.31 ns |  1.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    69.17 ns | 0.019 ns | 0.017 ns |    69.17 ns |  1.27 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    83.74 ns | 0.016 ns | 0.013 ns |    83.75 ns |  1.54 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    88.70 ns | 0.017 ns | 0.015 ns |    88.71 ns |  1.63 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    54.27 ns | 0.020 ns | 0.019 ns |    54.28 ns |  1.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    77.12 ns | 0.025 ns | 0.023 ns |    77.12 ns |  1.42 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    94.42 ns | 0.024 ns | 0.022 ns |    94.42 ns |  1.74 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   123.16 ns | 0.033 ns | 0.031 ns |   123.17 ns |  2.27 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    54.26 ns | 0.026 ns | 0.024 ns |    54.27 ns |  1.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    96.96 ns | 0.029 ns | 0.027 ns |    96.97 ns |  1.79 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |   106.38 ns | 0.015 ns | 0.014 ns |   106.38 ns |  1.96 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   152.42 ns | 0.019 ns | 0.017 ns |   152.41 ns |  2.81 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    54.37 ns | 0.025 ns | 0.023 ns |    54.37 ns |  1.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |   138.89 ns | 0.044 ns | 0.037 ns |   138.89 ns |  2.55 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   147.01 ns | 0.032 ns | 0.028 ns |   147.00 ns |  2.70 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   455.90 ns | 0.052 ns | 0.049 ns |   455.88 ns |  8.38 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    54.22 ns | 0.025 ns | 0.022 ns |    54.22 ns |  1.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   297.85 ns | 0.080 ns | 0.071 ns |   297.84 ns |  5.49 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   306.66 ns | 0.073 ns | 0.068 ns |   306.66 ns |  5.66 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,562.05 ns | 0.176 ns | 0.156 ns | 1,562.01 ns | 28.81 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    54.21 ns | 0.028 ns | 0.026 ns |    54.21 ns |  0.93 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    58.35 ns | 0.145 ns | 0.136 ns |    58.39 ns |  1.00 | Yes      | 0.0008 |      56 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   114.83 ns | 0.027 ns | 0.021 ns |   114.84 ns |  0.59 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   130.69 ns | 0.205 ns | 0.192 ns |   130.62 ns |  0.67 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   135.40 ns | 0.176 ns | 0.147 ns |   135.39 ns |  0.70 | No       | 0.0010 |      72 B |        0.25 |
 UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   155.46 ns | 0.411 ns | 0.343 ns |   155.52 ns |  0.80 | No       | 0.0010 |      72 B |        0.25 |
 UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   193.78 ns | 0.273 ns | 0.242 ns |   193.78 ns |  1.00 | Yes      | 0.0043 |     288 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,011.76 ns | 0.431 ns | 0.382 ns | 1,011.67 ns |  0.80 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,019.92 ns | 0.289 ns | 0.271 ns | 1,019.89 ns |  0.80 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,153.25 ns | 1.139 ns | 1.066 ns | 1,152.87 ns |  0.91 | No       | 0.0057 |     392 B |        0.30 |
 UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,271.55 ns | 1.220 ns | 1.018 ns | 1,271.33 ns |  1.00 | Yes      | 0.0191 |    1312 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   252.04 ns | 0.338 ns | 0.316 ns |   251.97 ns |  0.84 | No       |      - |         - |        0.00 |
 BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   298.82 ns | 1.134 ns | 1.061 ns |   299.29 ns |  1.00 | Yes      | 0.0054 |     367 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   230.13 ns | 0.280 ns | 0.262 ns |   230.19 ns |  1.00 | Yes      | 0.0032 |     214 B |        1.00 |
 BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   246.85 ns | 0.157 ns | 0.122 ns |   246.83 ns |  1.07 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |   100.12 ns | 0.138 ns | 0.129 ns |   100.13 ns |  1.00 | Yes      | 0.0012 |      87 B |        1.00 |
 BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   137.73 ns | 0.353 ns | 0.330 ns |   137.57 ns |  1.38 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   104.79 ns | 0.126 ns | 0.117 ns |   104.75 ns |  1.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   216.94 ns | 0.328 ns | 0.290 ns |   216.95 ns |  2.07 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   234.96 ns | 0.343 ns | 0.321 ns |   234.85 ns |  2.24 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   238.80 ns | 0.343 ns | 0.321 ns |   238.73 ns |  2.28 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   248.24 ns | 0.232 ns | 0.217 ns |   248.25 ns |  2.37 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   111.51 ns | 0.365 ns | 0.342 ns |   111.51 ns |  1.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   238.54 ns | 0.190 ns | 0.177 ns |   238.61 ns |  2.14 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   251.39 ns | 0.364 ns | 0.341 ns |   251.23 ns |  2.25 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   253.94 ns | 0.385 ns | 0.341 ns |   254.09 ns |  2.28 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   263.78 ns | 0.353 ns | 0.330 ns |   263.73 ns |  2.37 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   111.56 ns | 0.212 ns | 0.198 ns |   111.63 ns |  1.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   239.85 ns | 0.240 ns | 0.224 ns |   239.94 ns |  2.15 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   251.51 ns | 0.095 ns | 0.080 ns |   251.51 ns |  2.25 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   255.38 ns | 0.256 ns | 0.239 ns |   255.31 ns |  2.29 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   264.79 ns | 0.269 ns | 0.252 ns |   264.85 ns |  2.37 | No       |      - |         - |          NA |

```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-N2, 4 physical cores
Memory: 15.57 GB Total, 11.56 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a


```
| Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error    | StdDev   | Median      | Ratio | Baseline | Gen0   | Allocated | Alloc Ratio |
|------------------------- |---------------------------------- |------------- |------- |----------- |------------:|---------:|---------:|------------:|------:|--------- |-------:|----------:|------------:|
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    54.00 ns | 0.015 ns | 0.013 ns |    54.01 ns |  1.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    69.80 ns | 0.024 ns | 0.020 ns |    69.79 ns |  1.29 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    70.05 ns | 0.033 ns | 0.030 ns |    70.06 ns |  1.30 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    85.70 ns | 0.033 ns | 0.031 ns |    85.70 ns |  1.59 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    54.31 ns | 0.011 ns | 0.011 ns |    54.31 ns |  1.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    69.17 ns | 0.019 ns | 0.017 ns |    69.17 ns |  1.27 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    83.74 ns | 0.016 ns | 0.013 ns |    83.75 ns |  1.54 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    88.70 ns | 0.017 ns | 0.015 ns |    88.71 ns |  1.63 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    54.27 ns | 0.020 ns | 0.019 ns |    54.28 ns |  1.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    77.12 ns | 0.025 ns | 0.023 ns |    77.12 ns |  1.42 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    94.42 ns | 0.024 ns | 0.022 ns |    94.42 ns |  1.74 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   123.16 ns | 0.033 ns | 0.031 ns |   123.17 ns |  2.27 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    54.26 ns | 0.026 ns | 0.024 ns |    54.27 ns |  1.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    96.96 ns | 0.029 ns | 0.027 ns |    96.97 ns |  1.79 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |   106.38 ns | 0.015 ns | 0.014 ns |   106.38 ns |  1.96 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   152.42 ns | 0.019 ns | 0.017 ns |   152.41 ns |  2.81 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    54.37 ns | 0.025 ns | 0.023 ns |    54.37 ns |  1.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |   138.89 ns | 0.044 ns | 0.037 ns |   138.89 ns |  2.55 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   147.01 ns | 0.032 ns | 0.028 ns |   147.00 ns |  2.70 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   455.90 ns | 0.052 ns | 0.049 ns |   455.88 ns |  8.38 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    54.22 ns | 0.025 ns | 0.022 ns |    54.22 ns |  1.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   297.85 ns | 0.080 ns | 0.071 ns |   297.84 ns |  5.49 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   306.66 ns | 0.073 ns | 0.068 ns |   306.66 ns |  5.66 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,562.05 ns | 0.176 ns | 0.156 ns | 1,562.01 ns | 28.81 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    54.21 ns | 0.028 ns | 0.026 ns |    54.21 ns |  0.93 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    58.35 ns | 0.145 ns | 0.136 ns |    58.39 ns |  1.00 | Yes      | 0.0008 |      56 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   114.83 ns | 0.027 ns | 0.021 ns |   114.84 ns |  0.59 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   130.69 ns | 0.205 ns | 0.192 ns |   130.62 ns |  0.67 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   135.40 ns | 0.176 ns | 0.147 ns |   135.39 ns |  0.70 | No       | 0.0010 |      72 B |        0.25 |
| UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   155.46 ns | 0.411 ns | 0.343 ns |   155.52 ns |  0.80 | No       | 0.0010 |      72 B |        0.25 |
| UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   193.78 ns | 0.273 ns | 0.242 ns |   193.78 ns |  1.00 | Yes      | 0.0043 |     288 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,011.76 ns | 0.431 ns | 0.382 ns | 1,011.67 ns |  0.80 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,019.92 ns | 0.289 ns | 0.271 ns | 1,019.89 ns |  0.80 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,153.25 ns | 1.139 ns | 1.066 ns | 1,152.87 ns |  0.91 | No       | 0.0057 |     392 B |        0.30 |
| UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,271.55 ns | 1.220 ns | 1.018 ns | 1,271.33 ns |  1.00 | Yes      | 0.0191 |    1312 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   252.04 ns | 0.338 ns | 0.316 ns |   251.97 ns |  0.84 | No       |      - |         - |        0.00 |
| BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   298.82 ns | 1.134 ns | 1.061 ns |   299.29 ns |  1.00 | Yes      | 0.0054 |     367 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   230.13 ns | 0.280 ns | 0.262 ns |   230.19 ns |  1.00 | Yes      | 0.0032 |     214 B |        1.00 |
| BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   246.85 ns | 0.157 ns | 0.122 ns |   246.83 ns |  1.07 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |   100.12 ns | 0.138 ns | 0.129 ns |   100.13 ns |  1.00 | Yes      | 0.0012 |      87 B |        1.00 |
| BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   137.73 ns | 0.353 ns | 0.330 ns |   137.57 ns |  1.38 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   104.79 ns | 0.126 ns | 0.117 ns |   104.75 ns |  1.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   216.94 ns | 0.328 ns | 0.290 ns |   216.95 ns |  2.07 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   234.96 ns | 0.343 ns | 0.321 ns |   234.85 ns |  2.24 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   238.80 ns | 0.343 ns | 0.321 ns |   238.73 ns |  2.28 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   248.24 ns | 0.232 ns | 0.217 ns |   248.25 ns |  2.37 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   111.51 ns | 0.365 ns | 0.342 ns |   111.51 ns |  1.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   238.54 ns | 0.190 ns | 0.177 ns |   238.61 ns |  2.14 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   251.39 ns | 0.364 ns | 0.341 ns |   251.23 ns |  2.25 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   253.94 ns | 0.385 ns | 0.341 ns |   254.09 ns |  2.28 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   263.78 ns | 0.353 ns | 0.330 ns |   263.73 ns |  2.37 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   111.56 ns | 0.212 ns | 0.198 ns |   111.63 ns |  1.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   239.85 ns | 0.240 ns | 0.224 ns |   239.94 ns |  2.15 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   251.51 ns | 0.095 ns | 0.080 ns |   251.51 ns |  2.25 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   255.38 ns | 0.256 ns | 0.239 ns |   255.31 ns |  2.29 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   264.79 ns | 0.269 ns | 0.252 ns |   264.85 ns |  2.37 | No       |      - |         - |          NA |

