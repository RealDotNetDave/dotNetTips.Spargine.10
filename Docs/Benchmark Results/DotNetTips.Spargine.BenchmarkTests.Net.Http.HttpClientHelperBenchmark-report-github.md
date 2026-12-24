```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=IO  

```
| Method                                        | Mean     | Error   | StdDev  | StdErr  | Min      | Q1       | Median   | Q3       | Max      | Op/s        | Iterations | Baseline | Exceptions | Code Size | Gen0   | Gen1   | Gen2   | Allocated |
|---------------------------------------------- |---------:|--------:|--------:|--------:|---------:|---------:|---------:|---------:|---------:|------------:|-----------:|--------- |-----------:|----------:|-------:|-------:|-------:|----------:|
| **CreateOptimizedHttpClient()**                   | **228.6 ns** | **4.47 ns** | **6.42 ns** | **1.21 ns** | **219.4 ns** | **221.2 ns** | **230.5 ns** | **232.2 ns** | **243.7 ns** | **4,373,707.9** |      **28.00** | **No**       |          **-** |   **4,689 B** | **0.0262** |      **-** |      **-** |     **800 B** |
| **CreateOptimizedHttpClient(HttpClientOptions?)** | **220.9 ns** | **4.41 ns** | **4.33 ns** | **1.08 ns** | **214.2 ns** | **218.2 ns** | **219.8 ns** | **223.6 ns** | **230.6 ns** | **4,526,650.5** |      **16.00** | **No**       |          **-** |   **4,697 B** | **0.0172** | **0.0005** | **0.0005** |     **800 B** |
