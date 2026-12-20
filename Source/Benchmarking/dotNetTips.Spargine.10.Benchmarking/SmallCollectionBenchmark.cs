// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Benchmarking
// Author           : David McCarter
// Created          : 07-28-2022
//
// Last Modified By : David McCarter
// Last Modified On : 12-20-2026
// ***********************************************************************
// <copyright file="SmallCollectionBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Provides the standard small counts for benchmarks that preload person and coordinate collections.
// </summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Core.DataAnnotations;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Benchmarking;

/// <summary>
/// Provides the standard small counts for benchmarks that preload person and coordinate collections.
/// </summary>
[Information(Documentation = "https://bit.ly/BenchmarkLikeDotNetDave", Status = Status.Available)]
public class SmallCollectionBenchmark : CollectionBenchmark
{

	/// <summary>
	/// Initializes a new instance of the <see cref="SmallCollectionBenchmark"/> class using the maximum value in <see cref="BenchmarkCounts.Small"/>.
	/// </summary>
	public SmallCollectionBenchmark() : base(BenchmarkCounts.Small[^1]) => LogInfo($"Max Count={this.MaxCount}: {nameof(SmallCollectionBenchmark)}.");

	/// <summary>
	/// Gets or sets the number of elements selected from <see cref="BenchmarkCounts.Small"/>.
	/// </summary>
	[ParamsSource(typeof(BenchmarkCounts), nameof(BenchmarkCounts.Small))]
	public int Count { get; set; }

	/// <summary>
	/// Sets the collection size before the inherited setup loads the test data.
	/// </summary>
	public override void Setup()
	{
		LogInfo($"Count={this.Count}: {nameof(SmallCollectionBenchmark)}");

		this.MaxCount = this.Count;

		base.Setup();
	}

}

