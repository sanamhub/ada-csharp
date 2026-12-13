# Benchmark summary

Every figure compares against `System.Uri` measured in the same process on the
same machine, so the ratios are meaningful on every platform and comparable
between them. Lower is faster.

Absolute nanoseconds are deliberately not here. The runners are different
hardware, so putting one platform's timing beside another's invites a comparison
that is not valid. Per platform detail, with every column, is linked at the end.

## TranscodeBenchmarks

| Benchmark | Linux x64 ratio | Linux x64 alloc | Linux arm64 ratio | Linux arm64 alloc | Windows x64 ratio | Windows x64 alloc | Windows arm64 ratio | Windows arm64 alloc | macOS arm64 ratio | macOS arm64 alloc |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `Utf8_NoTranscode [Length=16]` | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** |
| `Utf16_NonAscii [Length=16]` | 1.27x | **0 B** | 1.41x | **0 B** | 1.30x | **0 B** | 1.44x | **0 B** | 1.46x | **0 B** |
| `Utf16_Ascii [Length=16]` | 1.29x | **0 B** | 1.45x | **0 B** | 1.25x | **0 B** | 1.42x | **0 B** | 1.49x | **0 B** |
| `Utf16_CallerTranscodes [Length=16]` | 1.39x | **0 B** | 1.59x | **0 B** | 1.41x | **0 B** | 1.37x | **0 B** | 1.33x | **0 B** |
| `Utf8_NoTranscode [Length=64]` | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** |
| `Utf16_Ascii [Length=64]` | 1.32x | **0 B** | 1.41x | **0 B** | 1.21x | **0 B** | 1.40x | **0 B** | 1.49x | **0 B** |
| `Utf16_CallerTranscodes [Length=64]` | 1.51x | **0 B** | 1.60x | **0 B** | 1.30x | **0 B** | 1.51x | **0 B** | 1.41x | **0 B** |
| `Utf16_NonAscii [Length=64]` | 1.61x | **0 B** | 1.70x | **0 B** | 1.39x | **0 B** | 1.76x | **0 B** | 1.76x | **0 B** |
| `Utf8_NoTranscode [Length=170]` | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** |
| `Utf16_Ascii [Length=170]` | 1.37x | **0 B** | 1.47x | **0 B** | 1.35x | **0 B** | 1.61x | **0 B** | 1.55x | **0 B** |
| `Utf16_CallerTranscodes [Length=170]` | 1.54x | **0 B** | 1.71x | **0 B** | 1.50x | **0 B** | 1.58x | **0 B** | 1.48x | **0 B** |
| `Utf16_NonAscii [Length=170]` | 2.25x | **0 B** | 2.38x | **0 B** | 2.13x | **0 B** | 2.59x | **0 B** | 2.41x | **0 B** |
| `Utf8_NoTranscode [Length=256]` | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** |
| `Utf16_CallerTranscodes [Length=256]` | 1.58x | **0 B** | 1.87x | **0 B** | 1.52x | **0 B** | 1.67x | **0 B** | 1.66x | **0 B** |
| `Utf16_Ascii [Length=256]` | 1.69x | **0 B** | 2.04x | **0 B** | 1.61x | **0 B** | 1.89x | **0 B** | 1.86x | **0 B** |
| `Utf16_NonAscii [Length=256]` | 2.81x | **0 B** | 2.96x | **0 B** | 2.63x | **0 B** | 3.27x | **0 B** | 3.12x | **0 B** |
| `Utf8_NoTranscode [Length=1024]` | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** |
| `Utf16_CallerTranscodes [Length=1024]` | 2.04x | **0 B** | 2.60x | **0 B** | 1.80x | **0 B** | 2.58x | **0 B** | 2.54x | **0 B** |
| `Utf16_Ascii [Length=1024]` | 2.07x | **0 B** | 2.92x | **0 B** | 1.93x | **0 B** | 2.78x | **0 B** | 2.66x | **0 B** |
| `Utf16_NonAscii [Length=1024]` | 8.49x | **0 B** | 8.84x | **0 B** | 7.26x | **0 B** | 9.72x | **0 B** | 8.81x | **0 B** |
| `Utf8_NoTranscode [Length=4096]` | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** |
| `Utf16_Ascii [Length=4096]` | 3.69x | **0 B** | 5.94x | **0 B** | 3.16x | **0 B** | 6.39x | **0 B** | 6.25x | **0 B** |
| `Utf16_CallerTranscodes [Length=4096]` | 3.72x | **0 B** | 5.67x | **0 B** | 3.04x | **0 B** | 6.15x | **0 B** | 5.95x | **0 B** |
| `Utf16_NonAscii [Length=4096]` | 29.39x | **0 B** | 30.30x | **0 B** | 24.26x | **0 B** | 34.55x | **0 B** | 31.30x | **0 B** |

