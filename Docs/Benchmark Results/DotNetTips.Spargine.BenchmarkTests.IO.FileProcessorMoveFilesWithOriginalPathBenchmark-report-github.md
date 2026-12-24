```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method                    | Mean             | Error          | StdDev          | StdErr         | Min              | Q1               | Median           | Q3               | Max              | Op/s  | Iterations | Baseline | Code Size | Exceptions | Allocated |
|-------------------------- |-----------------:|---------------:|----------------:|---------------:|-----------------:|-----------------:|-----------------:|-----------------:|-----------------:|------:|-----------:|--------- |----------:|-----------:|----------:|
| MoveFilesWithOriginalPath | 270,892,067.7 ns | 6,154,149.0 ns | 17,458,297.7 ns | 1,810,341.1 ns | 239,164,200.0 ns | 257,522,400.0 ns | 268,191,500.0 ns | 281,578,500.0 ns | 318,904,500.0 ns | 3.692 |      93.00 | No       |  11,926 B |          - | 614.95 KB |
