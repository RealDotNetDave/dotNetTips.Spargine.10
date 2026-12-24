// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Tester.BenchmarkTests
// Author           : Copilot Agent
// Created          : 10-14-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-22-2026
// ***********************************************************************
// <copyright file="PersonValComparerByLastNameBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Benchmarks sorting value-type Person objects by LastName with PersonComparerByLastName versus OrderBy without a comparer.</summary>
// ***********************************************************************

using System;
using System.Linq;
using BenchmarkDotNet.Attributes;
using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Tester.Models.ValueTypes;
using DotNetTips.Spargine.Tester.Models.ValueTypes.Comparers;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.BenchmarkTests.Comparers;

/// <summary>
/// Benchmarks the value-type <see cref="PersonComparerByLastName"/>.
/// </summary>
[BenchmarkCategory(Categories.Collections, Categories.ValueType)]
[MemoryDiagnoser]
public class PersonValComparerByLastNameBenchmark : LargeCountBenchmark
{
	private readonly PersonComparerByLastName _comparer = new();
	private Person[] _people = [];

	[Benchmark(Description = "Order(): Comparer: Val: LastName", Baseline = true)]
	public Person[] OrderWithComparer() =>
		this._people.Order(this._comparer).ToArray();

	[Benchmark(Description = "OrderBy(): Ordinal keys: Val: LastName")]
	public Person[] OrderByWithoutComparer()
	{
		return this._people.OrderBy(static person => person.LastName, StringComparer.Ordinal).ToArray();
	}

	/// <inheritdoc/>
	public override void Setup()
	{
		base.Setup();
		this._people = PersonValSortFixture.Create(this.Count, repeatIds: false);
		PersonValSortFixture.CheckOrder(this.OrderWithComparer(), this.OrderByWithoutComparer(), this.Count);
	}
}
