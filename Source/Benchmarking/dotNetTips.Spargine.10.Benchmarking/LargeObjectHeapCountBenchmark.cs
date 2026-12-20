// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Benchmarking
// Author           : David McCarter
// Created          : 12-20-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-20-2026
// ***********************************************************************
// <copyright file="LargeObjectHeapCountBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Benchmarks the estimated large object heap transition using caller-supplied data.
// </summary>
// ***********************************************************************
using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Core.DataAnnotations;

namespace DotNetTips.Spargine.Benchmarking;

/// <summary>
/// Benchmarks the estimated large object heap transition using caller-supplied data.
/// </summary>
/// <typeparam name="T">The element type of the array under test.</typeparam>
[Information(Documentation = "https://bit.ly/BenchmarkLikeDotNetDave", Status = Status.New)]
public class LargeObjectHeapCountBenchmark<T> : Benchmark
{
	/// <summary>
	/// Gets or sets the number of elements for the current benchmark case.
	/// </summary>
	[ParamsSource(nameof(Counts))]
	public int Count { get; set; }

	/// <summary>
	/// Gets the counts for an exactly sized array. Override to target a different allocation pattern.
	/// </summary>
	public virtual IEnumerable<int> Counts => BenchmarkCounts.LargeObjectHeap<T>();

	/// <summary>
	/// Logs the selected count and runs the standard benchmark setup.
	/// </summary>
	public override void Setup()
	{
		LogInfo($"Count={this.Count}: {nameof(LargeObjectHeapCountBenchmark<>)}");

		base.Setup();
	}
}
