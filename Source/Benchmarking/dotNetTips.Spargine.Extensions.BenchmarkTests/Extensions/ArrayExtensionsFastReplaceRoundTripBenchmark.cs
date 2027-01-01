// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-29-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-29-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsFastReplaceRoundTripBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Numerics;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>Measures sustained replacement throughput on the shared large counts.</summary>
[GenericTypeArguments(typeof(float))]
[GenericTypeArguments(typeof(double))]
public class ArrayExtensionsFastReplaceRoundTripBenchmark<T> : FastReplaceRoundTripBase<T>
	where T : unmanaged, IFloatingPointIeee754<T>
{
	/// <summary>Gets or sets the number of elements in each array.</summary>
	[ParamsSource(typeof(BenchmarkCounts), nameof(BenchmarkCounts.Large))]
	public int Count { get; set; }

	/// <summary>Gets or sets the percentage of matching elements.</summary>
	[Params(0, 50, 100)]
	public int MatchPercent { get; set; }

	/// <summary>When true, only the forward pass searches for NaN.</summary>
	[Params(false, true)]
	public bool SearchNaN { get; set; }

	/// <inheritdoc/>
	public override void Setup()
	{
		base.Setup();
		this.Initialize(this.Count, this.MatchPercent, this.SearchNaN);
	}
}

/// <summary>Checks vector boundaries using ordinary values and a 50% match rate.</summary>
[GenericTypeArguments(typeof(float))]
[GenericTypeArguments(typeof(double))]
public class ArrayExtensionsFastReplaceBoundaryBenchmark<T> : FastReplaceRoundTripBase<T>
	where T : unmanaged, IFloatingPointIeee754<T>
{
	/// <summary>Includes both vector widths and their neighboring lengths.</summary>
	public static IEnumerable<int> Counts => BenchmarkCounts.Boundaries
		.Concat(new[] { 3, 4, 5 }).Distinct().Order();

	/// <summary>Gets or sets the array length.</summary>
	[ParamsSource(nameof(Counts))]
	public int Count { get; set; }

	/// <inheritdoc/>
	public override void Setup()
	{
		base.Setup();
		this.Initialize(this.Count, 50, false);
	}
}

