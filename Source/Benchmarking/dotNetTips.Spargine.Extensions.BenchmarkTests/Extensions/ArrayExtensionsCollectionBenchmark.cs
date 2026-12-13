// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 11-13-2021
//
// Last Modified By : David McCarter
// Last Modified On : 12-13-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsCollectionBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Globalization;
using System.Text;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Diagnostics.Windows.Configs;

using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Extensions;
using DotNetTips.Spargine.Tester.Models.RefTypes;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Class ArrayExtensionsCollectionBenchmark.
/// Implements the <see cref="LargeCollectionBenchmark" />
/// </summary>
/// <seealso cref="LargeCollectionBenchmark" />
[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
[TailCallDiagnoser]
public class ArrayExtensionsCollectionBenchmark : LargeCollectionBenchmark
{
	private const int OperationsCount = 1024;
	private readonly byte _fastCountByteTarget = 42;
	private readonly double _fastCountDoubleTarget = 42d;
	private readonly int _fastCountInt32Target = 42;
	private readonly float _fastCountSingleTarget = 42f;
	private byte[] _byteArray = default!;
	private byte[] _fastAverageByteArray = default!;
	private double[] _fastAverageDoubleArray = default!;
	private int[] _fastAverageInt32Array = default!;
	private float[] _fastAverageSingleArray = default!;
	private byte[][] _fastCountByteArrays = default!;
	private double[][] _fastCountDoubleArrays = default!;
	private int[][] _fastCountInt32Arrays = default!;
	private float[][] _fastCountSingleArrays = default!;
	private byte[][] _fastIndexesOfByteArrays = default!;
	private double[][] _fastIndexesOfDoubleArrays = default!;
	private int[][] _fastIndexesOfInt32Arrays = default!;
	private float[][] _fastIndexesOfSingleArrays = default!;
	private int[] _intArray = default!;
	private byte[] _minMaxByteArray = default!;
	private double[] _minMaxDoubleArray = default!;
	private int[] _minMaxInt32Array = default!;
	private float[] _minMaxSingleArray = default!;
	private PersonRecord[] _personRecordArray = default!;
	private Person[] _personRefArray = default!;
	private Person[] _personRefArrayHalf = default!;
	private Person[] _personRefArrayWithDups = default!;
	private Tester.Models.ValueTypes.Person[] _personValArray = default!;
	private Tester.Models.ValueTypes.Person[] _personValArrayHalf = default!;

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": Different collections as Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void AreEqualRef()
	{
		var result = this._personRefArray.AreEqual(this._personRefArrayHalf);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": Same collection as Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void AreEqualSameRef()
	{
		var result = this._personRefArray.AreEqual(this._personRefArray);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": Same collection as Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void AreEqualSameVal()
	{
		var result = this._personValArray.AreEqual(this._personValArray);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": Different collections as Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void AreEqualVal()
	{
		var result = this._personValArray.AreEqual(this._personValArrayHalf);

		this.Consume(result);
	}

	[Benchmark(Description = "Array: Spargine IndexOf(ref)")]
	[BenchmarkCategory(Categories.GenericCollections)]
	public int Array_Search_IndexOf_LINQ_Ref()
	{
		return this._personRefArray.IndexOf(p => p.Equals(this.PersonRefLookupLast));
	}

	[Benchmark(Description = nameof(GetHashCode))]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void ArrayHashCode_Ref()
	{
		this.Consume(this._personRefArray.GetHashCode());
	}

	[Benchmark(Description = nameof(ArrayExtensions.AsReadOnlySpan) + " : Reference")]
	[BenchmarkCategory(Categories.Span, Categories.ReferenceType)]
	public void AsReadOnlySpan_Ref()
	{
		var result = this._personRefArray.AsReadOnlySpan();

		this.Consume(result.Length);
	}

	[Benchmark(Description = nameof(ArrayExtensions.AsReadOnlySpan) + " : Value")]
	[BenchmarkCategory(Categories.Span, Categories.ValueType)]
	public void AsReadOnlySpan_Val()
	{
		var result = this._personValArray.AsReadOnlySpan();

		this.Consume(result.Length);
	}

	[Benchmark(Description = nameof(Array.Clone) + ": Array as Record")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType, Categories.ForComparison)]
	public void CloneArrayClonePersonRecord_ForComparison()
	{
		var result = this._personRecordArray.Clone();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(Array.Clone) + ": Array as Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType, Categories.ForComparison)]
	public void CloneArrayClonePersonRef_ForComparison()
	{
		var result = this._personRefArray.Clone();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(Array.Clone) + ": Array as Val")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType, Categories.ForComparison)]
	public void CloneArrayClonePersonVal_ForComparison()
	{
		var result = this._personValArray.Clone();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastClone) + ": Array - Record")]
	[BenchmarkCategory(Categories.Array, Categories.RecordType)]
	public void CloneFastClonePersonRecordRecord()
	{
		var result = this._personRecordArray.FastClone();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastClone) + ": Array - Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void CloneFastClonePersonRef()
	{
		var result = this._personRefArray.FastClone();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastClone) + ": Array - Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void CloneFastClonePersonVal()
	{
		var result = this._personValArray.FastClone();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastSum) + ": Managed foreach-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void Fast_SumForEach_ForComparison()
	{
		long sum = 0;

		foreach (var item in this._byteArray)
		{
			sum += item;
		}

		this.Consume(sum);
	}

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

	[Benchmark(Description = nameof(ArrayExtensions.FastConvertToBytes) + " : int[]")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastConvertToBytes()
	{
		var result = this._intArray.FastConvertToBytes();

		this.Consume(result);
	}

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

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": byte[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOf_Byte(int matchPercent)
	{
		this.Consume(this._fastIndexesOfByteArrays[matchPercent].FastIndexesOf((byte)42));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": byte[] - Enumerable.Select/Where/ToArray")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOf_Byte_Enumerable(int matchPercent)
	{
		var target = (byte)42;
		var result = this._fastIndexesOfByteArrays[matchPercent]
			.Select(static (value, index) => (Value: value, Index: index))
			.Where(item => item.Value.Equals(target))
			.Select(static item => item.Index)
			.ToArray();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": byte[] - Managed for-loop with List<int>")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOf_Byte_ForLoop(int matchPercent)
	{
		var array = this._fastIndexesOfByteArrays[matchPercent];
		var result = new List<int>();

		for (var index = 0; index < array.Length; index++)
		{
			if (array[index].Equals(42))
			{
				result.Add(index);
			}
		}

		this.Consume(result.ToArray());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": double[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOf_Double(int matchPercent)
	{
		this.Consume(this._fastIndexesOfDoubleArrays[matchPercent].FastIndexesOf(42));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": double[] - Enumerable.Select/Where/ToArray")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOf_Double_Enumerable(int matchPercent)
	{
		var target = (double)42;
		var result = this._fastIndexesOfDoubleArrays[matchPercent]
			.Select(static (value, index) => (Value: value, Index: index))
			.Where(item => item.Value.Equals(target))
			.Select(static item => item.Index)
			.ToArray();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": double[] - Managed for-loop with List<int>")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOf_Double_ForLoop(int matchPercent)
	{
		var array = this._fastIndexesOfDoubleArrays[matchPercent];
		var result = new List<int>();

		for (var index = 0; index < array.Length; index++)
		{
			if (array[index].Equals(42))
			{
				result.Add(index);
			}
		}

		this.Consume(result.ToArray());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": int[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOf_Int32(int matchPercent)
	{
		this.Consume(this._fastIndexesOfInt32Arrays[matchPercent].FastIndexesOf(42));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": int[] - Enumerable.Select/Where/ToArray")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOf_Int32_Enumerable(int matchPercent)
	{
		var target = 42;
		var result = this._fastIndexesOfInt32Arrays[matchPercent]
			.Select(static (value, index) => (Value: value, Index: index))
			.Where(item => item.Value.Equals(target))
			.Select(static item => item.Index)
			.ToArray();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": int[] - Managed for-loop with List<int>")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOf_Int32_ForLoop(int matchPercent)
	{
		var array = this._fastIndexesOfInt32Arrays[matchPercent];
		var result = new List<int>();

		for (var index = 0; index < array.Length; index++)
		{
			if (array[index].Equals(42))
			{
				result.Add(index);
			}
		}

		this.Consume(result.ToArray());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": float[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf")]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOf_Single(int matchPercent)
	{
		this.Consume(this._fastIndexesOfSingleArrays[matchPercent].FastIndexesOf(42));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": float[] - Enumerable.Select/Where/ToArray")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOf_Single_Enumerable(int matchPercent)
	{
		var target = (float)42;
		var result = this._fastIndexesOfSingleArrays[matchPercent]
			.Select(static (value, index) => (Value: value, Index: index))
			.Where(item => item.Value.Equals(target))
			.Select(static item => item.Index)
			.ToArray();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastIndexesOf) + ": float[] - Managed for-loop with List<int>")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastIndexesOf", Categories.ForComparison)]
	[Arguments(0)]
	[Arguments(10)]
	[Arguments(50)]
	[Arguments(100)]
	public void FastIndexesOf_Single_ForLoop(int matchPercent)
	{
		var array = this._fastIndexesOfSingleArrays[matchPercent];
		var result = new List<int>();

		for (var index = 0; index < array.Length; index++)
		{
			if (array[index].Equals(42))
			{
				result.Add(index);
			}
		}

		this.Consume(result.ToArray());
	}

	[Benchmark(OperationsPerInvoke = OperationsCount, Description = nameof(ArrayExtensions.FastLongCount) + ": Ref")]
	[BenchmarkCategory(Categories.Array)]
	public void FastLongCountArrayRef()
	{
		this.Consume(this._personRefArray.FastLongCount());
	}

	[Benchmark(OperationsPerInvoke = OperationsCount, Description = nameof(ArrayExtensions.FastLongCount) + ": Val")]
	[BenchmarkCategory(Categories.Array)]
	public void FastLongCountArrayVal()
	{
		this.Consume(this._personValArray.FastLongCount());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": byte[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastMinMax_Byte()
	{
		this.Consume(this._minMaxByteArray.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": byte[] - Enumerable.Min/Max")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void FastMinMax_Byte_Enumerable()
	{
		var result = (Minimum: Enumerable.Min(this._minMaxByteArray), Maximum: Enumerable.Max(this._minMaxByteArray));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": byte[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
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
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastMinMax_Double()
	{
		this.Consume(this._minMaxDoubleArray.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": double[] - Enumerable.Min/Max")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void FastMinMax_Double_Enumerable()
	{
		var result = (Minimum: Enumerable.Min(this._minMaxDoubleArray), Maximum: Enumerable.Max(this._minMaxDoubleArray));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": double[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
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
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastMinMax_Int32()
	{
		this.Consume(this._minMaxInt32Array.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": int[] - Enumerable.Min/Max")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void FastMinMax_Int32_Enumerable()
	{
		var result = (Minimum: Enumerable.Min(this._minMaxInt32Array), Maximum: Enumerable.Max(this._minMaxInt32Array));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": int[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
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
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastMinMax_Single()
	{
		this.Consume(this._minMaxSingleArray.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": float[] - Enumerable.Min/Max")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void FastMinMax_Single_Enumerable()
	{
		var result = (Minimum: Enumerable.Min(this._minMaxSingleArray), Maximum: Enumerable.Max(this._minMaxSingleArray));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": float[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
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

	[Benchmark(Description = nameof(ArrayExtensions.FastProcessor) + ": Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastProcessorVal()
	{
		var count = 0;

		this._personValArray.FastProcessor(_ => count++);

		this.Consume(count);
	}


	[Benchmark(Description = nameof(ArrayExtensions.FastSum) + ": byte[]")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastSum()
	{
		this.Consume(this._byteArray.FastSum());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastSum) + ": Enumerable.Sum()")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void FastSum_Enumerable_Sum()
	{
		var result = Enumerable.Sum(this._byteArray, static value => (long)value);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastSum) + ": Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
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
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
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

	[Benchmark(Description = nameof(ArrayExtensions.GenerateHashCode) + " : Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void GenerateHashCode_Ref()
	{
		this.Consume(this._personRefArray.GenerateHashCode());
	}

	[Benchmark(Description = nameof(ArrayExtensions.GenerateHashCode) + " : Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void GenerateHashCode_Val()
	{
		this.Consume(this._personValArray.GenerateHashCode());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastHashData) + ": byte[]")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void HashDataFastHashData()
	{
		this.Consume(this._byteArray.FastHashData());
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": With Predicate - Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void HasItemsWithPredicateVal()
	{
		this.Consume(this._personValArray.IsNotEmpty(p => p.LastName.IsNotEmpty()));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IndexOf) + ": Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void IndexOfRefReference()
	{
		this.Consume(this._personRefArray.IndexOf(this.PersonRef01));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IndexOf) + ": Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void IndexOfRefValue()
	{
		this.Consume(this._personValArray.IndexOf(this.PersonVal01));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": as Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void IsNotEmptyRef()
	{
		this.Consume(this._personRefArray.IsNotEmpty());
	}


	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void IsNotEmptyVal()
	{
		this.Consume(this._personValArray.IsNotEmpty());
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": With Count - Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void IsNotEmptyWithCountRef()
	{
		this.Consume(this._personRefArray.IsNotEmpty(this.Count));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": With Count - Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void IsNotEmptyWithCountVal()
	{
		this.Consume(this._personValArray.IsNotEmpty(this.Count));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": With Predicate - Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void IsNotEmptyWithPredicateRef()
	{
		this.Consume(this._personRefArray.IsNotEmpty(p => p.LastName.IsNotEmpty()));
	}

	[Benchmark(Description = nameof(ArrayExtensions.LastIndexOf) + ": Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void LastIndexOfRefReference()
	{
		this.Consume(this._personRefArray.LastIndexOf(this.PersonRef01));
	}

	[Benchmark(Description = nameof(ArrayExtensions.LastIndexOf) + ": Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void LastIndexOfVal()
	{
		this.Consume(this._personValArray.LastIndexOf(this.PersonVal01));
	}

	[Benchmark(Description = nameof(ArrayExtensions.PerformAction) + " :Record")]
	[BenchmarkCategory(Categories.ReferenceType)]
	public void PerformActionRecord()
	{
		var byteArray = this._personRecordArray;
		var sb = new StringBuilder();

		byteArray.PerformAction((person) =>
		{
			_ = sb.Append(CultureInfo.CurrentCulture, $"{person.PropertiesToString()}|");
		});

		this.Consume(sb.ToString());
	}

	[Benchmark(Description = nameof(ArrayExtensions.PerformAction) + " : Record (Comparison)")]
	[BenchmarkCategory(Categories.Array, Categories.RecordType, Categories.ForComparison)]
	public void PerformActionRecordComparison_ForComparison()
	{
		var people = this._personRecordArray;
		var sb = new StringBuilder();

		for (var index = 0; index < people.LongLength; index++)
		{
			_ = sb.Append(CultureInfo.CurrentCulture, $"{people[index].GetHashCode()}-");
		}

		this.Consume(sb.ToString());
	}

	[Benchmark(Description = nameof(ArrayExtensions.PerformAction) + " :Ref")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void PerformActionRef()
	{
		var sb = new StringBuilder();

		this._personRefArray.PerformAction((person) => _ = sb.Append(CultureInfo.CurrentCulture, $"{person.GetHashCode()}-"));

		this.Consume(sb.ToString());
	}

	[Benchmark(Description = nameof(ArrayExtensions.PerformAction) + " :Ref (Comparison)")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType, Categories.ForComparison)]
	public void PerformActionRefComparison_ForComparison()
	{
		var people = this._personRefArray;
		var sb = new StringBuilder();

		for (var index = 0; index < people.LongLength; index++)
		{
			_ = sb.Append(CultureInfo.CurrentCulture, $"{people[index].GetHashCode()}-");
		}

		this.Consume(sb.ToString());
	}

	[Benchmark(Description = nameof(ArrayExtensions.PerformAction) + " :Val")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void PerformActionVal()
	{
		var people = this._personValArray;
		var sb = new StringBuilder();

		people.PerformAction((person) => _ = sb.Append(CultureInfo.CurrentCulture, $"{person.GetHashCode()}-"));

		this.Consume(sb.ToString());
	}

	[Benchmark(Description = nameof(ArrayExtensions.PerformAction) + " :Val (Comparison)")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void PerformActionValComparison_ForComparison()
	{
		var people = this._personValArray;
		var sb = new StringBuilder();

		for (var index = 0; index < people.LongLength; index++)
		{
			_ = sb.Append(CultureInfo.CurrentCulture, $"{people[index].GetHashCode()}-");
		}

		this.Consume(sb.ToString());
	}

	[Benchmark(Description = "Select Items: ArraySegment-HalfCount")]
	[BenchmarkCategory(Categories.Collections, Categories.ForComparison)]
	public void SelectItemsArraySegment_ForComparison()
	{
		var result = new ArraySegment<Person>(this._personRefArray, 0, this.HalfCount).ToArray();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastSelectItems) + ": Half Count")]
	[BenchmarkCategory(Categories.Collections)]
	public void SelectItemsFastSelectItems()
	{
		var result = this._personRefArray.FastSelectItems(0, this.HalfCount);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastSelectItems) + ": Value - Half Count")]
	[BenchmarkCategory(Categories.Collections, Categories.ValueType)]
	public void SelectItemsFastSelectItemsVal()
	{
		var result = this._personValArray.FastSelectItems(0, this.HalfCount);

		this.Consume(result);
	}

	public override void Setup()
	{
		base.Setup();

		this._personRecordArray = this.GetPersonRecordArray();
		this._personRefArray = this.GetPersonRefArray();
		this._personRefArrayHalf = [.. this.GetPersonRefArray().Take(this.HalfCount)];
		this._personValArray = this.GetPersonValArray();
		this._personValArrayHalf = [.. this.GetPersonValArray().Take(this.HalfCount)];
		this._byteArray = this.GetByteArray(this.Count);
		this._intArray = Enumerable.Range(1, this.Count).ToArray();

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

		this.SetupFastAverageArrays();
		this.SetupFastCountArrays();
		this.SetupFastIndexesOfArrays();

		this._personRefArrayWithDups = this.GetPersonRefArray();

		var personDups = this.GetPersonRefArray().ToList();
		_ = personDups.AddRange(this.GetPersonRefArray().Take(this.HalfCount), false);
		_ = this._personRefArrayWithDups = [.. personDups];

		LogInfo($"PersonRecordArray: {this._personRecordArray.Length}");
		LogInfo($"PersonRefArray: {this._personRefArray.Length}");
		LogInfo($"PersonValArray: {this._personValArray.Length}");
	}

	[Benchmark(Description = nameof(ArrayExtensions.ToDistinct) + " : Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void ToDistinctRef()
	{
		this.Consume(this._personRefArrayWithDups.ToDistinct());
	}

	[Benchmark(Description = nameof(ArrayExtensions.ToDistinct) + " : Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void ToDistinctVal()
	{
		this.Consume(this._personValArray.ToDistinct());
	}

	[Benchmark(Description = nameof(ArrayExtensions.ToFrozenSet) + " : Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void ToFrozenSetRef()
	{
		this.Consume(this._personRefArray.ToFrozenSet());
	}

	[Benchmark(Description = nameof(ArrayExtensions.ToFrozenSet) + " : Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void ToFrozenSetVal()
	{
		this.Consume(this._personValArray.ToFrozenSet());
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

	private void SetupFastIndexesOfArrays()
	{
		// Reproduce the experimental benchmark data without changing FastCount datasets.
		// Index by match percentage so unrelated benchmarks do not gain a Params dimension.
		this._fastIndexesOfByteArrays = new byte[101][];
		this._fastIndexesOfDoubleArrays = new double[101][];
		this._fastIndexesOfInt32Arrays = new int[101][];
		this._fastIndexesOfSingleArrays = new float[101][];

		foreach (var matchPercent in new[] { 0, 10, 50, 100 })
		{
			var random = new Random(12345);
			var matchCount = (int)((long)this.Count * matchPercent / 100);
			var bytes = new byte[this.Count];
			var doubles = new double[this.Count];
			var integers = new int[this.Count];
			var singles = new float[this.Count];

			for (var index = 0; index < bytes.Length; index++)
			{
				var value = random.Next(0, 256);
				bytes[index] = index < matchCount ? (byte)42 : (byte)(value == 42 ? 43 : value);
			}

			// Fisher-Yates shuffle preserves the exact number of matches.
			for (var index = bytes.Length - 1; index > 0; index--)
			{
				var other = random.Next(index + 1);
				(bytes[index], bytes[other]) = (bytes[other], bytes[index]);
			}

			var expected = new int[matchCount];
			var written = 0;

			for (var index = 0; index < bytes.Length; index++)
			{
				integers[index] = bytes[index];
				singles[index] = bytes[index];
				doubles[index] = bytes[index];

				if (bytes[index] == 42)
				{
					expected[written++] = index;
				}
			}

			if (written != matchCount)
			{
				throw new InvalidOperationException($"FastIndexesOf dataset validation failed at {matchPercent}% matches.");
			}

			this._fastIndexesOfByteArrays[matchPercent] = bytes;
			this._fastIndexesOfDoubleArrays[matchPercent] = doubles;
			this._fastIndexesOfInt32Arrays[matchPercent] = integers;
			this._fastIndexesOfSingleArrays[matchPercent] = singles;

			// Validate every returned index and its order outside the measured operations.
			if (!System.MemoryExtensions.SequenceEqual((ReadOnlySpan<int>)expected, bytes.FastIndexesOf((byte)42)))
			{
				throw new InvalidOperationException($"FastIndexesOf validation failed for byte[] at {matchPercent}% matches.");
			}

			if (!System.MemoryExtensions.SequenceEqual((ReadOnlySpan<int>)expected, doubles.FastIndexesOf(42)))
			{
				throw new InvalidOperationException($"FastIndexesOf validation failed for double[] at {matchPercent}% matches.");
			}

			if (!System.MemoryExtensions.SequenceEqual((ReadOnlySpan<int>)expected, integers.FastIndexesOf(42)))
			{
				throw new InvalidOperationException($"FastIndexesOf validation failed for int[] at {matchPercent}% matches.");
			}

			if (!System.MemoryExtensions.SequenceEqual((ReadOnlySpan<int>)expected, singles.FastIndexesOf(42)))
			{
				throw new InvalidOperationException($"FastIndexesOf validation failed for float[] at {matchPercent}% matches.");
			}
		}
	}
}
