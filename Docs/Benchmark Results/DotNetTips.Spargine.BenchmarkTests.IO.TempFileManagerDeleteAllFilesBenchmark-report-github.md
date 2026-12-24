```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method         | FileCount | Mean             | Error          | StdDev         | StdErr       | Min              | Q1               | Median           | Q3               | Max              | Op/s    | Iterations | Baseline | Exceptions | Code Size | Allocated |
|--------------- |---------- |-----------------:|---------------:|---------------:|-------------:|-----------------:|-----------------:|-----------------:|-----------------:|-----------------:|--------:|-----------:|--------- |-----------:|----------:|----------:|
| DeleteAllFiles | 10        |   1,867,434.8 ns |    56,340.6 ns |   158,909.6 ns |  16,567.5 ns |   1,602,950.0 ns |   1,748,525.0 ns |   1,834,500.0 ns |   1,947,200.0 ns |   2,412,250.0 ns | 535.494 |      92.00 | No       |          - |   9,234 B |   8.81 KB |
| DeleteAllFiles | 100       |  14,388,231.0 ns |   286,081.8 ns |   340,560.1 ns |  74,316.3 ns |  13,969,250.0 ns |  14,135,350.0 ns |  14,278,450.0 ns |  14,548,550.0 ns |  15,176,150.0 ns |  69.501 |      21.00 | No       |          - |        NA |  10.95 KB |
| DeleteAllFiles | 1000      | 146,351,903.2 ns | 2,878,222.7 ns | 4,395,350.5 ns | 789,428.2 ns | 139,571,200.0 ns | 142,872,700.0 ns | 146,488,000.0 ns | 148,612,600.0 ns | 155,280,300.0 ns |   6.833 |      31.00 | No       |          - |        NA |  32.02 KB |
