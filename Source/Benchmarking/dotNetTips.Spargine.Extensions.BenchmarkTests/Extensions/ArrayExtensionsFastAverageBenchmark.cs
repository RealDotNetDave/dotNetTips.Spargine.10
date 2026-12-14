// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-14-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-14-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsFastAverageBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Measures FastAverage performance across large numeric arrays.
/// </summary>
[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
public class ArrayExtensionsFastAverageBenchmark : Benchmark
{
	private byte[] _fastAverageByteArray = default!;
	private double[] _fastAverageDoubleArray = default!;
	private int[] _fastAverageInt32Array = default!;
	private float[] _fastAverageSingleArray = default!;

	/// <summary>
	/// Gets or sets the number of elements in the benchmark arrays.
	/// </summary>
	[Params(64, 128, 256, 512, 1024, 2048, 4096, 8192)]
	public int Count { get; set; }

	[Benchmark(Description = nameof(ArrayExtensions.FastAverage) + ": byte[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage")]
	public void FastAverage_Byte()
	{
		this.Consume(this._fastAverageByteArray.FastAverage());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastAverage) + ": byte[] - Enumerable.Average")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void FastAverage_Byte_Enumerable()
	{
		var array = this._fastAverageByteArray;
		var result = Enumerable.Average(array, static value => value);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastAverage) + ": byte[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void FastAverage_Byte_ForLoop()
	{
		var array = this._fastAverageByteArray;
		long sum = 0;

		for (var index = 0; index < array.Length; index++)
		{
			sum += array[index];
		}

		this.Consume((double)sum / array.Length);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastAverage) + ": double[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage")]
	public void FastAverage_Double()
	{
		this.Consume(this._fastAverageDoubleArray.FastAverage());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastAverage) + ": double[] - Enumerable.Average")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void FastAverage_Double_Enumerable()
	{
		var array = this._fastAverageDoubleArray;
		var result = Enumerable.Average(array);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastAverage) + ": double[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void FastAverage_Double_ForLoop()
	{
		var array = this._fastAverageDoubleArray;
		double sum = 0;

		for (var index = 0; index < array.Length; index++)
		{
			sum += array[index];
		}

		this.Consume(sum / array.Length);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastAverage) + ": int[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage")]
	public void FastAverage_Int32()
	{
		this.Consume(this._fastAverageInt32Array.FastAverage());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastAverage) + ": int[] - Enumerable.Average")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void FastAverage_Int32_Enumerable()
	{
		var array = this._fastAverageInt32Array;
		var result = Enumerable.Average(array);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastAverage) + ": int[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void FastAverage_Int32_ForLoop()
	{
		var array = this._fastAverageInt32Array;
		long sum = 0;

		for (var index = 0; index < array.Length; index++)
		{
			sum += array[index];
		}

		this.Consume((double)sum / array.Length);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastAverage) + ": float[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage")]
	public void FastAverage_Single()
	{
		this.Consume(this._fastAverageSingleArray.FastAverage());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastAverage) + ": float[] - Enumerable.Average")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void FastAverage_Single_Enumerable()
	{
		var array = this._fastAverageSingleArray;
		var result = Enumerable.Average(array);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastAverage) + ": float[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void FastAverage_Single_ForLoop()
	{
		var array = this._fastAverageSingleArray;
		double sum = 0;

		for (var index = 0; index < array.Length; index++)
		{
			sum += array[index];
		}

		this.Consume((float)(sum / array.Length));
	}

	public override void Setup()
	{
		base.Setup();

		this.SetupFastAverageArrays();
	}

	private void SetupFastAverageArrays()
	{
		// Match the experimental average benchmark's finite, binary-exact dataset.
		// Independent seeded generators preserve the per-type random sequences.
		var byteRandom = new Random(12345);
		var intRandom = new Random(12345);
		var floatingRandom = new Random(12345);
		this._fastAverageByteArray = new byte[this.Count];
		this._fastAverageDoubleArray = new double[this.Count];
		this._fastAverageInt32Array = new int[this.Count];
		this._fastAverageSingleArray = new float[this.Count];

		long byteSum = 0;
		long intSum = 0;
		double floatingSum = 0;

		for (var index = 0; index < this.Count; index++)
		{
			var byteValue = (byte)byteRandom.Next(0, 256);
			var intValue = intRandom.Next(-100000, 100001);
			var floatingValue = floatingRandom.Next(-400000, 400001) * 0.25;

			this._fastAverageByteArray[index] = byteValue;
			this._fastAverageInt32Array[index] = intValue;
			this._fastAverageSingleArray[index] = (float)floatingValue;
			this._fastAverageDoubleArray[index] = floatingValue;

			byteSum += byteValue;
			intSum += intValue;
			floatingSum += floatingValue;
		}

		// Validate outside the measured methods. Quarter increments are exactly
		// representable, so reassociation does not affect these benchmark results.
		var expectedByte = (double)byteSum / this.Count;
		var expectedInt32 = (double)intSum / this.Count;
		var expectedDouble = floatingSum / this.Count;
		var expectedSingle = (float)expectedDouble;

		if (this._fastAverageByteArray.FastAverage() != expectedByte ||
			Enumerable.Average(this._fastAverageByteArray, static value => value) != expectedByte)
		{
			throw new InvalidOperationException("FastAverage validation failed for byte[].");
		}

		if (this._fastAverageDoubleArray.FastAverage() != expectedDouble ||
			Enumerable.Average(this._fastAverageDoubleArray) != expectedDouble)
		{
			throw new InvalidOperationException("FastAverage validation failed for double[].");
		}

		if (this._fastAverageInt32Array.FastAverage() != expectedInt32 ||
			Enumerable.Average(this._fastAverageInt32Array) != expectedInt32)
		{
			throw new InvalidOperationException("FastAverage validation failed for int[].");
		}

		if (this._fastAverageSingleArray.FastAverage() != expectedSingle ||
			Enumerable.Average(this._fastAverageSingleArray) != expectedSingle)
		{
			throw new InvalidOperationException("FastAverage validation failed for float[].");
		}
	}
}
