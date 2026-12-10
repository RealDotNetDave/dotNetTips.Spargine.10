```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7940/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method        | Mean           | Error       | StdDev       | StdErr      | Min            | Q1             | Median         | Q3             | Max            | Op/s  | CI99.9% Margin | Iterations | Baseline | Completed Work Items | Lock Contentions | Exceptions | Code Size | Allocated |
|-------------- |---------------:|------------:|-------------:|------------:|---------------:|---------------:|---------------:|---------------:|---------------:|------:|---------------:|-----------:|--------- |---------------------:|-----------------:|-----------:|----------:|----------:|
| **CopyFile**      | **1,153,836.0 ns** | **42,043.1 ns** | **114,381.2 ns** | **12,334.0 ns** |   **996,400.0 ns** | **1,071,800.0 ns** | **1,125,900.0 ns** | **1,198,975.0 ns** | **1,509,200.0 ns** | **866.7** |    **-6,124.0 ns** |      **86.00** | **No**       |                    **-** |                **-** |          **-** |        **NA** |  **81.35 KB** |
| **CopyFileAsync** | **1,278,669.5 ns** | **38,750.8 ns** | **106,079.8 ns** | **11,372.9 ns** | **1,086,850.0 ns** | **1,210,650.0 ns** | **1,262,350.0 ns** | **1,320,800.0 ns** | **1,603,650.0 ns** | **782.1** |    **-5,643.0 ns** |      **87.00** | **No**       |               **3.0000** |                **-** |          **-** |     **296 B** |  **83.02 KB** |
