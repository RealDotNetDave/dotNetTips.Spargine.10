// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-14-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-14-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsFastCountBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Measures FastCount performance across large numeric arrays.
/// </summary>
[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
public class ArrayExtensionsFastCountBenchmark : Benchmark
{
	private readonly byte _fastCountByteTarget = 42;
	private readonly double _fastCountDoubleTarget = 42d;
	private readonly int _fastCountInt32Target = 42;
	private readonly float _fastCountSingleTarget = 42f;
	private byte[][] _fastCountByteArrays = default!;
	private double[][] _fastCountDoubleArrays = default!;
	private int[][] _fastCountInt32Arrays = default!;
	private float[][] _fastCountSingleArrays = default!;

	/// <summary>
	/// Gets or sets the number of elements in the benchmark arrays.
	/// </summary>
	[Params(64, 128, 256, 512, 1024, 2048, 4096, 8192)]
	public int Count { get; set; }

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": byte[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Byte(int matchPercent)
	{
		this.Consume(this._fastCountByteArrays[matchPercent].FastCount(this._fastCountByteTarget));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": byte[] - Enumerable.Count")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Byte_Enumerable(int matchPercent)
	{
		var result = Enumerable.Count(this._fastCountByteArrays[matchPercent], value => value.Equals(this._fastCountByteTarget));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": byte[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Byte_ForLoop(int matchPercent)
	{
		var array = this._fastCountByteArrays[matchPercent];
		var target = this._fastCountByteTarget;
		var count = 0;

		for (var index = 0; index < array.Length; index++)
		{
			if (array[index].Equals(target))
			{
				count++;
			}
		}

		this.Consume(count);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": byte[] - MemoryExtensions.Count")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Byte_MemoryExtensions(int matchPercent)
	{
		var result = System.MemoryExtensions.Count((ReadOnlySpan<byte>)this._fastCountByteArrays[matchPercent], this._fastCountByteTarget);
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": double[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Double(int matchPercent)
	{
		this.Consume(this._fastCountDoubleArrays[matchPercent].FastCount(this._fastCountDoubleTarget));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": double[] - Enumerable.Count")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Double_Enumerable(int matchPercent)
	{
		var result = Enumerable.Count(this._fastCountDoubleArrays[matchPercent], value => value.Equals(this._fastCountDoubleTarget));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": double[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Double_ForLoop(int matchPercent)
	{
		var array = this._fastCountDoubleArrays[matchPercent];
		var target = this._fastCountDoubleTarget;
		var count = 0;

		for (var index = 0; index < array.Length; index++)
		{
			if (array[index].Equals(target))
			{
				count++;
			}
		}

		this.Consume(count);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": double[] - MemoryExtensions.Count")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Double_MemoryExtensions(int matchPercent)
	{
		var result = System.MemoryExtensions.Count((ReadOnlySpan<double>)this._fastCountDoubleArrays[matchPercent], this._fastCountDoubleTarget);
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": int[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Int32(int matchPercent)
	{
		this.Consume(this._fastCountInt32Arrays[matchPercent].FastCount(this._fastCountInt32Target));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": int[] - Enumerable.Count")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Int32_Enumerable(int matchPercent)
	{
		var result = Enumerable.Count(this._fastCountInt32Arrays[matchPercent], value => value.Equals(this._fastCountInt32Target));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": int[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Int32_ForLoop(int matchPercent)
	{
		var array = this._fastCountInt32Arrays[matchPercent];
		var target = this._fastCountInt32Target;
		var count = 0;

		for (var index = 0; index < array.Length; index++)
		{
			if (array[index].Equals(target))
			{
				count++;
			}
		}

		this.Consume(count);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": int[] - MemoryExtensions.Count")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Int32_MemoryExtensions(int matchPercent)
	{
		var result = System.MemoryExtensions.Count((ReadOnlySpan<int>)this._fastCountInt32Arrays[matchPercent], this._fastCountInt32Target);
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": float[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Single(int matchPercent)
	{
		this.Consume(this._fastCountSingleArrays[matchPercent].FastCount(this._fastCountSingleTarget));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": float[] - Enumerable.Count")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Single_Enumerable(int matchPercent)
	{
		var result = Enumerable.Count(this._fastCountSingleArrays[matchPercent], value => value.Equals(this._fastCountSingleTarget));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": float[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Single_ForLoop(int matchPercent)
	{
		var array = this._fastCountSingleArrays[matchPercent];
		var target = this._fastCountSingleTarget;
		var count = 0;

		for (var index = 0; index < array.Length; index++)
		{
			if (array[index].Equals(target))
			{
				count++;
			}
		}

		this.Consume(count);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCount) + ": float[] - MemoryExtensions.Count")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCount", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCount_Single_MemoryExtensions(int matchPercent)
	{
		var result = System.MemoryExtensions.Count((ReadOnlySpan<float>)this._fastCountSingleArrays[matchPercent], this._fastCountSingleTarget);
		this.Consume(result);
	}

	public override void Setup()
	{
		base.Setup();

		this.SetupFastCountArrays();
	}

	private void SetupFastCountArrays()
	{
		// Index datasets by match percentage to avoid a class-wide Params property.
		// The four numeric types use identical values and match positions.
		this._fastCountByteArrays = new byte[101][];
		this._fastCountInt32Arrays = new int[101][];
		this._fastCountSingleArrays = new float[101][];
		this._fastCountDoubleArrays = new double[101][];

		foreach (var matchPercent in new[] { 0, 10, 50, 100 })
		{
			var random = new Random(12345);
			var expected = (int)((long)this.Count * matchPercent / 100);
			var bytes = new byte[this.Count];
			var integers = new int[this.Count];
			var singles = new float[this.Count];
			var doubles = new double[this.Count];

			for (var index = 0; index < bytes.Length; index++)
			{
				var value = random.Next(1, 255);
				if (value == this._fastCountByteTarget)
				{
					value = 43;
				}

				bytes[index] = index < expected ? this._fastCountByteTarget : (byte)value;
			}

			// Fisher-Yates shuffle: distribute the exact number of matches randomly.
			for (var index = bytes.Length - 1; index > 0; index--)
			{
				var other = random.Next(index + 1);
				(bytes[index], bytes[other]) = (bytes[other], bytes[index]);
			}

			for (var index = 0; index < bytes.Length; index++)
			{
				integers[index] = bytes[index];
				singles[index] = bytes[index];
				doubles[index] = bytes[index];
			}

			this._fastCountByteArrays[matchPercent] = bytes;
			this._fastCountInt32Arrays[matchPercent] = integers;
			this._fastCountSingleArrays[matchPercent] = singles;
			this._fastCountDoubleArrays[matchPercent] = doubles;

			// Validate against the known count outside the timed benchmark methods.
			if (bytes.FastCount(this._fastCountByteTarget) != expected ||
				System.MemoryExtensions.Count((ReadOnlySpan<byte>)bytes, this._fastCountByteTarget) != expected ||
				Enumerable.Count(bytes, value => value.Equals(this._fastCountByteTarget)) != expected)
			{
				throw new InvalidOperationException($"FastCount validation failed for byte[] at {matchPercent}% matches.");
			}

			if (integers.FastCount(this._fastCountInt32Target) != expected ||
				System.MemoryExtensions.Count((ReadOnlySpan<int>)integers, this._fastCountInt32Target) != expected ||
				Enumerable.Count(integers, value => value.Equals(this._fastCountInt32Target)) != expected)
			{
				throw new InvalidOperationException($"FastCount validation failed for int[] at {matchPercent}% matches.");
			}

			if (singles.FastCount(this._fastCountSingleTarget) != expected ||
				System.MemoryExtensions.Count((ReadOnlySpan<float>)singles, this._fastCountSingleTarget) != expected ||
				Enumerable.Count(singles, value => value.Equals(this._fastCountSingleTarget)) != expected)
			{
				throw new InvalidOperationException($"FastCount validation failed for float[] at {matchPercent}% matches.");
			}

			if (doubles.FastCount(this._fastCountDoubleTarget) != expected ||
				System.MemoryExtensions.Count((ReadOnlySpan<double>)doubles, this._fastCountDoubleTarget) != expected ||
				Enumerable.Count(doubles, value => value.Equals(this._fastCountDoubleTarget)) != expected)
			{
				throw new InvalidOperationException($"FastCount validation failed for double[] at {matchPercent}% matches.");
			}
		}
	}
}
