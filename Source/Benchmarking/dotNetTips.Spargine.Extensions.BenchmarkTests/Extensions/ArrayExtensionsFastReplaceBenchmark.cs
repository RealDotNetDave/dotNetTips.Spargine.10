// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-18-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-18-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsFastReplaceBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************

using System;
using System.Numerics;
using System.Runtime.InteropServices;

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Extensions;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
public class ArrayExtensionsFastReplaceBenchmark : Benchmark
{
	private byte[] _byteData = default!;
	private double[] _doubleData = default!;
	private double[] _doubleNaNData = default!;
	private int[] _int32Data = default!;
	private float[] _singleData = default!;
	private float[] _singleNaNData = default!;

	[Params(63, 64, 128, 1025, 8192)]
	public int Count { get; set; }

	[Params(0, 50, 100)]
	public int MatchPercent { get; set; }

	[Benchmark(Description = "FastReplace: byte[] - Spargine", OperationsPerInvoke = 2)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastReplace")]
	public void FastReplaceByte()
	{
		ArrayExtensions.FastReplace<byte>(this._byteData, 1, 2);
		ArrayExtensions.FastReplace<byte>(this._byteData, 2, 1);
	}

	[Benchmark(Description = "FastReplace: byte[] - Span.Replace", OperationsPerInvoke = 2)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastReplace", Categories.ForComparison)]
	public void FastReplaceByteSpan()
	{
		System.MemoryExtensions.Replace<byte>(this._byteData.AsSpan(), 1, 2);
		System.MemoryExtensions.Replace<byte>(this._byteData.AsSpan(), 2, 1);
	}

	[Benchmark(Description = "FastReplace: double[] - Spargine", OperationsPerInvoke = 2)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastReplace")]
	public void FastReplaceDouble()
	{
		ArrayExtensions.FastReplace<double>(this._doubleData, 1d, 2d);
		ArrayExtensions.FastReplace<double>(this._doubleData, 2d, 1d);
	}

	[Benchmark(Description = "FastReplace: double[] - Span.Replace", OperationsPerInvoke = 2)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastReplace", Categories.ForComparison)]
	public void FastReplaceDoubleSpan()
	{
		System.MemoryExtensions.Replace<double>(this._doubleData.AsSpan(), 1d, 2d);
		System.MemoryExtensions.Replace<double>(this._doubleData.AsSpan(), 2d, 1d);
	}

	[Benchmark(Description = "FastReplace: double[] (NaN) - Spargine", OperationsPerInvoke = 2)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastReplace", "ReplaceNaN")]
	public void FastReplaceDoubleNaN()
	{
		ArrayExtensions.FastReplace<double>(this._doubleNaNData, double.NaN, 2d);
		ArrayExtensions.FastReplace<double>(this._doubleNaNData, 2d, double.NaN);
	}

	[Benchmark(Description = "FastReplace: double[] (NaN) - Span.Replace", OperationsPerInvoke = 2)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastReplace", "ReplaceNaN", Categories.ForComparison)]
	public void FastReplaceDoubleNaNSpan()
	{
		System.MemoryExtensions.Replace<double>(this._doubleNaNData.AsSpan(), double.NaN, 2d);
		System.MemoryExtensions.Replace<double>(this._doubleNaNData.AsSpan(), 2d, double.NaN);
	}

	[Benchmark(Description = "FastReplace: int[] - Spargine", OperationsPerInvoke = 2)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastReplace")]
	public void FastReplaceInt32()
	{
		ArrayExtensions.FastReplace<int>(this._int32Data, 1, 2);
		ArrayExtensions.FastReplace<int>(this._int32Data, 2, 1);
	}

	[Benchmark(Description = "FastReplace: int[] - Span.Replace", OperationsPerInvoke = 2)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastReplace", Categories.ForComparison)]
	public void FastReplaceInt32Span()
	{
		System.MemoryExtensions.Replace<int>(this._int32Data.AsSpan(), 1, 2);
		System.MemoryExtensions.Replace<int>(this._int32Data.AsSpan(), 2, 1);
	}

	[Benchmark(Description = "FastReplace: float[] - Spargine", OperationsPerInvoke = 2)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastReplace")]
	public void FastReplaceSingle()
	{
		ArrayExtensions.FastReplace<float>(this._singleData, 1f, 2f);
		ArrayExtensions.FastReplace<float>(this._singleData, 2f, 1f);
	}

	[Benchmark(Description = "FastReplace: float[] - Span.Replace", OperationsPerInvoke = 2)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastReplace", Categories.ForComparison)]
	public void FastReplaceSingleSpan()
	{
		System.MemoryExtensions.Replace<float>(this._singleData.AsSpan(), 1f, 2f);
		System.MemoryExtensions.Replace<float>(this._singleData.AsSpan(), 2f, 1f);
	}

	[Benchmark(Description = "FastReplace: float[] (NaN) - Spargine", OperationsPerInvoke = 2)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastReplace", "ReplaceNaN")]
	public void FastReplaceSingleNaN()
	{
		ArrayExtensions.FastReplace<float>(this._singleNaNData, float.NaN, 2f);
		ArrayExtensions.FastReplace<float>(this._singleNaNData, 2f, float.NaN);
	}

	[Benchmark(Description = "FastReplace: float[] (NaN) - Span.Replace", OperationsPerInvoke = 2)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastReplace", "ReplaceNaN", Categories.ForComparison)]
	public void FastReplaceSingleNaNSpan()
	{
		System.MemoryExtensions.Replace<float>(this._singleNaNData.AsSpan(), float.NaN, 2f);
		System.MemoryExtensions.Replace<float>(this._singleNaNData.AsSpan(), 2f, float.NaN);
	}

	public override void Setup()
	{
		base.Setup();

		// Reserve the replacement value (2) so the reverse operation restores the original array.
		this._byteData = CreateData<byte>(this.Count, this.MatchPercent, 1);
		this._doubleData = CreateData(this.Count, this.MatchPercent, 1d);
		this._doubleNaNData = CreateData(this.Count, this.MatchPercent, double.NaN);
		this._int32Data = CreateData(this.Count, this.MatchPercent, 1);
		this._singleData = CreateData(this.Count, this.MatchPercent, 1f);
		this._singleNaNData = CreateData(this.Count, this.MatchPercent, float.NaN);

		ValidateRoundTrip<byte>(this._byteData, 1, 2);
		ValidateRoundTrip(this._doubleData, 1d, 2d);
		ValidateRoundTrip(this._doubleNaNData, double.NaN, 2d);
		ValidateRoundTrip(this._int32Data, 1, 2);
		ValidateRoundTrip(this._singleData, 1f, 2f);
		ValidateRoundTrip(this._singleNaNData, float.NaN, 2f);
	}

	private static T[] CreateData<T>(int count, int matchPercent, T oldValue)
		where T : unmanaged, INumber<T>
	{
		var random = new Random(12345);
		var data = new T[count];
		var matches = count * matchPercent / 100;

		for (var index = 0; index < count; index++)
		{
			data[index] = index < matches ? oldValue : T.CreateChecked(random.Next(3, 256));
		}

		// Distribute the requested number of matches throughout the array.
		random.Shuffle(data.AsSpan());

		return data;
	}

	private static void ValidateResult<T>(T[] expected, T[] actual, string method)
		where T : unmanaged
	{
		if (!System.MemoryExtensions.SequenceEqual(MemoryMarshal.AsBytes(expected.AsSpan()), MemoryMarshal.AsBytes(actual.AsSpan())))
		{
			throw new InvalidOperationException($"{method} failed FastReplace benchmark validation for {typeof(T).Name}.");
		}
	}

	private static void ValidateRoundTrip<T>(T[] original, T oldValue, T newValue)
		where T : unmanaged, INumber<T>
	{
		var expected = (T[])original.Clone();

		for (var index = 0; index < expected.Length; index++)
		{
			if (expected[index].Equals(oldValue))
			{
				expected[index] = newValue;
			}
		}

		var spargine = (T[])original.Clone();
		ArrayExtensions.FastReplace<T>(spargine, oldValue, newValue);
		ValidateResult(expected, spargine, nameof(ArrayExtensions.FastReplace));
		ArrayExtensions.FastReplace<T>(spargine, newValue, oldValue);
		ValidateResult(original, spargine, nameof(ArrayExtensions.FastReplace));

		var span = (T[])original.Clone();
		System.MemoryExtensions.Replace(span.AsSpan(), oldValue, newValue);
		ValidateResult(expected, span, nameof(System.MemoryExtensions.Replace));
		System.MemoryExtensions.Replace(span.AsSpan(), newValue, oldValue);
		ValidateResult(original, span, nameof(System.MemoryExtensions.Replace));
	}
}
