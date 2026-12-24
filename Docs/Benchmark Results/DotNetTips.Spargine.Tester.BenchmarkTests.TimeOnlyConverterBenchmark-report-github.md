```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=JSON  

```
| Method | Mean     | Error   | StdDev  | StdErr  | Min      | Q1       | Median   | Q3       | Max      | Op/s        | Iterations | Baseline | Exceptions | Gen0   | Code Size | Allocated |
|------- |---------:|--------:|--------:|--------:|---------:|---------:|---------:|---------:|---------:|------------:|-----------:|--------- |-----------:|-------:|----------:|----------:|
| **Read**   | **247.3 ns** | **2.06 ns** | **1.93 ns** | **0.50 ns** | **244.5 ns** | **246.0 ns** | **246.8 ns** | **248.3 ns** | **251.4 ns** | **4,044,370.9** |      **15.00** | **No**       |          **-** | **0.0014** |   **2,571 B** |      **48 B** |
| **Write**  | **216.3 ns** | **4.01 ns** | **4.77 ns** | **1.04 ns** | **210.8 ns** | **213.2 ns** | **214.7 ns** | **218.2 ns** | **227.7 ns** | **4,622,208.2** |      **21.00** | **No**       |          **-** | **0.0060** |   **4,538 B** |     **184 B** |
