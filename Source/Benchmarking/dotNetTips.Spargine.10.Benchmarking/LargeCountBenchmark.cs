// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Benchmarking
// Author           : David McCarter
// Created          : 12-20-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-20-2026
// ***********************************************************************
// <copyright file="LargeCountBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Provides the standard large counts for benchmarks that supply their own data.
// </summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Core.DataAnnotations;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Benchmarking;

/// <summary>
/// Provides the standard large counts for benchmarks that supply their own data.
/// </summary>
/// <seealso cref="Benchmark" />
[Information(Status = Status.New, Documentation = "https://bit.ly/BenchmarkLikeDotNetDave")]
public class LargeCountBenchmark : Benchmark
{

	/// <summary>
	/// Gets or sets the number of elements selected from <see cref="BenchmarkCounts.Large"/>.
	/// </summary>
	[ParamsSource(typeof(BenchmarkCounts), nameof(BenchmarkCounts.Large))]
	public int Count { get; set; }

	/// <summary>
	/// Logs the selected count and runs the standard benchmark setup.
	/// </summary>
	public override void Setup()
	{
		LogInfo($"Count={this.Count}: {nameof(LargeCountBenchmark)}");

		base.Setup();
	}

}

