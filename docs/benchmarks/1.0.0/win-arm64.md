# win-arm64

Hardware: arm64, Windows, GitHub hosted.

Ratios are comparable within this file. Absolute nanoseconds are not comparable
with another platform's file, because the hardware differs.


BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2) (Hyper-V)
Cobalt 100 3.40GHz, 1 CPU, 4 logical and 4 physical cores
.NET SDK 10.0.405
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a


 Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error    | StdDev   | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
------------------------- |---------------------------------- |------------- |------- |----------- |------------:|---------:|---------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    45.95 ns | 0.039 ns | 0.037 ns |    45.95 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    63.00 ns | 0.058 ns | 0.051 ns |    63.01 ns |  1.37 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    65.28 ns | 0.053 ns | 0.047 ns |    65.28 ns |  1.42 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    66.21 ns | 0.067 ns | 0.063 ns |    66.22 ns |  1.44 |    0.00 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    44.73 ns | 0.047 ns | 0.044 ns |    44.73 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    62.82 ns | 0.082 ns | 0.072 ns |    62.83 ns |  1.40 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    67.44 ns | 0.052 ns | 0.049 ns |    67.44 ns |  1.51 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    78.52 ns | 0.069 ns | 0.061 ns |    78.51 ns |  1.76 |    0.00 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    44.74 ns | 0.040 ns | 0.035 ns |    44.74 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    70.87 ns | 0.055 ns | 0.046 ns |    70.85 ns |  1.58 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    71.98 ns | 0.043 ns | 0.038 ns |    71.99 ns |  1.61 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   115.87 ns | 0.052 ns | 0.046 ns |   115.86 ns |  2.59 |    0.00 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    44.73 ns | 0.036 ns | 0.033 ns |    44.74 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    74.69 ns | 0.065 ns | 0.057 ns |    74.68 ns |  1.67 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    84.59 ns | 0.064 ns | 0.060 ns |    84.59 ns |  1.89 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   146.35 ns | 0.086 ns | 0.072 ns |   146.35 ns |  3.27 |    0.00 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    44.65 ns | 0.039 ns | 0.034 ns |    44.65 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |   115.38 ns | 0.067 ns | 0.063 ns |   115.37 ns |  2.58 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   124.18 ns | 0.066 ns | 0.062 ns |   124.17 ns |  2.78 |    0.00 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   433.86 ns | 0.132 ns | 0.117 ns |   433.87 ns |  9.72 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    44.70 ns | 0.073 ns | 0.065 ns |    44.70 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   275.06 ns | 0.073 ns | 0.061 ns |   275.07 ns |  6.15 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   285.84 ns | 0.096 ns | 0.085 ns |   285.83 ns |  6.39 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,544.46 ns | 0.587 ns | 0.549 ns | 1,544.19 ns | 34.55 |    0.05 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    45.31 ns | 0.023 ns | 0.022 ns |    45.31 ns |  0.65 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    70.22 ns | 0.076 ns | 0.071 ns |    70.24 ns |  1.00 |    0.00 | Yes      | 0.0267 |      56 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   146.14 ns | 0.081 ns | 0.072 ns |   146.16 ns |  0.72 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   163.69 ns | 0.100 ns | 0.093 ns |   163.70 ns |  0.80 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   164.43 ns | 0.161 ns | 0.143 ns |   164.49 ns |  0.81 |    0.00 | No       | 0.0343 |      72 B |        0.25 |
 UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   190.41 ns | 0.198 ns | 0.185 ns |   190.41 ns |  0.94 |    0.00 | No       | 0.0343 |      72 B |        0.25 |
 UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   203.61 ns | 0.334 ns | 0.313 ns |   203.57 ns |  1.00 |    0.00 | Yes      | 0.1376 |     288 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,402.50 ns | 0.859 ns | 0.804 ns | 1,402.77 ns |  0.91 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,435.88 ns | 1.628 ns | 1.523 ns | 1,435.68 ns |  0.94 |    0.00 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,530.62 ns | 0.925 ns | 0.820 ns | 1,530.64 ns |  1.00 |    0.00 | No       | 0.1869 |     392 B |        0.18 |
 UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,534.00 ns | 3.089 ns | 2.889 ns | 1,533.39 ns |  1.00 |    0.00 | Yes      | 1.0319 |    2160 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   337.63 ns | 0.211 ns | 0.197 ns |   337.58 ns |  0.92 |    0.00 | No       |      - |         - |        0.00 |
 BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   366.35 ns | 1.155 ns | 1.081 ns |   366.35 ns |  1.00 |    0.00 | Yes      | 0.1772 |     371 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   304.87 ns | 1.151 ns | 1.076 ns |   304.28 ns |  1.00 |    0.00 | Yes      | 0.1040 |     218 B |        1.00 |
 BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   333.96 ns | 0.172 ns | 0.153 ns |   334.01 ns |  1.10 |    0.00 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |   116.81 ns | 0.161 ns | 0.150 ns |   116.79 ns |  1.00 |    0.00 | Yes      | 0.0435 |      91 B |        1.00 |
 BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   167.83 ns | 0.116 ns | 0.097 ns |   167.84 ns |  1.44 |    0.00 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   115.81 ns | 0.492 ns | 0.460 ns |   115.64 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   298.13 ns | 0.367 ns | 0.306 ns |   298.21 ns |  2.57 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   326.48 ns | 0.633 ns | 0.529 ns |   326.40 ns |  2.82 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   330.46 ns | 0.720 ns | 0.674 ns |   330.58 ns |  2.85 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   340.52 ns | 0.314 ns | 0.294 ns |   340.58 ns |  2.94 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   112.09 ns | 0.310 ns | 0.290 ns |   112.08 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   305.41 ns | 0.135 ns | 0.120 ns |   305.43 ns |  2.72 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   331.84 ns | 0.267 ns | 0.250 ns |   331.91 ns |  2.96 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   335.96 ns | 0.364 ns | 0.340 ns |   335.85 ns |  3.00 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   346.55 ns | 0.220 ns | 0.195 ns |   346.60 ns |  3.09 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   111.85 ns | 0.453 ns | 0.424 ns |   111.73 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   306.74 ns | 0.280 ns | 0.248 ns |   306.70 ns |  2.74 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   332.72 ns | 0.313 ns | 0.293 ns |   332.61 ns |  2.97 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   336.55 ns | 0.197 ns | 0.184 ns |   336.54 ns |  3.01 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   348.10 ns | 0.305 ns | 0.285 ns |   348.08 ns |  3.11 |    0.01 | No       |      - |         - |          NA |

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2) (Hyper-V)
Cobalt 100 3.40GHz, 1 CPU, 4 logical and 4 physical cores
.NET SDK 10.0.405
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a


