```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=Array,Value Type,FastAverage,**FOR COMPARISON**,Collections  

```
| Method               | Count | Mean       | Error     | StdDev    | StdErr    | Min        | Q1         | Median     | Q3         | Max        | Op/s            | CI99.9% Margin | Iterations | Baseline | Exceptions | Gen0   | Code Size | Gen1   | Gen2   | Allocated |
|--------------------- |------ |-----------:|----------:|----------:|----------:|-----------:|-----------:|-----------:|-----------:|-----------:|----------------:|---------------:|-----------:|--------- |-----------:|-------:|----------:|-------:|-------:|----------:|
| **ByteEnumerable**       | **1**     | **11.5957 ns** | **0.0532 ns** | **0.0497 ns** | **0.0128 ns** | **11.5033 ns** | **11.5687 ns** | **11.5981 ns** | **11.6241 ns** | **11.6731 ns** |    **86,239,150.4** |       **7.494 ns** |      **15.00** | **No**       |          **-** | **0.0014** |     **871 B** | **0.0000** | **0.0000** |         **-** |
| ByteEnumerable       | 7     |         NA |        NA |        NA |        NA |         NA |         NA |         NA |         NA |         NA |              NA |             NA |         NA | No       |         NA |     NA |        NA |     NA |     NA |        NA |
| **DoubleEnumerable**     | **1**     |  **0.9760 ns** | **0.0053 ns** | **0.0042 ns** | **0.0012 ns** |  **0.9677 ns** |  **0.9733 ns** |  **0.9775 ns** |  **0.9787 ns** |  **0.9805 ns** | **1,024,620,818.9** |       **5.999 ns** |      **12.00** | **No**       |          **-** |      **-** |     **340 B** |      **-** |      **-** |         **-** |
| **Int32Avx2Widen128**    | **1**     |  **2.2736 ns** | **0.0171 ns** | **0.0152 ns** | **0.0041 ns** |  **2.2522 ns** |  **2.2651 ns** |  **2.2723 ns** |  **2.2803 ns** |  **2.3008 ns** |   **439,829,042.7** |       **6.998 ns** |      **14.00** | **No**       |          **-** |      **-** |   **1,938 B** |      **-** |      **-** |         **-** |
| **Int32Enumerable**      | **1**     |  **2.3855 ns** | **0.0135 ns** | **0.0120 ns** | **0.0032 ns** |  **2.3696 ns** |  **2.3767 ns** |  **2.3833 ns** |  **2.3888 ns** |  **2.4108 ns** |   **419,207,387.3** |       **6.998 ns** |      **14.00** | **No**       |          **-** |      **-** |     **330 B** |      **-** |      **-** |         **-** |
| **Int32TwoAccumulators** | **1**     |  **2.1583 ns** | **0.0087 ns** | **0.0081 ns** | **0.0021 ns** |  **2.1482 ns** |  **2.1508 ns** |  **2.1600 ns** |  **2.1620 ns** |  **2.1751 ns** |   **463,333,748.6** |       **7.499 ns** |      **15.00** | **No**       |          **-** |      **-** |   **1,932 B** |      **-** |      **-** |         **-** |
| **SingleEnumerable**     | **1**     |  **0.7156 ns** | **0.0156 ns** | **0.0146 ns** | **0.0038 ns** |  **0.7001 ns** |  **0.7040 ns** |  **0.7098 ns** |  **0.7227 ns** |  **0.7461 ns** | **1,397,436,047.0** |       **7.498 ns** |      **15.00** | **No**       |          **-** |      **-** |     **340 B** |      **-** |      **-** |         **-** |

Benchmarks with issues:
  ArrayExtensionsFastAverageBoundaryBenchmark.ByteEnumerable: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True) [Count=7]
