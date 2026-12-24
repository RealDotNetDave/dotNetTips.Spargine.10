```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method     | FileCount | Mean         | Error       | StdDev      | StdErr     | Min          | Q1           | Median       | Q3           | Max          | Op/s    | Iterations | Baseline | Exceptions | Allocated |
|----------- |---------- |-------------:|------------:|------------:|-----------:|-------------:|-------------:|-------------:|-------------:|-------------:|--------:|-----------:|--------- |-----------:|----------:|
| DeleteFile | 10        | 425,390.4 ns | 25,986.7 ns | 74,141.5 ns | 7,647.1 ns | 267,550.0 ns | 379,700.0 ns | 416,850.0 ns | 466,675.0 ns | 617,950.0 ns | 2,350.8 |      94.00 | No       |          - |         - |
| DeleteFile | 100       | 316,192.5 ns | 10,813.1 ns | 29,600.7 ns | 3,173.5 ns | 238,050.0 ns | 298,400.0 ns | 310,350.0 ns | 331,750.0 ns | 396,950.0 ns | 3,162.6 |      87.00 | No       |          - |         - |
| DeleteFile | 1000      | 388,553.8 ns | 24,996.2 ns | 70,909.9 ns | 7,353.0 ns | 258,000.0 ns | 332,600.0 ns | 380,400.0 ns | 430,300.0 ns | 552,700.0 ns | 2,573.6 |      93.00 | No       |          - |         - |
