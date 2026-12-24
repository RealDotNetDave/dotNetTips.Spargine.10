```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method      | Mean           | Error       | StdDev      | StdErr     | Min            | Q1             | Median         | Q3             | Max            | Op/s  | Iterations | Baseline | Code Size | Completed Work Items | Lock Contentions | Exceptions | Allocated |
|------------ |---------------:|------------:|------------:|-----------:|---------------:|---------------:|---------------:|---------------:|---------------:|------:|-----------:|--------- |----------:|---------------------:|-----------------:|-----------:|----------:|
| UnGZipAsync | 1,322,344.6 ns | 33,885.4 ns | 95,574.5 ns | 9,964.3 ns | 1,135,150.0 ns | 1,255,700.0 ns | 1,313,200.0 ns | 1,377,175.0 ns | 1,602,350.0 ns | 756.2 |      92.00 | No       |     224 B |               3.0000 |                - |          - |  83.63 KB |
