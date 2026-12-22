```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=Database  

```
| Method                         | Mean       | Error    | StdDev   | StdErr   | Min        | Q1         | Median     | Q3         | Max        | Op/s      | Iterations | Baseline | Gen0   | Exceptions | Allocated |
|------------------------------- |-----------:|---------:|---------:|---------:|-----------:|-----------:|-----------:|-----------:|-----------:|----------:|-----------:|--------- |-------:|-----------:|----------:|
| **RegisterEnumAsStringConverters** | **6,917.9 ns** | **115.0 ns** | **101.9 ns** | **27.24 ns** | **6,730.8 ns** | **6,859.7 ns** | **6,910.7 ns** | **7,013.7 ns** | **7,054.0 ns** | **144,551.7** |      **14.00** | **No**       | **0.3510** |          **-** |  **10.53 KB** |
| **RegisterGuidAsStringConverters** | **6,799.4 ns** | **130.1 ns** | **115.3 ns** | **30.81 ns** | **6,664.5 ns** | **6,705.4 ns** | **6,779.7 ns** | **6,849.4 ns** | **7,032.1 ns** | **147,072.1** |      **14.00** | **No**       | **0.3357** |          **-** |  **10.45 KB** |
