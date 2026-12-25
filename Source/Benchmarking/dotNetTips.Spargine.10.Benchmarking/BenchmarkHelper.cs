// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Benchmarking
// Author           : David McCarter
// Created          : 01-01-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-25-2026
// ***********************************************************************
// <copyright file="BenchmarkHelper.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Provides utility methods for running BenchmarkDotNet benchmarks with
// minimal boilerplate, including assembly-wide benchmark discovery, selective
// benchmark execution, report saving, and audio completion feedback.
// </summary>
// ***********************************************************************

using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.Versioning;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Running;

using DotNetTips.Spargine.Benchmarking.Properties;
using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Core.DataAnnotations;
using DotNetTips.Spargine.Core.Diagnostics;
using DotNetTips.Spargine.Extensions;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Benchmarking;

/// <summary>
/// Provides utility methods for running BenchmarkDotNet benchmark tests.
/// This class simplifies the execution of benchmarks by providing convenient methods
/// to run all benchmarks in an assembly or specific benchmark types with custom configurations.
/// </summary>
/// <remarks>
/// <para>
/// The <see cref="BenchmarkHelper"/> class is designed to be used in Program.cs files of benchmark test projects.
/// It wraps the BenchmarkDotNet API to provide a more convenient interface for common benchmarking scenarios.
/// </para>
/// <para>
/// <strong>Key Features:</strong>
/// <list type="bullet">
/// <item><description>Automatic discovery and execution of all benchmarks in an assembly</description></item>
/// <item><description>Selective execution of specific benchmark types</description></item>
/// <item><description>Audio feedback for benchmark completion (success/error beeps)</description></item>
/// <item><description>Consistent logging of benchmark results to console</description></item>
/// <item><description>Support for custom BenchmarkDotNet configurations</description></item>
/// </list>
/// </para>
/// <para>
/// <strong>Typical Usage Pattern:</strong>
/// This class is intended to be used from Program.cs files in benchmark test projects
/// to execute benchmarks with minimal boilerplate code.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// // Basic usage in Program.cs
/// using BenchmarkDotNet.Configs;
/// using DotNetTips.Spargine.Benchmarking;
/// 
/// var config = DefaultConfig.Instance
///     .WithOptions(ConfigOptions.DisableOptimizationsValidator);
/// 
/// // Run all benchmarks in the calling assembly
/// BenchmarkHelper.RunAllBenchmarks(config);
/// 
/// // Or run specific benchmarks
/// BenchmarkHelper.RunBenchmarks(
///     config,
///     typeof(StringExtensionsBenchmark),
///     typeof(CollectionBenchmark)
/// );
/// 
/// // Provide audio feedback
/// BenchmarkHelper.PlaySuccessBeep();
/// </code>
/// </example>
/// <seealso cref="Benchmark"/>
[Information(description: nameof(BenchmarkHelper), Status = Status.Available, Documentation = "https://bit.ly/BenchmarkLikeDotNetDave")]
public static class BenchmarkHelper
{
	/// <summary>
	/// Plays an error beep sequence using system beep tones.
	/// Produces two beeps to indicate an error, failure, or problematic benchmark result.
	/// The second beep uses a high frequency for an extended duration to create an attention-grabbing alert tone.
	/// </summary>
	/// <remarks>
	/// The high frequency and long duration make this beep sequence distinctly different from the success beep,
	/// making it immediately recognizable as an error notification.
	/// Note: This method blocks the calling thread during beep playback and may not work in all environments
	/// (e.g., containerized applications or headless systems without audio hardware).
	/// </remarks>
	/// <example>
	/// <code>
	/// // Play error beep when a benchmark fails validation
	/// [GlobalCleanup]
	/// public void Cleanup()
	/// {
	///     if (benchmarkFailed)
	///     {
	///         Benchmark.PlayErrorBeep();
	///     }
	/// }
	/// </code>
	/// </example>
	[SupportedOSPlatform("windows")]
	[Information(description: nameof(PlayErrorBeep), Status = Status.Available)]
	public static void PlayErrorBeep()
	{
		Console.Beep(frequency: 800, duration: 300);
		Console.Beep(frequency: 400, duration: 400);
		Console.Beep(frequency: 400, duration: 800);
	}

