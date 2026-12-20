// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Benchmarking
// Author           : David McCarter
// Created          : 12-20-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-20-2026
// ***********************************************************************
// <copyright file="BoundaryCountBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Benchmarks selected power-of-two boundaries using caller-supplied data.
// </summary>
// ***********************************************************************
using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Core.DataAnnotations;

namespace DotNetTips.Spargine.Benchmarking;

/// <summary>
/// Benchmarks selected power-of-two boundaries using caller-supplied data.
/// </summary>
[Information(Documentation = "https://bit.ly/BenchmarkLikeDotNetDave", Status = Status.New)]
public class BoundaryCountBenchmark : Benchmark
{
	/// <summary>
	/// Gets or sets the number of elements for the current benchmark case.
	/// </summary>
	[ParamsSource(typeof(BenchmarkCounts), nameof(BenchmarkCounts.Boundaries))]
	public int Count { get; set; }

	/// <summary>
	/// Logs the selected count and runs the standard benchmark setup.
	/// </summary>
	public override void Setup()
	{
		LogInfo($"Count={this.Count}: {nameof(BoundaryCountBenchmark)}");

		base.Setup();
	}
}
