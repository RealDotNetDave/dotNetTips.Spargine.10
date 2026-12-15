// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-15-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-15-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsFastDotProductBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************

using System;
using System.Linq;

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Extensions;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
public class ArrayExtensionsFastDotProductBenchmark : Benchmark
{
	private byte[] _byteLeft = default!;
	private byte[] _byteRight = default!;
	private double[] _doubleLeft = default!;
	private double[] _doubleRight = default!;
	private int[] _int32Left = default!;
	private int[] _int32Right = default!;
	private float[] _singleLeft = default!;
	private float[] _singleRight = default!;

	[Params(64, 128, 256, 512, 1024, 1025, 2048, 4096, 8192)]
	public int Count { get; set; }

	[Benchmark(Description = "FastDotProduct: byte[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct")]
	public void FastDotProduct_Byte()
	{
		this.Consume(this._byteLeft.FastDotProduct(this._byteRight));
	}

	[Benchmark(Description = "FastDotProduct: byte[] - Enumerable.Zip and Aggregate")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Byte_Enumerable()
	{
		var result = this._byteLeft.Zip(this._byteRight, static (first, second) => (long)first * second)
			.Aggregate(0L, static (sum, product) => sum + product);

		this.Consume(result);
	}

	[Benchmark(Description = "FastDotProduct: byte[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Byte_ForLoop()
	{
		var left = this._byteLeft;
		var right = this._byteRight;
		var sum = 0L;

		for (var index = 0; index < left.Length; index++)
		{
			sum += (long)left[index] * right[index];
		}

		this.Consume(sum);
	}

	[Benchmark(Description = "FastDotProduct: double[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct")]
	public void FastDotProduct_Double()
	{
		this.Consume(this._doubleLeft.FastDotProduct(this._doubleRight));
	}

	[Benchmark(Description = "FastDotProduct: double[] - Enumerable.Zip and Aggregate")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Double_Enumerable()
	{
		var result = this._doubleLeft.Zip(this._doubleRight, static (first, second) => first * second)
			.Aggregate(0d, static (sum, product) => sum + product);

		this.Consume(result);
	}

	[Benchmark(Description = "FastDotProduct: double[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Double_ForLoop()
	{
		var left = this._doubleLeft;
		var right = this._doubleRight;
		var sum = 0d;

		for (var index = 0; index < left.Length; index++)
		{
			sum += left[index] * right[index];
		}

		this.Consume(sum);
	}

	[Benchmark(Description = "FastDotProduct: int[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct")]
	public void FastDotProduct_Int32()
	{
		this.Consume(this._int32Left.FastDotProduct(this._int32Right));
	}

	[Benchmark(Description = "FastDotProduct: int[] - Enumerable.Zip and Aggregate")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Int32_Enumerable()
	{
		var result = this._int32Left.Zip(this._int32Right, static (first, second) => (long)first * second)
			.Aggregate(0L, static (sum, product) => sum + product);

		this.Consume(result);
	}

	[Benchmark(Description = "FastDotProduct: int[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Int32_ForLoop()
	{
		var left = this._int32Left;
		var right = this._int32Right;
		var sum = 0L;

		for (var index = 0; index < left.Length; index++)
		{
			sum += (long)left[index] * right[index];
		}

		this.Consume(sum);
	}

	[Benchmark(Description = "FastDotProduct: float[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct")]
	public void FastDotProduct_Single()
	{
		this.Consume(this._singleLeft.FastDotProduct(this._singleRight));
	}

	[Benchmark(Description = "FastDotProduct: float[] - Enumerable.Zip and Aggregate")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Single_Enumerable()
	{
		var result = this._singleLeft.Zip(this._singleRight, static (first, second) => first * second)
			.Aggregate(0f, static (sum, product) => sum + product);

		this.Consume(result);
	}

	[Benchmark(Description = "FastDotProduct: float[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Single_ForLoop()
	{
		var left = this._singleLeft;
		var right = this._singleRight;
		var sum = 0f;

		for (var index = 0; index < left.Length; index++)
		{
			sum += left[index] * right[index];
		}

		this.Consume(sum);
	}

	public override void Setup()
	{
		base.Setup();

		var random = new Random(12345);
		this._byteLeft = new byte[this.Count];
		this._byteRight = new byte[this.Count];
		this._doubleLeft = new double[this.Count];
		this._doubleRight = new double[this.Count];
		this._int32Left = new int[this.Count];
		this._int32Right = new int[this.Count];
		this._singleLeft = new float[this.Count];
		this._singleRight = new float[this.Count];

		// Use binary fractions so all floating-point products and sums are exact at the tested sizes.
		for (var index = 0; index < this.Count; index++)
		{
			this._byteLeft[index] = (byte)random.Next(0, 256);
			this._byteRight[index] = (byte)random.Next(0, 256);
			this._doubleLeft[index] = random.Next(-16, 17) / 8d;
			this._doubleRight[index] = random.Next(-16, 17) / 8d;
			this._int32Left[index] = random.Next(-100000, 100001);
			this._int32Right[index] = random.Next(-100000, 100001);
			this._singleLeft[index] = random.Next(-16, 17) / 8f;
			this._singleRight[index] = random.Next(-16, 17) / 8f;
		}

		var expectedByte = this._byteLeft.Zip(this._byteRight, static (first, second) => (long)first * second)
			.Aggregate(0L, static (sum, product) => sum + product);

		if (this._byteLeft.FastDotProduct(this._byteRight) != expectedByte)
		{
			throw new InvalidOperationException("FastDotProduct validation failed for byte arrays.");
		}

		var expectedDouble = this._doubleLeft.Zip(this._doubleRight, static (first, second) => first * second)
			.Aggregate(0d, static (sum, product) => sum + product);

		if (this._doubleLeft.FastDotProduct(this._doubleRight) != expectedDouble)
		{
			throw new InvalidOperationException("FastDotProduct validation failed for double arrays.");
		}

		var expectedInt32 = this._int32Left.Zip(this._int32Right, static (first, second) => (long)first * second)
			.Aggregate(0L, static (sum, product) => sum + product);

		if (this._int32Left.FastDotProduct(this._int32Right) != expectedInt32)
		{
			throw new InvalidOperationException("FastDotProduct validation failed for int arrays.");
		}

		var expectedSingle = this._singleLeft.Zip(this._singleRight, static (first, second) => first * second)
			.Aggregate(0f, static (sum, product) => sum + product);

		if (this._singleLeft.FastDotProduct(this._singleRight) != expectedSingle)
		{
			throw new InvalidOperationException("FastDotProduct validation failed for float arrays.");
		}
	}
}