	/// <summary>
	/// Plays a success beep sequence using system beep tones.
	/// Produces four consecutive beeps with increasing frequency and duration
	/// to indicate successful completion of a benchmark or operation.
	/// </summary>
	/// <remarks>
	/// The total duration of the sequence is approximately 6 seconds plus the default beep duration.
	/// Note: This method blocks the calling thread during beep playback and may not work in all environments
	/// (e.g., containerized applications or headless systems without audio hardware).
	/// </remarks>
	/// <example>
	/// <code>
	/// // Play success beep after completing a benchmark
	/// [GlobalCleanup]
	/// public void Cleanup()
	/// {
	///     Benchmark.PlaySuccessBeep();
	/// }
	/// </code>
	/// </example>
	[SupportedOSPlatform("windows")]
	[Information(description: nameof(PlaySuccessBeep), Status = Status.Available)]
	public static void PlaySuccessBeep()
	{
		Console.Beep(frequency: 500, duration: 300);
		Console.Beep(frequency: 600, duration: 400);
		Console.Beep(frequency: 800, duration: 1000);
	}

	/// <summary>
	/// Runs all benchmark tests found in the calling assembly using the specified configuration.
	/// </summary>
	/// <param name="config">
	/// The BenchmarkDotNet <see cref="IConfig"/> instance used to run the benchmarks.
	/// This controls jobs, diagnosers, exporters, loggers, and other execution settings.
	/// Must not be <c>null</c>.
	/// </param>
	/// <remarks>
	/// <para>
	/// This method is intended to be called from a benchmark project’s <c>Program.cs</c> file to
	/// execute every benchmark that derives from <see cref="Benchmark"/> in the calling assembly.
	/// It uses <see cref="Assembly.GetCallingAssembly"/> to discover all non-abstract classes
	/// assignable to <see cref="Benchmark"/> and then delegates execution to the private
	/// <see cref="Run(IConfig,bool,Type[],Assembly,string)"/> helper, which handles validation, timing,
	/// logging, and optional result persistence.
	/// </para>
	/// <para>
	/// The discovered benchmark types are filtered using:
	/// </para>
	/// <list type="bullet">
	/// <item><description><see cref="Type.IsClass"/> is <c>true</c> (only classes are considered).</description></item>
	/// <item><description><see cref="Type.IsAbstract"/> is <c>false</c> (abstract base benchmarks are skipped).</description></item>
	/// <item><description><see cref="Type"/> is assignable to <see cref="Benchmark"/>.</description></item>
	/// </list>
	/// <para>
	/// This overload passes <c>true</c> for the <c>saveResults</c> parameter, which causes
	/// <see cref="Run(IConfig,bool,Type[],Assembly,string)"/> to write the aggregated timing summary
	/// to the BenchmarkDotNet artifacts directory via <see cref="SaveReportToFile(IConfig,string,string)"/>,
	/// in addition to logging it to the console.
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentNullException">
	/// Thrown when <paramref name="config"/> is <c>null</c>.
	/// </exception>
	[Information(description: nameof(RunAllBenchmarks), Status = Status.Updated)]
	public static void RunAllBenchmarks([DisallowNull] IConfig config)
	{
		config = config.ArgumentNotNull();

		var callingAssembly = Assembly.GetCallingAssembly();
		var assemblyName = callingAssembly.GetName().Name;

		ConsoleLogger.Default.WriteLineInfo($"Discovering {nameof(Benchmark)}-derived classes in assembly: {assemblyName}");

		// Find all concrete classes that inherit from Benchmark in the calling assembly.
		// Cheap flag checks (IsClass, IsAbstract) short-circuit before the costlier IsAssignableFrom reflection call.
		var allTypes = callingAssembly.GetTypes();
		var benchmarkBaseType = typeof(Benchmark);
		var benchmarkTypes = new List<Type>(capacity: 16);

		for (var typeIndex = 0; typeIndex < allTypes.Length; typeIndex++)
		{
			var type = allTypes[typeIndex];

			if (type.IsClass && !type.IsAbstract && benchmarkBaseType.IsAssignableFrom(type)
				&& (!type.ContainsGenericParameters || (type.IsGenericTypeDefinition
					&& type.IsDefined(typeof(GenericTypeArgumentsAttribute), inherit: false))))
			{
				benchmarkTypes.Add(type);
			}
		}

		if (benchmarkTypes.Count == 0)
		{
			ConsoleLogger.Default.WriteLineInfo(
				$"No {nameof(Benchmark)}-derived benchmark classes found in assembly: {assemblyName}");
			return;
		}

		Run(config, saveResults: true, [.. benchmarkTypes], callingAssembly, filePrefix: null);
	}

