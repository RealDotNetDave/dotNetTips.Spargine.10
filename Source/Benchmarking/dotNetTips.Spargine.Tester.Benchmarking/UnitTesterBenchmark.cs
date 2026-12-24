// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Tester.BenchmarkTests
// Author           : Copilot Agent
// Created          : 06-10-2025
//
// Last Modified By : David McCarter
// Last Modified On : 12-22-2026
// ***********************************************************************
// <copyright file="UnitTesterBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Measures the UnitTester timing helper without file I/O.</summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;

namespace DotNetTips.Spargine.Tester.BenchmarkTests;

[MemoryDiagnoser]
[BenchmarkCategory("MeasureAction")]
public class UnitTesterBenchmark : Benchmark
{
	private BenchmarkUnitTester _tester = null!;

	[Benchmark(Description = "MeasureAction: printResult=false")]
	public TimeSpan MeasureActionPrintFalse() =>
		this._tester.MeasureAction(static () => { }, printResult: false, "Bench");

	[Benchmark(Description = "MeasureAction: printResult=true")]
	public TimeSpan MeasureActionPrintTrue() =>
		this._tester.MeasureAction(static () => { }, printResult: true, "Bench");

	/// <inheritdoc/>
	public override void Setup()
	{
		base.Setup();
		this._tester = new BenchmarkUnitTester(this.CreateTemporaryDirectory().FullName);
	}
}

/// <summary>Provides a concrete tester for the timing and file benchmarks.</summary>
internal sealed class BenchmarkUnitTester(string outputDirectory) : UnitTester(outputDirectory);
