// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-14-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-14-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsFastCountDifferencesBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Numerics;

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Measures FastCountDifferences performance across large numeric arrays.
/// </summary>
[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
public class ArrayExtensionsFastCountDifferencesBenchmark : Benchmark
{
	private byte[][] _byteLeft = default!;
	private byte[][] _byteRight = default!;
	private double[][] _doubleLeft = default!;
	private double[][] _doubleRight = default!;
	private int[][] _int32Left = default!;
	private int[][] _int32Right = default!;
	private float[][] _singleLeft = default!;
	private float[][] _singleRight = default!;

	/// <summary>
	/// Gets or sets the number of elements in each array.
	/// </summary>
	[Params(64, 128, 256, 512, 1024, 2048, 4096, 8192)]
	public int Count { get; set; }

	[Benchmark(Description = nameof(ArrayExtensions.FastCountDifferences) + ": byte[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCountDifferences")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCountDifferencesByte(int differencePercent)
	{
		this.Consume(this._byteLeft[differencePercent].FastCountDifferences(this._byteRight[differencePercent]));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCountDifferences) + ": byte[] - Enumerable.Zip and Count")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCountDifferences", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCountDifferencesByteEnumerable(int differencePercent)
	{
		var left = this._byteLeft[differencePercent];
		var right = this._byteRight[differencePercent];
		var result = left.Zip(right, static (first, second) => !first.Equals(second)).Count(static different => different);
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCountDifferences) + ": byte[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCountDifferences", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCountDifferencesByteForLoop(int differencePercent)
	{
		var left = this._byteLeft[differencePercent];
		var right = this._byteRight[differencePercent];
		var count = 0;

		for (var index = 0; index < left.Length; index++)
		{
			if (!left[index].Equals(right[index]))
			{
				count++;
			}
		}

		this.Consume(count);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCountDifferences) + ": double[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCountDifferences")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCountDifferencesDouble(int differencePercent)
	{
		this.Consume(this._doubleLeft[differencePercent].FastCountDifferences(this._doubleRight[differencePercent]));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCountDifferences) + ": double[] - Enumerable.Zip and Count")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCountDifferences", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCountDifferencesDoubleEnumerable(int differencePercent)
	{
		var left = this._doubleLeft[differencePercent];
		var right = this._doubleRight[differencePercent];
		var result = left.Zip(right, static (first, second) => !first.Equals(second)).Count(static different => different);
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCountDifferences) + ": double[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCountDifferences", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCountDifferencesDoubleForLoop(int differencePercent)
	{
		var left = this._doubleLeft[differencePercent];
		var right = this._doubleRight[differencePercent];
		var count = 0;

		for (var index = 0; index < left.Length; index++)
		{
			if (!left[index].Equals(right[index]))
			{
				count++;
			}
		}

		this.Consume(count);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCountDifferences) + ": int[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCountDifferences")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCountDifferencesInt32(int differencePercent)
	{
		this.Consume(this._int32Left[differencePercent].FastCountDifferences(this._int32Right[differencePercent]));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCountDifferences) + ": int[] - Enumerable.Zip and Count")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCountDifferences", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCountDifferencesInt32Enumerable(int differencePercent)
	{
		var left = this._int32Left[differencePercent];
		var right = this._int32Right[differencePercent];
		var result = left.Zip(right, static (first, second) => !first.Equals(second)).Count(static different => different);
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCountDifferences) + ": int[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCountDifferences", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCountDifferencesInt32ForLoop(int differencePercent)
	{
		var left = this._int32Left[differencePercent];
		var right = this._int32Right[differencePercent];
		var count = 0;

		for (var index = 0; index < left.Length; index++)
		{
			if (!left[index].Equals(right[index]))
			{
				count++;
			}
		}

		this.Consume(count);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCountDifferences) + ": float[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCountDifferences")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCountDifferencesSingle(int differencePercent)
	{
		this.Consume(this._singleLeft[differencePercent].FastCountDifferences(this._singleRight[differencePercent]));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCountDifferences) + ": float[] - Enumerable.Zip and Count")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCountDifferences", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCountDifferencesSingleEnumerable(int differencePercent)
	{
		var left = this._singleLeft[differencePercent];
		var right = this._singleRight[differencePercent];
		var result = left.Zip(right, static (first, second) => !first.Equals(second)).Count(static different => different);
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastCountDifferences) + ": float[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastCountDifferences", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastCountDifferencesSingleForLoop(int differencePercent)
	{
		var left = this._singleLeft[differencePercent];
		var right = this._singleRight[differencePercent];
		var count = 0;

		for (var index = 0; index < left.Length; index++)
		{
			if (!left[index].Equals(right[index]))
			{
				count++;
			}
		}

		this.Consume(count);
	}

	public override void Setup()
	{
		base.Setup();

		(this._byteLeft, this._byteRight) = this.SetupArrays<byte>();
		(this._doubleLeft, this._doubleRight) = this.SetupArrays<double>();
		(this._int32Left, this._int32Right) = this.SetupArrays<int>();
		(this._singleLeft, this._singleRight) = this.SetupArrays<float>();
	}

	private (T[][] Left, T[][] Right) SetupArrays<T>() where T : unmanaged, INumber<T>
	{
		ArgumentOutOfRangeException.ThrowIfLessThan(this.Count, 1);

		var leftArrays = new T[101][];
		var rightArrays = new T[101][];

		foreach (var differencePercent in new[] { 0, 10, 50, 100 })
		{
			var random = new Random(12345);
			var expected = int.CreateChecked((long)this.Count * differencePercent / 100);
			var left = new T[this.Count];
			var right = new T[this.Count];
			var positions = new int[this.Count];

			for (var index = 0; index < this.Count; index++)
			{
				left[index] = T.CreateChecked(random.Next(0, 256));
				right[index] = left[index];
				positions[index] = index;
			}

			// Select distinct positions using a partial Fisher-Yates shuffle.
			for (var index = 0; index < expected; index++)
			{
				var other = random.Next(index, positions.Length);
				(positions[index], positions[other]) = (positions[other], positions[index]);
				var position = positions[index];
				var value = int.CreateChecked(left[position]);
				right[position] = T.CreateChecked((value + random.Next(1, 256)) & 255);
			}

			// Validate the production method and the independent LINQ reference before measurement.
			if (left.FastCountDifferences(right) != expected ||
				left.Zip(right, static (first, second) => !first.Equals(second)).Count(static different => different) != expected)
			{
				throw new InvalidOperationException($"FastCountDifferences validation failed for {typeof(T).Name} at {differencePercent}% differences.");
			}

			leftArrays[differencePercent] = left;
			rightArrays[differencePercent] = right;
		}

		return (leftArrays, rightArrays);
	}
}
