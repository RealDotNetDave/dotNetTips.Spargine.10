// ***********************************************************************
// Assembly         : dotNetTips.Spargine.Tester.BenchmarkTests
// Author           : David McCarter
// Created          : 12-21-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-21-2026
// ***********************************************************************
// <copyright file="RandomDataOrderingBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary>Measures complete sorts of reference, record and value-type people.</summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Tester.Models.RefTypes;

using ValuePerson = DotNetTips.Spargine.Tester.Models.ValueTypes.Person;

namespace DotNetTips.Spargine.Tester.BenchmarkTests;

/// <summary>
/// Sorts preloaded arrays by last name. Each result includes materialization of the sorted array.
/// </summary>
[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
public class RandomDataOrderingBenchmark : LargeCollectionBenchmark
{
	private Person[] _people = [];
	private PersonRecord[] _records = [];
	private ValuePerson[] _values = [];

	[Benchmark(Description = "OrderBy(): Ref")]
	public Person[] PersonOrderByBenchmark()
	{
		return [.. this._people.OrderBy(static person => person.LastName)];
	}

	[Benchmark(Description = "OrderBy(): Record")]
	[BenchmarkCategory(Categories.RecordType)]
	public PersonRecord[] PersonRecordOrderBy()
	{
		return [.. this._records.OrderBy(static person => person.LastName)];
	}

	[Benchmark(Description = "OrderBy(): Val")]
	[BenchmarkCategory(Categories.ValueType)]
	public ValuePerson[] PersonValOrderBy()
	{
		return [.. this._values.OrderBy(static person => person.LastName)];
	}

	/// <inheritdoc/>
	public override void Setup()
	{
		base.Setup();

		this._people = this.GetPersonRefArray();
		this._records = this.GetPersonRecordArray();
		this._values = this.GetPersonValArray();
	}
}
