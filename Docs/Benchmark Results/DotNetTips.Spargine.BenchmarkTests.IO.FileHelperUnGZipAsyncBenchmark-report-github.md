```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7940/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method      | Mean           | Error       | StdDev      | StdErr     | Min            | Q1             | Median         | Q3             | Max            | Op/s  | CI99.9% Margin | Iterations | Baseline | Exceptions | Completed Work Items | Lock Contentions | Code Size | Allocated |
|------------ |---------------:|------------:|------------:|-----------:|---------------:|---------------:|---------------:|---------------:|---------------:|------:|---------------:|-----------:|--------- |-----------:|---------------------:|-----------------:|----------:|----------:|
| UnGZipAsync | 1,340,860.5 ns | 29,108.0 ns | 79,190.5 ns | 8,539.3 ns | 1,133,950.0 ns | 1,278,925.0 ns | 1,337,300.0 ns | 1,386,050.0 ns | 1,602,350.0 ns | 745.8 |    -4,226.7 ns |      86.00 | No       |          - |               3.0000 |                - |     224 B |  83.63 KB |
