# linux-arm64

Hardware: arm64, Linux, GitHub hosted.

Ratios are comparable within this file. Absolute nanoseconds are not comparable
with another platform's file, because the hardware differs.


BenchmarkDotNet v0.15.8, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-N2, 4 physical cores
.NET SDK 10.0.405
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a


 Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error    | StdDev   | Median      | Ratio | Baseline | Gen0   | Allocated | Alloc Ratio |
------------------------- |---------------------------------- |------------- |------- |----------- |------------:|---------:|---------:|------------:|------:|--------- |-------:|----------:|------------:|
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    51.28 ns | 0.017 ns | 0.016 ns |    51.28 ns |  1.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    72.33 ns | 0.044 ns | 0.041 ns |    72.34 ns |  1.41 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    74.36 ns | 0.026 ns | 0.021 ns |    74.36 ns |  1.45 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    81.54 ns | 0.031 ns | 0.029 ns |    81.53 ns |  1.59 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    51.65 ns | 0.011 ns | 0.010 ns |    51.64 ns |  1.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    72.83 ns | 0.050 ns | 0.046 ns |    72.81 ns |  1.41 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    82.85 ns | 0.017 ns | 0.014 ns |    82.84 ns |  1.60 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    87.99 ns | 0.021 ns | 0.020 ns |    88.00 ns |  1.70 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    52.39 ns | 0.029 ns | 0.026 ns |    52.39 ns |  1.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    77.02 ns | 0.018 ns | 0.017 ns |    77.01 ns |  1.47 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    89.67 ns | 0.024 ns | 0.022 ns |    89.68 ns |  1.71 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   124.66 ns | 0.049 ns | 0.044 ns |   124.65 ns |  2.38 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    51.64 ns | 0.018 ns | 0.017 ns |    51.63 ns |  1.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    96.36 ns | 0.079 ns | 0.073 ns |    96.35 ns |  1.87 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |   105.23 ns | 0.029 ns | 0.027 ns |   105.23 ns |  2.04 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   152.83 ns | 0.042 ns | 0.039 ns |   152.83 ns |  2.96 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    51.42 ns | 0.011 ns | 0.011 ns |    51.42 ns |  1.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |   133.93 ns | 0.092 ns | 0.086 ns |   133.91 ns |  2.60 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   150.35 ns | 0.122 ns | 0.108 ns |   150.33 ns |  2.92 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   454.73 ns | 0.062 ns | 0.055 ns |   454.74 ns |  8.84 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    51.51 ns | 0.018 ns | 0.016 ns |    51.52 ns |  1.00 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   291.96 ns | 0.122 ns | 0.114 ns |   291.98 ns |  5.67 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   306.16 ns | 0.078 ns | 0.073 ns |   306.14 ns |  5.94 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,560.86 ns | 0.357 ns | 0.334 ns | 1,560.80 ns | 30.30 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    52.24 ns | 0.009 ns | 0.008 ns |    52.24 ns |  0.70 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    74.71 ns | 0.102 ns | 0.086 ns |    74.71 ns |  1.00 | Yes      | 0.0008 |      56 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   113.05 ns | 0.052 ns | 0.046 ns |   113.03 ns |  0.52 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   129.12 ns | 0.095 ns | 0.089 ns |   129.12 ns |  0.59 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   134.63 ns | 0.076 ns | 0.063 ns |   134.61 ns |  0.62 | No       | 0.0010 |      72 B |        0.25 |
 UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   159.88 ns | 0.162 ns | 0.152 ns |   159.85 ns |  0.73 | No       | 0.0010 |      72 B |        0.25 |
 UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   218.88 ns | 0.313 ns | 0.277 ns |   218.89 ns |  1.00 | Yes      | 0.0043 |     288 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,012.91 ns | 0.482 ns | 0.450 ns | 1,012.94 ns |  0.63 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,027.48 ns | 0.623 ns | 0.582 ns | 1,027.51 ns |  0.63 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,171.69 ns | 1.050 ns | 0.876 ns | 1,171.64 ns |  0.72 | No       | 0.0057 |     392 B |        0.18 |
 UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,619.49 ns | 2.897 ns | 2.568 ns | 1,618.42 ns |  1.00 | Yes      | 0.0305 |    2160 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   253.04 ns | 0.083 ns | 0.069 ns |   253.04 ns |  0.66 | No       |      - |         - |        0.00 |
 BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   381.28 ns | 0.336 ns | 0.262 ns |   381.31 ns |  1.00 | Yes      | 0.0054 |     371 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   247.92 ns | 0.075 ns | 0.066 ns |   247.92 ns |  0.79 | No       |      - |         - |        0.00 |
 BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   314.74 ns | 0.259 ns | 0.216 ns |   314.79 ns |  1.00 | Yes      | 0.0029 |     218 B |        1.00 |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |   121.72 ns | 0.125 ns | 0.098 ns |   121.74 ns |  1.00 | Yes      | 0.0013 |      91 B |        1.00 |
 BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   138.08 ns | 0.065 ns | 0.058 ns |   138.09 ns |  1.13 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   104.89 ns | 0.186 ns | 0.165 ns |   104.83 ns |  1.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   216.04 ns | 0.346 ns | 0.307 ns |   215.97 ns |  2.06 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   233.67 ns | 0.244 ns | 0.216 ns |   233.66 ns |  2.23 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   238.37 ns | 0.239 ns | 0.223 ns |   238.27 ns |  2.27 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   247.61 ns | 0.664 ns | 0.621 ns |   247.31 ns |  2.36 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   111.74 ns | 0.142 ns | 0.133 ns |   111.80 ns |  1.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   239.41 ns | 0.106 ns | 0.099 ns |   239.43 ns |  2.14 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   252.34 ns | 0.149 ns | 0.139 ns |   252.39 ns |  2.26 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   253.78 ns | 0.081 ns | 0.072 ns |   253.80 ns |  2.27 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   263.96 ns | 0.108 ns | 0.096 ns |   263.96 ns |  2.36 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   111.45 ns | 0.097 ns | 0.091 ns |   111.45 ns |  1.00 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   240.24 ns | 0.099 ns | 0.093 ns |   240.22 ns |  2.16 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   255.34 ns | 0.087 ns | 0.082 ns |   255.34 ns |  2.29 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   256.29 ns | 0.212 ns | 0.198 ns |   256.32 ns |  2.30 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   265.35 ns | 0.206 ns | 0.193 ns |   265.39 ns |  2.38 | No       |      - |         - |          NA |

