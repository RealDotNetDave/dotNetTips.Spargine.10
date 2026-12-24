```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=IO  

```
| Method        | Mean            | Error          | StdDev         | StdErr       | Min             | Q1              | Median          | Q3              | Max             | Op/s  | Iterations | Baseline | Code Size | Exceptions | Allocated |
|-------------- |----------------:|---------------:|---------------:|-------------:|----------------:|----------------:|----------------:|----------------:|----------------:|------:|-----------:|--------- |----------:|-----------:|----------:|
| CopyDirectory | 83,753,570.9 ns | 1,673,225.8 ns | 4,552,134.6 ns | 490,869.3 ns | 78,015,416.7 ns | 79,777,570.8 ns | 83,076,766.7 ns | 86,861,866.7 ns | 95,622,150.0 ns | 11.94 |      86.00 | No       |  14,799 B |          - | 370.05 KB |
