// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Core.BenchmarkTests
// Author           : David McCarter
// Created          : 12-27-2022
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-01-2026
// ***********************************************************************
// <copyright file="ValidatorBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************
using System.Runtime.CompilerServices;

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Tester;
using DotNetTips.Spargine.Tester.Models.RefTypes;

namespace DotNetTips.Spargine.Core.BenchmarkTests;

[MemoryDiagnoser]
public class ValidatorBenchmark : Benchmark
{

	private const string TestString = "This IS a Test string.";

	private readonly IEnumerable<Person> _people = RandomData.GeneratePersonRefCollection(100).ToList();

	[Benchmark(Description = nameof(Validator.ArgumentDefined))]
	[BenchmarkCategory(Categories.Validation)]
	public void ArgumentDefined()
	{
		var value = Status.Available;

		var result = value.ArgumentDefined();

		this.Consume(result);
	}

	[Benchmark(Description = "Validating Empty/Null String: No Validation")]
	[BenchmarkCategory(Categories.Validation, Categories.ForComparison)]
	public void ArgumentNotNullOrEmpty_NoValidation_ForComparison()
	{
		_ = this.ValidateIsNullOrEmpty_Test_NoValidation(TestString);
	}

	[Benchmark(Description = "Validating Empty/Null String: Validation")]
	[BenchmarkCategory(Categories.Validation, Categories.ForComparison)]
	public void ArgumentNotNullOrEmpty_Validation_ForComparison()
	{
		_ = this.ValidateIsNullOrEmpty_Test_Validation(TestString);
	}

	[Benchmark(Description = "Validating Empty/Null String: Validation + Inlining")]
	[BenchmarkCategory(Categories.Validation, Categories.ForComparison)]
	public void ArgumentNotNullOrEmpty_Validation_Inlining_ForComparison()
	{
		_ = this.ValidateIsNullOrEmpty_Test_Validation_Inlining(TestString);
	}

	[Benchmark(Description = nameof(Validator.CheckIsNotNullOrWhiteSpace))]
	[BenchmarkCategory(Categories.Validation)]
	public void CheckIsNotNullOrWhiteSpace()
	{
		var result = TestString.CheckIsNotNullOrWhiteSpace();

		this.Consume(result);
	}

	[Benchmark(Description = "Validating Collection: No Validation")]
	[BenchmarkCategory(Categories.Validation, Categories.ForComparison)]
	public void CheckItemsExists_NoValidation_ForComparison()
	{
		_ = this.ValidateItemsExist_NoValidation(this._people);
	}

	[Benchmark(Description = "Validating Collection: Validation")]
	[BenchmarkCategory(Categories.Validation)]
	public void CheckItemsExists_Validation()
	{
		_ = this.ValidateItemsExist_Validation(this._people);
	}

	[Benchmark(Description = "Validating Collection: Validation + Inlining")]
	[BenchmarkCategory(Categories.Validation)]
	public void CheckItemsExists_Validation_Inlining()
	{
		_ = this.ValidateItemsExist_Validation_Inlining(this._people);
	}

	[Benchmark(Description = nameof(Validator.EnsureCountInRange))]
	[BenchmarkCategory(Categories.Validation)]
	public void EnsureCountInRange()
	{
		var result = this._people.EnsureCountInRange(1, int.MaxValue);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(Validator.EnsureInRange) + ": double")]
	[BenchmarkCategory(Categories.Validation)]
	public void EnsureInRangeDouble()
	{
		var result = 50.5d.EnsureInRange(0d, 100d);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(Validator.EnsureInRange) + ": int")]
	[BenchmarkCategory(Categories.Validation)]
	public void EnsureInRangeInt()
	{
		var result = 50.EnsureInRange(0, 100);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(Validator.EnsureInRange) + ": long")]
	[BenchmarkCategory(Categories.Validation)]
	public void EnsureInRangeLong()
	{
		var result = 50L.EnsureInRange(0L, 100L);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(Validator.EnsureNotEmpty))]
	[BenchmarkCategory(Categories.Validation)]
	public void EnsureNotEmpty()
	{
		var result = this._people.EnsureNotEmpty();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(Validator.EnsureNotNullOrEmpty))]
	[BenchmarkCategory(Categories.Validation)]
	public void EnsureNotNullOrEmpty()
	{
		var result = TestString.EnsureNotNullOrEmpty();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(Validator.EnsureNotNullOrWhiteSpace))]
	[BenchmarkCategory(Categories.Validation)]
	public void EnsureNotNullOrWhiteSpace()
	{
		var result = TestString.EnsureNotNullOrWhiteSpace();

		this.Consume(result);
	}

	private string ValidateIsNullOrEmpty_Test_NoValidation(string input)
	{
		var result = input;

		this.Consume(input);

		return result;
	}

	private string ValidateIsNullOrEmpty_Test_Validation(string input)
	{
		var result = input.ArgumentNotNullOrEmpty();

		this.Consume(input);

		return result;
	}

	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private string ValidateIsNullOrEmpty_Test_Validation_Inlining(string input)
	{
		var result = input.ArgumentNotNullOrEmpty();

		this.Consume(input);

		return result;
	}

	private bool ValidateItemsExist_NoValidation<T>(IEnumerable<T> input)
	{
		var result = true;

		this.Consume(input);

		return result;
	}

	private bool ValidateItemsExist_Validation<T>(IEnumerable<T> input)
	{
		var result = input.CheckItemsExists();

		this.Consume(input);

		return result;
	}

	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private bool ValidateItemsExist_Validation_Inlining<T>(IEnumerable<T> input)
	{
		var result = input.CheckItemsExists();

		this.Consume(input);

		return result;
	}

}
