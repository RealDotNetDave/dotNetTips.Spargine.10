// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 11-13-2021
//
// Last Modified By : OpenAI Codex
// Last Modified On : 12-19-2026
// ***********************************************************************
// <copyright file="AssemblyExtensionsBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary>Benchmarks assembly discovery and instance creation.</summary>
// ***********************************************************************

using System;
using System.Linq;
using System.Reflection;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Diagnostics.Windows.Configs;
using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Measures reflection over the benchmark assembly. The filtered operations
/// share a contract with two lightweight implementations.
/// </summary>
/// <seealso cref="Benchmark" />
[BenchmarkCategory(Categories.Reflection)]
[MemoryDiagnoser]
[TailCallDiagnoser]
public class AssemblyExtensionsBenchmark : Benchmark
{
	private static readonly Assembly TargetAssembly = typeof(AssemblyExtensionsBenchmark).Assembly;
	private static readonly Type ContractType = typeof(IBenchmarkService);

	[Benchmark(Description = nameof(AssemblyExtensions.GetAllInterfaces))]
	[BenchmarkCategory(Categories.Reflection)]
	public void GetAllInterfaces()
	{
		var result = TargetAssembly.GetAllInterfaces();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(AssemblyExtensions.GetAllTypes))]
	[BenchmarkCategory(Categories.Reflection)]
	public void GetAllTypes()
	{
		var result = TargetAssembly.GetAllTypes();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(AssemblyExtensions.GetInstances))]
	[BenchmarkCategory(Categories.Reflection)]
	public void GetInstances()
	{
		// Enumeration performs the scan and activates each matching type.
		foreach (var instance in TargetAssembly.GetInstances<IBenchmarkService>())
		{
			this.Consume(instance);
		}
	}

	[Benchmark(Description = nameof(AssemblyExtensions.GetTypes))]
	[BenchmarkCategory(Categories.Reflection)]
	public void GetTypes()
	{
		var result = TargetAssembly.GetTypes(ContractType);

		this.Consume(result);
	}

	public override void Setup()
	{
		base.Setup();

		// Check the fixture outside the measured work, independent of discovery order.
		var allTypes = TargetAssembly.GetAllTypes();
		var matches = TargetAssembly.GetTypes(ContractType);
		var instances = TargetAssembly.GetInstances<IBenchmarkService>().ToArray();

		if (!TargetAssembly.GetAllInterfaces().Contains(ContractType) ||
			!allTypes.Contains(typeof(FirstService)) || !allTypes.Contains(typeof(SecondService)) ||
			matches.Count != 2 || !matches.Contains(typeof(FirstService)) || !matches.Contains(typeof(SecondService)) ||
			instances.Length != 2 || !instances.Any(static item => item is FirstService) ||
			!instances.Any(static item => item is SecondService))
		{
			throw new InvalidOperationException("Expected the benchmark service interface and both implementations to be discoverable and instantiable.");
		}
	}

	// Keep activation independent of the benchmark base class and its initialization.
	private interface IBenchmarkService
	{
	}

	private sealed class FirstService : IBenchmarkService
	{
	}

	private sealed class SecondService : IBenchmarkService
	{
	}
}
