```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PGDFHO : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=384  UnrollFactor=1  

```
| Method                                             | Categories          | Mean         | Error       | StdDev      | StdErr     | Median       | Min          | Q1           | Q3           | Max          | Op/s    | Iterations | Baseline | Code Size | Exceptions |
|--------------------------------------------------- |-------------------- |-------------:|------------:|------------:|-----------:|-------------:|-------------:|-------------:|-------------:|-------------:|--------:|-----------:|--------- |----------:|-----------:|
| **&#39;SaveAsJsonToFile: empty method name (random key)&#39;** | **SaveAsJsonToFile,IO** | **378,111.9 ns** | **11,853.9 ns** | **33,043.8 ns** | **3,483.1 ns** | **366,538.8 ns** | **342,543.1 ns** | **354,857.1 ns** | **392,186.3 ns** | **485,427.7 ns** | **2,644.7** |      **90.00** | **No**       |  **10,043 B** |          **-** |
| **&#39;SaveAsJsonToFile: with method name&#39;**               | **SaveAsJsonToFile,IO** | **385,154.5 ns** | **24,132.5 ns** | **68,066.1 ns** | **7,096.4 ns** | **376,225.1 ns** | **300,503.1 ns** | **329,436.0 ns** | **419,978.5 ns** | **565,566.4 ns** | **2,596.4** |      **92.00** | **No**       |  **18,019 B** |          **-** |
| **&#39;SaveToFile&lt;T&gt;(IEnumerable&lt;T&gt;): 100 items&#39;**         | **SaveToFile,IO**       | **287,136.7 ns** |  **5,139.3 ns** | **12,012.8 ns** | **1,490.0 ns** | **282,899.1 ns** | **270,121.7 ns** | **278,708.7 ns** | **291,270.4 ns** | **322,011.1 ns** | **3,482.7** |      **65.00** | **No**       |  **11,461 B** |          **-** |
