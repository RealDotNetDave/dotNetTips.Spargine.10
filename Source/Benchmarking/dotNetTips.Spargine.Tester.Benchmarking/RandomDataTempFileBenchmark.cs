// ***********************************************************************
// Assembly         : dotNetTips.Spargine.Tester.BenchmarkTests
// Author           : David McCarter
// Created          : 12-21-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-21-2026
// ***********************************************************************
// <copyright file="RandomDataTempFileBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary>Measures file generation in a dedicated temporary directory.</summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Loggers;

using DotNetTips.Spargine.Benchmarking;

namespace DotNetTips.Spargine.Tester.BenchmarkTests;

/// <summary>
/// Measures file creation and writing. Each operation writes Count bytes.
/// File removal runs outside the timed workload and only inside this case's private directory.
/// </summary>
[BenchmarkCategory(Categories.Collections, Categories.IO)]
[InvocationCount(256, 1)]
public class RandomDataTempFileBenchmark : LargeCountBenchmark
{
	private string _directory = null!;

	/// <summary>
	/// Removes the current batch. The inherited global cleanup removes the directory and any remaining files.
	/// </summary>
	[IterationCleanup]
	public void DeleteGeneratedFiles()
	{
		var fileCount = 0;

		foreach (var file in Directory.EnumerateFiles(this._directory, "*.dotnettips.temp"))
		{
			File.Delete(file);
			fileCount++;
		}

		ConsoleLogger.Default.WriteLine(LogKind.Info, $"Files deleted: {fileCount}.");
	}

	[Benchmark(Description = nameof(RandomData.GenerateTempFile))]
	public string GenerateTempFile()
	{
		return RandomData.GenerateTempFile(this._directory, this.Count);
	}

	/// <inheritdoc/>
	public override void Setup()
	{
		base.Setup();

		this._directory = this.CreateTemporaryDirectory().FullName;

		ConsoleLogger.Default.WriteLine(LogKind.Info, $"Temp Directory: {this._directory}");
	}
}
