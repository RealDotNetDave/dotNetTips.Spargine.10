```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method   | Mean           | Error       | StdDev       | StdErr      | Median       | Min          | Q1           | Q3             | Max            | Op/s  | Iterations | Baseline | Exceptions | Code Size | Allocated |
|--------- |---------------:|------------:|-------------:|------------:|-------------:|-------------:|-------------:|---------------:|---------------:|------:|-----------:|--------- |-----------:|----------:|----------:|
| MoveFile | 1,003,576.0 ns | 43,529.2 ns | 125,591.7 ns | 12,818.1 ns | 953,800.0 ns | 827,300.0 ns | 920,125.0 ns | 1,061,125.0 ns | 1,335,100.0 ns | 996.4 |      96.00 | No       |          - |     580 B |     696 B |
