```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7940/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method   | Mean         | Error       | StdDev       | StdErr      | Median       | Min          | Q1           | Q3           | Max            | Op/s    | CI99.9% Margin | Iterations | Baseline | Code Size | Exceptions | Allocated |
|--------- |-------------:|------------:|-------------:|------------:|-------------:|-------------:|-------------:|-------------:|---------------:|--------:|---------------:|-----------:|--------- |----------:|-----------:|----------:|
| MoveFile | 954,532.4 ns | 53,702.1 ns | 150,586.5 ns | 15,785.8 ns | 892,550.0 ns | 814,250.0 ns | 866,100.0 ns | 966,400.0 ns | 1,485,150.0 ns | 1,047.6 |    -7,847.4 ns |      91.00 | No       |     580 B |          - |     696 B |
