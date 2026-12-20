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
// <summary></summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Core.DataAnnotations;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Benchmarking;

/// <summary>
/// Class LargeCountBenchmark.
/// Implements the <see cref="Benchmark" />
/// </summary>
/// <seealso cref="Benchmark" />
[Information(Status = Status.New, Documentation = "https://bit.ly/BenchmarkLikeDotNetDave")]
public class LargeCountBenchmark : Benchmark
{

	/// <summary>
	/// Gets or sets the collection count for the benchmark. This value determines the size of the collection to be used in the benchmark tests.
	/// Valid values are 64, 128, 256, 512, 1,024, 2,048, 4,096, and 8,192, allowing for a range of large collection sizes to be tested.
	/// </summary>
	/// <value>The collection count.</value>
	[Params(64, 128, 256, 512, 1024, 2048, 4096, 8192)]
	public int Count { get; set; }

	/// <summary>
	/// Performs setup operations specific to LargeCountBenchmark. This includes logging the current count before and after the base setup is called,
	/// and adjusting the MaxCount property to match the current Count. This method is called automatically by the BenchmarkDotNet framework before each benchmark run.
	/// </summary>
	public override void Setup()
	{
		LogInfo($"Count={this.Count}: {nameof(LargeCountBenchmark)}");

		base.Setup();
	}

}

