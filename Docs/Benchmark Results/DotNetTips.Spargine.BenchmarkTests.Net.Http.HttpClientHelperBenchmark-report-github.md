```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7940/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=IO  

```
| Method                                        | Mean     | Error   | StdDev  | StdErr  | Min      | Q1       | Median   | Q3       | Max      | Op/s        | CI99.9% Margin | Iterations | Baseline | Code Size | Exceptions | Gen0   | Gen1   | Gen2   | Allocated |
|---------------------------------------------- |---------:|--------:|--------:|--------:|---------:|---------:|---------:|---------:|---------:|------------:|---------------:|-----------:|--------- |----------:|-----------:|-------:|-------:|-------:|----------:|
| **CreateOptimizedHttpClient()**                   | **217.0 ns** | **4.18 ns** | **5.28 ns** | **1.10 ns** | **203.8 ns** | **216.2 ns** | **218.5 ns** | **219.8 ns** | **223.4 ns** | **4,609,173.3** |       **10.95 ns** |      **23.00** | **No**       |   **4,692 B** |          **-** | **0.0148** | **0.0005** | **0.0005** |     **800 B** |
| **CreateOptimizedHttpClient(HttpClientOptions?)** | **210.1 ns** | **4.21 ns** | **7.04 ns** | **1.17 ns** | **198.5 ns** | **200.8 ns** | **213.2 ns** | **214.6 ns** | **218.9 ns** | **4,760,068.3** |       **17.41 ns** |      **36.00** | **No**       |   **4,697 B** |          **-** | **0.0203** | **0.0002** | **0.0002** |         **-** |
