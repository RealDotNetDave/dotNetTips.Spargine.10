```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=Reflection  

```
| Method                 | Mean           | Error       | StdDev      | StdErr     | Min            | Q1             | Median         | Q3             | Max            | Op/s  | CI99.9% Margin | Iterations | Baseline | Exceptions | Gen0    | Allocated |
|----------------------- |---------------:|------------:|------------:|-----------:|---------------:|---------------:|---------------:|---------------:|---------------:|------:|---------------:|-----------:|--------- |-----------:|--------:|----------:|
| GetInformationMetadata | 3,924,128.3 ns | 21,456.2 ns | 20,070.2 ns | 5,182.1 ns | 3,888,912.5 ns | 3,910,564.8 ns | 3,925,817.2 ns | 3,943,398.4 ns | 3,951,082.8 ns | 254.8 |    -2,583.5 ns |      15.00 | No       |          - | 46.8750 |    1.4 MB |
