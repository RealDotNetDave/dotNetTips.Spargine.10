```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  

```
| Method                              | Mean           | Error       | StdDev      | StdErr      | Min            | Q1             | Median         | Q3             | Max            | Op/s  | CI99.9% Margin | Iterations | Baseline | Exceptions | Gen0    | Gen1   | Gen2   | Allocated |
|------------------------------------ |---------------:|------------:|------------:|------------:|---------------:|---------------:|---------------:|---------------:|---------------:|------:|---------------:|-----------:|--------- |-----------:|--------:|-------:|-------:|----------:|
| GenerateMarkdownDocumentForAssembly | 2,232,399.4 ns | 44,582.9 ns | 66,729.6 ns | 12,183.1 ns | 2,154,571.1 ns | 2,181,098.0 ns | 2,203,928.1 ns | 2,292,294.5 ns | 2,351,481.2 ns | 447.9 |    -6,076.6 ns |      30.00 | No       |          - | 39.0625 | 7.8125 | 7.8125 |   1.31 MB |
