// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Tester.BenchmarkTests
// Author           : Copilot Agent
// Created          : 06-10-2025
//
// Last Modified By : David McCarter
// Last Modified On : 12-23-2026
// ***********************************************************************
// <copyright file="UnitTesterFileBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Measures full UnitTester saves, with cleanup outside the timed operation.</summary>
// ***********************************************************************

using System.Reflection;

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Tester.Models.RefTypes;

namespace DotNetTips.Spargine.Tester.BenchmarkTests;

[BenchmarkCategory(Categories.IO)]
[InvocationCount(384, 1)]
public class UnitTesterFileBenchmark : Benchmark
{
	private static readonly Func<PropertyInfo, bool> _allProps = static _ => true;
	private string _outputDir = null!;
	private Person[] _people = [];
	private BenchmarkUnitTester _tester = null!;

	/// <summary>Remove only files inside the private output tree owned by this benchmark.</summary>
	[IterationCleanup]
	public void DeleteGeneratedFiles()
	{
		foreach (var file in Directory.EnumerateFiles(this._outputDir, "*", SearchOption.AllDirectories))
		{
			File.Delete(file);
		}
	}

	[Benchmark(Description = "SaveAsJsonToFile: with method name")]
	[BenchmarkCategory("SaveAsJsonToFile")]
	public string SaveAsJsonToFile()
	{
		return this._tester.SaveAsJsonToFile(this._people[0], "BenchmarkMethod");
	}

	[Benchmark(Description = "SaveAsJsonToFile: empty method name (random key)")]
	[BenchmarkCategory("SaveAsJsonToFile")]
	public string SaveAsJsonToFileNoMethod()
	{
		return this._tester.SaveAsJsonToFile(this._people[0], string.Empty);
	}

	[Benchmark(Description = "SaveToFile<T>(IEnumerable<T>): 100 items")]
	[BenchmarkCategory("SaveToFile")]
	public string SaveToFileCollection()
	{
		return this._tester.SaveToFile(this._people, _allProps, "BenchmarkMethod");
	}

	/// <inheritdoc/>
	public override void Setup()
	{
		base.Setup();
		this._outputDir = this.CreateTemporaryDirectory().FullName;
		this._tester = new BenchmarkUnitTester(this._outputDir);
		this._people = [.. RandomData.GeneratePersonRefCollection(100)];
	}
}
