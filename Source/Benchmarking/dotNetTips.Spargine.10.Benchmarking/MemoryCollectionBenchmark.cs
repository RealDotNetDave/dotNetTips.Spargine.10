// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Benchmarking
// Author           : David McCarter
// Created          : 12-20-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-20-2026
// ***********************************************************************
// <copyright file="MemoryCollectionBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Benchmarks increasing working set sizes using preloaded collections.
// </summary>
// ***********************************************************************
using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Core.DataAnnotations;

namespace DotNetTips.Spargine.Benchmarking;

/// <summary>
/// Benchmarks increasing working set sizes using preloaded collections.
/// </summary>
[Information(Documentation = "https://bit.ly/BenchmarkLikeDotNetDave", Status = Status.New)]
public class MemoryCollectionBenchmark : CollectionBenchmark
{
	/// <summary>
	/// Initializes a new instance of the <see cref="MemoryCollectionBenchmark"/> class.
	/// </summary>
	public MemoryCollectionBenchmark() : base(BenchmarkCounts.CollectionMemory[^1]) => LogInfo($"Max Count={this.MaxCount}: {nameof(MemoryCollectionBenchmark)}.");

	/// <summary>
	/// Gets or sets the number of elements for the current benchmark case.
	/// </summary>
	[ParamsSource(typeof(BenchmarkCounts), nameof(BenchmarkCounts.CollectionMemory))]
	public int Count { get; set; }

	/// <summary>
	/// Sets the collection size before the inherited setup loads the test data.
	/// </summary>
	public override void Setup()
	{
		LogInfo($"Count={this.Count}: {nameof(MemoryCollectionBenchmark)}");

		this.MaxCount = this.Count;
		base.Setup();
	}
}
