```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  

```
| Method                              | Mean           | Error       | StdDev      | StdErr     | Min            | Q1             | Median         | Q3             | Max            | Op/s  | Iterations | Baseline | Exceptions | Gen0    | Gen1    | Gen2    | Allocated |
|------------------------------------ |---------------:|------------:|------------:|-----------:|---------------:|---------------:|---------------:|---------------:|---------------:|------:|-----------:|--------- |-----------:|--------:|--------:|--------:|----------:|
| GenerateMarkdownDocumentForAssembly | 4,971,637.4 ns | 40,831.9 ns | 34,096.5 ns | 9,456.7 ns | 4,927,315.6 ns | 4,953,454.7 ns | 4,965,767.2 ns | 4,986,696.9 ns | 5,052,868.8 ns | 201.1 |      13.00 | No       |          - | 93.7500 | 15.6250 | 15.6250 |   2.91 MB |