```

BenchmarkDotNet v0.15.8, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Neoverse-N2, 4 physical cores
.NET SDK 10.0.405
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a


```
| Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error    | StdDev   | Median      | Ratio | Baseline | Gen0   | Allocated | Alloc Ratio |
|------------------------- |---------------------------------- |------------- |------- |----------- |------------:|---------:|---------:|------------:|------:|--------- |-------:|----------:|------------:|
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    51.28 ns | 0.017 ns | 0.016 ns |    51.28 ns |  1.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    72.33 ns | 0.044 ns | 0.041 ns |    72.34 ns |  1.41 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    74.36 ns | 0.026 ns | 0.021 ns |    74.36 ns |  1.45 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    81.54 ns | 0.031 ns | 0.029 ns |    81.53 ns |  1.59 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    51.65 ns | 0.011 ns | 0.010 ns |    51.64 ns |  1.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    72.83 ns | 0.050 ns | 0.046 ns |    72.81 ns |  1.41 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    82.85 ns | 0.017 ns | 0.014 ns |    82.84 ns |  1.60 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    87.99 ns | 0.021 ns | 0.020 ns |    88.00 ns |  1.70 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    52.39 ns | 0.029 ns | 0.026 ns |    52.39 ns |  1.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    77.02 ns | 0.018 ns | 0.017 ns |    77.01 ns |  1.47 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    89.67 ns | 0.024 ns | 0.022 ns |    89.68 ns |  1.71 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   124.66 ns | 0.049 ns | 0.044 ns |   124.65 ns |  2.38 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    51.64 ns | 0.018 ns | 0.017 ns |    51.63 ns |  1.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    96.36 ns | 0.079 ns | 0.073 ns |    96.35 ns |  1.87 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |   105.23 ns | 0.029 ns | 0.027 ns |   105.23 ns |  2.04 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   152.83 ns | 0.042 ns | 0.039 ns |   152.83 ns |  2.96 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    51.42 ns | 0.011 ns | 0.011 ns |    51.42 ns |  1.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |   133.93 ns | 0.092 ns | 0.086 ns |   133.91 ns |  2.60 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   150.35 ns | 0.122 ns | 0.108 ns |   150.33 ns |  2.92 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   454.73 ns | 0.062 ns | 0.055 ns |   454.74 ns |  8.84 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    51.51 ns | 0.018 ns | 0.016 ns |    51.52 ns |  1.00 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   291.96 ns | 0.122 ns | 0.114 ns |   291.98 ns |  5.67 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   306.16 ns | 0.078 ns | 0.073 ns |   306.14 ns |  5.94 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,560.86 ns | 0.357 ns | 0.334 ns | 1,560.80 ns | 30.30 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    52.24 ns | 0.009 ns | 0.008 ns |    52.24 ns |  0.70 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    74.71 ns | 0.102 ns | 0.086 ns |    74.71 ns |  1.00 | Yes      | 0.0008 |      56 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   113.05 ns | 0.052 ns | 0.046 ns |   113.03 ns |  0.52 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   129.12 ns | 0.095 ns | 0.089 ns |   129.12 ns |  0.59 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   134.63 ns | 0.076 ns | 0.063 ns |   134.61 ns |  0.62 | No       | 0.0010 |      72 B |        0.25 |
| UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   159.88 ns | 0.162 ns | 0.152 ns |   159.85 ns |  0.73 | No       | 0.0010 |      72 B |        0.25 |
| UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   218.88 ns | 0.313 ns | 0.277 ns |   218.89 ns |  1.00 | Yes      | 0.0043 |     288 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,012.91 ns | 0.482 ns | 0.450 ns | 1,012.94 ns |  0.63 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,027.48 ns | 0.623 ns | 0.582 ns | 1,027.51 ns |  0.63 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 1,171.69 ns | 1.050 ns | 0.876 ns | 1,171.64 ns |  0.72 | No       | 0.0057 |     392 B |        0.18 |
| UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,619.49 ns | 2.897 ns | 2.568 ns | 1,618.42 ns |  1.00 | Yes      | 0.0305 |    2160 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   253.04 ns | 0.083 ns | 0.069 ns |   253.04 ns |  0.66 | No       |      - |         - |        0.00 |
| BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   381.28 ns | 0.336 ns | 0.262 ns |   381.31 ns |  1.00 | Yes      | 0.0054 |     371 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   247.92 ns | 0.075 ns | 0.066 ns |   247.92 ns |  0.79 | No       |      - |         - |        0.00 |
| BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   314.74 ns | 0.259 ns | 0.216 ns |   314.79 ns |  1.00 | Yes      | 0.0029 |     218 B |        1.00 |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |   121.72 ns | 0.125 ns | 0.098 ns |   121.74 ns |  1.00 | Yes      | 0.0013 |      91 B |        1.00 |
| BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   138.08 ns | 0.065 ns | 0.058 ns |   138.09 ns |  1.13 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   104.89 ns | 0.186 ns | 0.165 ns |   104.83 ns |  1.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   216.04 ns | 0.346 ns | 0.307 ns |   215.97 ns |  2.06 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   233.67 ns | 0.244 ns | 0.216 ns |   233.66 ns |  2.23 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   238.37 ns | 0.239 ns | 0.223 ns |   238.27 ns |  2.27 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   247.61 ns | 0.664 ns | 0.621 ns |   247.31 ns |  2.36 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   111.74 ns | 0.142 ns | 0.133 ns |   111.80 ns |  1.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   239.41 ns | 0.106 ns | 0.099 ns |   239.43 ns |  2.14 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   252.34 ns | 0.149 ns | 0.139 ns |   252.39 ns |  2.26 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   253.78 ns | 0.081 ns | 0.072 ns |   253.80 ns |  2.27 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   263.96 ns | 0.108 ns | 0.096 ns |   263.96 ns |  2.36 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |          |          |             |       |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   111.45 ns | 0.097 ns | 0.091 ns |   111.45 ns |  1.00 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   240.24 ns | 0.099 ns | 0.093 ns |   240.22 ns |  2.16 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   255.34 ns | 0.087 ns | 0.082 ns |   255.34 ns |  2.29 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   256.29 ns | 0.212 ns | 0.198 ns |   256.32 ns |  2.30 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   265.35 ns | 0.206 ns | 0.193 ns |   265.39 ns |  2.38 | No       |      - |         - |          NA |

