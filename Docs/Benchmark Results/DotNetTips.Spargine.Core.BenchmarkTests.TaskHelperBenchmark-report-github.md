```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  

```
| Method                                              | Mean       | Error   | StdDev  | StdErr  | Min        | Q1         | Median     | Q3         | Max        | Op/s      | Iterations | Baseline | Exceptions | Code Size | Gen0   | Allocated |
|---------------------------------------------------- |-----------:|--------:|--------:|--------:|-----------:|-----------:|-----------:|-----------:|-----------:|----------:|-----------:|--------- |-----------:|----------:|-------:|----------:|
| **&#39;RunSync(Func&lt;ValueTask&lt;TResult&gt;&gt;) - returns value&#39;** | **1,298.0 ns** | **5.09 ns** | **4.76 ns** | **1.23 ns** | **1,289.8 ns** | **1,295.2 ns** | **1,298.3 ns** | **1,302.3 ns** | **1,304.0 ns** | **770,427.2** |      **15.00** | **No**       |          **-** |   **2,412 B** | **0.0076** |     **264 B** |
| **RunSync(Func&lt;ValueTask&gt;)**                            | **1,310.8 ns** | **5.35 ns** | **5.00 ns** | **1.29 ns** | **1,299.2 ns** | **1,307.9 ns** | **1,312.2 ns** | **1,314.5 ns** | **1,318.0 ns** | **762,884.5** |      **15.00** | **No**       |          **-** |        **NA** | **0.0076** |     **248 B** |
