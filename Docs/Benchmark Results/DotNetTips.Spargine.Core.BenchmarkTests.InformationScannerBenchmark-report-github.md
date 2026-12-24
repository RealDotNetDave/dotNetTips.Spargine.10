```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=Reflection  

```
| Method                 | Mean           | Error       | StdDev      | StdErr     | Min            | Q1             | Median         | Q3             | Max            | Op/s  | Iterations | Baseline | Exceptions | Gen0    | Allocated |
|----------------------- |---------------:|------------:|------------:|-----------:|---------------:|---------------:|---------------:|---------------:|---------------:|------:|-----------:|--------- |-----------:|--------:|----------:|
| GetInformationMetadata | 3,924,653.1 ns | 18,652.4 ns | 17,447.4 ns | 4,504.9 ns | 3,895,181.2 ns | 3,913,828.9 ns | 3,925,314.1 ns | 3,935,833.6 ns | 3,954,215.6 ns | 254.8 |      15.00 | No       |          - | 39.0625 |   1.38 MB |
