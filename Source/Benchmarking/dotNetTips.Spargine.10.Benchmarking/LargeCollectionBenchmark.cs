// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Benchmarking
// Author           : David McCarter
// Created          : 11-13-2021
//
// Last Modified By : David McCarter
// Last Modified On : 11-29-2026
// ***********************************************************************
// <copyright file="LargeCollectionBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Provides the standard large counts for benchmarks that preload person and coordinate collections.
// </summary>
// ***********************************************************************
using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Core.DataAnnotations;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Benchmarking;

/// <summary>
/// Provides the standard large counts for benchmarks that preload person and coordinate collections.
/// </summary>
[Information(Documentation = "https://bit.ly/BenchmarkLikeDotNetDave", Status = Status.Available)]
public class LargeCollectionBenchmark : CollectionBenchmark
{

	/// <summary>
	/// Initializes a new instance of the <see cref="LargeCollectionBenchmark"/> class using the maximum value in <see cref="BenchmarkCounts.Large"/>.
	/// </summary>
	public LargeCollectionBenchmark() : base(BenchmarkCounts.Large[^1]) => LogInfo($"Max Count={this.MaxCount}: {nameof(LargeCollectionBenchmark)}.");

	/// <summary>
	/// Gets or sets the number of elements selected from <see cref="BenchmarkCounts.Large"/>.
	/// </summary>
	[ParamsSource(typeof(BenchmarkCounts), nameof(BenchmarkCounts.Large))]
	public int Count { get; set; }

	/// <summary>
	/// Sets the collection size before the inherited setup loads the test data.
	/// </summary>
	public override void Setup()
	{
		LogInfo($"Count={this.Count}: {nameof(LargeCollectionBenchmark)}");

		this.MaxCount = this.Count;
		base.Setup();
	}

}
