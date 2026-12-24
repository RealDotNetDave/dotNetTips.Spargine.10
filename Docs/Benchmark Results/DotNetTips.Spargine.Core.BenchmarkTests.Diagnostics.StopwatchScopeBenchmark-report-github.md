```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  

```
| Method                           | Mean     | Error    | StdDev   | StdErr   | Min      | Q1       | Median   | Q3       | Max      | Op/s         | Iterations | Baseline | Gen0   | Code Size | Exceptions | Allocated |
|--------------------------------- |---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|-------------:|-----------:|--------- |-------:|----------:|-----------:|----------:|
| &#39;StopwatchScope.Start + Dispose&#39; | 59.40 ns | 0.221 ns | 0.206 ns | 0.053 ns | 59.08 ns | 59.21 ns | 59.43 ns | 59.53 ns | 59.83 ns | 16,836,279.0 |      15.00 | No       | 0.0013 |     463 B |          - |      40 B |
