```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method        | Mean           | Error       | StdDev      | StdErr     | Min            | Q1             | Median         | Q3             | Max            | Op/s  | Iterations | Baseline | Exceptions | Completed Work Items | Lock Contentions | Code Size | Allocated |
|-------------- |---------------:|------------:|------------:|-----------:|---------------:|---------------:|---------------:|---------------:|---------------:|------:|-----------:|--------- |-----------:|---------------------:|-----------------:|----------:|----------:|
| **CopyFile**      | **1,120,080.2 ns** | **22,438.2 ns** | **51,555.4 ns** | **6,495.4 ns** | **1,004,950.0 ns** | **1,090,100.0 ns** | **1,124,250.0 ns** | **1,150,350.0 ns** | **1,254,050.0 ns** | **892.8** |      **63.00** | **No**       |          **-** |                    **-** |                **-** |        **NA** |  **81.35 KB** |
| **CopyFileAsync** | **1,259,115.2 ns** | **26,753.0 ns** | **75,457.3 ns** | **7,867.0 ns** | **1,098,650.0 ns** | **1,201,100.0 ns** | **1,256,350.0 ns** | **1,309,275.0 ns** | **1,464,050.0 ns** | **794.2** |      **92.00** | **No**       |          **-** |               **3.0000** |                **-** |     **296 B** |  **83.02 KB** |
