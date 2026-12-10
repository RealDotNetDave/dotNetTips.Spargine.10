```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7940/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method     | FileCount | Mean         | Error       | StdDev      | StdErr     | Min          | Q1           | Median       | Q3           | Max          | Op/s    | CI99.9% Margin | Iterations | Baseline | Code Size | Exceptions | Allocated |
|----------- |---------- |-------------:|------------:|------------:|-----------:|-------------:|-------------:|-------------:|-------------:|-------------:|--------:|---------------:|-----------:|--------- |----------:|-----------:|----------:|
| DeleteFile | 10        | 359,277.0 ns | 15,150.6 ns | 41,982.4 ns | 4,450.1 ns | 278,950.0 ns | 327,050.0 ns | 355,950.0 ns | 381,750.0 ns | 475,650.0 ns | 2,783.4 |    -2,180.6 ns |      89.00 | No       |     170 B |          - |         - |
| DeleteFile | 100       | 317,788.7 ns | 10,646.3 ns | 30,201.9 ns | 3,131.8 ns | 252,550.0 ns | 298,550.0 ns | 312,350.0 ns | 325,350.0 ns | 401,250.0 ns | 3,146.7 |    -1,519.4 ns |      93.00 | No       |        NA |          - |         - |
| DeleteFile | 1000      | 322,575.8 ns |  9,745.9 ns | 27,005.9 ns | 2,862.6 ns | 236,150.0 ns | 307,550.0 ns | 316,250.0 ns | 335,750.0 ns | 392,750.0 ns | 3,100.0 |    -1,386.8 ns |      89.00 | No       |        NA |          - |         - |
