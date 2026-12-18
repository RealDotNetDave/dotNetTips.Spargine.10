```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=Database  

```
| Method                         | Mean       | Error    | StdDev   | StdErr   | Min        | Q1         | Median     | Q3         | Max        | Op/s      | CI99.9% Margin | Iterations | Baseline | Exceptions | Gen0   | Gen1   | Gen2   | Allocated |
|------------------------------- |-----------:|---------:|---------:|---------:|-----------:|-----------:|-----------:|-----------:|-----------:|----------:|---------------:|-----------:|--------- |-----------:|-------:|-------:|-------:|----------:|
| **RegisterEnumAsStringConverters** | **6,920.4 ns** | **47.17 ns** | **41.82 ns** | **11.18 ns** | **6,852.3 ns** | **6,889.0 ns** | **6,918.3 ns** | **6,948.4 ns** | **6,993.0 ns** | **144,499.8** |       **1.412 ns** |      **14.00** | **No**       |          **-** | **0.3357** |      **-** |      **-** |  **10.53 KB** |
| **RegisterGuidAsStringConverters** | **6,552.7 ns** | **24.59 ns** | **23.00 ns** |  **5.94 ns** | **6,514.6 ns** | **6,537.5 ns** | **6,550.3 ns** | **6,570.9 ns** | **6,592.2 ns** | **152,609.8** |       **4.530 ns** |      **15.00** | **No**       |          **-** | **0.3433** | **0.0153** | **0.0153** |  **10.45 KB** |
