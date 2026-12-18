// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-16-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-16-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsIsAllZeroBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************

using System;
using System.Linq;

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
public class ArrayExtensionsIsAllZeroBenchmark : Benchmark
{
	private const int BatchSize = 16;
	private byte[][] _data = default!;

	public enum ZeroScenario
	{
		AllZero,
		First,
		Middle,
		Last
	}

	[Params(16, 32, 64, 128, 256, 512, 1024, 2048, 4096, 8192)]
	public int Count { get; set; }

	[Params(ZeroScenario.AllZero, ZeroScenario.First, ZeroScenario.Middle, ZeroScenario.Last)]
	public ZeroScenario Scenario { get; set; }

	[Benchmark(Description = "IsAllZero: byte[] - Spargine", OperationsPerInvoke = BatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "IsAllZero")]
	public void IsAllZero()
	{
		var result = 0;

		foreach (var data in this._data)
		{
			if (data.IsAllZero())
			{
				result++;
			}
		}

		this.Consume(result);
	}

	[Benchmark(Description = "IsAllZero: byte[] - Array.TrueForAll", OperationsPerInvoke = BatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "IsAllZero", Categories.ForComparison)]
	public void IsAllZeroArrayTrueForAll()
	{
		var result = 0;

		foreach (var data in this._data)
		{
			if (Array.TrueForAll(data, static value => value == 0))
			{
				result++;
			}
		}

		this.Consume(result);
	}

	[Benchmark(Description = "IsAllZero: byte[] - LINQ All", OperationsPerInvoke = BatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "IsAllZero", Categories.ForComparison)]
	public void IsAllZeroEnumerable()
	{
		var result = 0;

		foreach (var data in this._data)
		{
			if (data.All(static value => value == 0))
			{
				result++;
			}
		}

		this.Consume(result);
	}

	[Benchmark(Description = "IsAllZero: byte[] - Managed for-loop", OperationsPerInvoke = BatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "IsAllZero", Categories.ForComparison)]
	public void IsAllZeroManagedFor()
	{
		var result = 0;

		foreach (var data in this._data)
		{
			if (CheckManaged(data))
			{
				result++;
			}
		}

		this.Consume(result);
	}

	[Benchmark(Description = "IsAllZero: byte[] - Span ContainsAnyExcept", OperationsPerInvoke = BatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "IsAllZero", Categories.ForComparison)]
	public void IsAllZeroSpanContainsAnyExcept()
	{
		var result = 0;

		foreach (var data in this._data)
		{
			if (!System.MemoryExtensions.ContainsAnyExcept<byte>(data.AsSpan(), 0))
			{
				result++;
			}
		}

		this.Consume(result);
	}

	public override void Setup()
	{
		base.Setup();

		this._data = new byte[BatchSize][];
		var expected = this.Scenario == ZeroScenario.AllZero;

		for (var index = 0; index < this._data.Length; index++)
		{
			var data = new byte[this.Count];

			switch (this.Scenario)
			{
				case ZeroScenario.AllZero:
					break;
				case ZeroScenario.First:
					data[0] = byte.MaxValue;
					break;
				case ZeroScenario.Middle:
					data[data.Length / 2] = byte.MaxValue;
					break;
				case ZeroScenario.Last:
					data[^1] = byte.MaxValue;
					break;
				default:
					throw new InvalidOperationException("Invalid zero scenario.");
			}

			if (data.IsAllZero() != expected ||
				Array.TrueForAll(data, static value => value == 0) != expected ||
				data.All(static value => value == 0) != expected ||
				CheckManaged(data) != expected ||
				System.MemoryExtensions.ContainsAnyExcept<byte>(data.AsSpan(), 0) == expected)
			{
				throw new InvalidOperationException("IsAllZero benchmark validation failed.");
			}

			this._data[index] = data;
		}
	}

	private static bool CheckManaged(byte[] data)
	{
		for (var index = 0; index < data.Length; index++)
		{
			if (data[index] != 0)
			{
				return false;
			}
		}

		return true;
	}
}