	/// <summary>
	/// Runs all benchmarks in the entry (or calling) assembly via <see cref="BenchmarkSwitcher"/>, honoring
	/// BenchmarkDotNet command-line arguments so profilers and CI can filter and configure runs.
	/// </summary>
	/// <param name="config">The BenchmarkDotNet configuration. Must not be <c>null</c>.</param>
	/// <param name="args">The command-line arguments from <c>Program.cs</c>. Must not be <c>null</c>.</param>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="config"/> or <paramref name="args"/> is <c>null</c>.</exception>
	[Information(description: nameof(RunAllBenchmarks), Status = Status.Available)]
	public static void RunAllBenchmarks([DisallowNull] IConfig config, [DisallowNull] string[] args)
	{
		config = config.ArgumentNotNull();
		args = args.ArgumentNotNull();

		var assembly = Assembly.GetEntryAssembly() ?? Assembly.GetCallingAssembly();
		var benchmarkBaseType = typeof(Benchmark);
		var benchmarkTypes = new List<Type>(capacity: 16);

		foreach (var type in assembly.GetTypes())
		{
			if (type.IsClass && !type.IsAbstract && benchmarkBaseType.IsAssignableFrom(type)
				&& (!type.ContainsGenericParameters || (type.IsGenericTypeDefinition
					&& type.IsDefined(typeof(GenericTypeArgumentsAttribute), inherit: false))))
			{
				benchmarkTypes.Add(type);
			}
		}

		if (benchmarkTypes.Count == 0)
		{
			ConsoleLogger.Default.WriteLineInfo($"No {nameof(Benchmark)}-derived benchmark classes found in assembly: {assembly.GetName().Name}");
			return;
		}

		RunWithArguments(config, args, [.. benchmarkTypes]);
	}

	/// <summary>
	/// Runs the specified benchmark types using the provided BenchmarkDotNet configuration.
	/// Optionally saves a human-readable timing summary report to the BenchmarkDotNet artifacts directory.
	/// </summary>
	/// <param name="config">
	/// The BenchmarkDotNet <see cref="IConfig"/> instance used to run the benchmarks.
	/// This controls jobs, diagnosers, exporters, loggers, and other execution settings.
	/// Must not be <c>null</c>.
	/// </param>
	/// <param name="saveResults">
	/// When set to <c>true</c>, a consolidated timing summary produced by
	/// <see cref="PerformanceStopwatch.GetSummaryReport"/> is written to a file in the
	/// BenchmarkDotNet artifacts directory via <see cref="SaveReportToFile(IConfig, string, string)"/>.
	/// When <c>false</c>, the summary is only written to the console.
	/// </param>
	/// <param name="benchmarks">
	/// One or more benchmark <see cref="Type"/> objects to execute.
	/// Open generic definitions are expanded using <see cref="GenericTypeArgumentsAttribute"/>.
	/// Each resulting closed type must:
	/// <list type="bullet">
	/// <item><description>Inherit from <see cref="Benchmark"/></description></item>
	/// <item><description>Be defined in the calling assembly</description></item>
	/// <item><description>Contain at least one method decorated with <see cref="BenchmarkAttribute"/></description></item>
	/// </list>
	/// Passing <c>null</c> or an empty array results in an <see cref="ArgumentException"/>.
	/// </param>
	/// <remarks>
	/// <para>
	/// This overload is intended for selectively running a subset of benchmarks from a given
	/// assembly. It should typically be called from a benchmark project’s <c>Program.cs</c>:
	/// </para>
	/// <code>
	/// using BenchmarkDotNet.Configs;
	/// using DotNetTips.Spargine.Benchmarking;
	/// 
	/// var config = DefaultConfig.Instance
	///     .WithOptions(ConfigOptions.DisableOptimizationsValidator);
	/// 
	/// BenchmarkHelper.RunBenchmarks(
	///     config,
	///     saveResults: true,
	///     typeof(StringExtensionsBenchmark),
	///     typeof(CollectionExtensionsCollectionBenchmark));
	/// </code>
	/// <para>
	/// The method:
	/// </para>
	/// <list type="number">
	/// <item><description>Validates input arguments and ensures at least one benchmark type is provided.</description></item>
	/// <item><description>Resolves the calling assembly using <see cref="Assembly.GetCallingAssembly"/> to ensure benchmarks run in the correct context for diagnosers (for example, <see cref="MemoryDiagnoserAttribute"/>).</description></item>
	/// <item><description>Delegates to a private <c>Run</c> helper that validates each type (inheritance and assembly), runs each benchmark type via BenchmarkRunner.Run(Type, IConfig), and aggregates timing information with <see cref="PerformanceStopwatch"/>.</description></item>
	/// </list>
	/// </remarks>
	/// <exception cref="ArgumentException">
	/// Thrown when:
	/// <list type="bullet">
	/// <item><description><paramref name="benchmarks"/> is <c>null</c> or empty.</description></item>
	/// <item><description>Any provided type does not inherit from <see cref="Benchmark"/> or is not defined in the calling assembly.</description></item>
	/// </list>
	/// </exception>
	[Information(description: nameof(RunBenchmarks), Status = Status.Available)]
	public static void RunBenchmarks([DisallowNull] IConfig config, bool saveResults, [DisallowNull] params Type[] benchmarks)
	{
		config = config.ArgumentNotNull();
		benchmarks = benchmarks.ArgumentItemsExists();

		Run(config, saveResults, benchmarks, Assembly.GetCallingAssembly(), filePrefix: null);
	}

