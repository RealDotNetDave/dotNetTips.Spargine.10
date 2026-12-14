// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-14-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-14-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsFastMinMaxBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Measures FastMinMax performance across large numeric arrays.
/// </summary>
[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
public class ArrayExtensionsFastMinMaxBenchmark : Benchmark
{
	private byte[] _minMaxByteArray = default!;
	private double[] _minMaxDoubleArray = default!;
	private int[] _minMaxInt32Array = default!;
	private float[] _minMaxSingleArray = default!;

	/// <summary>
	/// Gets or sets the number of elements in the benchmark arrays.
	/// </summary>
	[Params(64, 128, 256, 512, 1024, 2048, 4096, 8192)]
	public int Count { get; set; }

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": byte[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastMinMax")]
	public void FastMinMax_Byte()
	{
		this.Consume(this._minMaxByteArray.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": byte[] - Enumerable.Min/Max")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMax_Byte_Enumerable()
	{
		var result = (Minimum: Enumerable.Min(this._minMaxByteArray), Maximum: Enumerable.Max(this._minMaxByteArray));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": byte[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMax_Byte_ForLoop()
	{
		var array = this._minMaxByteArray;
		var minimum = array[0];
		var maximum = minimum;

		for (var index = 1; index < array.Length; index++)
		{
			var value = array[index];
			minimum = Math.Min(minimum, value);
			maximum = Math.Max(maximum, value);
		}

		this.Consume((Minimum: minimum, Maximum: maximum));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": double[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastMinMax")]
	public void FastMinMax_Double()
	{
		this.Consume(this._minMaxDoubleArray.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": double[] - Enumerable.Min/Max")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMax_Double_Enumerable()
	{
		var result = (Minimum: Enumerable.Min(this._minMaxDoubleArray), Maximum: Enumerable.Max(this._minMaxDoubleArray));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": double[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMax_Double_ForLoop()
	{
		var array = this._minMaxDoubleArray;
		var minimum = array[0];
		var maximum = minimum;

		for (var index = 1; index < array.Length; index++)
		{
			var value = array[index];
			minimum = Math.Min(minimum, value);
			maximum = Math.Max(maximum, value);
		}

		this.Consume((Minimum: minimum, Maximum: maximum));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": int[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastMinMax")]
	public void FastMinMax_Int32()
	{
		this.Consume(this._minMaxInt32Array.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": int[] - Enumerable.Min/Max")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMax_Int32_Enumerable()
	{
		var result = (Minimum: Enumerable.Min(this._minMaxInt32Array), Maximum: Enumerable.Max(this._minMaxInt32Array));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": int[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMax_Int32_ForLoop()
	{
		var array = this._minMaxInt32Array;
		var minimum = array[0];
		var maximum = minimum;

		for (var index = 1; index < array.Length; index++)
		{
			var value = array[index];
			minimum = Math.Min(minimum, value);
			maximum = Math.Max(maximum, value);
		}

		this.Consume((Minimum: minimum, Maximum: maximum));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": float[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastMinMax")]
	public void FastMinMax_Single()
	{
		this.Consume(this._minMaxSingleArray.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": float[] - Enumerable.Min/Max")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMax_Single_Enumerable()
	{
		var result = (Minimum: Enumerable.Min(this._minMaxSingleArray), Maximum: Enumerable.Max(this._minMaxSingleArray));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": float[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMax_Single_ForLoop()
	{
		var array = this._minMaxSingleArray;
		var minimum = array[0];
		var maximum = minimum;

		for (var index = 1; index < array.Length; index++)
		{
			var value = array[index];
			minimum = MathF.Min(minimum, value);
			maximum = MathF.Max(maximum, value);
		}

		this.Consume((Minimum: minimum, Maximum: maximum));
	}

	public override void Setup()
	{
		base.Setup();

		// Prepare independent, deterministic datasets for the FastMinMax benchmarks.
		// Keep the existing byte and integer arrays unchanged for other benchmarks.
		ArgumentOutOfRangeException.ThrowIfLessThan(this.Count, 1);
		var random = new Random(12345);
		this._minMaxByteArray = new byte[this.Count];
		this._minMaxInt32Array = new int[this.Count];
		this._minMaxSingleArray = new float[this.Count];
		this._minMaxDoubleArray = new double[this.Count];

		random.NextBytes(this._minMaxByteArray);

		for (var index = 0; index < this.Count; index++)
		{
			this._minMaxInt32Array[index] = random.Next(int.MinValue, int.MaxValue);
			this._minMaxSingleArray[index] = (float)(random.NextDouble() * 20000.0 - 10000.0);
			this._minMaxDoubleArray[index] = random.NextDouble() * 20000.0 - 10000.0;
		}

		// Validate outside the measured methods; inputs are finite and contain no negative zero.
		if (this._minMaxByteArray.FastMinMax() != (Enumerable.Min(this._minMaxByteArray), Enumerable.Max(this._minMaxByteArray)))
		{
			throw new InvalidOperationException("FastMinMax validation failed for byte[].");
		}

		if (this._minMaxInt32Array.FastMinMax() != (Enumerable.Min(this._minMaxInt32Array), Enumerable.Max(this._minMaxInt32Array)))
		{
			throw new InvalidOperationException("FastMinMax validation failed for int[].");
		}

		if (this._minMaxSingleArray.FastMinMax() != (Enumerable.Min(this._minMaxSingleArray), Enumerable.Max(this._minMaxSingleArray)))
		{
			throw new InvalidOperationException("FastMinMax validation failed for float[].");
		}

		if (this._minMaxDoubleArray.FastMinMax() != (Enumerable.Min(this._minMaxDoubleArray), Enumerable.Max(this._minMaxDoubleArray)))
		{
			throw new InvalidOperationException("FastMinMax validation failed for double[].");
		}
	}
}
