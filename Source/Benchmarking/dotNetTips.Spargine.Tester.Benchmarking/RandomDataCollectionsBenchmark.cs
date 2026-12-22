// ***********************************************************************
// Assembly         : dotNetTips.Spargine.Tester.BenchmarkTests
// Author           : David McCarter
// Created          : 08-02-2022
//
// Last Modified By : David McCarter
// Last Modified On : 12-21-2026
// ***********************************************************************
// <copyright file="RandomDataCollectionsBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary>Measures count-dependent data generation.</summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;
using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Tester.Data;
using DotNetTips.Spargine.Tester.Data.Models;
using DotNetTips.Spargine.Tester.Models.RefTypes;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.BenchmarkTests;

/// <summary>
/// Measures data generation using the historical large counts without preloading collections.
/// </summary>
[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
public class RandomDataCollectionsBenchmark : LargeCountBenchmark
{
	private readonly Country DefaultCountry = CountryRepository.GetCountry(CountryName.UnitedStates)
		?? throw new System.InvalidOperationException("The United States benchmark country could not be loaded.");

	[Benchmark(Description = nameof(RandomData.GenerateAddressCollection) + ": Ref")]
	public void GenerateAddressCollectionRef()
	{
		var result = RandomData.GenerateAddressCollection<Address>(this.DefaultCountry, this.Count);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GenerateAddressCollection) + ": Record")]
	public void GenerateAddressRecordCollection()
	{
		var result = RandomData.GenerateAddressCollection<AddressRecord>(this.DefaultCountry, this.Count);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GenerateByteArray))]
	public void GenerateByteArray()
	{
		var result = RandomData.GenerateByteArray(this.Count);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GenerateCoordinateCollection))]
	public void GenerateCoordinateCollection()
	{
		var result = RandomData.GenerateCoordinateCollection<Coordinate>(this.Count);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GenerateCreditCards))]
	public void GenerateCreditCards()
	{
		var result = RandomData.GenerateCreditCards(this.Count);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GenerateNonZeroByteArray))]
	public void GenerateNonZeroByteArray()
	{
		var result = RandomData.GenerateNonZeroByteArray(this.Count);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GenerateNumber))]
	public void GenerateNumber()
	{
		var result = RandomData.GenerateNumber(this.Count);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GeneratePersonNames))]
	public void GeneratePersonNames()
	{
		var result = RandomData.GeneratePersonNames(this.Count);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GeneratePersonRecordCollection))]
	public void GeneratePersonRecordCollection()
	{
		var result = RandomData.GeneratePersonRecordCollection(this.Count);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GeneratePersonRefCollection) + ": Person")]
	public void GeneratePersonRefCollection()
	{
		var result = RandomData.GeneratePersonRefCollection(this.Count);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GeneratePersonValCollection))]
	public void GeneratePersonValCollection()
	{
		var result = RandomData.GeneratePersonValCollection(this.Count);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GenerateWord))]
	public void GenerateWord()
	{
		var result = RandomData.GenerateWord(this.Count);
		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GenerateWord) + ": MIN AND MAX CHAR")]
	public void GenerateWordMinMaxChar()
	{
		var result = RandomData.GenerateWord(this.Count, char.MinValue, char.MaxValue);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GenerateWord) + ": MIN AND MAX LENGTH")]
	public void GenerateWordMinMaxLength()
	{
		var result = RandomData.GenerateWord(this.Count, this.Count + 100);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GenerateWord) + ": MIN AND MAX LENGTH + CHAR")]
	public void GenerateWordMinMaxLengthChar()
	{
		var result = RandomData.GenerateWord(this.Count, this.Count + 100, char.MinValue, char.MaxValue);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(RandomData.GenerateWords))]
	public void GenerateWords()
	{
		var result = RandomData.GenerateWords(this.Count, 5, 10);

		this.Consume(result);
	}
}
