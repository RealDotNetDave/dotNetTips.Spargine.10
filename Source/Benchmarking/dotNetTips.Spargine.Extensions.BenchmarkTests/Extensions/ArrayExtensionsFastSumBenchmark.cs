// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-14-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-14-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsFastSumBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Measures FastSum performance across large numeric arrays.
/// </summary>
[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
public class ArrayExtensionsFastSumBenchmark : Benchmark
{
	private byte[] _byteArray = default!;

	/// <summary>
	/// Gets or sets the number of elements in the benchmark arrays.
	/// </summary>
	[Params(64, 128, 256, 512, 1024, 2048, 4096, 8192)]
	public int Count { get; set; }

	[Benchmark(Description = nameof(ArrayExtensions.FastSum) + ": Managed foreach-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastSum")]
	public void Fast_SumForEach_ForComparison()
	{
		long sum = 0;

		foreach (var item in this._byteArray)
		{
			sum += item;
		}

		this.Consume(sum);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastSum) + ": byte[]")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastSum")]
	public void FastSum()
	{
		this.Consume(this._byteArray.FastSum());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastSum) + ": Enumerable.Sum()")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastSum")]
	public void FastSum_Enumerable_Sum()
	{
		var result = Enumerable.Sum(this._byteArray, static value => (long)value);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastSum) + ": Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastSum")]
	public void FastSum_ForLoop()
	{
		var array = this._byteArray;
		long sum = 0;

		for (var index = 0; index < array.Length; index++)
		{
			sum += array[index];
		}

		this.Consume(sum);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastSum) + ": ReadOnlySpan for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastSum")]
	public void FastSum_Span()
	{
		ReadOnlySpan<byte> span = this._byteArray;
		long sum = 0;

		for (var index = 0; index < span.Length; index++)
		{
			sum += span[index];
		}

		this.Consume(sum);
	}

	public override void Setup()
	{
		base.Setup();

		this._byteArray = new byte[this.Count];
		new Random(12345).NextBytes(this._byteArray);

		if (this._byteArray.FastSum() != Enumerable.Sum(this._byteArray, static value => (long)value))
		{
			throw new InvalidOperationException("FastSum validation failed for byte[].");
		}
	}
}
