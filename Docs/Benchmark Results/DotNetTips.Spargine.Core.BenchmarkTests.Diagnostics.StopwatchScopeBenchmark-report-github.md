```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  

```
| Method                           | Mean     | Error    | StdDev   | StdErr   | Min      | Q1       | Median   | Q3       | Max      | Op/s         | CI99.9% Margin | Iterations | Baseline | Code Size | Exceptions | Gen0   | Allocated |
|--------------------------------- |---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|-------------:|---------------:|-----------:|--------- |----------:|-----------:|-------:|----------:|
| &#39;StopwatchScope.Start + Dispose&#39; | 59.83 ns | 0.268 ns | 0.251 ns | 0.065 ns | 59.53 ns | 59.62 ns | 59.79 ns | 59.99 ns | 60.41 ns | 16,715,396.2 |       7.468 ns |      15.00 | No       |     463 B |          - | 0.0013 |      40 B |