```
| Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error    | StdDev   | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
|------------------------- |---------------------------------- |------------- |------- |----------- |------------:|---------:|---------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    45.95 ns | 0.039 ns | 0.037 ns |    45.95 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    63.00 ns | 0.058 ns | 0.051 ns |    63.01 ns |  1.37 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    65.28 ns | 0.053 ns | 0.047 ns |    65.28 ns |  1.42 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    66.21 ns | 0.067 ns | 0.063 ns |    66.22 ns |  1.44 |    0.00 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    44.73 ns | 0.047 ns | 0.044 ns |    44.73 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    62.82 ns | 0.082 ns | 0.072 ns |    62.83 ns |  1.40 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    67.44 ns | 0.052 ns | 0.049 ns |    67.44 ns |  1.51 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    78.52 ns | 0.069 ns | 0.061 ns |    78.51 ns |  1.76 |    0.00 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    44.74 ns | 0.040 ns | 0.035 ns |    44.74 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    70.87 ns | 0.055 ns | 0.046 ns |    70.85 ns |  1.58 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    71.98 ns | 0.043 ns | 0.038 ns |    71.99 ns |  1.61 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   115.87 ns | 0.052 ns | 0.046 ns |   115.86 ns |  2.59 |    0.00 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    44.73 ns | 0.036 ns | 0.033 ns |    44.74 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    74.69 ns | 0.065 ns | 0.057 ns |    74.68 ns |  1.67 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    84.59 ns | 0.064 ns | 0.060 ns |    84.59 ns |  1.89 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   146.35 ns | 0.086 ns | 0.072 ns |   146.35 ns |  3.27 |    0.00 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    44.65 ns | 0.039 ns | 0.034 ns |    44.65 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |   115.38 ns | 0.067 ns | 0.063 ns |   115.37 ns |  2.58 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   124.18 ns | 0.066 ns | 0.062 ns |   124.17 ns |  2.78 |    0.00 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   433.86 ns | 0.132 ns | 0.117 ns |   433.87 ns |  9.72 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    44.70 ns | 0.073 ns | 0.065 ns |    44.70 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   275.06 ns | 0.073 ns | 0.061 ns |   275.07 ns |  6.15 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   285.84 ns | 0.096 ns | 0.085 ns |   285.83 ns |  6.39 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,544.46 ns | 0.587 ns | 0.549 ns | 1,544.19 ns | 34.55 |    0.05 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    45.31 ns | 0.023 ns | 0.022 ns |    45.31 ns |  0.65 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    70.22 ns | 0.076 ns | 0.071 ns |    70.24 ns |  1.00 |    0.00 | Yes      | 0.0267 |      56 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   146.14 ns | 0.081 ns | 0.072 ns |   146.16 ns |  0.72 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   163.69 ns | 0.100 ns | 0.093 ns |   163.70 ns |  0.80 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   164.43 ns | 0.161 ns | 0.143 ns |   164.49 ns |  0.81 |    0.00 | No       | 0.0343 |      72 B |        0.25 |
| UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   190.41 ns | 0.198 ns | 0.185 ns |   190.41 ns |  0.94 |    0.00 | No       | 0.0343 |      72 B |        0.25 |
| UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   203.61 ns | 0.334 ns | 0.313 ns |   203.57 ns |  1.00 |    0.00 | Yes      | 0.1376 |     288 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,402.50 ns | 0.859 ns | 0.804 ns | 1,402.77 ns |  0.91 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,435.88 ns | 1.628 ns | 1.523 ns | 1,435.68 ns |  0.94 |    0.00 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,530.62 ns | 0.925 ns | 0.820 ns | 1,530.64 ns |  1.00 |    0.00 | No       | 0.1869 |     392 B |        0.18 |
| UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,534.00 ns | 3.089 ns | 2.889 ns | 1,533.39 ns |  1.00 |    0.00 | Yes      | 1.0319 |    2160 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   337.63 ns | 0.211 ns | 0.197 ns |   337.58 ns |  0.92 |    0.00 | No       |      - |         - |        0.00 |
| BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   366.35 ns | 1.155 ns | 1.081 ns |   366.35 ns |  1.00 |    0.00 | Yes      | 0.1772 |     371 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   304.87 ns | 1.151 ns | 1.076 ns |   304.28 ns |  1.00 |    0.00 | Yes      | 0.1040 |     218 B |        1.00 |
| BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   333.96 ns | 0.172 ns | 0.153 ns |   334.01 ns |  1.10 |    0.00 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |   116.81 ns | 0.161 ns | 0.150 ns |   116.79 ns |  1.00 |    0.00 | Yes      | 0.0435 |      91 B |        1.00 |
| BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   167.83 ns | 0.116 ns | 0.097 ns |   167.84 ns |  1.44 |    0.00 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   115.81 ns | 0.492 ns | 0.460 ns |   115.64 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   298.13 ns | 0.367 ns | 0.306 ns |   298.21 ns |  2.57 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   326.48 ns | 0.633 ns | 0.529 ns |   326.40 ns |  2.82 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   330.46 ns | 0.720 ns | 0.674 ns |   330.58 ns |  2.85 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   340.52 ns | 0.314 ns | 0.294 ns |   340.58 ns |  2.94 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   112.09 ns | 0.310 ns | 0.290 ns |   112.08 ns |  1.00 |    0.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   305.41 ns | 0.135 ns | 0.120 ns |   305.43 ns |  2.72 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   331.84 ns | 0.267 ns | 0.250 ns |   331.91 ns |  2.96 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   335.96 ns | 0.364 ns | 0.340 ns |   335.85 ns |  3.00 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   346.55 ns | 0.220 ns | 0.195 ns |   346.60 ns |  3.09 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   111.85 ns | 0.453 ns | 0.424 ns |   111.73 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   306.74 ns | 0.280 ns | 0.248 ns |   306.70 ns |  2.74 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   332.72 ns | 0.313 ns | 0.293 ns |   332.61 ns |  2.97 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   336.55 ns | 0.197 ns | 0.184 ns |   336.54 ns |  3.01 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   348.10 ns | 0.305 ns | 0.285 ns |   348.08 ns |  3.11 |    0.01 | No       |      - |         - |          NA |