/// <summary>
/// Each invocation performs two passes on each of two arrays. The second pass
/// restores each input. Reported time is the average per pass, including the inverse.
/// No iteration setup is used, so BenchmarkDotNet can calibrate invocation counts.
/// </summary>
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory, BenchmarkLogicalGroupRule.ByParams)]
[MemoryDiagnoser]
public abstract class FastReplaceRoundTripBase<T> : Benchmark
	where T : unmanaged, IFloatingPointIeee754<T>
{
	private const int Passes = 4;
	private const string Group = "FastReplaceThroughput";
	private readonly T[][] _data = new T[2][];
	private float[][] _singles = [];
	private double[][] _doubles = [];
	private T _old;
	private T _replacement;
	private float _singleOld;
	private float _singleNew;
	private double _doubleOld;
	private double _doubleNew;

	/// <summary>Creates reversible inputs. Two arrays allow exactly 50% matches at odd sizes.</summary>
	protected void Initialize(int count, int percent, bool nan)
	{
		this._old = nan ? T.NaN : T.One;
		this._replacement = T.CreateChecked(2);
		var random = new Random(42);
		var remainder = 0;
		for (var row = 0; row < this._data.Length; row++)
		{
			var total = (count * percent) + remainder;
			var data = new T[count];
			// Exclude the replacement value and use a single NaN payload so the inverse is exact.
			Array.Fill(data, -T.One);
			Array.Fill(data, this._old, 0, total / 100);
			remainder = total % 100;
			random.Shuffle(data.AsSpan());
			this._data[row] = data;
		}

		if (this._data is float[][] singles)
		{
			this._singles = singles;
			this._singleOld = float.CreateChecked(this._old);
			this._singleNew = float.CreateChecked(this._replacement);
		}
		else if (this._data is double[][] doubles)
		{
			this._doubles = doubles;
			this._doubleOld = double.CreateChecked(this._old);
			this._doubleNew = double.CreateChecked(this._replacement);
		}
		else
		{
			throw new NotSupportedException(typeof(T).Name);
		}

		var originals = this._data.Select(static array => (T[])array.Clone()).ToArray();
		foreach (var data in this._data)
		{
			var expected = (T[])data.Clone();
			expected.AsSpan().Replace(this._old, this._replacement);
			var actual = (T[])data.Clone();
			actual.FastReplace(this._old, this._replacement);
			Check(expected, actual, nameof(this.FastReplaceArray));
			data.CopyTo(actual, 0);
			if (actual is float[] single)
			{
				single.AsSpan().FastReplace(this._singleOld, this._singleNew);
			}
			else if (actual is double[] doublesArray)
			{
				doublesArray.AsSpan().FastReplace(this._doubleOld, this._doubleNew);
			}
			Check(expected, actual, nameof(this.FastReplaceSpan));
		}

		Action[] operations = [this.ReplaceSpan, this.FastReplaceArray, this.FastReplaceSpan, this.ReplaceManagedFor];
		foreach (var operation in operations)
		{
			operation();
			for (var row = 0; row < originals.Length; row++)
			{
				Check(originals[row], this._data[row], operation.Method.Name);
			}
		}
	}

	private static void Check(T[] expected, T[] actual, string method)
	{
		if (!MemoryMarshal.AsBytes(expected.AsSpan()).SequenceEqual(MemoryMarshal.AsBytes(actual.AsSpan())))
		{
			throw new InvalidOperationException($"{method} failed for {typeof(T).Name}, length {actual.Length}.");
		}
	}

	/// <summary>Measures the framework baseline.</summary>
	[Benchmark(Baseline = true, OperationsPerInvoke = Passes)]
	[BenchmarkCategory(Group, Categories.ForComparison)]
	public void ReplaceSpan()
	{
		foreach (var data in this._data)
		{
			data.AsSpan().Replace(this._old, this._replacement);
			data.AsSpan().Replace(this._replacement, this._old);
		}
	}

	/// <summary>Measures the public array extension.</summary>
	[Benchmark(OperationsPerInvoke = Passes)]
	[BenchmarkCategory(Group, Categories.ForComparison)]
	public void FastReplaceArray()
	{
		foreach (var data in this._data)
		{
			data.FastReplace(this._old, this._replacement);
			data.FastReplace(this._replacement, this._old);
		}
	}

	/// <summary>Measures the public span overloads.</summary>
	[Benchmark(OperationsPerInvoke = Passes)]
	[BenchmarkCategory(Group, Categories.ForComparison)]
	public void FastReplaceSpan()
	{
		if (typeof(T) == typeof(float))
		{
			foreach (var data in this._singles)
			{
				data.AsSpan().FastReplace(this._singleOld, this._singleNew);
				data.AsSpan().FastReplace(this._singleNew, this._singleOld);
			}
		}
		else
		{
			foreach (var data in this._doubles)
			{
				data.AsSpan().FastReplace(this._doubleOld, this._doubleNew);
				data.AsSpan().FastReplace(this._doubleNew, this._doubleOld);
			}
		}
	}

	/// <summary>Measures the scalar reference using NaN-aware equality.</summary>
	[Benchmark(OperationsPerInvoke = Passes)]
	[BenchmarkCategory(Group, Categories.ForComparison)]
	public void ReplaceManagedFor()
	{
		foreach (var data in this._data)
		{
			Scalar(data, this._old, this._replacement);
			Scalar(data, this._replacement, this._old);
		}
	}

	private static void Scalar(T[] data, T oldValue, T newValue)
	{
		for (var i = 0; i < data.Length; i++)
		{
			if (data[i].Equals(oldValue))
			{
				data[i] = newValue;
			}
		}
	}
}
