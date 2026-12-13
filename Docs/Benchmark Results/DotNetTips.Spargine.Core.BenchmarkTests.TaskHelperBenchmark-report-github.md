```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  

```
| Method                                              | Mean       | Error   | StdDev  | StdErr  | Min        | Q1         | Median     | Q3         | Max        | Op/s      | CI99.9% Margin | Iterations | Baseline | Gen0   | Exceptions | Code Size | Allocated |
|---------------------------------------------------- |-----------:|--------:|--------:|--------:|-----------:|-----------:|-----------:|-----------:|-----------:|----------:|---------------:|-----------:|--------- |-------:|-----------:|----------:|----------:|
| **&#39;RunSync(Func&lt;ValueTask&lt;TResult&gt;&gt;) - returns value&#39;** | **1,295.3 ns** | **5.02 ns** | **4.69 ns** | **1.21 ns** | **1,286.2 ns** | **1,292.0 ns** | **1,294.8 ns** | **1,299.4 ns** | **1,301.8 ns** | **772,048.3** |       **6.894 ns** |      **15.00** | **No**       | **0.0076** |          **-** |   **2,412 B** |     **264 B** |
| **RunSync(Func&lt;ValueTask&gt;)**                            | **1,272.1 ns** | **3.23 ns** | **3.02 ns** | **0.78 ns** | **1,266.5 ns** | **1,270.6 ns** | **1,272.3 ns** | **1,274.2 ns** | **1,276.4 ns** | **786,093.6** |       **7.110 ns** |      **15.00** | **No**       | **0.0076** |          **-** |        **NA** |     **248 B** |
