```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7940/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method                   | Mean           | Error       | StdDev      | StdErr     | Min          | Q1             | Median         | Q3             | Max            | Op/s  | CI99.9% Margin | Iterations | Baseline | Exceptions | Code Size | Allocated |
|------------------------- |---------------:|------------:|------------:|-----------:|-------------:|---------------:|---------------:|---------------:|---------------:|------:|---------------:|-----------:|--------- |-----------:|----------:|----------:|
| DownloadFileFromWebAsync | 1,110,707.0 ns | 31,781.0 ns | 86,462.7 ns | 9,323.5 ns | 952,150.0 ns | 1,053,750.0 ns | 1,101,800.0 ns | 1,151,000.0 ns | 1,412,450.0 ns | 900.3 |    -4,618.8 ns |      86.00 | No       |          - |     230 B |  89.93 KB |
