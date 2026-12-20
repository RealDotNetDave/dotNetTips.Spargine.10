// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-14-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-19-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsFastIndexesOfBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Filters;

using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Measures FastIndexesOf performance across large numeric arrays.
/// </summary>
[BenchmarkCategory(Categories.Collections)]
[Config(typeof(QuickRunConfig))]
[MemoryDiagnoser]
public class ArrayExtensionsFastIndexesOfBenchmark : Benchmark
{
	private byte[][] _fastIndexesOfByteArrays = default!;
	private double[][] _fastIndexesOfDoubleArrays = default!;
	private int[][] _fastIndexesOfInt32Arrays = default!;
	private float[][] _fastIndexesOfSingleArrays = default!;

	/// <summary>
	/// Gets or sets the number of elements in the benchmark arrays.
	/// </summary>
	[Params(64, 128, 256, 512, 1024, 2048, 4096, 8192)]
	public int Count { get; set; }

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": byte[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOfByte(int matchPercent)
	{
		this.Consume(this._fastIndexesOfByteArrays[matchPercent].FastIndexesOf((byte)42));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": byte[] - Enumerable.Select/Where/ToArray")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOfByteEnumerable(int matchPercent)
	{
		byte target = 42;
		var result = this._fastIndexesOfByteArrays[matchPercent]
			.Select(static (value, index) => (Value: value, Index: index))
			.Where(item => item.Value.Equals(target))
			.Select(static item => item.Index)
			.ToArray();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": byte[] - Managed for-loop with List<int>")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOfByteForLoop(int matchPercent)
	{
		var array = this._fastIndexesOfByteArrays[matchPercent];
		const byte target = 42;
		var result = new List<int>();

		for (var index = 0; index < array.Length; index++)
		{
			if (array[index].Equals(target))
			{
				result.Add(index);
			}
		}

		this.Consume(result.ToArray());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": double[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOfDouble(int matchPercent)
	{
		this.Consume(this._fastIndexesOfDoubleArrays[matchPercent].FastIndexesOf(42));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": double[] - Enumerable.Select/Where/ToArray")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOfDoubleEnumerable(int matchPercent)
	{
		var target = 42d;
		var result = this._fastIndexesOfDoubleArrays[matchPercent]
			.Select(static (value, index) => (Value: value, Index: index))
			.Where(item => item.Value.Equals(target))
			.Select(static item => item.Index)
			.ToArray();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": double[] - Managed for-loop with List<int>")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOfDoubleForLoop(int matchPercent)
	{
		var array = this._fastIndexesOfDoubleArrays[matchPercent];
		var result = new List<int>();

		for (var index = 0; index < array.Length; index++)
		{
			if (array[index].Equals(42d))
			{
				result.Add(index);
			}
		}

		this.Consume(result.ToArray());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": int[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOfInt32(int matchPercent)
	{
		this.Consume(this._fastIndexesOfInt32Arrays[matchPercent].FastIndexesOf(42));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": int[] - Enumerable.Select/Where/ToArray")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOfInt32Enumerable(int matchPercent)
	{
		var target = 42;
		var result = this._fastIndexesOfInt32Arrays[matchPercent]
			.Select(static (value, index) => (Value: value, Index: index))
			.Where(item => item.Value.Equals(target))
			.Select(static item => item.Index)
			.ToArray();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": int[] - Managed for-loop with List<int>")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOfInt32ForLoop(int matchPercent)
	{
		var array = this._fastIndexesOfInt32Arrays[matchPercent];
		var result = new List<int>();

		for (var index = 0; index < array.Length; index++)
		{
			if (array[index].Equals(42))
			{
				result.Add(index);
			}
		}

		this.Consume(result.ToArray());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": float[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOfSingle(int matchPercent)
	{
		this.Consume(this._fastIndexesOfSingleArrays[matchPercent].FastIndexesOf(42));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": float[] - Enumerable.Select/Where/ToArray")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOfSingleEnumerable(int matchPercent)
	{
		var target = 42f;
		var result = this._fastIndexesOfSingleArrays[matchPercent]
			.Select(static (value, index) => (Value: value, Index: index))
			.Where(item => item.Value.Equals(target))
			.Select(static item => item.Index)
			.ToArray();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": float[] - Managed for-loop with List<int>")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOfSingleForLoop(int matchPercent)
	{
		var array = this._fastIndexesOfSingleArrays[matchPercent];
		var result = new List<int>();

		for (var index = 0; index < array.Length; index++)
		{
			if (array[index].Equals(42f))
			{
				result.Add(index);
			}
		}

		this.Consume(result.ToArray());
	}

	public override void Setup()
	{
		base.Setup();

		this.SetupFastIndexesOfArrays();
	}

	private void SetupFastIndexesOfArrays()
	{
		// Reproduce the experimental benchmark data without changing FastCount datasets.
		// Index by match percentage so unrelated benchmarks do not gain a Params dimension.
		this._fastIndexesOfByteArrays = new byte[101][];
		this._fastIndexesOfDoubleArrays = new double[101][];
		this._fastIndexesOfInt32Arrays = new int[101][];
		this._fastIndexesOfSingleArrays = new float[101][];

		foreach (var matchPercent in new[] { 0, 10, 50, 100 })
		{
			var random = new Random(12345);
			var matchCount = (int)((long)this.Count * matchPercent / 100);
			var bytes = new byte[this.Count];
			var doubles = new double[this.Count];
			var integers = new int[this.Count];
			var singles = new float[this.Count];

			for (var index = 0; index < bytes.Length; index++)
			{
				var value = random.Next(0, 256);
				bytes[index] = index < matchCount ? (byte)42 : (byte)(value == 42 ? 43 : value);
			}

			// Fisher-Yates shuffle preserves the exact number of matches.
			for (var index = bytes.Length - 1; index > 0; index--)
			{
				var other = random.Next(index + 1);
				(bytes[index], bytes[other]) = (bytes[other], bytes[index]);
			}

			var expected = new int[matchCount];
			var written = 0;

			for (var index = 0; index < bytes.Length; index++)
			{
				integers[index] = bytes[index];
				singles[index] = bytes[index];
				doubles[index] = bytes[index];

				if (bytes[index] == 42)
				{
					expected[written++] = index;
				}
			}

			if (written != matchCount)
			{
				throw new InvalidOperationException($"FastIndexesOf dataset validation failed at {matchPercent}% matches.");
			}

			this._fastIndexesOfByteArrays[matchPercent] = bytes;
			this._fastIndexesOfDoubleArrays[matchPercent] = doubles;
			this._fastIndexesOfInt32Arrays[matchPercent] = integers;
			this._fastIndexesOfSingleArrays[matchPercent] = singles;

			// Validate every returned index and its order outside the measured operations.
			if (!System.MemoryExtensions.SequenceEqual((ReadOnlySpan<int>)expected, bytes.FastIndexesOf((byte)42)))
			{
				throw new InvalidOperationException($"FastIndexesOf validation failed for byte[] at {matchPercent}% matches.");
			}

			if (!System.MemoryExtensions.SequenceEqual((ReadOnlySpan<int>)expected, doubles.FastIndexesOf(42)))
			{
				throw new InvalidOperationException($"FastIndexesOf validation failed for double[] at {matchPercent}% matches.");
			}

			if (!System.MemoryExtensions.SequenceEqual((ReadOnlySpan<int>)expected, integers.FastIndexesOf(42)))
			{
				throw new InvalidOperationException($"FastIndexesOf validation failed for int[] at {matchPercent}% matches.");
			}

			if (!System.MemoryExtensions.SequenceEqual((ReadOnlySpan<int>)expected, singles.FastIndexesOf(42)))
			{
				throw new InvalidOperationException($"FastIndexesOf validation failed for float[] at {matchPercent}% matches.");
			}
		}
	}

	/// <summary>
	/// Set SPARGINE_FASTINDEXESOF_QUICK=1 before launching this class to select
	/// four partial-match cases and two controls per job. All cases run by default.
	/// </summary>
	private sealed class QuickRunConfig : ManualConfig
	{
		public QuickRunConfig()
		{
			if (Environment.GetEnvironmentVariable("SPARGINE_FASTINDEXESOF_QUICK") == "1")
			{
				_ = this.AddFilter(new SimpleFilter(static benchmark =>
				{
					var method = benchmark.Descriptor.WorkloadMethod.Name;
					var length = (int)benchmark.Parameters[nameof(Count)];
					var percent = (int)benchmark.Parameters["matchPercent"];

					return (method, length, percent) switch
					{
						(nameof(FastIndexesOfByte), 8192, 0) => true,
						(nameof(FastIndexesOfInt32), 256, 100) => true,
						(nameof(FastIndexesOfByte) or nameof(FastIndexesOfDouble), 1024 or 8192, 50) => true,
						_ => false
					};
				}));
			}
		}
	}
}