## W0 validate

| Benchmark | Linux x64 ratio | Linux x64 alloc | Linux arm64 ratio | Linux arm64 alloc | Windows x64 ratio | Windows x64 alloc | Windows arm64 ratio | Windows arm64 alloc | macOS arm64 ratio | macOS arm64 alloc |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `Ada_Basic_CanParse` | 0.57x | **0 B** | 0.70x | **0 B** | 0.82x | **0 B** | 0.65x | **0 B** | 0.68x | **0 B** |
| `SystemUri_Basic_Validate` | baseline | 56 B | baseline | 56 B | baseline | 56 B | baseline | 56 B | baseline | 56 B |

## W1

| Benchmark | Linux x64 ratio | Linux x64 alloc | Linux arm64 ratio | Linux arm64 alloc | Windows x64 ratio | Windows x64 alloc | Windows arm64 ratio | Windows arm64 alloc | macOS arm64 ratio | macOS arm64 alloc |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `Ada_Basic_T1_SpanIn_SpanOut` | 0.47x | **0 B** | 0.52x | **0 B** | 1.06x | **0 B** | 0.72x | **0 B** | 0.68x | **0 B** |
| `Ada_Basic_T1_ReadEveryComponent` | 0.51x | **0 B** | 0.59x | **0 B** | 1.12x | **0 B** | 0.80x | **0 B** | 0.76x | **0 B** |
| `Ada_Basic_T2_SpanIn_StringOut` | 0.54x | 72 B | 0.62x | 72 B | 1.16x | 72 B | 0.81x | 72 B | 0.85x | 72 B |
| `Ada_Basic_T3_StringIn_StringOut` | 0.60x | 72 B | 0.73x | 72 B | 1.28x | 72 B | 0.94x | 72 B | 0.97x | 72 B |
| `SystemUri_Basic` | baseline | 288 B | baseline | 288 B | baseline | 288 B | baseline | 288 B | baseline | 288 B |

## W2

| Benchmark | Linux x64 ratio | Linux x64 alloc | Linux arm64 ratio | Linux arm64 alloc | Windows x64 ratio | Windows x64 alloc | Windows arm64 ratio | Windows arm64 alloc | macOS arm64 ratio | macOS arm64 alloc |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `Ada_Complex_T1_Normalize` | 0.70x | **0 B** | 0.63x | **0 B** | 1.12x | **0 B** | 0.91x | **0 B** | 0.82x | **0 B** |
| `Ada_Complex_T1_SpanIn_SpanOut` | 0.70x | **0 B** | 0.63x | **0 B** | 1.12x | **0 B** | 0.94x | **0 B** | 0.85x | **0 B** |
| `Ada_Complex_T3_StringIn_StringOut` | 0.80x | 392 B | 0.72x | 392 B | 1.22x | 392 B | 1.00x | 392 B | 0.93x | 392 B |
| `SystemUri_Complex` | baseline | 2160 B | baseline | 2160 B | baseline | 2160 B | baseline | 2160 B | baseline | 2160 B |

## W3 full read

| Benchmark | Linux x64 ratio | Linux x64 alloc | Linux arm64 ratio | Linux arm64 alloc | Windows x64 ratio | Windows x64 alloc | Windows arm64 ratio | Windows arm64 alloc | macOS arm64 ratio | macOS arm64 alloc |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `Ada_ReadAll` | 0.69x | **0 B** | 0.66x | **0 B** | 1.22x | **0 B** | 0.92x | **0 B** | 0.85x | **0 B** |
| `SystemUri_ReadAll` | baseline | 371 B | baseline | 371 B | baseline | 371 B | baseline | 371 B | baseline | 371 B |

## W3 hostname

| Benchmark | Linux x64 ratio | Linux x64 alloc | Linux arm64 ratio | Linux arm64 alloc | Windows x64 ratio | Windows x64 alloc | Windows arm64 ratio | Windows arm64 alloc | macOS arm64 ratio | macOS arm64 alloc |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `Ada_ExtractHostname` | 0.83x | **0 B** | 0.79x | **0 B** | 1.44x | **0 B** | 1.10x | **0 B** | 0.95x | **0 B** |
| `SystemUri_ExtractHostname` | baseline | 218 B | baseline | 218 B | baseline | 218 B | baseline | 218 B | baseline | 218 B |