	/// <summary>
	/// Runs the specified benchmark types via <see cref="BenchmarkSwitcher"/>, honoring BenchmarkDotNet
	/// command-line arguments so profilers and CI can filter and configure runs.
	/// </summary>
	/// <param name="config">The BenchmarkDotNet configuration. Must not be <c>null</c>.</param>
	/// <param name="args">The command-line arguments from <c>Program.cs</c>. Must not be <c>null</c>.</param>
	/// <param name="benchmarks">One or more benchmark types to run.</param>
	/// <exception cref="ArgumentNullException">Thrown when an argument is <c>null</c>.</exception>
	[Information(description: nameof(RunBenchmarks), Status = Status.Available)]
	public static void RunBenchmarks([DisallowNull] IConfig config, [DisallowNull] string[] args, [DisallowNull] params Type[] benchmarks)
	{
		config = config.ArgumentNotNull();
		args = args.ArgumentNotNull();
		benchmarks = benchmarks.ArgumentItemsExists();

		RunWithArguments(config, args, benchmarks);
	}

	/// <summary>
	/// Runs the specified benchmark types using the provided BenchmarkDotNet configuration,
	/// prepending a custom prefix to the timing summary file name.
	/// </summary>
	/// <param name="config">
	/// The BenchmarkDotNet <see cref="IConfig"/> instance used to run the benchmarks. Must not be <c>null</c>.
	/// </param>
	/// <param name="saveResults">
	/// When <c>true</c>, the timing summary is written to a file in the artifacts directory.
	/// When <c>false</c>, it is only written to the console.
	/// </param>
	/// <param name="filePrefix">
	/// A prefix string to prepend to the timing summary file name, followed by an underscore
	/// (e.g., <c>"MyProject"</c> produces <c>MyProject_BenchmarkTimingSummary_…txt</c>).
	/// Pass <c>null</c> or an empty string to omit the prefix.
	/// </param>
	/// <param name="benchmarks">
	/// One or more benchmark <see cref="Type"/> objects to execute. Each must inherit from
	/// <see cref="Benchmark"/> and be defined in the calling assembly.
	/// </param>
	/// <exception cref="ArgumentException">
	/// Thrown when <paramref name="benchmarks"/> is <c>null</c> or empty, or any type does not
	/// inherit from <see cref="Benchmark"/> or is not defined in the calling assembly.
	/// </exception>
	[Information(description: nameof(RunBenchmarks), Status = Status.Updated)]
	public static void RunBenchmarks([DisallowNull] IConfig config, bool saveResults, string? filePrefix, [DisallowNull] params Type[] benchmarks)
	{
		config = config.ArgumentNotNull();
		benchmarks = benchmarks.ArgumentItemsExists();

		Run(config, saveResults, benchmarks, Assembly.GetCallingAssembly(), filePrefix);
	}

	/// <summary>
	/// Expands open generic benchmark definitions using their declared type arguments.
	/// Closed generic and non-generic benchmark types are retained unchanged.
	/// </summary>
	/// <remarks>Duplicate closed types are removed while preserving their first occurrence.</remarks>
	private static Type[] ExpandBenchmarkTypes(Type[] benchmarks)
	{
		var expanded = new List<Type>(benchmarks.Length);
		var seen = new HashSet<Type>();

		foreach (var benchmark in benchmarks)
		{
			ArgumentNullException.ThrowIfNull(benchmark);

			if (!benchmark.ContainsGenericParameters)
			{
				if (seen.Add(benchmark))
				{
					expanded.Add(benchmark);
				}

				continue;
			}

			if (!benchmark.IsGenericTypeDefinition)
			{
				throw new ArgumentException($"Partially open benchmark type is not supported: {benchmark}.", nameof(benchmarks));
			}

			var attributes = benchmark.GetCustomAttributes<GenericTypeArgumentsAttribute>(inherit: false).ToArray();

			if (attributes.Length == 0)
			{
				throw new ArgumentException($"Open generic benchmark {benchmark} requires GenericTypeArguments attributes or explicit closed types.", nameof(benchmarks));
			}

			foreach (var attribute in attributes)
			{
				Type closedType;

				try
				{
					closedType = benchmark.MakeGenericType(attribute.GenericTypeArguments);
				}
				catch (ArgumentException ex)
				{
					throw new ArgumentException($"Invalid GenericTypeArguments for benchmark {benchmark}.", nameof(benchmarks), ex);
				}

				if (closedType.ContainsGenericParameters)
				{
					throw new ArgumentException($"GenericTypeArguments must produce a closed benchmark type: {closedType}.", nameof(benchmarks));
				}

				if (seen.Add(closedType))
				{
					expanded.Add(closedType);
				}
			}
		}

		return [.. expanded];
	}

