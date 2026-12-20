// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Benchmarking
// Author           : David McCarter
// Created          : 12-20-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-20-2026
// ***********************************************************************
// <copyright file="LargeObjectHeapCollectionBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Benchmarks the estimated large object heap transition using preloaded collections.
// </summary>
// ***********************************************************************
using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Core.DataAnnotations;
using DotNetTips.Spargine.Tester.Models.RefTypes;

namespace DotNetTips.Spargine.Benchmarking;

/// <summary>
/// Benchmarks the estimated large object heap transition using preloaded collections.
/// </summary>
/// <remarks>The default counts target an exactly sized array of person references.</remarks>
[Information(Documentation = "https://bit.ly/BenchmarkLikeDotNetDave", Status = Status.New)]
public class LargeObjectHeapCollectionBenchmark : CollectionBenchmark
{
	/// <summary>
	/// Initializes a new instance of the <see cref="LargeObjectHeapCollectionBenchmark"/> class.
	/// </summary>
	public LargeObjectHeapCollectionBenchmark() : base(BenchmarkCounts.LargeObjectHeap<Person>()[^1]) => LogInfo($"Max Count={this.MaxCount}: {nameof(LargeObjectHeapCollectionBenchmark)}.");

	/// <summary>
	/// Gets or sets the number of elements for the current benchmark case.
	/// </summary>
	[ParamsSource(nameof(Counts))]
	public int Count { get; set; }

	/// <summary>
	/// Gets the counts for an exactly sized array. Override to target a different allocation pattern.
	/// </summary>
	public virtual IEnumerable<int> Counts => BenchmarkCounts.LargeObjectHeap<Person>();

	/// <summary>
	/// Sets the collection size before the inherited setup loads the test data.
	/// </summary>
	public override void Setup()
	{
		LogInfo($"Count={this.Count}: {nameof(LargeObjectHeapCollectionBenchmark)}");

		this.MaxCount = this.Count;
		base.Setup();
	}
}
