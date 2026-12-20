// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Benchmarking
// Author           : David McCarter
// Created          : 12-20-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-20-2026
// ***********************************************************************
// <copyright file="BenchmarkCounts.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Supplies standard, boundary, memory and large object heap benchmark counts.
// </summary>
// ***********************************************************************
using System.Runtime.CompilerServices;

using DotNetTips.Spargine.Benchmarking.Properties;
using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Core.DataAnnotations;

namespace DotNetTips.Spargine.Benchmarking;

/// <summary>
/// Provides reusable element counts for BenchmarkDotNet parameter sources.
/// </summary>
[Information(Documentation = "https://bit.ly/BenchmarkLikeDotNetDave", Status = Status.New)]
public static class BenchmarkCounts
{
	/// <summary>
	/// Gets the standard tiny counts. Preserve these values for comparisons with historical reports.
	/// </summary>
	public static IReadOnlyList<int> Tiny { get; } =
		[2, 4, 8, 16, 32, 64, 128, 256];

	/// <summary>
	/// Gets the standard small counts. Preserve these values for comparisons with historical reports.
	/// </summary>
	public static IReadOnlyList<int> Small { get; } =
		[16, 32, 64, 128, 256, 512, 1_024, 2_048];

	/// <summary>
	/// Gets the standard large counts. Preserve these values for comparisons with historical reports.
	/// </summary>
	public static IReadOnlyList<int> Large { get; } =
		[64, 128, 256, 512, 1_024, 2_048, 4_096, 8_192];

	/// <summary>
	/// Gets a single element and the counts immediately below, at and above selected powers of two.
	/// </summary>
	public static IReadOnlyList<int> Boundaries { get; } =
	[
		1,
		7, 8, 9,
		15, 16, 17,
		31, 32, 33,
		63, 64, 65,
		127, 128, 129,
		255, 256, 257,
		4_095, 4_096, 4_097
	];

	/// <summary>
	/// Gets the counts for benchmarks that allocate their own data. Each count is in elements.
	/// </summary>
	public static IReadOnlyList<int> Memory { get; } =
	[
		64, 256, 1_024, 4_096, 8_192, 16_384, 32_768, 65_536,
		131_072, 262_144, 524_288, 1_048_576
	];

	/// <summary>
	/// Gets the memory range through 65,536 elements to limit the cost of preloading multiple collections.
	/// </summary>
	public static IReadOnlyList<int> CollectionMemory { get; } =
		[.. Memory.TakeWhile(static count => count <= 65_536)];

	/// <summary>
	/// Estimates the large object heap transition for an exactly sized, one-dimensional array.
	/// </summary>
	/// <typeparam name="T">The array element type. Reference types contribute one reference per slot.</typeparam>
	/// <returns>The preceding, first large and following lengths, excluding zero.</returns>
	/// <remarks>
	/// Uses the discovery process's GC threshold and the usual CoreCLR array header size.
	/// Array layout can vary by architecture and runtime. Objects referenced by the array are separate allocations.
	/// </remarks>
	public static IReadOnlyList<int> LargeObjectHeap<T>()
	{
		var first = FirstLargeArrayLength<T>();

		return first == 1 ? [1, 2] : [first - 1, first, first + 1];
	}

	/// <summary>
	/// Estimates the counts around the first large backing array for an initially empty
	/// <see cref="List{T}"/> populated one item at a time with the default .NET growth policy.
	/// </summary>
	/// <typeparam name="T">The list element type.</typeparam>
	/// <returns>The counts immediately before, at and after the growth, excluding zero.</returns>
	public static IReadOnlyList<int> ListGrowth<T>()
	{
		var first = FirstLargeArrayLength<T>();
		var capacity = 4;

		if (first <= capacity)
		{
			return [1, 2];
		}

		var previous = capacity;
		while (capacity < first)
		{
			previous = capacity;
			capacity = (int)Math.Min((long)capacity * 2, Array.MaxLength);
		}

		return [previous, previous + 1, previous + 2];
	}

	private static int FirstLargeArrayLength<T>()
	{
		const long DefaultThreshold = 85_000;

		var threshold = GC.GetConfigurationVariables().TryGetValue("LOHThreshold", out var value)
			&& value is long configured && configured >= DefaultThreshold ? configured : DefaultThreshold;
		var headerSize = 3 * IntPtr.Size;
		var elementSize = Unsafe.SizeOf<T>();
		var first = ((threshold - headerSize - 1) / elementSize) + 1;

		if (first >= Array.MaxLength)
		{
			throw new InvalidOperationException(Resources.ErrorTheConfiguredLOHThresholdLeavesNoRoomForTh);
		}

		return (int)first;
	}
}
