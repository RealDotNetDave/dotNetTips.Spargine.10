```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method                    | Mean                | Error              | StdDev              | StdErr             | Min                | Q1                  | Median              | Q3                  | Max                 | Op/s   | Iterations | Baseline | Gen0      | Exceptions | Code Size | Allocated |
|-------------------------- |--------------------:|-------------------:|--------------------:|-------------------:|-------------------:|--------------------:|--------------------:|--------------------:|--------------------:|-------:|-----------:|--------- |----------:|-----------:|----------:|----------:|
| MoveFilesWithOriginalPath | 23,153,721,563.0 ns | 4,654,880,191.2 ns | 13,725,020,264.9 ns | 1,372,502,026.5 ns | 3,438,065,450.0 ns | 11,249,959,450.0 ns | 20,704,234,750.0 ns | 33,471,620,500.0 ns | 52,856,423,150.0 ns | 0.0432 |      100.0 | No       | 1000.0000 |          - |  11,810 B | 124.94 MB |
