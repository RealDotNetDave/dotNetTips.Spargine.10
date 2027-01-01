// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-29-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-29-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsFastReplaceSinglePassBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary></summary>
// ***********************************************************************

using System;
using System.Numerics;
using System.Runtime.InteropServices;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>Measures a forward replacement on independent arrays, including NaN searches.</summary>
/// <remarks>
/// Keep the default single invocation per iteration imposed by IterationSetup.
/// The original round-trip benchmarks remain separate. OperationsPerInvoke
/// normalizes the batch to one array. Copying and validation are untimed.
/// </remarks>
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory, BenchmarkLogicalGroupRule.ByParams)]
[MemoryDiagnoser]
[WarmupCount(40)]
[GenericTypeArguments(typeof(float))]
[GenericTypeArguments(typeof(double))]
public class ArrayExtensionsFastReplaceSinglePassBenchmark<T> : LargeCountBenchmark
	where T : unmanaged, IFloatingPointIeee754<T>
{
	private const int BatchSize = 2_048;
	private const string Group = "FastReplaceSinglePass";
	private readonly T[][] _data = new T[BatchSize][];
	private readonly T[][] _source = new T[BatchSize][];
	private float[][] _singleData = [];
	private double[][] _doubleData = [];
	private float _singleOld;
	private float _singleNew;
	private double _doubleOld;
	private double _doubleNew;
	private T _newValue;
	private T _oldValue;

	/// <summary>Gets or sets the percentage of elements matching the search value.</summary>
	[Params(0, 50, 100)]
	public int MatchPercent { get; set; }

	/// <summary>Gets or sets whether to search for NaNs instead of one.</summary>
	[Params(false, true)]
	public bool SearchNaN { get; set; }

	/// <summary>Measures the public Spargine array extension, including validation.</summary>
	[Benchmark(OperationsPerInvoke = BatchSize, Description = "Replace: Spargine Array.FastReplace")]
	[BenchmarkCategory(Group, Categories.ForComparison)]
	public void FastReplaceArray()
	{
		foreach (var array in this._data)
		{
			array.FastReplace(this._oldValue, this._newValue);
		}
	}

	/// <summary>Measures the public Spargine span overload for the selected element type.</summary>
	[Benchmark(OperationsPerInvoke = BatchSize, Description = "Replace: Spargine Span.FastReplace")]
	[BenchmarkCategory(Group, Categories.ForComparison)]
	public void FastReplaceSpan()
	{
		if (typeof(T) == typeof(float))
		{
			foreach (var array in this._singleData)
			{
				array.AsSpan().FastReplace(this._singleOld, this._singleNew);
			}
		}
		else
		{
			foreach (var array in this._doubleData)
			{
				array.AsSpan().FastReplace(this._doubleOld, this._doubleNew);
			}
		}
	}

	/// <summary>Measures a scalar loop with NaN-aware equality.</summary>
	[Benchmark(OperationsPerInvoke = BatchSize, Description = "Replace: Managed for-loop")]
	[BenchmarkCategory(Group, Categories.ForComparison)]
	public void ReplaceManagedFor()
	{
		foreach (var array in this._data)
		{
			for (var index = 0; index < array.Length; index++)
			{
				if (array[index].Equals(this._oldValue))
				{
					array[index] = this._newValue;
				}
			}
		}
	}

	/// <summary>Measures the framework baseline for each parameter combination.</summary>
	[Benchmark(Baseline = true, OperationsPerInvoke = BatchSize, Description = "Replace: Span.Replace")]
	[BenchmarkCategory(Group, Categories.ForComparison)]
	public void ReplaceSpan()
	{
		foreach (var array in this._data)
		{
			array.AsSpan().Replace(this._oldValue, this._newValue);
		}
	}

	/// <summary>Restores every independent input before each measured batch.</summary>
	[IterationSetup]
	public void Restore()
	{
		for (var row = 0; row < BatchSize; row++)
		{
			this._source[row].AsSpan().CopyTo(this._data[row]);
		}
	}

	/// <inheritdoc/>
	public override void Setup()
	{
		base.Setup();
		if (typeof(T) != typeof(float) && typeof(T) != typeof(double))
		{
			throw new NotSupportedException(typeof(T).Name);
		}

		this._oldValue = this.SearchNaN ? T.NaN : T.One;
		this._newValue = T.CreateChecked(2);

		var alternate = typeof(T) == typeof(float)
			? (T)(object)BitConverter.Int32BitsToSingle(0x7FC00042)
			: (T)(object)BitConverter.Int64BitsToDouble(0x7FF8000000000042L);
		var random = new Random(42);
		var remainder = 0;

		for (var row = 0; row < BatchSize; row++)
		{
			// Carry fractional matches into the next row.
			var total = (this.Count * this.MatchPercent) + remainder;
			var matches = total / 100;
			remainder = total % 100;
			var values = new T[this.Count];

			Array.Fill(values, -T.One);

			for (var index = 0; index < matches; index++)
			{
				values[index] = this.SearchNaN && (index & 1) != 0 ? alternate : this._oldValue;
			}

			random.Shuffle(values.AsSpan());

			this._source[row] = values;
			this._data[row] = new T[this.Count];
		}

		// Point the concrete span overload at the same work arrays as the other methods.
		if (this._data is float[][] singles)
		{
			this._singleData = singles;
			this._singleOld = float.CreateChecked(this._oldValue);
			this._singleNew = float.CreateChecked(this._newValue);
		}
		else if (this._data is double[][] doubles)
		{
			this._doubleData = doubles;
			this._doubleOld = double.CreateChecked(this._oldValue);
			this._doubleNew = double.CreateChecked(this._newValue);
		}

		this.Validate(this.FastReplaceArray);
		this.Validate(this.FastReplaceSpan);
		this.Validate(this.ReplaceManagedFor);

		this.Restore();
	}

	private void Validate(Action operation)
	{
		this.Restore();
		operation();
		var expected = new T[this.Count];

		for (var row = 0; row < BatchSize; row++)
		{
			this._source[row].AsSpan().CopyTo(expected);
			expected.AsSpan().Replace(this._oldValue, this._newValue);

			if (!MemoryMarshal.AsBytes(expected.AsSpan()).SequenceEqual(MemoryMarshal.AsBytes(this._data[row].AsSpan())))
			{
				throw new InvalidOperationException($"{operation.Method.Name} failed for {typeof(T).Name} at row {row}.");
			}
		}
	}
}
