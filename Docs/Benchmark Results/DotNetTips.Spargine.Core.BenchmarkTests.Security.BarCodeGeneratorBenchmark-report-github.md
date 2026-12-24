```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  

```
| Method              | Mean       | Error    | StdDev   | StdErr  | Min        | Q1         | Median     | Q3         | Max        | Op/s      | Iterations | Return Value                                                                                           | Baseline | Gen0   | Exceptions | Allocated |
|-------------------- |-----------:|---------:|---------:|--------:|-----------:|-----------:|-----------:|-----------:|-----------:|----------:|-----------:|------------------------------------------------------------------------------------------------------- |--------- |-------:|-----------:|----------:|
| **BuildHmacBarcode**    | **2,322.2 ns** |  **5.69 ns** |  **5.04 ns** | **1.35 ns** | **2,313.9 ns** | **2,319.4 ns** | **2,322.2 ns** | **2,325.0 ns** | **2,330.8 ns** | **430,616.9** |      **14.00** | **v=1|tid=TICKET-123456|pid=PERF-123456|e=1798079762|iss=dotNetTips|alg=H256|kid=k1|sig=HXS3DRWXR3XKXDHD** | **No**       | **0.0381** |          **-** |   **1.19 KB** |
| **ValidateHmacBarcode** | **2,997.4 ns** | **18.97 ns** | **14.81 ns** | **4.27 ns** | **2,974.0 ns** | **2,987.1 ns** | **2,998.2 ns** | **3,006.0 ns** | **3,023.9 ns** | **333,617.6** |      **12.00** | **True**                                                                                                   | **No**       | **0.0801** |          **-** |    **2.5 KB** |
