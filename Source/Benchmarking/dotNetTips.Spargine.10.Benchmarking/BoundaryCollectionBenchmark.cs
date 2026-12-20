// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Benchmarking
// Author           : David McCarter
// Created          : 12-20-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-20-2026
// ***********************************************************************
// <copyright file="BoundaryCollectionBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Benchmarks selected power-of-two boundaries using preloaded collections.
// </summary>
// ***********************************************************************
using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Core.DataAnnotations;
using DotNetTips.Spargine.Tester.Models.RefTypes;

namespace DotNetTips.Spargine.Benchmarking;

/// <summary>
/// Benchmarks selected power-of-two boundaries using preloaded collections.
/// </summary>
[Information(Documentation = "https://bit.ly/BenchmarkLikeDotNetDave", Status = Status.New)]
public class BoundaryCollectionBenchmark : CollectionBenchmark
{
	/// <summary>
	/// Initializes a new instance of the <see cref="BoundaryCollectionBenchmark"/> class.
	/// </summary>
	public BoundaryCollectionBenchmark() : base(BenchmarkCounts.Boundaries[^1]) => LogInfo($"Max Count={this.MaxCount}: {nameof(BoundaryCollectionBenchmark)}.");

	/// <summary>
	/// Gets or sets the number of elements for the current benchmark case.
	/// </summary>
	[ParamsSource(typeof(BenchmarkCounts), nameof(BenchmarkCounts.Boundaries))]
	public int Count { get; set; }

	/// <summary>
	/// Sets the collection size before the inherited setup loads the test data.
	/// </summary>
	public override void Setup()
	{
		LogInfo($"Count={this.Count}: {nameof(BoundaryCollectionBenchmark)}");

		this.MaxCount = this.Count;
		base.Setup();
	}

	// A single element gives a half count of zero. The data generator can substitute sample data for zero.
	/// <inheritdoc/>
	protected override PersonRecord[] GetPersonRecordCollectionToInsert() =>
		this.HalfCount == 0 ? [] : base.GetPersonRecordCollectionToInsert();

	/// <inheritdoc/>
	protected override Person[] GetPersonRefCollectionToInsert() =>
		this.HalfCount == 0 ? [] : base.GetPersonRefCollectionToInsert();

	/// <inheritdoc/>
	protected override Tester.Models.ValueTypes.Person[] GetPersonValCollectionToInsert() =>
		this.HalfCount == 0 ? [] : base.GetPersonValCollectionToInsert();
}
