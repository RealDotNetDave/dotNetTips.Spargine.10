```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7940/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method         | FileCount | Mean             | Error          | StdDev         | StdErr       | Median           | Min              | Q1               | Q3               | Max              | Op/s    | CI99.9% Margin | Iterations | Baseline | Code Size | Exceptions | Allocated |
|--------------- |---------- |-----------------:|---------------:|---------------:|-------------:|-----------------:|-----------------:|-----------------:|-----------------:|-----------------:|--------:|---------------:|-----------:|--------- |----------:|-----------:|----------:|
| DeleteAllFiles | 10        |   1,852,570.2 ns |    85,750.3 ns |   237,613.8 ns |  25,187.0 ns |   1,760,350.0 ns |   1,636,150.0 ns |   1,708,750.0 ns |   1,888,550.0 ns |   2,528,450.0 ns | 539.791 |   -12,549.0 ns |      89.00 | No       |   9,225 B |          - |   8.84 KB |
| DeleteAllFiles | 100       |  13,815,947.2 ns |   259,346.0 ns |   433,308.9 ns |  72,218.2 ns |  13,712,400.0 ns |  13,144,100.0 ns |  13,532,300.0 ns |  14,044,675.0 ns |  14,970,500.0 ns |  72.380 |   -36,091.1 ns |      36.00 | No       |        NA |          - |  10.95 KB |
| DeleteAllFiles | 1000      | 139,464,860.0 ns | 2,705,182.0 ns | 2,530,428.9 ns | 653,353.9 ns | 139,355,300.0 ns | 134,488,000.0 ns | 138,233,000.0 ns | 141,475,400.0 ns | 143,567,200.0 ns |   7.170 |  -326,669.5 ns |      15.00 | No       |        NA |          - |  32.02 KB |
