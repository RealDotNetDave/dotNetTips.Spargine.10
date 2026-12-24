// ***********************************************************************
// Assembly         : dotNetTips.Spargine.Tester.BenchmarkTests
// Author           : David McCarter
// Created          : 08-02-2022
//
// Last Modified By : David McCarter
// Last Modified On : 12-22-2026
// ***********************************************************************
// <copyright file="RandomDataCollectionsBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary>Measures count-dependent data generation.</summary>
// ***********************************************************************

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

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
	private readonly Country _defaultCountry = CountryRepository.GetCountry(CountryName.UnitedStates)
		?? throw new InvalidOperationException("The United States benchmark country could not be loaded.");

	[Benchmark(Description = nameof(RandomData.GenerateAddressCollection) + ": Ref")]
	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<Address> GenerateAddressCollectionRef() =>
		RandomData.GenerateAddressCollection<Address>(this._defaultCountry, this.Count);

	[Benchmark(Description = nameof(RandomData.GenerateAddressCollection) + ": Record")]
	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<AddressRecord> GenerateAddressRecordCollection() =>
		RandomData.GenerateAddressCollection<AddressRecord>(this._defaultCountry, this.Count);

	[Benchmark(Description = nameof(RandomData.GenerateByteArray))]
	public byte[] GenerateByteArray() =>
		RandomData.GenerateByteArray(this.Count);

	[Benchmark(Description = nameof(RandomData.GenerateCoordinateCollection))]
	public ReadOnlyCollection<Coordinate> GenerateCoordinateCollection() =>
		RandomData.GenerateCoordinateCollection<Coordinate>(this.Count);

	[Benchmark(Description = nameof(RandomData.GenerateCreditCards))]
	public ReadOnlyCollection<string> GenerateCreditCards() =>
		RandomData.GenerateCreditCards(this.Count);

	[Benchmark(Description = nameof(RandomData.GenerateNonZeroByteArray))]
	public byte[] GenerateNonZeroByteArray() =>
		RandomData.GenerateNonZeroByteArray(this.Count);

	[Benchmark(Description = nameof(RandomData.GenerateNumber))]
	public string GenerateNumber() =>
		RandomData.GenerateNumber(this.Count);

	[Benchmark(Description = nameof(RandomData.GeneratePersonNames))]
	public ReadOnlyCollection<PersonName> GeneratePersonNames() =>
		RandomData.GeneratePersonNames(this.Count);

	[Benchmark(Description = nameof(RandomData.GeneratePersonRecordCollection))]
	[MethodImpl(MethodImplOptions.NoInlining)]
	public ReadOnlyCollection<PersonRecord> GeneratePersonRecordCollection() =>
		RandomData.GeneratePersonRecordCollection(this.Count);

	[Benchmark(Description = nameof(RandomData.GeneratePersonRefCollection) + ": Person")]
	[MethodImpl(MethodImplOptions.NoInlining)]
	public ReadOnlyCollection<Person> GeneratePersonRefCollection() =>
		RandomData.GeneratePersonRefCollection(this.Count);

	[Benchmark(Description = nameof(RandomData.GeneratePersonValCollection))]
	[MethodImpl(MethodImplOptions.NoInlining)]
	public ReadOnlyCollection<Models.ValueTypes.Person> GeneratePersonValCollection() =>
		RandomData.GeneratePersonValCollection(this.Count);

	[Benchmark(Description = nameof(RandomData.GenerateWord))]
	public string GenerateWord() =>
		RandomData.GenerateWord(this.Count);

	[Benchmark(Description = nameof(RandomData.GenerateWord) + ": MIN AND MAX CHAR")]
	public string GenerateWordMinMaxChar() =>
		RandomData.GenerateWord(this.Count, char.MinValue, char.MaxValue);

	[Benchmark(Description = nameof(RandomData.GenerateWord) + ": MIN AND MAX LENGTH")]
	public string GenerateWordMinMaxLength() =>
		RandomData.GenerateWord(this.Count, this.Count + 100);

	[Benchmark(Description = nameof(RandomData.GenerateWord) + ": MIN AND MAX LENGTH + CHAR")]
	public string GenerateWordMinMaxLengthChar() =>
		RandomData.GenerateWord(this.Count, this.Count + 100, char.MinValue, char.MaxValue);

	[Benchmark(Description = nameof(RandomData.GenerateWords))]
	public ReadOnlyCollection<string> GenerateWords() =>
		RandomData.GenerateWords(this.Count, 5, 10);
}
