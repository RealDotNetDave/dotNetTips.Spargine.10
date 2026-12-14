// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-14-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-14-2026
// ***********************************************************************
// <copyright file="ArrayBenchmarkRoutineFilter.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary></summary>
// ***********************************************************************
using BenchmarkDotNet.Filters;
using BenchmarkDotNet.Running;



namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Restricts array benchmarks to representative collection sizes for routine testing.
/// </summary>
public sealed class ArrayBenchmarkRoutineFilter : IFilter
{
	public bool Predicate(BenchmarkCase benchmarkCase)
	{
		return benchmarkCase.Parameters.Items.Any(static parameter => parameter.Name == "Count" && parameter.Value is int count && count is 64 or 1024 or 8192);
	}
}
