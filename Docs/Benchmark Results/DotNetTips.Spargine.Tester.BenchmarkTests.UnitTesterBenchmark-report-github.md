```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=MeasureAction  

```
| Method                             | Mean     | Error    | StdDev   | StdErr   | Min      | Q1       | Median   | Q3       | Max      | Op/s         | Iterations | Baseline | Exceptions | Code Size | Allocated |
|----------------------------------- |---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|-------------:|-----------:|--------- |-----------:|----------:|----------:|
| **&#39;MeasureAction: printResult=false&#39;** | **31.70 ns** | **0.136 ns** | **0.127 ns** | **0.033 ns** | **31.54 ns** | **31.60 ns** | **31.68 ns** | **31.79 ns** | **31.94 ns** | **31,546,040.7** |      **15.00** | **No**       |          **-** |     **349 B** |         **-** |
| **&#39;MeasureAction: printResult=true&#39;**  | **31.60 ns** | **0.250 ns** | **0.234 ns** | **0.060 ns** | **31.24 ns** | **31.44 ns** | **31.54 ns** | **31.78 ns** | **32.04 ns** | **31,645,831.4** |      **15.00** | **No**       |          **-** |     **349 B** |         **-** |
