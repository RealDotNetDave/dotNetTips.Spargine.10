```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7940/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=Strings  

```
| Method                                      | Length | Mean     | Error   | StdDev  | StdErr  | Min      | Q1       | Median   | Q3       | Max      | Op/s        | CI99.9% Margin | Iterations | Ratio | Baseline | Gen0   | Exceptions | Code Size | Allocated | Alloc Ratio |
|-------------------------------------------- |------- |---------:|--------:|--------:|--------:|---------:|---------:|---------:|---------:|---------:|------------:|---------------:|-----------:|------:|--------- |-------:|-----------:|----------:|----------:|------------:|
| &#39;GenerateWord: MIN AND MAX CHAR (baseline)&#39; | 10     | 126.4 ns | 0.39 ns | 0.36 ns | 0.09 ns | 125.9 ns | 126.1 ns | 126.4 ns | 126.7 ns | 127.0 ns | 7,911,101.1 |       7.453 ns |      15.00 |  1.00 | Yes      | 0.0014 |          - |   1,189 B |      48 B |        1.00 |
|                                             |        |          |         |         |         |          |          |          |          |          |             |                |            |       |          |        |            |           |           |             |
| &#39;GenerateWord: MIN AND MAX CHAR (baseline)&#39; | 50     | 299.0 ns | 1.36 ns | 1.21 ns | 0.32 ns | 297.4 ns | 298.0 ns | 299.0 ns | 300.2 ns | 300.5 ns | 3,344,094.0 |       6.839 ns |      14.00 |  1.00 | Yes      | 0.0038 |          - |   1,189 B |     128 B |        1.00 |
|                                             |        |          |         |         |         |          |          |          |          |          |             |                |            |       |          |        |            |           |           |             |
| &#39;GenerateWord: MIN AND MAX CHAR (baseline)&#39; | 100    | 499.0 ns | 2.74 ns | 2.57 ns | 0.66 ns | 495.8 ns | 497.0 ns | 498.1 ns | 500.7 ns | 503.3 ns | 2,004,137.9 |       7.169 ns |      15.00 |  1.00 | Yes      | 0.0048 |          - |   1,001 B |     224 B |        1.00 |