## W3 validate

| Benchmark | Linux x64 ratio | Linux x64 alloc | Linux arm64 ratio | Linux arm64 alloc | Windows x64 ratio | Windows x64 alloc | Windows arm64 ratio | Windows arm64 alloc | macOS arm64 ratio | macOS arm64 alloc |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `SystemUri_Validate` | baseline | 91 B | baseline | 91 B | baseline | 91 B | baseline | 91 B | baseline | 91 B |
| `Ada_Validate` | 1.12x | **0 B** | 1.13x | **0 B** | 1.78x | **0 B** | 1.44x | **0 B** | 1.26x | **0 B** |

## W4

| Benchmark | Linux x64 ratio | Linux x64 alloc | Linux arm64 ratio | Linux arm64 alloc | Windows x64 ratio | Windows x64 alloc | Windows arm64 ratio | Windows arm64 alloc | macOS arm64 ratio | macOS arm64 alloc |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `CanParse [WorkingSet=100]` | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** |
| `ReuseHandleAndReadHostname [WorkingSet=100]` | 2.32x | **0 B** | 2.06x | **0 B** | 2.63x | **0 B** | 2.57x | **0 B** | 3.19x | **0 B** |
| `ParseAndDispose [WorkingSet=100]` | 2.37x | **0 B** | 2.23x | **0 B** | 2.86x | **0 B** | 2.82x | **0 B** | 2.64x | **0 B** |
| `ParseAndReadHostname [WorkingSet=100]` | 2.43x | **0 B** | 2.27x | **0 B** | 2.87x | **0 B** | 2.85x | **0 B** | 3.02x | **0 B** |
| `ParseAndReadFive [WorkingSet=100]` | 2.56x | **0 B** | 2.36x | **0 B** | 2.97x | **0 B** | 2.94x | **0 B** | 3.24x | **0 B** |
| `CanParse [WorkingSet=10000]` | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** |
| `ReuseHandleAndReadHostname [WorkingSet=10000]` | 2.46x | **0 B** | 2.14x | **0 B** | 2.81x | **0 B** | 2.72x | **0 B** | 2.42x | **0 B** |
| `ParseAndReadHostname [WorkingSet=10000]` | 2.55x | **0 B** | 2.27x | **0 B** | 3.07x | **0 B** | 3.00x | **0 B** | 2.48x | **0 B** |
| `ParseAndDispose [WorkingSet=10000]` | 2.57x | **0 B** | 2.26x | **0 B** | 3.10x | **0 B** | 2.96x | **0 B** | 2.49x | **0 B** |
| `ParseAndReadFive [WorkingSet=10000]` | 2.72x | **0 B** | 2.36x | **0 B** | 3.21x | **0 B** | 3.09x | **0 B** | 2.39x | **0 B** |
| `CanParse [WorkingSet=200000]` | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** | baseline | **0 B** |
| `ReuseHandleAndReadHostname [WorkingSet=200000]` | 2.49x | **0 B** | 2.16x | **0 B** | 2.82x | **0 B** | 2.74x | **0 B** | 2.39x | **0 B** |
| `ParseAndDispose [WorkingSet=200000]` | 2.55x | **0 B** | 2.29x | **0 B** | 3.05x | **0 B** | 2.97x | **0 B** | 2.71x | **0 B** |
| `ParseAndReadHostname [WorkingSet=200000]` | 2.63x | **0 B** | 2.30x | **0 B** | 3.04x | **0 B** | 3.01x | **0 B** | 2.67x | **0 B** |
| `ParseAndReadFive [WorkingSet=200000]` | 2.73x | **0 B** | 2.38x | **0 B** | 3.21x | **0 B** | 3.11x | **0 B** | 2.48x | **0 B** |

## Detail

Full BenchmarkDotNet output, every column, one file per platform.

- [Linux x64](linux-x64.md)
- [Linux arm64](linux-arm64.md)
- [Windows x64](win-x64.md)
- [Windows arm64](win-arm64.md)
- [macOS arm64](osx-arm64.md)

## Reading these

A ratio of `0.50x` means half the time of `System.Uri`, so twice as fast.
`baseline` marks the row each group is measured against.

Allocation is the column that usually matters more. A parser that allocates
nothing does not add GC pressure no matter how many URLs go through it.
