```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method                   | Mean           | Error       | StdDev       | StdErr      | Median         | Min            | Q1             | Q3             | Max            | Op/s  | Iterations | Baseline | Exceptions | Code Size | Allocated |
|------------------------- |---------------:|------------:|-------------:|------------:|---------------:|---------------:|---------------:|---------------:|---------------:|------:|-----------:|--------- |-----------:|----------:|----------:|
| DownloadFileFromWebAsync | 1,262,223.6 ns | 63,757.5 ns | 174,535.2 ns | 18,712.1 ns | 1,201,450.0 ns | 1,039,550.0 ns | 1,152,300.0 ns | 1,299,400.0 ns | 1,831,650.0 ns | 792.3 |      87.00 | No       |          - |     224 B |  89.66 KB |
