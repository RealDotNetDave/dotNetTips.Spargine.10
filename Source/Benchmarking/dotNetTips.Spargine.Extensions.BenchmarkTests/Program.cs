// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 11-13-2021
//
// Last Modified By : David McCarter
// Last Modified On : 09-15-2026
// ***********************************************************************
// <copyright file="Program.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary>Divided into 3 groups to reduce single-run duration.</summary>
// ***********************************************************************
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Reports;

using DotNetTips.Spargine.Benchmarking;

using Perfolizer.Horology;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Class Program.
/// </summary>
internal sealed class Program
{
	/// <summary>
	/// Defines the entry point of the application.
	/// </summary>
	public static void Main()
	{
		var config = DefaultConfig.Instance
			.AddJob(Job.Default.WithRuntime(CoreRuntime.Latest))
			.WithSummaryStyle(SummaryStyle.Default.WithTimeUnit(TimeUnit.Nanosecond));

		config = config.WithOption(ConfigOptions.DisableOptimizationsValidator, true);

		// Run All Tests
		//BenchmarkHelper.RunAllBenchmarks(config);

		// Temp tests
		BenchmarkHelper.RunBenchmarks(config, true,
typeof(ArrayExtensionsFastReplaceSinglePassBenchmark<>),
         typeof(ArrayExtensionsFastReplaceRoundTripBenchmark<>));

		//		BenchmarkHelper.RunBenchmarks(config, true,
		//typeof(ArrayExtensionsCollectionBenchmark),
		//		 typeof(CollectionExtensionsCollectionBenchmark)
		//		);

		// Group 1: ArrayExtensions: 13:30 hours - 1,644 benchmarks.
		//BenchmarkHelper.RunBenchmarks(config, true, filePrefix: "Group1_ArrayExtensions_",
		//	typeof(ArrayExtensionsCollectionBenchmark),
		//	typeof(ArrayExtensionsFastDotProductBenchmark),
		//	typeof(ArrayExtensionsFastAverageBenchmark),
		//	typeof(ArrayExtensionsFastCountBenchmark),
		//	typeof(ArrayExtensionsFastCountDifferencesBenchmark)
		//	);

		// Group 2: ArrayExtensions-D: ??? hours - 1,363 benchmarks. FIRST 11 REVIEWED BY AI.
		//BenchmarkHelper.RunBenchmarks(config, saveResults: true, filePrefix: "Group2_ArrayExtensions-D_",
		// typeof(ArrayExtensionsFastIndexesOfBenchmark),
		//	typeof(ArrayExtensionsFastMinMaxBenchmark),
		//	typeof(ArrayExtensionsFastSumBenchmark),
		//	typeof(ArrayExtensionsFastReplaceBenchmark),
		// typeof(ArrayExtensionsFastReplaceRoundTripBenchmark),
		//  typeof(ArrayExtensionsFastReplaceSinglePassBenchmark),
		//	typeof(ArrayExtensionsSliceBenchmark),
		//	typeof(ArrayExtensionsMutatingCollectionBenchmark),
		//  typeof(ArrayExtensionsProcessingBenchmark),
		//	typeof(AssemblyExtensionsBenchmark),
		//	typeof(CharacterExtensionsBenchmark),
		//	typeof(CollectionExtensionsCollectionBenchmark),
		//	typeof(CollectionExtensionsMutatingCollectionBenchmark),
		//	typeof(ConcurrentBagExtensionsCollectionBenchmark),
		//	typeof(DataContextExtensionsBenchmark),
		//  typeof(DataflowExtensionsBenchmark),
		//	typeof(DataReaderExtensionsBenchmark),
		//	typeof(DataTableExtensionsBenchmark),
		//	typeof(DateTimeExtensionsBenchmark),
		//	typeof(DbContextExtensionsBenchmark),
		//	typeof(DictionaryExtensionsCollectionBenchmark),
		//	typeof(DictionaryExtensionsMutatingCollectionBenchmark),
		//	typeof(DirectoryInfoExtensionsBenchmark)
		//);

		// Group 3: E–H - 10:15 hours, 952 benchmarks
		//BenchmarkHelper.RunBenchmarks(config, true, filePrefix: "Group3_E–H_",
		// typeof(EfCoreModelBuilderExtensionsBenchmark),
		// typeof(EnumExtensionsBenchmark),
		//	typeof(EnumerableExtensionsCollectionBenchmark),
		//	typeof(EnumerableExtensionsConvertingCollectionBenchmark),
		//	typeof(EnumerableExtensionsCountCollectionBenchmark),
		//	typeof(EnumerableExtensionsDistinctCollectionBenchmark),
		//	typeof(EnumerableExtensionsMutatingCollectionBenchmark),
		//	typeof(ExceptionExtensionsBenchmark),
		//	typeof(FileInfoExtensionsBenchmark),
		//	typeof(HashSetExtensionsCollectionBenchmark),
		//	typeof(HttpClientExtensionsBenchmark),
		//	typeof(HttpRequestExtensionsBenchmark),
		//	typeof(HashSetExtensionsMutatingCollectionBenchmark)
		//);

		// Group 4: L–T - 11:30 hours, 1,027 benchmarks
		//BenchmarkHelper.RunBenchmarks(config, saveResults: true, filePrefix: "Group4_L–T_",
		//  typeof(ImmutableArrayExtensionsBenchmark),
		//	typeof(LinqExtensionsBenchmark),
		//	typeof(ListExtensionsAddRemoveCollectionBenchmark),
		//	typeof(ListExtensionsCollectionBenchmark),
		//	typeof(MemoryExtensionsBenchmark),
		//	typeof(MessagePackExtensionsBenchmark),
		//	typeof(NumericExtensionsBenchmark),
		//	typeof(ObjectExtensionsBenchmark),
		//	typeof(OpenTelemetryExtensionsBenchmark),
		//	typeof(ObservableCollectionExtensionsCollectionBenchmark),
		//	typeof(ReadOnlyCollectionExtensionsBenchmark),
		//	typeof(ReadOnlyMemoryExtensionsBenchmark),
		//	typeof(ReadOnlySpanExtensionsBenchmark),
		//	typeof(SortedDictionaryExtensionsBenchmark),
		//	typeof(SortedSetExtensionsBenchmark),
		//	typeof(StreamExtensionsBenchmark),
		//	typeof(StringBuilderExtensionsCounterBenchmark),
		//	typeof(StringExtensionsBenchmark),
		//	typeof(StringExtensionsCounterBenchmark),
		//	typeof(TaskExtensionsBenchmark),
		//	typeof(TypeExtensionsBenchmark)
		//);
	}
}
