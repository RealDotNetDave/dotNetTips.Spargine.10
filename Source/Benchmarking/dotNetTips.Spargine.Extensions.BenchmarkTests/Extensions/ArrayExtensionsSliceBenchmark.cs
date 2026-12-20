// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : Copilot Agent
// Created          : 07-02-2026
//
// Last Modified By : OpenAI Codex
// Last Modified On : 12-19-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsSliceBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary>Benchmark tests for ArrayExtensions FastSlice methods.</summary>
// ***********************************************************************

using System.Runtime.CompilerServices;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnostics.Windows.Configs;
using BenchmarkDotNet.Filters;

using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Tester.Models.RefTypes;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Measures batches of zero-copy views over identical precomputed ranges.
/// Each reported operation includes range lookup, view creation and a non-inlined
/// consumer call. Set SPARGINE_SLICE_QUICK=1 to select all eight methods at Count 256.
/// </summary>
/// <seealso cref="SmallCollectionBenchmark" />
[BenchmarkCategory(Categories.Collections)]
[Config(typeof(QuickRunConfig))]
[MemoryDiagnoser]
[TailCallDiagnoser]
public class ArrayExtensionsSliceBenchmark : SmallCollectionBenchmark
{
	private const int BatchSize = 64;
	private Person[] _personRefArray = default!;
	private Tester.Models.ValueTypes.Person[] _personValArray = default!;
	private (int Start, int Length)[] _ranges = default!;

	[Benchmark(OperationsPerInvoke = BatchSize, Description = nameof(ArrayExtensions.FastSliceToMemory) + ": Reference, varying ranges")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void FastSliceToMemoryRef()
	{
		var array = this._personRefArray;

		foreach (var (start, length) in this._ranges)
		{
			var view = array.FastSliceToMemory(start, length);
			ConsumeView(in view);
		}
	}

	[Benchmark(OperationsPerInvoke = BatchSize, Description = nameof(ArrayExtensions.FastSliceToMemory) + ": Value, varying ranges")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastSliceToMemoryVal()
	{
		var array = this._personValArray;

		foreach (var (start, length) in this._ranges)
		{
			var view = array.FastSliceToMemory(start, length);
			ConsumeView(in view);
		}
	}

	[Benchmark(OperationsPerInvoke = BatchSize, Description = nameof(ArrayExtensions.FastSliceToReadOnlyMemory) + ": Reference, varying ranges")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void FastSliceToReadOnlyMemoryRef()
	{
		var array = this._personRefArray;

		foreach (var (start, length) in this._ranges)
		{
			var view = array.FastSliceToReadOnlyMemory(start, length);
			ConsumeView(in view);
		}
	}

	[Benchmark(OperationsPerInvoke = BatchSize, Description = nameof(ArrayExtensions.FastSliceToReadOnlyMemory) + ": Value, varying ranges")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastSliceToReadOnlyMemoryVal()
	{
		var array = this._personValArray;

		foreach (var (start, length) in this._ranges)
		{
			var view = array.FastSliceToReadOnlyMemory(start, length);
			ConsumeView(in view);
		}
	}

	[Benchmark(OperationsPerInvoke = BatchSize, Description = nameof(ArrayExtensions.FastSliceToReadOnlySpan) + ": Reference, varying ranges")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void FastSliceToReadOnlySpanRef()
	{
		var array = this._personRefArray;

		foreach (var (start, length) in this._ranges)
		{
			var view = array.FastSliceToReadOnlySpan(start, length);
			ConsumeView(in view);
		}
	}

	[Benchmark(OperationsPerInvoke = BatchSize, Description = nameof(ArrayExtensions.FastSliceToReadOnlySpan) + ": Value, varying ranges")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastSliceToReadOnlySpanVal()
	{
		var array = this._personValArray;

		foreach (var (start, length) in this._ranges)
		{
			var view = array.FastSliceToReadOnlySpan(start, length);
			ConsumeView(in view);
		}
	}

	[Benchmark(OperationsPerInvoke = BatchSize, Description = nameof(ArrayExtensions.FastSliceToSpan) + ": Reference, varying ranges")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void FastSliceToSpanRef()
	{
		var array = this._personRefArray;

		foreach (var (start, length) in this._ranges)
		{
			var view = array.FastSliceToSpan(start, length);
			ConsumeView(in view);
		}
	}

	[Benchmark(OperationsPerInvoke = BatchSize, Description = nameof(ArrayExtensions.FastSliceToSpan) + ": Value, varying ranges")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastSliceToSpanVal()
	{
		var array = this._personValArray;

		foreach (var (start, length) in this._ranges)
		{
			var view = array.FastSliceToSpan(start, length);
			ConsumeView(in view);
		}
	}

	public override void Setup()
	{
		base.Setup();

		this._personRefArray = this.GetPersonRefArray();
		this._personValArray = this.GetPersonValArray();

		this._ranges = CreateRanges(this.Count);

		ValidateViews(this._personRefArray, this._ranges);
		ValidateViews(this._personValArray, this._ranges);
	}

	// Pass the complete view by reference to an opaque call. The empty body is
	// intentional. It keeps both memory and span views observable without boxing,
	// copying the elements or measuring a traversal of the slice.
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ConsumeView<TView>(in TView _) where TView : allows ref struct
	{
	}

	private static (int Start, int Length)[] CreateRanges(int count)
	{
		var ranges = new (int Start, int Length)[BatchSize];
		var random = new Random(12345);

		// Retain the original slice and include the first and last valid boundaries.
		ranges[0] = (5, 10);
		ranges[1] = (0, count);
		ranges[2] = (count - 1, 1);
		ranges[3] = (count, 0);

		for (var index = 4; index < ranges.Length; index++)
		{
			var start = random.Next(count);
			ranges[index] = (start, random.Next(1, count - start + 1));
		}

		return ranges;
	}

	private static void ValidateViews<T>(T[] array, (int Start, int Length)[] ranges)
	{
		foreach (var (start, length) in ranges)
		{
			// Span equality checks the starting reference and length, including
			// the empty slice at the end. Equal contents alone would allow copies.
			ReadOnlySpan<T> expected = array.AsSpan(start, length);

			if (array.FastSliceToMemory(start, length).Span != expected ||
				array.FastSliceToReadOnlyMemory(start, length).Span != expected ||
				array.FastSliceToSpan(start, length) != expected ||
				array.FastSliceToReadOnlySpan(start, length) != expected)
			{
				throw new InvalidOperationException($"Invalid {typeof(T).FullName} view at start {start}, length {length}.");
			}
		}
	}

	private sealed class QuickRunConfig : ManualConfig
	{
		public QuickRunConfig()
		{
			if (Environment.GetEnvironmentVariable("SPARGINE_SLICE_QUICK") == "1")
			{
				_ = this.AddFilter(new SimpleFilter(static benchmark => (int)benchmark.Parameters[nameof(Count)] == 256));
			}
		}
	}
}
