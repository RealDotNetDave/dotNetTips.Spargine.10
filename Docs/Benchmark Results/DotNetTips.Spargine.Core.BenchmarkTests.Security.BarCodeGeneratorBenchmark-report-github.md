```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PSYKRA : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  

```
| Method              | Mean       | Error    | StdDev   | StdErr  | Min        | Q1         | Median     | Q3         | Max        | Op/s      | CI99.9% Margin | Iterations | Return Value                                                                                           | Baseline | Exceptions | Gen0   | Allocated |
|-------------------- |-----------:|---------:|---------:|--------:|-----------:|-----------:|-----------:|-----------:|-----------:|----------:|---------------:|-----------:|------------------------------------------------------------------------------------------------------- |--------- |-----------:|-------:|----------:|
| **BuildHmacBarcode**    | **2,318.0 ns** |  **7.30 ns** |  **6.47 ns** | **1.73 ns** | **2,309.4 ns** | **2,313.2 ns** | **2,316.0 ns** | **2,323.6 ns** | **2,330.8 ns** | **431,411.2** |       **6.135 ns** |      **14.00** | **v=1|tid=TICKET-123456|pid=PERF-123456|e=1797114641|iss=dotNetTips|alg=H256|kid=k1|sig=S062FNV2PF846K9C** | **No**       |          **-** | **0.0381** |   **1.19 KB** |
| **ValidateHmacBarcode** | **3,156.0 ns** | **15.76 ns** | **13.97 ns** | **3.73 ns** | **3,139.7 ns** | **3,145.3 ns** | **3,149.2 ns** | **3,168.2 ns** | **3,179.8 ns** | **316,851.9** |       **5.134 ns** |      **14.00** | **True**                                                                                                   | **No**       |          **-** | **0.0801** |    **2.5 KB** |
