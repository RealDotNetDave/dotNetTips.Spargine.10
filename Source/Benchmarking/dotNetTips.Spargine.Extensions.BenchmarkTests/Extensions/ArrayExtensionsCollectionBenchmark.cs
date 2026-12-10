// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 11-13-2021
//
// Last Modified By : David McCarter
// Last Modified On : 12-10-2026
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
	private byte[] _byteArray = default!;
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

	[Benchmark(Description = nameof(ArrayExtensions.FastConvertToBytes) + " : int[]")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastConvertToBytes()
	{
		var result = this._intArray.FastConvertToBytes();

		this.Consume(result);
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


}
