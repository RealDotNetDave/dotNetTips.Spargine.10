```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  

```
| Method                         | Mean            | Error       | StdDev      | StdErr      | Min             | Q1              | Median          | Q3              | Max             | Op/s  | Iterations | Baseline | Exceptions | Allocated |
|------------------------------- |----------------:|------------:|------------:|------------:|----------------:|----------------:|----------------:|----------------:|----------------:|------:|-----------:|--------- |-----------:|----------:|
| GetActiveNetworkInterfaceNames | 26,847,344.6 ns | 70,766.6 ns | 62,732.7 ns | 16,766.0 ns | 26,754,704.7 ns | 26,791,394.5 ns | 26,853,200.0 ns | 26,881,076.6 ns | 26,961,895.3 ns | 37.25 |      14.00 | No       |          - |   53.5 KB |