	/// <summary>
	/// Creates a benchmark configuration that preserves existing reports.
	/// </summary>
	private static IConfig GetBenchmarkConfig(IConfig config, Type benchmarkType)
	{
		return benchmarkType.IsGenericType
			? ManualConfig.Create(config).WithOption(ConfigOptions.DontOverwriteResults, true)
			: config;
	}

	/// <summary>
	/// Returns a readable benchmark name including the generic type arguments, if any.
	/// </summary>
	private static string GetBenchmarkName(Type benchmarkType)
	{
		if (!benchmarkType.IsGenericType)
		{
			return benchmarkType.Name;
		}

		var name = benchmarkType.Name.Split('`')[0];
		var arguments = string.Join(", ", benchmarkType.GetGenericArguments().Select(GetBenchmarkName));

		return $"{name}<{arguments}>";
	}

	/// <summary>
	/// Determines whether the process is running under a profiler, CI system, or with BenchmarkDotNet
	/// command-line arguments, in which case audio feedback and custom reporting should be skipped.
	/// </summary>
	/// <param name="args">The command-line arguments, or <c>null</c> when unavailable.</param>
	/// <returns><c>true</c> when running in an automated or profiler context; otherwise <c>false</c>.</returns>
	private static bool IsAutomatedRun(string[]? args = null)
	{
		if (Environment.GetEnvironmentVariable("CI") is not null
			|| Environment.GetEnvironmentVariable("GITHUB_ACTIONS") is not null
			|| Environment.GetEnvironmentVariable("TF_BUILD") is not null)
		{
			return true;
		}

		if (args is null)
		{
			return false;
		}

		for (var argIndex = 0; argIndex < args.Length; argIndex++)
		{
			var arg = args[argIndex];

			if (arg.StartsWith("--filter", StringComparison.OrdinalIgnoreCase)
				|| arg.StartsWith("--inProcess", StringComparison.OrdinalIgnoreCase)
				|| arg.StartsWith("-f", StringComparison.Ordinal))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Executes the specified benchmark types using the provided configuration and assembly context.
	/// </summary>
	/// <param name="config">
	/// The BenchmarkDotNet <see cref="IConfig"/> instance that defines jobs, diagnosers, exporters,
	/// loggers, and other settings used when running the benchmarks. Must not be <c>null</c>.
	/// </param>
	/// <param name="saveResults">
	/// When set to <c>true</c>, a consolidated timing summary generated by
	/// <see cref="PerformanceStopwatch.GetSummaryReport"/> is persisted to the BenchmarkDotNet
	/// artifacts directory via <see cref="SaveReportToFile(IConfig, string, string)"/>. When <c>false</c>,
	/// the summary is only written to the console.
	/// </param>
	/// <param name="benchmarks">
	/// An array of benchmark <see cref="Type"/> instances to execute. Each type is expected to:
	/// <list type="bullet">
	/// <item><description>Inherit from <see cref="Benchmark"/>.</description></item>
	/// <item><description>Be defined in the <paramref name="callingAssembly"/>.</description></item>
	/// <item><description>Contain one or more methods decorated with <see cref="BenchmarkAttribute"/>.</description></item>
	/// </list>
	/// This method assumes <paramref name="benchmarks"/> has already been validated for null/empty
	/// by the public <see cref="RunBenchmarks(IConfig, bool, string, Type[])"/> overload.
	/// </param>
	/// <param name="callingAssembly">
	/// The assembly that is considered the owning context for the benchmark types. All entries in
	/// <paramref name="benchmarks"/> must be defined in this assembly; otherwise an
	/// <see cref="ArgumentException"/> is thrown. Using the correct assembly context is critical
	/// for diagnosers such as <see cref="MemoryDiagnoserAttribute"/> to function properly.
	/// </param>
	/// <param name="filePrefix">
	/// An optional prefix string to prepend to the timing summary file name, followed by an underscore.
	/// When <c>null</c> or empty, no prefix is applied.
	/// </param>
	/// <remarks>
	/// <para>
	/// Generic definitions are expanded before execution. Closed generic types use separate artifact directories.
	/// This private helper centralizes the core benchmark execution logic for
	/// <see cref="RunBenchmarks(IConfig, bool, string, Type[])"/>:
	/// </para>
	/// <list type="number">
	/// <item><description>Validates that each benchmark type inherits from <see cref="Benchmark"/> and is defined in <paramref name="callingAssembly"/>.</description></item>
	/// <item><description>Attaches <see cref="ConsoleLogger.Default"/> to the configuration for consistent console output.</description></item>
	/// <item><description>Uses <see cref="PerformanceStopwatch"/> to record per-type timing and build an aggregated summary.</description></item>
	/// <item><description>
	/// Inspects the <c>Summary</c> returned by <c>BenchmarkRunner.Run(Type, IConfig)</c> for each benchmark type
	/// to detect cases that did not produce usable measurements (reported as "N/A" in exported reports) instead
	/// of relying solely on exceptions being thrown.
	/// </description></item>
	/// </list>
	/// <para>
	/// When all benchmark cases across all types complete successfully, a success beep is played via
	/// <see cref="PlaySuccessBeep"/> and a timing summary is optionally saved to disk when
	/// <paramref name="saveResults"/> is <c>true</c>.
	/// </para>
	/// <para>
	/// When one or more benchmark cases fail to produce results (<c>BenchmarkReport.Success</c> is <c>false</c>
	/// or <c>BenchmarkReport.ResultStatistics</c> is <c>null</c>) or a type has critical validation errors, the
	/// failing cases are logged to <see cref="ConsoleLogger.Default"/> and an error beep is played via
	/// <see cref="PlayErrorBeep"/> instead of the success beep.
	/// </para>
	/// <para>
	/// If any exception is thrown during validation or execution, the error is logged to
	/// <see cref="ConsoleLogger.Default"/> and an error beep is played via <see cref="PlayErrorBeep"/>.
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentException">
	/// Thrown when one or more types in <paramref name="benchmarks"/> do not inherit from
	/// <see cref="Benchmark"/> or are not defined in <paramref name="callingAssembly"/>.
	/// </exception>
	private static void Run(IConfig config, bool saveResults, Type[] benchmarks, Assembly callingAssembly, string? filePrefix = null)
	{
		try
		{
			// Expand generic definitions before validating and executing the closed benchmark types.
			benchmarks = ExpandBenchmarkTypes(benchmarks);

			// Verify all benchmark types inherit from Benchmark and belong to the calling assembly.
			// Assembly reference comparison is cheaper than IsAssignableFrom, so check it first.
			var benchmarkBaseType = typeof(Benchmark);
			var invalidTypes = new List<Type>(capacity: 4);

			for (var typeIndex = 0; typeIndex < benchmarks.Length; typeIndex++)
			{
				var type = benchmarks[typeIndex];

				if (type.Assembly != callingAssembly || !benchmarkBaseType.IsAssignableFrom(type))
				{
					invalidTypes.Add(type);
				}
			}

			if (invalidTypes.Count > 0)
			{
				var typeNamesCheck = string.Join(ControlChars.CommaSpace, invalidTypes.Select(static t => t.FullName));

				ExceptionThrower.ThrowArgumentException(
					$"All benchmark types must inherit from {nameof(Benchmark)} and be from the calling assembly. Invalid types: {typeNamesCheck}", nameof(benchmarks));
			}

			config = config.AddLogger(ConsoleLogger.Default);

			var sw = PerformanceStopwatch.StartNew();

			sw.AddDiagnosticEntry($"Found {benchmarks.Length} benchmark classes to run.");

			var benchmarkCount = benchmarks.Length;
			var totalTestCount = 0;
			var failedBenchmarks = new List<string>(capacity: 4);

			// Run each benchmark type individually using BenchmarkRunner.Run()
			// This ensures each benchmark runs in the calling assembly's context
			// which is required for diagnosers like MemoryDiagnoser to work properly
			for (var benchmarkIndex = 0; benchmarkIndex < benchmarkCount; benchmarkIndex++)
			{
				var benchmarkType = benchmarks[benchmarkIndex];
				var benchmarkName = GetBenchmarkName(benchmarkType);
				var benchmarkConfig = GetBenchmarkConfig(config, benchmarkType);

				ConsoleLogger.Default.WriteLineInfo($"Running benchmark {benchmarkIndex + 1} of {benchmarkCount}: {benchmarkName}");

				ConsoleLogger.Default.WriteLineInfo(string.Empty);

				using var runInfo = BenchmarkConverter.TypeToBenchmarks(benchmarkType, benchmarkConfig);

				var testCount = runInfo.BenchmarksCases.Length;
				totalTestCount += testCount;

				sw.AddDiagnosticEntry($"Starting benchmark: {benchmarkName} - Test Count: {testCount}");

				var startTime = sw.Elapsed;

				var runSummary = BenchmarkRunner.Run(benchmarkType, benchmarkConfig);

				// BenchmarkDotNet reports "N/A" for failed cases in exported reports instead of
				// surfacing an exception, so the resulting Summary must be inspected directly to
				// detect cases that did not produce usable measurements.
				if (runSummary.HasCriticalValidationErrors)
				{
					failedBenchmarks.Add($"{benchmarkName} - critical validation error(s)");
				}

				foreach (var report in runSummary.Reports)
				{
					if (!report.Success || report.ResultStatistics is null)
					{
						failedBenchmarks.Add(report.BenchmarkCase.DisplayInfo);
					}
					else if (GetMemoryDiagnosticWarning(report) is { } warning)
					{
						sw.AddDiagnosticEntry(warning);
						ConsoleLogger.Default.WriteLine(LogKind.Warning, warning);
					}
				}

				var totalBenchmarkTime = sw.Elapsed.Subtract(startTime);

				sw.RecordLap();

				sw.AddDiagnosticEntry($"Benchmark completed: {benchmarkName} - Runtime: {totalBenchmarkTime.MillisecondsToString()}");
			}

			ConsoleLogger.Default.WriteLineInfo(string.Empty);
			ConsoleLogger.Default.WriteLineInfo(Resources.BenchmarkTestsAreCompleteRockOn);
			ConsoleLogger.Default.WriteLineInfo(string.Empty);

			sw.AddDiagnosticEntry($"Total benchmark tests across all classes: {totalTestCount}");

			if (failedBenchmarks.Count > 0)
			{
				sw.AddDiagnosticEntry($"Failed benchmark cases: {failedBenchmarks.Count}");

				foreach (var failedCase in failedBenchmarks)
				{
					sw.AddDiagnosticEntry($"  - {failedCase}");
				}
			}

			sw.Stop();

			var summary = sw.GetSummaryReport();
			ConsoleLogger.Default.WriteLineInfo(summary);

			if (saveResults)
			{
				SaveReportToFile(config, summary, filePrefix);
			}

			if (failedBenchmarks.Count > 0)
			{
				ConsoleLogger.Default.WriteLineError(string.Empty);
				ConsoleLogger.Default.WriteLineError($"{failedBenchmarks.Count} benchmark case(s) failed to produce results:");

				for (var failureIndex = 0; failureIndex < failedBenchmarks.Count; failureIndex++)
				{
					ConsoleLogger.Default.WriteLineError($"  - {failedBenchmarks[failureIndex]}");
				}

				Environment.ExitCode = 1;

				TryPlayBeep(success: false);
			}
			else
			{
				TryPlayBeep(success: true);
			}
		}
		catch (Exception ex)
		{
			ConsoleLogger.Default.WriteLineError(Resources.DangerThereHasBeenAnErrorRunningBenchmarkT);
			ConsoleLogger.Default.WriteLineError(ex.ToString());

			Environment.ExitCode = 1;

			TryPlayBeep(success: false);
		}
	}

	/// <summary>
	/// Runs the specified benchmark types through <see cref="BenchmarkSwitcher"/> so that command-line
	/// arguments (for example <c>--filter</c>, <c>--job</c>, <c>--inProcess</c>) supplied by a profiler or CI are honored.
	/// Sets <see cref="Environment.ExitCode"/> to 1 when any benchmark case fails.
	/// </summary>
	private static void RunWithArguments(IConfig config, string[] args, Type[] benchmarks)
	{
		config = config.AddLogger(ConsoleLogger.Default);

		try
		{
			// Preserve the switcher's command-line filtering and generic discovery.
			if (benchmarks.Any(static type => type.IsGenericType))
			{
				config = ManualConfig.Create(config).WithOption(ConfigOptions.DontOverwriteResults, true);
			}

			var summaries = BenchmarkSwitcher.FromTypes(benchmarks).Run(args, config);
			var failed = false;

			foreach (var summary in summaries)
			{
				if (summary.HasCriticalValidationErrors)
				{
					failed = true;
					continue;
				}

				foreach (var report in summary.Reports)
				{
					if (!report.Success || report.ResultStatistics is null)
					{
						failed = true;
						ConsoleLogger.Default.WriteLineError($"Benchmark failed: {report.BenchmarkCase.DisplayInfo}");
					}
					else if (GetMemoryDiagnosticWarning(report) is { } warning)
					{
						ConsoleLogger.Default.WriteLine(LogKind.Warning, warning);
					}
				}
			}

			if (failed)
			{
				Environment.ExitCode = 1;
			}

			TryPlayBeep(success: !failed);
		}
		catch (InvalidOperationException ex)
		{
			ConsoleLogger.Default.WriteLineError(Resources.DangerThereHasBeenAnErrorRunningBenchmarkT);
			ConsoleLogger.Default.WriteLineError(ex.ToString());

			Environment.ExitCode = 1;
		}
	}

	/// <summary>
	/// Detects missing or suspicious memory diagnostic measurements without failing timing results.
	/// </summary>
	/// <param name="report">The completed benchmark report.</param>
	/// <returns>A diagnostic warning, or <see langword="null"/> if none is detected.</returns>
	private static string? GetMemoryDiagnosticWarning(BenchmarkReport report)
	{
		var benchmarkCase = report.BenchmarkCase;
		if (!benchmarkCase.Config.GetDiagnosers().Any(static diagnoser => diagnoser is MemoryDiagnoser))
		{
			return null;
		}

		var stats = report.GcStats;
		var allocated = stats.GetBytesAllocatedPerOperation(benchmarkCase);
		if (stats.TotalOperations <= 0 || allocated is null)
		{
			return $"Memory diagnostic warning: Missing allocation measurement for {benchmarkCase.DisplayInfo}.";
		}

		if (allocated == 0 && (stats.Gen0Collections > 0 || stats.Gen1Collections > 0 || stats.Gen2Collections > 0))
		{
			return $"Memory diagnostic warning: Zero bytes per operation with recorded GC collections for {benchmarkCase.DisplayInfo}. Verify with a focused rerun.";
		}

		return null;
	}

	/// <summary>
	/// Saves the aggregated benchmark timing summary to a text file in the BenchmarkDotNet artifacts directory.
	/// </summary>
	/// <param name="config">
	/// The BenchmarkDotNet configuration used to resolve the artifacts directory via <see cref="IConfig.ArtifactsPath"/>.
	/// This determines where the timing summary file is written.
	/// </param>
	/// <param name="summary">
	/// The human-readable timing summary generated by <see cref="PerformanceStopwatch.GetSummaryReport"/>.
	/// This content is written directly to the output file.
	/// </param>
	/// <param name="filePrefix">
	/// An optional prefix string to prepend to the timing summary file name, followed by an underscore.
	/// When <c>null</c> or empty, no prefix is applied and the file is named using the default pattern.
	/// </param>
	/// <remarks>
	/// <para>
	/// The summary is saved as a UTF-8 encoded text file named using the pattern:
	/// <c>BenchmarkTimingSummary_{timestamp}_{uniqueId}.txt</c>.
	/// </para>
	/// <para>
	/// The file is created in the directory specified by <see cref="IConfig.ArtifactsPath"/>. If the directory
	/// does not already exist, it is created before writing the file.
	/// </para>
	/// <para>
	/// Any exceptions that occur while creating the directory or writing the file are caught and logged
	/// to <see cref="ConsoleLogger.Default"/> as a warning, ensuring that failures in report persistence do
	/// not terminate the benchmark run.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// using BenchmarkDotNet.Configs;
	/// using DotNetTips.Spargine.Benchmarking;
	/// 
	/// var config = DefaultConfig.Instance;
	/// var summary = "Benchmark timing summary...";
	/// 
	/// // Persist the summary to the BenchmarkDotNet artifacts directory
	/// BenchmarkHelper.SaveReportToFile(config, summary);
	/// </code>
	/// </example>
	/// <seealso cref="IConfig.ArtifactsPath"/>
	/// <seealso cref="ConsoleLogger"/>
	/// <seealso cref="PerformanceStopwatch.GetSummaryReport"/>
	private static void SaveReportToFile(IConfig config, string summary, string? filePrefix = null)
	{
		try
		{
			_ = Directory.CreateDirectory(config.ArtifactsPath);

			var timestamp = DateTime.Now;
			var baseFileName = $"BenchmarkTimingSummary_{timestamp:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}.txt";
			var resultsFileName = string.IsNullOrWhiteSpace(filePrefix)
				? baseFileName
				: $"{filePrefix}_{baseFileName}";
			var resultsPath = Path.Combine(config.ArtifactsPath, resultsFileName);

			using (var stream = new FileStream(resultsPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
			{
				using (var writer = new StreamWriter(stream))
				{
					writer.Write(summary);
				}
			}

			ConsoleLogger.Default.WriteLineInfo(string.Empty);
			ConsoleLogger.Default.WriteLineInfo($"Timing summary saved to: {resultsPath}");
		}
		catch (Exception saveEx)
		{
			ConsoleLogger.Default.WriteLineError($"Warning: Could not save timing summary: {saveEx.Message}");
		}
	}

	/// <summary>
	/// Plays the success or error beep on Windows unless running in an automated context.
	/// Failures to play audio are ignored because audio hardware may be unavailable.
	/// </summary>
	/// <param name="success"><c>true</c> to play the success beep; otherwise the error beep.</param>
	private static void TryPlayBeep(bool success)
	{
		if (!OperatingSystem.IsWindows() || IsAutomatedRun())
		{
			return;
		}

		try
		{
			if (success)
			{
				PlaySuccessBeep();
			}
			else
			{
				PlayErrorBeep();
			}
		}
		catch (IOException ex)
		{
			ConsoleLogger.Default.WriteLineInfo(ex.Message);
		}
	}
}
