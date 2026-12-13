# win-x64

Hardware: x64, Windows, GitHub hosted.

Ratios are comparable within this file. Absolute nanoseconds are not comparable
with another platform's file, because the hardware differs.


BenchmarkDotNet v0.15.8, Windows 10 (10.0.20348.5870) (Hyper-V)
AMD EPYC 7763 2.44GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 10.0.405
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


 Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
------------------------- |---------------------------------- |------------- |------- |----------- |------------:|----------:|----------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    55.58 ns |  0.294 ns |  0.260 ns |    55.60 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    69.29 ns |  0.163 ns |  0.144 ns |    69.32 ns |  1.25 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    72.45 ns |  0.297 ns |  0.278 ns |    72.43 ns |  1.30 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    78.10 ns |  0.594 ns |  0.464 ns |    78.14 ns |  1.41 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    59.01 ns |  0.459 ns |  0.407 ns |    58.87 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    71.53 ns |  0.634 ns |  0.593 ns |    71.38 ns |  1.21 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    76.86 ns |  0.299 ns |  0.280 ns |    76.72 ns |  1.30 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    81.90 ns |  0.200 ns |  0.167 ns |    81.91 ns |  1.39 |    0.01 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    55.25 ns |  0.403 ns |  0.377 ns |    55.15 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    74.77 ns |  0.312 ns |  0.292 ns |    74.75 ns |  1.35 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    82.65 ns |  0.207 ns |  0.184 ns |    82.64 ns |  1.50 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   117.59 ns |  0.584 ns |  0.546 ns |   117.61 ns |  2.13 |    0.02 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    55.38 ns |  0.327 ns |  0.306 ns |    55.43 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    84.19 ns |  0.321 ns |  0.268 ns |    84.09 ns |  1.52 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    89.03 ns |  0.115 ns |  0.102 ns |    89.06 ns |  1.61 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   145.61 ns |  0.604 ns |  0.504 ns |   145.41 ns |  2.63 |    0.02 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    55.22 ns |  0.294 ns |  0.275 ns |    55.16 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |    99.39 ns |  0.175 ns |  0.146 ns |    99.42 ns |  1.80 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   106.45 ns |  0.291 ns |  0.243 ns |   106.39 ns |  1.93 |    0.01 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   401.16 ns |  1.177 ns |  0.983 ns |   400.77 ns |  7.26 |    0.04 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    55.62 ns |  0.338 ns |  0.300 ns |    55.57 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   168.81 ns |  0.299 ns |  0.265 ns |   168.78 ns |  3.04 |    0.02 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   175.95 ns |  0.236 ns |  0.197 ns |   175.97 ns |  3.16 |    0.02 | No       |      - |         - |          NA |
 TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,349.23 ns |  1.456 ns |  1.291 ns | 1,349.27 ns | 24.26 |    0.13 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    55.68 ns |  0.304 ns |  0.284 ns |    55.70 ns |  0.82 |    0.01 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    67.65 ns |  0.460 ns |  0.408 ns |    67.45 ns |  1.00 |    0.01 | Yes      | 0.0033 |      56 B |        1.00 |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   175.35 ns |  2.221 ns |  2.077 ns |   175.17 ns |  1.00 |    0.02 | Yes      | 0.0172 |     288 B |        1.00 |
 UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   185.85 ns |  0.381 ns |  0.318 ns |   185.85 ns |  1.06 |    0.01 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   195.89 ns |  0.497 ns |  0.415 ns |   195.76 ns |  1.12 |    0.01 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   203.23 ns |  0.653 ns |  0.545 ns |   203.28 ns |  1.16 |    0.01 | No       | 0.0043 |      72 B |        0.25 |
 UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   223.68 ns |  2.901 ns |  2.714 ns |   225.63 ns |  1.28 |    0.02 | No       | 0.0043 |      72 B |        0.25 |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,747.33 ns | 13.684 ns | 12.800 ns | 1,748.05 ns |  1.00 |    0.01 | Yes      | 0.1278 |    2160 B |        1.00 |
 UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,961.30 ns |  8.778 ns |  7.781 ns | 1,962.62 ns |  1.12 |    0.01 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,964.36 ns |  9.988 ns |  8.855 ns | 1,967.48 ns |  1.12 |    0.01 | No       |      - |         - |        0.00 |
 UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 2,132.43 ns |  9.635 ns |  8.541 ns | 2,132.69 ns |  1.22 |    0.01 | No       | 0.0229 |     392 B |        0.18 |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   368.84 ns |  0.761 ns |  0.675 ns |   368.88 ns |  1.00 |    0.00 | Yes      | 0.0220 |     371 B |        1.00 |
 BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   450.70 ns |  0.898 ns |  0.796 ns |   450.78 ns |  1.22 |    0.00 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   305.51 ns |  1.218 ns |  1.017 ns |   305.43 ns |  1.00 |    0.00 | Yes      | 0.0127 |     218 B |        1.00 |
 BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   440.89 ns |  1.240 ns |  1.035 ns |   440.70 ns |  1.44 |    0.01 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |   130.47 ns |  2.741 ns |  8.039 ns |   127.21 ns |  1.00 |    0.08 | Yes      | 0.0054 |      91 B |        1.00 |
 BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   231.55 ns |  0.768 ns |  0.681 ns |   231.44 ns |  1.78 |    0.10 | No       |      - |         - |        0.00 |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   150.97 ns |  1.181 ns |  1.047 ns |   151.12 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   397.12 ns |  7.661 ns |  9.689 ns |   391.36 ns |  2.63 |    0.07 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   432.05 ns |  1.816 ns |  1.610 ns |   432.11 ns |  2.86 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   433.01 ns |  3.819 ns |  3.189 ns |   432.23 ns |  2.87 |    0.03 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   448.23 ns |  1.822 ns |  1.521 ns |   448.17 ns |  2.97 |    0.02 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   147.83 ns |  0.843 ns |  0.789 ns |   147.60 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   414.78 ns |  0.525 ns |  0.465 ns |   414.73 ns |  2.81 |    0.01 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   454.21 ns |  1.716 ns |  1.339 ns |   454.50 ns |  3.07 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   457.53 ns |  1.636 ns |  1.367 ns |   457.61 ns |  3.10 |    0.02 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   474.63 ns |  1.661 ns |  1.387 ns |   474.66 ns |  3.21 |    0.02 | No       |      - |         - |          NA |
                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
 AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   148.68 ns |  2.333 ns |  1.948 ns |   148.41 ns |  1.00 |    0.02 | Yes      |      - |         - |          NA |
 AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   419.48 ns |  1.255 ns |  0.980 ns |   419.52 ns |  2.82 |    0.04 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   451.49 ns |  1.213 ns |  1.075 ns |   451.32 ns |  3.04 |    0.04 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   452.77 ns |  0.896 ns |  0.838 ns |   452.62 ns |  3.05 |    0.04 | No       |      - |         - |          NA |
 AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   477.72 ns |  0.685 ns |  0.572 ns |   477.67 ns |  3.21 |    0.04 | No       |      - |         - |          NA |

