```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i5-10400 CPU 2.90GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  Job-JZFTPE : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3

EvaluateOverhead=True  Runtime=.NET 10.0  Server=True  
InvocationCount=1  UnrollFactor=1  Categories=IO  

```
| Method    | Mean             | Error          | StdDev         | StdErr         | Min              | Q1               | Median           | Q3               | Max              | Op/s  | Iterations | Baseline | Code Size | Exceptions | Allocated |
|---------- |-----------------:|---------------:|---------------:|---------------:|-----------------:|-----------------:|-----------------:|-----------------:|-----------------:|------:|-----------:|--------- |----------:|-----------:|----------:|
| MoveFiles | 192,083,082.4 ns | 3,841,184.5 ns | 6,202,797.5 ns | 1,063,771.0 ns | 181,559,050.0 ns | 187,320,975.0 ns | 190,374,900.0 ns | 196,248,325.0 ns | 207,773,150.0 ns | 5.206 |      34.00 | No       |   4,137 B |          - | 224.09 KB |
