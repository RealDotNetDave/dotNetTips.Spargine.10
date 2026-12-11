```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7940/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=JSON  

```
| Method | Mean     | Error   | StdDev  | StdErr  | Min      | Q1       | Median   | Q3       | Max      | Op/s        | CI99.9% Margin | Iterations | Baseline | Code Size | Exceptions | Gen0   | Allocated |
|------- |---------:|--------:|--------:|--------:|---------:|---------:|---------:|---------:|---------:|------------:|---------------:|-----------:|--------- |----------:|-----------:|-------:|----------:|
| **Read**   | **244.2 ns** | **2.10 ns** | **1.86 ns** | **0.50 ns** | **241.4 ns** | **243.0 ns** | **243.5 ns** | **245.2 ns** | **248.8 ns** | **4,094,613.4** |       **6.751 ns** |      **14.00** | **No**       |   **2,399 B** |          **-** | **0.0014** |      **48 B** |
| **Write**  | **206.1 ns** | **1.50 ns** | **1.40 ns** | **0.36 ns** | **203.9 ns** | **204.7 ns** | **206.4 ns** | **207.0 ns** | **208.6 ns** | **4,852,546.8** |       **7.319 ns** |      **15.00** | **No**       |   **4,538 B** |          **-** | **0.0060** |     **184 B** |