```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.20348.5870) (Hyper-V)
AMD EPYC 7763 2.44GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 10.0.405
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Type                     | Method                            | Categories   | Length | WorkingSet | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Baseline | Gen0   | Allocated | Alloc Ratio |
|------------------------- |---------------------------------- |------------- |------- |----------- |------------:|----------:|----------:|------------:|------:|--------:|--------- |-------:|----------:|------------:|
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 16     | ?          |    55.58 ns |  0.294 ns |  0.260 ns |    55.60 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 16     | ?          |    69.29 ns |  0.163 ns |  0.144 ns |    69.32 ns |  1.25 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 16     | ?          |    72.45 ns |  0.297 ns |  0.278 ns |    72.43 ns |  1.30 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 16     | ?          |    78.10 ns |  0.594 ns |  0.464 ns |    78.14 ns |  1.41 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 64     | ?          |    59.01 ns |  0.459 ns |  0.407 ns |    58.87 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 64     | ?          |    71.53 ns |  0.634 ns |  0.593 ns |    71.38 ns |  1.21 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 64     | ?          |    76.86 ns |  0.299 ns |  0.280 ns |    76.72 ns |  1.30 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 64     | ?          |    81.90 ns |  0.200 ns |  0.167 ns |    81.91 ns |  1.39 |    0.01 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 170    | ?          |    55.25 ns |  0.403 ns |  0.377 ns |    55.15 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 170    | ?          |    74.77 ns |  0.312 ns |  0.292 ns |    74.75 ns |  1.35 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 170    | ?          |    82.65 ns |  0.207 ns |  0.184 ns |    82.64 ns |  1.50 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 170    | ?          |   117.59 ns |  0.584 ns |  0.546 ns |   117.61 ns |  2.13 |    0.02 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 256    | ?          |    55.38 ns |  0.327 ns |  0.306 ns |    55.43 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 256    | ?          |    84.19 ns |  0.321 ns |  0.268 ns |    84.09 ns |  1.52 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 256    | ?          |    89.03 ns |  0.115 ns |  0.102 ns |    89.06 ns |  1.61 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 256    | ?          |   145.61 ns |  0.604 ns |  0.504 ns |   145.41 ns |  2.63 |    0.02 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 1024   | ?          |    55.22 ns |  0.294 ns |  0.275 ns |    55.16 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 1024   | ?          |    99.39 ns |  0.175 ns |  0.146 ns |    99.42 ns |  1.80 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 1024   | ?          |   106.45 ns |  0.291 ns |  0.243 ns |   106.39 ns |  1.93 |    0.01 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 1024   | ?          |   401.16 ns |  1.177 ns |  0.983 ns |   400.77 ns |  7.26 |    0.04 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| TranscodeBenchmarks      | Utf8_NoTranscode                  |              | 4096   | ?          |    55.62 ns |  0.338 ns |  0.300 ns |    55.57 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_CallerTranscodes            |              | 4096   | ?          |   168.81 ns |  0.299 ns |  0.265 ns |   168.78 ns |  3.04 |    0.02 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_Ascii                       |              | 4096   | ?          |   175.95 ns |  0.236 ns |  0.197 ns |   175.97 ns |  3.16 |    0.02 | No       |      - |         - |          NA |
| TranscodeBenchmarks      | Utf16_NonAscii                    |              | 4096   | ?          | 1,349.23 ns |  1.456 ns |  1.291 ns | 1,349.27 ns | 24.26 |    0.13 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| UrlBenchmarks            | Ada_Basic_CanParse                | W0 validate  | ?      | ?          |    55.68 ns |  0.304 ns |  0.284 ns |    55.70 ns |  0.82 |    0.01 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | SystemUri_Basic_Validate          | W0 validate  | ?      | ?          |    67.65 ns |  0.460 ns |  0.408 ns |    67.45 ns |  1.00 |    0.01 | Yes      | 0.0033 |      56 B |        1.00 |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| UrlBenchmarks            | SystemUri_Basic                   | W1           | ?      | ?          |   175.35 ns |  2.221 ns |  2.077 ns |   175.17 ns |  1.00 |    0.02 | Yes      | 0.0172 |     288 B |        1.00 |
| UrlBenchmarks            | Ada_Basic_T1_SpanIn_SpanOut       | W1           | ?      | ?          |   185.85 ns |  0.381 ns |  0.318 ns |   185.85 ns |  1.06 |    0.01 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T1_ReadEveryComponent   | W1           | ?      | ?          |   195.89 ns |  0.497 ns |  0.415 ns |   195.76 ns |  1.12 |    0.01 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Basic_T2_SpanIn_StringOut     | W1           | ?      | ?          |   203.23 ns |  0.653 ns |  0.545 ns |   203.28 ns |  1.16 |    0.01 | No       | 0.0043 |      72 B |        0.25 |
| UrlBenchmarks            | Ada_Basic_T3_StringIn_StringOut   | W1           | ?      | ?          |   223.68 ns |  2.901 ns |  2.714 ns |   225.63 ns |  1.28 |    0.02 | No       | 0.0043 |      72 B |        0.25 |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| UrlBenchmarks            | SystemUri_Complex                 | W2           | ?      | ?          | 1,747.33 ns | 13.684 ns | 12.800 ns | 1,748.05 ns |  1.00 |    0.01 | Yes      | 0.1278 |    2160 B |        1.00 |
| UrlBenchmarks            | Ada_Complex_T1_SpanIn_SpanOut     | W2           | ?      | ?          | 1,961.30 ns |  8.778 ns |  7.781 ns | 1,962.62 ns |  1.12 |    0.01 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T1_Normalize          | W2           | ?      | ?          | 1,964.36 ns |  9.988 ns |  8.855 ns | 1,967.48 ns |  1.12 |    0.01 | No       |      - |         - |        0.00 |
| UrlBenchmarks            | Ada_Complex_T3_StringIn_StringOut | W2           | ?      | ?          | 2,132.43 ns |  9.635 ns |  8.541 ns | 2,132.69 ns |  1.22 |    0.01 | No       | 0.0229 |     392 B |        0.18 |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_ReadAll                 | W3 full read | ?      | ?          |   368.84 ns |  0.761 ns |  0.675 ns |   368.88 ns |  1.00 |    0.00 | Yes      | 0.0220 |     371 B |        1.00 |
| BatchBenchmarks          | Ada_ReadAll                       | W3 full read | ?      | ?          |   450.70 ns |  0.898 ns |  0.796 ns |   450.78 ns |  1.22 |    0.00 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_ExtractHostname         | W3 hostname  | ?      | ?          |   305.51 ns |  1.218 ns |  1.017 ns |   305.43 ns |  1.00 |    0.00 | Yes      | 0.0127 |     218 B |        1.00 |
| BatchBenchmarks          | Ada_ExtractHostname               | W3 hostname  | ?      | ?          |   440.89 ns |  1.240 ns |  1.035 ns |   440.70 ns |  1.44 |    0.01 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| BatchBenchmarks          | SystemUri_Validate                | W3 validate  | ?      | ?          |   130.47 ns |  2.741 ns |  8.039 ns |   127.21 ns |  1.00 |    0.08 | Yes      | 0.0054 |      91 B |        1.00 |
| BatchBenchmarks          | Ada_Validate                      | W3 validate  | ?      | ?          |   231.55 ns |  0.768 ns |  0.681 ns |   231.44 ns |  1.78 |    0.10 | No       |      - |         - |        0.00 |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 100        |   150.97 ns |  1.181 ns |  1.047 ns |   151.12 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 100        |   397.12 ns |  7.661 ns |  9.689 ns |   391.36 ns |  2.63 |    0.07 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 100        |   432.05 ns |  1.816 ns |  1.610 ns |   432.11 ns |  2.86 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 100        |   433.01 ns |  3.819 ns |  3.189 ns |   432.23 ns |  2.87 |    0.03 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 100        |   448.23 ns |  1.822 ns |  1.521 ns |   448.17 ns |  2.97 |    0.02 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 10000      |   147.83 ns |  0.843 ns |  0.789 ns |   147.60 ns |  1.00 |    0.01 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 10000      |   414.78 ns |  0.525 ns |  0.465 ns |   414.73 ns |  2.81 |    0.01 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 10000      |   454.21 ns |  1.716 ns |  1.339 ns |   454.50 ns |  3.07 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 10000      |   457.53 ns |  1.636 ns |  1.367 ns |   457.61 ns |  3.10 |    0.02 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 10000      |   474.63 ns |  1.661 ns |  1.387 ns |   474.66 ns |  3.21 |    0.02 | No       |      - |         - |          NA |
|                          |                                   |              |        |            |             |           |           |             |       |         |          |        |           |             |
| AllocationCostBenchmarks | CanParse                          | W4           | ?      | 200000     |   148.68 ns |  2.333 ns |  1.948 ns |   148.41 ns |  1.00 |    0.02 | Yes      |      - |         - |          NA |
| AllocationCostBenchmarks | ReuseHandleAndReadHostname        | W4           | ?      | 200000     |   419.48 ns |  1.255 ns |  0.980 ns |   419.52 ns |  2.82 |    0.04 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadHostname              | W4           | ?      | 200000     |   451.49 ns |  1.213 ns |  1.075 ns |   451.32 ns |  3.04 |    0.04 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndDispose                   | W4           | ?      | 200000     |   452.77 ns |  0.896 ns |  0.838 ns |   452.62 ns |  3.05 |    0.04 | No       |      - |         - |          NA |
| AllocationCostBenchmarks | ParseAndReadFive                  | W4           | ?      | 200000     |   477.72 ns |  0.685 ns |  0.572 ns |   477.67 ns |  3.21 |    0.04 | No       |      - |         - |          NA |

