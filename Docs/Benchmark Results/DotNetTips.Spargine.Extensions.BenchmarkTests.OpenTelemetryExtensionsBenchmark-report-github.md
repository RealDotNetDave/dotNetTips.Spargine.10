```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=LOGGING  

```
| Method           | Mean     | Error   | StdDev  | StdErr  | Min      | Q1       | Median   | Q3       | Max      | Op/s        | Iterations | Baseline | Exceptions | Gen0   | Code Size | Gen1   | Gen2   | Allocated |
|----------------- |---------:|--------:|--------:|--------:|---------:|---------:|---------:|---------:|---------:|------------:|-----------:|--------- |-----------:|-------:|----------:|-------:|-------:|----------:|
| **AddTagsIfPresent** | **220.5 ns** | **1.12 ns** | **0.93 ns** | **0.26 ns** | **219.0 ns** | **220.2 ns** | **220.2 ns** | **220.8 ns** | **222.5 ns** | **4,534,186.2** |      **13.00** | **No**       |          **-** | **0.0238** |   **3,751 B** | **0.0005** | **0.0005** |         **-** |
| **SetStatusIfError** | **155.8 ns** | **2.05 ns** | **1.92 ns** | **0.50 ns** | **153.2 ns** | **154.3 ns** | **155.9 ns** | **156.8 ns** | **160.0 ns** | **6,416,693.0** |      **15.00** | **No**       |          **-** | **0.0143** |   **3,360 B** | **0.0005** | **0.0005** |     **416 B** |
