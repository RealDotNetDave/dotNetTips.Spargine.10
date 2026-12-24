```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
Categories=Serialization  

```
| Method             | Mean     | Error    | StdDev   | StdErr   | Min      | Q1       | Median   | Q3       | Max      | Op/s         | Iterations | Baseline | Gen0   | Exceptions | Code Size | Gen1   | Gen2   | Allocated |
|------------------- |---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|-------------:|-----------:|--------- |-------:|-----------:|----------:|-------:|-------:|----------:|
| **FromMessagePack**    | **96.05 ns** | **0.258 ns** | **0.229 ns** | **0.061 ns** | **95.63 ns** | **95.93 ns** | **96.03 ns** | **96.14 ns** | **96.45 ns** | **10,411,100.3** |      **14.00** | **No**       | **0.0025** |          **-** |   **5,559 B** | **0.0001** | **0.0001** |         **-** |
| **ToMessagePackBytes** | **58.78 ns** | **0.285 ns** | **0.253 ns** | **0.068 ns** | **58.48 ns** | **58.60 ns** | **58.73 ns** | **58.93 ns** | **59.43 ns** | **17,011,158.1** |      **14.00** | **No**       | **0.0013** |          **-** |   **5,014 B** |      **-** |      **-** |      **40 B** |
