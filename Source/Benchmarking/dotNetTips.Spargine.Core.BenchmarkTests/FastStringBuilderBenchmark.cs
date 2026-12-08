// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Core.BenchmarkTests
// Author           : David McCarter
// Created          : 03-06-2025
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-08-2026
// ***********************************************************************
// <copyright file="FastStringBuilderBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************
using System.Text;
using BenchmarkDotNet.Attributes;
using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Tester;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Core.BenchmarkTests;

[BenchmarkCategory(Categories.Strings)]
[MemoryDiagnoser]
public class FastStringBuilderBenchmark : Benchmark
{

	private string[] _words = default!;

	[Benchmark(Description = nameof(FastStringBuilder.Format))]
	[BenchmarkCategory(Categories.Strings)]
	public void Format()
	{
		var result = FastStringBuilder.Format("Word1 {0}, Word2 {1}, Word3 {1}", this._words);

		this.Consume(result);
	}

	[Benchmark(Description = "Format: SB.AppendFormat() for Comparison")]
	[BenchmarkCategory(Categories.Strings, Categories.ForComparison)]
	public void Format_ForComparison()
	{
		var sb = new StringBuilder();

		var result = sb.AppendFormat("Word1 {0}, Word2 {1}, Word3 {1}", this._words);

		this.Consume(result.ToString());
	}

	[Benchmark(Description = nameof(FastStringBuilder.FormatCurrentCulture))]
	[BenchmarkCategory(Categories.Strings, Categories.Globalization)]
	public void FormatCurrentCulture()
	{
		var result = FastStringBuilder.FormatCurrentCulture("Word1 {0}, Word2 {1}, Word3 {1}", this._words);

		this.Consume(result);
	}

	[Benchmark(Description = "FormatCurrentCulture: inline argument")]
	[BenchmarkCategory(Categories.Strings, Categories.Globalization)]
	public void FormatCurrentCultureInlineArgument()
	{
		var result = FastStringBuilder.FormatCurrentCulture("Value: {0:N1}", 1234.5);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(FastStringBuilder.FormatInvariant))]
	[BenchmarkCategory(Categories.Strings, Categories.Globalization)]
	public void FormatInvariant()
	{
		var result = FastStringBuilder.FormatInvariant("Word1 {0}, Word2 {1}, Word3 {1}", this._words);

		this.Consume(result);
	}

	[Benchmark(Description = "FormatInvariant: inline argument")]
	[BenchmarkCategory(Categories.Strings, Categories.Globalization)]
	public void FormatInvariantInlineArgument()
	{
		var result = FastStringBuilder.FormatInvariant("Value: {0:N1}", 1234.5);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(FastStringBuilder.Remove))]
	[BenchmarkCategory(Categories.Strings)]
	public void Remove()
	{
		var result = FastStringBuilder.Remove(this.LongTestString, "and");

		this.Consume(result);
	}

	[Benchmark(Description = "Remove: SB.Replace() with string.Empty for Comparison")]
	[BenchmarkCategory(Categories.Strings, Categories.ForComparison)]
	public void Remove_ForComparison()
	{
		var sb = new StringBuilder(this.LongTestString);

		var result = sb.Replace("and", string.Empty);

		this.Consume(result.ToString());
	}

	public override void Setup()
	{
		base.Setup();

		this._words = [.. RandomData.GenerateWords(3, 10, 10)];
	}
}
