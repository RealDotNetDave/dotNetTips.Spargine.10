// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 11-13-2021
//
// Last Modified By : David McCarter
// Last Modified On : 12-18-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsCollectionBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Globalization;
using System.Text;

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;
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
public class ArrayExtensionsCollectionBenchmark : LargeCollectionBenchmark
{
	private const int FastOperationBatchSize = 64;
	private byte[] _byteArray = default!;
	private Action<Tester.Models.ValueTypes.Person> _fastProcessorAction = default!;
	private int _fastProcessorCount;
	private int[] _intArray = default!;
	private PersonRecord[] _personRecordArray = default!;
	private Person[] _personRefArray = default!;
	private Person[] _personRefArrayDifferentFirst = default!;
	private Person[] _personRefArrayDifferentLast = default!;
	private Person[] _personRefArrayDifferentMiddle = default!;
	private Person[] _personRefArrayEqual = default!;
	private Person[] _personRefArrayHalf = default!;
	private Person[] _personRefArrayWithDups = default!;
	private Person[][] _personRefCheckInputs = default!;
	private Func<Person, bool> _personRefPredicate = default!;
	private Person[][] _personRefPredicateInputs = default!;
	private Tester.Models.ValueTypes.Person[] _personValArray = default!;
	private Tester.Models.ValueTypes.Person[] _personValArrayDifferentFirst = default!;
	private Tester.Models.ValueTypes.Person[] _personValArrayDifferentLast = default!;
	private Tester.Models.ValueTypes.Person[] _personValArrayDifferentMiddle = default!;
	private Tester.Models.ValueTypes.Person[] _personValArrayEqual = default!;
	private Tester.Models.ValueTypes.Person[] _personValArrayHalf = default!;
	private Tester.Models.ValueTypes.Person[] _personValArrayWithDups = default!;
	private Tester.Models.ValueTypes.Person[][] _personValCheckInputs = default!;
	private Func<Tester.Models.ValueTypes.Person, bool> _personValPredicate = default!;
	private Tester.Models.ValueTypes.Person[][] _personValPredicateInputs = default!;

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": Equal contents, different instances - Ref")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void AreEqualContentsRef()
	{
		this.Consume(this._personRefArray.AreEqual(this._personRefArrayEqual));
	}

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": Equal contents, different instances - Val")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void AreEqualContentsVal()
	{
		this.Consume(this._personValArray.AreEqual(this._personValArrayEqual));
	}

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": First element differs - Ref")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void AreEqualDifferentFirstRef()
	{
		this.Consume(this._personRefArray.AreEqual(this._personRefArrayDifferentFirst));
	}

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": First element differs - Val")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void AreEqualDifferentFirstVal()
	{
		this.Consume(this._personValArray.AreEqual(this._personValArrayDifferentFirst));
	}

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": Last element differs - Ref")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void AreEqualDifferentLastRef()
	{
		this.Consume(this._personRefArray.AreEqual(this._personRefArrayDifferentLast));
	}

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": Last element differs - Val")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void AreEqualDifferentLastVal()
	{
		this.Consume(this._personValArray.AreEqual(this._personValArrayDifferentLast));
	}

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": Middle element differs - Ref")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void AreEqualDifferentMiddleRef()
	{
		this.Consume(this._personRefArray.AreEqual(this._personRefArrayDifferentMiddle));
	}

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": Middle element differs - Val")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void AreEqualDifferentMiddleVal()
	{
		this.Consume(this._personValArray.AreEqual(this._personValArrayDifferentMiddle));
	}

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": Different lengths - Reference")]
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

	[Benchmark(Description = nameof(ArrayExtensions.AreEqual) + ": Different lengths - Value")]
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

	[Benchmark(Description = nameof(ArrayExtensions.AsReadOnlySpan) + ": Reference - Read last item")]
	[BenchmarkCategory(Categories.Span, Categories.ReferenceType)]
	public void AsReadOnlySpan_Ref()
	{
		var result = this._personRefArray.AsReadOnlySpan();
		this.Consume(result[^1].LastName);
	}

	[Benchmark(Description = nameof(ArrayExtensions.AsReadOnlySpan) + ": Value - Read last item")]
	[BenchmarkCategory(Categories.Span, Categories.ValueType)]
	public void AsReadOnlySpan_Val()
	{
		var result = this._personValArray.AsReadOnlySpan();
		this.Consume(result[^1].LastName);
	}

	[Benchmark(Description = nameof(ArrayExtensions.AsReadOnlySpan) + ": Reference - Read last item (Built-in comparison)")]
	[BenchmarkCategory(Categories.Span, Categories.ReferenceType, Categories.ForComparison)]
	public void AsReadOnlySpanBuiltInRef()
	{
		ReadOnlySpan<Person> result = this._personRefArray;
		this.Consume(result[^1].LastName);
	}

	[Benchmark(Description = nameof(ArrayExtensions.AsReadOnlySpan) + ": Value - Read last item (Built-in comparison)")]
	[BenchmarkCategory(Categories.Span, Categories.ValueType, Categories.ForComparison)]
	public void AsReadOnlySpanBuiltInVal()
	{
		ReadOnlySpan<Tester.Models.ValueTypes.Person> result = this._personValArray;
		this.Consume(result[^1].LastName);
	}

	[Benchmark(Description = nameof(Array.Clone) + ": Array as Record")]
	[BenchmarkCategory(Categories.Array, Categories.RecordType, Categories.ForComparison)]
	public void CloneArrayClonePersonRecord()
	{
		var result = (PersonRecord[])this._personRecordArray.Clone();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(Array.Clone) + ": Array as Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType, Categories.ForComparison)]
	public void CloneArrayClonePersonRef()
	{
		var result = (Person[])this._personRefArray.Clone();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(Array.Clone) + ": Array as Val")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void CloneArrayClonePersonVal()
	{
		var result = (Tester.Models.ValueTypes.Person[])this._personValArray.Clone();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastClone) + ": Array - Record")]
	[BenchmarkCategory(Categories.Array, Categories.RecordType)]
	public void CloneFastClonePersonRecord()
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

	[Benchmark(Description = nameof(ArrayExtensions.FastConvertToBytes) + " : int[]")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastConvertToBytes()
	{
		var result = this._intArray.FastConvertToBytes();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastLongCount) + ": Reference - Batched", OperationsPerInvoke = FastOperationBatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void FastLongCountArrayRef()
	{
		long sum = 0;

		foreach (var input in this._personRefCheckInputs)
		{
			sum += input.FastLongCount();
		}

		this.Consume(sum);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastLongCount) + ": Reference - Batched (Comparison)", OperationsPerInvoke = FastOperationBatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType, Categories.ForComparison)]
	public void FastLongCountArrayRefBuiltIn()
	{
		long sum = 0;

		foreach (var input in this._personRefCheckInputs)
		{
			sum += input.LongLength;
		}

		this.Consume(sum);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastLongCount) + ": Value - Batched", OperationsPerInvoke = FastOperationBatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastLongCountArrayVal()
	{
		long sum = 0;

		foreach (var input in this._personValCheckInputs)
		{
			sum += input.FastLongCount();
		}

		this.Consume(sum);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastLongCount) + ": Value - Batched (Comparison)", OperationsPerInvoke = FastOperationBatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void FastLongCountArrayValBuiltIn()
	{
		long sum = 0;

		foreach (var input in this._personValCheckInputs)
		{
			sum += input.LongLength;
		}

		this.Consume(sum);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastProcessor) + ": Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void FastProcessorVal()
	{
		this._fastProcessorCount = 0;
		this._personValArray.FastProcessor(this._fastProcessorAction);

		this.Consume(this._fastProcessorCount);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastProcessor) + ": Value - For loop (Comparison)")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void FastProcessorValComparison()
	{
		this._fastProcessorCount = 0;
		var people = this._personValArray;
		var action = this._fastProcessorAction;
		for (var index = 0; index < people.Length; index++)
		{
			action(people[index]);
		}

		this.Consume(this._fastProcessorCount);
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

	[Benchmark(Description = nameof(ArrayExtensions.IndexOf) + ": Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void IndexOfRefReference()
	{
		this.Consume(this._personRefArray.IndexOf(this.PersonRef01));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IndexOf) + ": Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void IndexOfValue()
	{
		this.Consume(this._personValArray.IndexOf(this.PersonVal01));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": Reference - Batched", OperationsPerInvoke = FastOperationBatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void IsNotEmptyRef()
	{
		var matches = 0;

		foreach (var input in this._personRefCheckInputs)
		{
			matches += input.IsNotEmpty() ? 1 : 0;
		}

		this.Consume(matches);
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": Reference - Batched (Comparison)", OperationsPerInvoke = FastOperationBatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType, Categories.ForComparison)]
	public void IsNotEmptyRefBuiltIn()
	{
		var matches = 0;

		foreach (var input in this._personRefCheckInputs)
		{
			matches += input.Length > 0 ? 1 : 0;
		}

		this.Consume(matches);
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": Value - Batched", OperationsPerInvoke = FastOperationBatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void IsNotEmptyVal()
	{
		var matches = 0;

		foreach (var input in this._personValCheckInputs)
		{
			matches += input.IsNotEmpty() ? 1 : 0;
		}

		this.Consume(matches);
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": Value - Batched (Comparison)", OperationsPerInvoke = FastOperationBatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void IsNotEmptyValBuiltIn()
	{
		var matches = 0;

		foreach (var input in this._personValCheckInputs)
		{
			matches += input.Length > 0 ? 1 : 0;
		}

		this.Consume(matches);
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + " - With Count: Reference - Batched", OperationsPerInvoke = FastOperationBatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void IsNotEmptyWithCountRef()
	{
		var expectedCount = this.Count;
		var matches = 0;

		foreach (var input in this._personRefCheckInputs)
		{
			matches += input.IsNotEmpty(expectedCount) ? 1 : 0;
		}

		this.Consume(matches);
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + " - With Count: Reference - Batched (Comparison)", OperationsPerInvoke = FastOperationBatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType, Categories.ForComparison)]
	public void IsNotEmptyWithCountRefBuiltIn()
	{
		var expectedCount = this.Count;
		var matches = 0;

		foreach (var input in this._personRefCheckInputs)
		{
			matches += input.Length == expectedCount ? 1 : 0;
		}

		this.Consume(matches);
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + " - With Count: Value - Batched", OperationsPerInvoke = FastOperationBatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void IsNotEmptyWithCountVal()
	{
		var expectedCount = this.Count;
		var matches = 0;

		foreach (var input in this._personValCheckInputs)
		{
			matches += input.IsNotEmpty(expectedCount) ? 1 : 0;
		}

		this.Consume(matches);
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + " - With Count: Value - Batched (Comparison)", OperationsPerInvoke = FastOperationBatchSize)]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void IsNotEmptyWithCountValBuiltIn()
	{
		var expectedCount = this.Count;
		var matches = 0;

		foreach (var input in this._personValCheckInputs)
		{
			matches += input.Length == expectedCount ? 1 : 0;
		}

		this.Consume(matches);
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": Predicate - Ref - First")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void IsNotEmptyWithPredicateRef()
	{
		this.Consume(this._personRefPredicateInputs[0].IsNotEmpty(this._personRefPredicate));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": Predicate - Ref - Last")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void IsNotEmptyWithPredicateRefLast()
	{
		this.Consume(this._personRefPredicateInputs[2].IsNotEmpty(this._personRefPredicate));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": Predicate - Ref - Middle")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void IsNotEmptyWithPredicateRefMiddle()
	{
		this.Consume(this._personRefPredicateInputs[1].IsNotEmpty(this._personRefPredicate));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": Predicate - Ref - NoMatch")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void IsNotEmptyWithPredicateRefNoMatch()
	{
		this.Consume(this._personRefPredicateInputs[3].IsNotEmpty(this._personRefPredicate));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": Predicate - Val - First")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void IsNotEmptyWithPredicateVal()
	{
		this.Consume(this._personValPredicateInputs[0].IsNotEmpty(this._personValPredicate));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": Predicate - Val - Last")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void IsNotEmptyWithPredicateValLast()
	{
		this.Consume(this._personValPredicateInputs[2].IsNotEmpty(this._personValPredicate));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": Predicate - Val - Middle")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void IsNotEmptyWithPredicateValMiddle()
	{
		this.Consume(this._personValPredicateInputs[1].IsNotEmpty(this._personValPredicate));
	}

	[Benchmark(Description = nameof(ArrayExtensions.IsNotEmpty) + ": Predicate - Val - NoMatch")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void IsNotEmptyWithPredicateValNoMatch()
	{
		this.Consume(this._personValPredicateInputs[3].IsNotEmpty(this._personValPredicate));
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
	[BenchmarkCategory(Categories.Array, Categories.RecordType)]
	public void PerformActionRecord()
	{
		var sb = new StringBuilder();
		this._personRecordArray.PerformAction(person => _ = sb.Append(CultureInfo.CurrentCulture, $"{person.GetHashCode()}-"));

		this.Consume(sb.ToString());
	}

	[Benchmark(Description = nameof(ArrayExtensions.PerformAction) + " : Record (Comparison)")]
	[BenchmarkCategory(Categories.Array, Categories.RecordType, Categories.ForComparison)]
	public void PerformActionRecordComparison()
	{
		var people = this._personRecordArray;
		var sb = new StringBuilder();

		for (var index = 0; index < people.Length; index++)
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
	public void PerformActionRefComparison()
	{
		var people = this._personRefArray;
		var sb = new StringBuilder();

		for (var index = 0; index < people.Length; index++)
		{
			_ = sb.Append(CultureInfo.CurrentCulture, $"{people[index].GetHashCode()}-");
		}

		this.Consume(sb.ToString());
	}

	[Benchmark(Description = nameof(ArrayExtensions.PerformAction) + " :Val")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void PerformActionVal()
	{
		var people = this._personValArray;
		var sb = new StringBuilder();

		people.PerformAction((person) => _ = sb.Append(CultureInfo.CurrentCulture, $"{person.GetHashCode()}-"));

		this.Consume(sb.ToString());
	}

	[Benchmark(Description = nameof(ArrayExtensions.PerformAction) + " :Val (Comparison)")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void PerformActionValComparison()
	{
		var people = this._personValArray;
		var sb = new StringBuilder();

		for (var index = 0; index < people.Length; index++)
		{
			_ = sb.Append(CultureInfo.CurrentCulture, $"{people[index].GetHashCode()}-");
		}

		this.Consume(sb.ToString());
	}

	[Benchmark(Description = "Select Items: ArraySegment-HalfCount")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType, Categories.ForComparison)]
	public void SelectItemsArraySegment()
	{
		var result = new ArraySegment<Person>(this._personRefArray, 0, this.HalfCount).ToArray();

		this.Consume(result);
	}

	[Benchmark(Description = "Select Items: ArraySegment-Value-HalfCount (Comparison)")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison)]
	public void SelectItemsArraySegmentVal()
	{
		var result = new ArraySegment<Tester.Models.ValueTypes.Person>(this._personValArray, 0, this.HalfCount).ToArray();
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastSelectItems) + ": Half Count")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void SelectItemsFastSelectItems()
	{
		var result = this._personRefArray.FastSelectItems(0, this.HalfCount);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastSelectItems) + ": Value - Half Count")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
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
		this._personRefArrayHalf = [.. this._personRefArray.Take(this.HalfCount)];
		this._personValArray = this.GetPersonValArray();
		this._personValArrayHalf = [.. this._personValArray.Take(this.HalfCount)];
		this._byteArray = this.GetByteArray(this.Count);
		this._intArray = [.. Enumerable.Range(1, this.Count)];

		this._fastProcessorAction = _ => this._fastProcessorCount++;
		this._personRefCheckInputs = CreateCheckInputs(this._personRefArray, this._personRefArrayHalf);
		this._personValCheckInputs = CreateCheckInputs(this._personValArray, this._personValArrayHalf);

		this._personRefArrayEqual = (Person[])this._personRefArray.Clone();
		this._personRefArrayDifferentFirst = CreateDifferentArray(this._personRefArray, 0);
		this._personRefArrayDifferentMiddle = CreateDifferentArray(this._personRefArray, this._personRefArray.Length / 2);
		this._personRefArrayDifferentLast = CreateDifferentArray(this._personRefArray, this._personRefArray.Length - 1);
		this._personValArrayEqual = (Tester.Models.ValueTypes.Person[])this._personValArray.Clone();
		this._personValArrayDifferentFirst = CreateDifferentArray(this._personValArray, 0);
		this._personValArrayDifferentMiddle = CreateDifferentArray(this._personValArray, this._personValArray.Length / 2);
		this._personValArrayDifferentLast = CreateDifferentArray(this._personValArray, this._personValArray.Length - 1);

		(this._personRefPredicateInputs, this._personRefPredicate) = CreatePredicateInputs(this._personRefArray);
		(this._personValPredicateInputs, this._personValPredicate) = CreatePredicateInputs(this._personValArray);

		this._personRefArrayWithDups = CreateArrayWithDuplicates(this._personRefArray);
		this._personValArrayWithDups = CreateArrayWithDuplicates(this._personValArray);

		LogInfo($"PersonRecordArray: {this._personRecordArray.Length}");
		LogInfo($"PersonRefArray: {this._personRefArray.Length}");
		LogInfo($"PersonValArray: {this._personValArray.Length}");
	}

	[Benchmark(Description = nameof(ArrayExtensions.ToDistinct) + ": Reference - Duplicate inputs")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void ToDistinctRef()
	{
		this.Consume(this._personRefArrayWithDups.ToDistinct());
	}

	[Benchmark(Description = nameof(ArrayExtensions.ToDistinct) + ": Value - Duplicate inputs")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void ToDistinctVal()
	{
		this.Consume(this._personValArrayWithDups.ToDistinct());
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

	private static T[] CreateArrayWithDuplicates<T>(T[] source)
	{
		var result = (T[])source.Clone();
		var half = source.Length / 2;
		Array.Copy(source, 0, result, half, source.Length - half);
		return result;
	}

	private static T[][] CreateCheckInputs<T>(T[] full, T[] half)
	{
		var inputs = new T[FastOperationBatchSize][];
		for (var index = 0; index < inputs.Length; index++)
		{
			inputs[index] = (index % 4) switch
			{
				0 => full,
				1 => half,
				2 => Array.Empty<T>(),
				_ => full
			};
		}

		return inputs;
	}

	private static T[] CreateDifferentArray<T>(T[] source, int index)
	{
		var comparer = EqualityComparer<T>.Default;
		var replacementIndex = Array.FindIndex(source, item => !comparer.Equals(item, source[index]));
		if (replacementIndex < 0)
		{
			throw new InvalidOperationException("The benchmark requires at least two distinct elements.");
		}

		var result = (T[])source.Clone();
		result[index] = source[replacementIndex];
		return result;
	}

	private static (T[][] Inputs, Func<T, bool> Predicate) CreatePredicateInputs<T>(T[] source)
	{
		var comparer = EqualityComparer<T>.Default;
		var target = source[0];
		var nonMatchIndex = Array.FindIndex(source, item => !comparer.Equals(item, target));
		if (nonMatchIndex < 0)
		{
			throw new InvalidOperationException("The predicate benchmark requires at least two distinct elements.");
		}

		var inputs = new T[4][];
		for (var index = 0; index < inputs.Length; index++)
		{
			inputs[index] = new T[source.Length];
			Array.Fill(inputs[index], source[nonMatchIndex]);
		}

		inputs[0][0] = target;
		inputs[1][source.Length / 2] = target;
		inputs[2][source.Length - 1] = target;
		return (inputs, item => comparer.Equals(item, target));
	}

}
