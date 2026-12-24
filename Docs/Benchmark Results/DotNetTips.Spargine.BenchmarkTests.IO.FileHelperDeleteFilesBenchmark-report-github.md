```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method      | Mean            | Error          | StdDev         | StdErr       | Median          | Min             | Q1              | Q3              | Max             | Op/s  | Iterations | Baseline | Exceptions | Code Size | Allocated |
|------------ |----------------:|---------------:|---------------:|-------------:|----------------:|----------------:|----------------:|----------------:|----------------:|------:|-----------:|--------- |-----------:|----------:|----------:|
| DeleteFiles | 46,414,658.5 ns | 1,922,612.1 ns | 5,485,321.0 ns | 565,767.7 ns | 44,838,700.0 ns | 39,142,150.0 ns | 42,272,925.0 ns | 48,911,200.0 ns | 62,446,750.0 ns | 21.54 |      94.00 | No       |          - |   6,865 B |   4.09 KB |
