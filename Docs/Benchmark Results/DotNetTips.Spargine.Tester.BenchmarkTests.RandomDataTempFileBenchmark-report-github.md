```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-PGDFHO : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=384  UnrollFactor=1  Categories=Collections,IO  

```
| Method           | Count | Mean         | Error       | StdDev       | StdErr      | Median       | Min          | Q1           | Q3           | Max          | Op/s    | Iterations | Baseline | Exceptions |
|----------------- |------ |-------------:|------------:|-------------:|------------:|-------------:|-------------:|-------------:|-------------:|-------------:|--------:|-----------:|--------- |-----------:|
| GenerateTempFile | 64    | 322,159.6 ns |  6,253.4 ns |   9,549.7 ns |  1,715.2 ns | 322,494.1 ns | 306,577.0 ns | 314,187.9 ns | 327,865.1 ns | 349,927.5 ns | 3,104.1 |      31.00 | No       |          - |
| GenerateTempFile | 128   | 313,672.0 ns |  6,255.6 ns |   7,204.0 ns |  1,610.9 ns | 313,334.4 ns | 302,904.4 ns | 308,627.9 ns | 318,281.4 ns | 329,160.7 ns | 3,188.0 |      20.00 | No       |          - |
| GenerateTempFile | 256   | 363,183.0 ns | 18,360.2 ns |  52,678.9 ns |  5,404.7 ns | 345,187.5 ns | 302,807.8 ns | 321,539.5 ns | 387,032.0 ns | 506,560.2 ns | 2,753.4 |      95.00 | No       |          - |
| GenerateTempFile | 512   | 335,011.2 ns |  8,273.1 ns |  23,198.8 ns |  2,431.9 ns | 331,580.1 ns | 301,696.0 ns | 318,111.5 ns | 346,729.2 ns | 409,142.6 ns | 2,985.0 |      91.00 | No       |          - |
| GenerateTempFile | 1024  | 397,959.7 ns | 20,134.5 ns |  56,789.8 ns |  5,920.7 ns | 374,999.5 ns | 327,365.4 ns | 357,548.1 ns | 434,262.2 ns | 558,121.1 ns | 2,512.8 |      92.00 | No       |          - |
| GenerateTempFile | 2048  | 457,552.5 ns | 37,939.5 ns | 111,865.6 ns | 11,186.6 ns | 411,858.6 ns | 339,733.1 ns | 364,493.1 ns | 539,552.9 ns | 767,376.6 ns | 2,185.5 |     100.00 | No       |          - |
| GenerateTempFile | 4096  | 370,325.3 ns | 10,831.3 ns |  30,372.0 ns |  3,183.9 ns | 359,298.7 ns | 332,837.0 ns | 348,895.4 ns | 383,616.8 ns | 464,343.2 ns | 2,700.3 |      91.00 | No       |          - |
| GenerateTempFile | 8192  | 383,475.3 ns | 14,924.7 ns |  42,580.9 ns |  4,391.9 ns | 366,958.6 ns | 336,694.4 ns | 350,743.8 ns | 408,827.3 ns | 509,767.1 ns | 2,607.7 |      94.00 | No       |          - |
