# DotNetTips.Spargine.Benchmarking v2027.10.1.1 for .NET 10
![Spargine 10 banner](https://raw.githubusercontent.com/RealDotNetDave/dotNetTips.Spargine.10/master/Docs/Graphics/SPARGINE-10-BANNER-BACKGROUND-100.png)
Open-source .NET assembly from dotNetTips.com and David (dotNetDave) McCarter for benchmarking code using BenchmarkDotNet. 
This repository is for the dotNetTips.Spargine code for .NET 10. Please support this project by [**clicking here**]("https://github.com/sponsors/RealDotNetDave).
[**Click here**](https://dotnettips.wordpress.com/spargine/) to visit the Spargine page on **dotNetTips.com**. Much of this code is also documented on
[**dotNetTips.com**](https://dotnettips.wordpress.com/category/open-source/spargine/).

# NuGet
All of the Spargine assemblies listed below can be found on NuGet by
[**clicking here**](https://www.nuget.org/profiles/davidmccarter)

* **Benchmark**: Abstract base class that provides common BenchmarkDotNet setup, cleanup, logging, fixture, async-enumeration, and temporary-directory helpers.
* **BenchmarkCounts**: Provides reusable tiny, small, large, boundary, memory, collection-memory, and large-object-heap benchmark count sequences.
* **BenchmarkHelper**: Provides utilities for discovering benchmark types, expanding generic benchmarks, and running BenchmarkDotNet benchmarks with command-line configuration and profiler support.
* **BoundaryCollectionBenchmark**: Base class for collection benchmarks using element counts immediately below, at, and above selected powers of two.
* **BoundaryCountBenchmark**: Base class for count benchmarks using element counts immediately below, at, and above selected powers of two.
* **Categories**: Provides standard BenchmarkDotNet category names for classifying benchmark workloads.
* **CollectionBenchmark**: Abstract base class for collection benchmarks that preloads coordinate and person fixtures and provides collection insertion helpers.
* **LargeCollectionBenchmark**: Base class for collection benchmarks using counts of 64, 128, 256, 512, 1024, 2048, 4096, and 8192 elements.
* **LargeCountBenchmark**: Base class for count benchmarks using counts of 64, 128, 256, 512, 1024, 2048, 4096, and 8192 elements.
* **LargeObjectHeapCollectionBenchmark**: Base class for collection benchmarks that exercise data sizes near and above the large-object-heap threshold.
* **LargeObjectHeapCountBenchmark**: Generic base class for count benchmarks that exercise array lengths near and above the large-object-heap threshold.
* **MemoryCollectionBenchmark**: Base class for collection benchmarks using memory-oriented element counts.
* **MemoryCountBenchmark**: Base class for count benchmarks using caller-supplied memory-oriented element counts.
* **ReturnValueColumn**: Adds a BenchmarkDotNet custom column that attempts to display the benchmark workload return value.
* **ReturnValueColumnConfig**: BenchmarkDotNet configuration that registers `ReturnValueColumn` for custom benchmark output.
* **SmallCollectionBenchmark**: Base class for collection benchmarks using counts of 16, 32, 64, 128, 256, 512, 1024, and 2048 elements.
* **SmallCountBenchmark**: Base class for count benchmarks using counts of 16, 32, 64, 128, 256, 512, 1024, and 2048 elements.
* **TinyCollectionBenchmark**: Base class for collection benchmarks using counts of 2, 4, 8, 16, 32, 64, 128, and 256 elements.
* **TinyCountBenchmark**: Base class for count benchmarks using counts of 2, 4, 8, 16, 32, 64, 128, and 256 elements.
## Benchmark fixture helpers

- `DataSeed` defaults to `null`. Set it during setup to reproduce byte/string fixtures with the same arguments on the same runtime, independently of helper call order. It applies to `GetByteArray`, `GetByteArrayByLength`, `GetStringArray`, and the copy helpers, not person or other scalar fixtures. Seeded data is not suitable for cryptographic use, and runtime upgrades may change the generated sequence.
- `GetByteArrayByLength(byteCount)` accepts an exact nonnegative byte count, including zero. The existing `GetByteArray(count)` continues to require at least one **byte**; older KB documentation was incorrect.
- `CopyByteArrayTo(destination)` and `CopyStringArrayTo(destination, wordMinLength, wordMaxLength)` fill the entire destination span from a private, pristine fixture. Changing an array returned by a getter does not contaminate that fixture. Empty destination spans are supported. String bounds are normalized in the same way as `GetStringArray`; the maximum is inclusive.
- Cached getters return the same mutable array for repeated equivalent requests. Private byte snapshots double retained byte-array storage; string snapshots add an array of references but do not duplicate string contents.
- `ClearDataCaches()` releases the cached source and working arrays without forcing GC or changing the seed. Existing array references remain valid. Changing `DataSeed` also clears these caches; assigning the same seed does not.

Generate fixtures during setup and save them in fields. Restore mutable working buffers outside measured code unless copying itself is the intended workload. Cache clearing and seed changes are setup/cleanup operations, not concurrent reconfiguration APIs. No automatic iteration hooks are installed by the base class; benchmarks that mutate state must explicitly choose appropriate reset boundaries.

## Asynchronous lifecycle and streams

BenchmarkDotNet now calls `GlobalSetupAsync()` and `GlobalCleanupAsync()`. Their default hooks call the synchronous `Setup()` and `Cleanup()` exactly once, preserving existing overrides.

- For synchronous initialization, continue overriding `Setup()` and call `base.Setup()` first.
- For asynchronous initialization, override `SetupAsync()`, await `base.SetupAsync()`, and then await custom initialization. Do not also call `Setup()` or add another `[GlobalSetup]` method.
- For asynchronous cleanup, override `CleanupAsync()` and await `base.CleanupAsync()`. The default now calls `Cleanup()`; overrides that previously called both base async cleanup and synchronous cleanup must remove the duplicate call.
- Manual `GlobalSetup()` and `GlobalCleanup()` entry points remain synchronous and do not run async overrides. Manual callers that need async behavior must await the corresponding async entry points.
- `ConsumeAsyncEnumerableAsync(source, cancellationToken)` consumes every element and awaits enumerator disposal. It forwards cancellation to the source and checks between elements. A pending move still requires the source to cooperate with cancellation. Enumeration and consumption are measured when this helper is called inside a benchmark.

## Temporary directories

`CreateTemporaryDirectory()` creates a unique directory only when explicitly called. The instance tracks its original path, and both global cleanup entry points recursively delete tracked directories and their contents after the cleanup hook. Cleanup is attempted even when the hook fails; already-deleted directories are accepted, and other deletion errors propagate. Failed paths remain tracked for a later cleanup attempt.

Use these directories only for disposable benchmark data. Do not move them or place data that must survive cleanup inside them. No arbitrary external path can be registered for deletion. Manually created benchmark instances must invoke a global cleanup entry point; calling only `Cleanup()` or `CleanupAsync()` does not perform tracked-directory cleanup.

## Unit tests
**Unit test coverage: 46.3%**

The standalone `Source/Unit Tests/DotNetTips.Spargine.10.Benchmarking.Tests` MSTest project contains fixture, lifecycle, async-stream, and directory-ownership regression tests. Its library reference is supplied by a project-local `Directory.Build.targets`, leaving the project file unchanged. Run it with `dotnet test` using the project path; it is not included in the open benchmarking solution.

# Benchmark Tests
## TaskTracker threading benchmarks

The public `DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark` derives from the Spargine `Benchmark` base and remains unsealed for BenchmarkDotNet's generated runner. It covers:

- Fresh pending-task registration, with and without an exception callback.
- Duplicate pending-task registration, explicitly labeled as a separate case.
- Successful pending-task removal by task reference and by ULID.
- Waiting for a pending task signaled inline, an empty tracker, and a zero-timeout pending task.

From the repository root, run only these eight cases with `dotnet run --project Source/Benchmarking/dotNetTips.Spargine.Core.BenchmarkTests/DotNetTips.Spargine.Core.BenchmarkTests.csproj -c Release -- --task-tracker`. The Core runner also discovers this class during its default all-benchmark run; the Extensions runner remains independent.

Iteration setup creates fresh pending task sources and registrations outside measurement. Each iteration uses one invocation and an unroll factor of one so registration and removal do not silently become duplicate or no-op operations. Cleanup completes the sources before disposing the trackers, releasing retained continuations even after unregistering a task.

The active completion wait uses an infinite timeout and includes inline task signaling and completion continuations; it does not measure sleeps, elapsed delays, timer scheduling, or task creation/registration. The callback-registration case measures attaching the callback, not exception forwarding. Single-invocation results can be noisy for these short operations; review BenchmarkDotNet diagnostics before interpreting measurements.

[**click here**](https://github.com/RealDotNetDave/dotNetTips.Spargine.8/tree/master/docs/Benchmark%20Results)
 to view current benchmark results for this project.
# Your Support Is Appreciated!
Do you have code you would like to submit to these repositories? Submit a pull request or submit an issue. I promise to take a look and include it if I like it! **I might just send you some cool geeky swag that includes one of my books (as supplies last).** You can also support this via 
[**GitHub Sponsors:**](https://github.com/sponsors/RealDotNetDave)
