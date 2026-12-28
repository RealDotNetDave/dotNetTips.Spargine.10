// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Extensions
// Author           : David McCarter
// Created          : 11-21-2020
//
// Last Modified By : David McCarter
// Last Modified On : 12-25-2026
// ***********************************************************************
// <copyright file="ArrayExtensions.cs" company="dotNetTips.com - McCarter Consulting">
//     Copyright (c) David McCarter - dotNetTips.com. All rights reserved.
// </copyright>
// <summary>
// High-performance extension methods for arrays, providing utilities for adding elements (AddFirst, AddLast,
// AddIf), removing elements (RemoveFirst, RemoveLast), searching (IndexOf, LastIndexOf), cloning (FastClone),
// hashing (GenerateHashCode), iterating (FastProcessor, PerformAction), converting (ToDistinct, ToFrozenSet,
// AsReadOnlySpan, FastSelectItems), checking presence (IsNotEmpty), inserting or updating (Upsert), and
// numeric-array helpers (FastAverage, FastCount, FastCountDifferences, FastDotProduct, FastIndexesOf, FastMinMax, FastReplace, FastSum) and byte-array helpers (BytesToString, FastConvertToBytes, FastHashData).
// </summary>
// ***********************************************************************
using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Extensions.Properties;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions;

/// <summary>
/// Provides extension methods for arrays, enhancing functionality with additional utility methods.
/// </summary>
/// <remarks>
/// This class includes methods for adding elements to the beginning or end of an array, checking array equality,
/// converting byte arrays to strings, cloning arrays, checking for the presence of any items, performing actions on array elements,
/// generating hash codes for arrays, removing elements, and more. These methods are designed to be efficient and
/// are optimized for performance where applicable.
/// </remarks>
[Information(Status = Status.UpdateDocumentation, Documentation = "https://bit.ly/SpargineArrayExtensions")]
public static class ArrayExtensions
{

	/// <summary>Enumerates validated array slices without copying elements.</summary>
	private static IEnumerable<ReadOnlyMemory<T>> EnumerateBatches<T>(T[] array, int batchSize)
	{
		for (var offset = 0; offset < array.Length;)
		{
			var length = Math.Min(batchSize, array.Length - offset);
			yield return new ReadOnlyMemory<T>(array, offset, length);
			offset += length;
		}
	}


	/// <summary>
	/// Calculates the average of a nonempty Double array using four vector accumulators.
	/// </summary>
	/// <param name="array">The source array.</param>
	/// <returns>The arithmetic mean.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static double FastAverageDouble(double[] array)
	{
		// Loop guards bound every offset and increment; only index arithmetic is affected by unchecked.
		unchecked
		{
			const int width = 4;
			const int unrollWidth = width * 4;

			var length = array.Length;
			var index = 0;
			ref var first = ref MemoryMarshal.GetArrayDataReference(array);

			var sum0 = Vector256<double>.Zero;
			var sum1 = Vector256<double>.Zero;
			var sum2 = Vector256<double>.Zero;
			var sum3 = Vector256<double>.Zero;

			for (; index <= length - unrollWidth; index += unrollWidth)
			{
				sum0 += Vector256.LoadUnsafe(ref first, (nuint)index);
				sum1 += Vector256.LoadUnsafe(ref first, (nuint)(index + width));
				sum2 += Vector256.LoadUnsafe(ref first, (nuint)(index + (2 * width)));
				sum3 += Vector256.LoadUnsafe(ref first, (nuint)(index + (3 * width)));
			}

			sum0 = sum0 + sum1 + (sum2 + sum3);

			for (; index <= length - width; index += width)
			{
				sum0 += Vector256.LoadUnsafe(ref first, (nuint)index);
			}

			var sum = Vector256.Sum(sum0);

			for (; index < length; index++)
			{
				sum += array[index];
			}

			return sum / length;
		}
	}

	/// <summary>
	/// Recalculates an exceptional Double average using scaling and compensated summation.
	/// </summary>
	/// <param name="array">The source array.</param>
	/// <returns>The arithmetic mean, or the appropriate NaN or infinity result.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static double FastAverageDoubleExceptional(double[] array)
	{
		var hasPositiveInfinity = false;
		var hasNegativeInfinity = false;
		var maximumMagnitude = 0d;

		foreach (var value in array)
		{
			if (double.IsNaN(value))
			{
				return double.NaN;
			}

			if (double.IsPositiveInfinity(value))
			{
				hasPositiveInfinity = true;
			}
			else if (double.IsNegativeInfinity(value))
			{
				hasNegativeInfinity = true;
			}
			else
			{
				maximumMagnitude = Math.Max(maximumMagnitude, Math.Abs(value));
			}
		}

		if (hasPositiveInfinity && hasNegativeInfinity)
		{
			return double.NaN;
		}

		if (hasPositiveInfinity)
		{
			return double.PositiveInfinity;
		}

		if (hasNegativeInfinity)
		{
			return double.NegativeInfinity;
		}

		if (maximumMagnitude == 0d)
		{
			return 0d;
		}

		// Scale finite values to avoid intermediate summation overflow.
		var sum = 0d;
		var correction = 0d;

		foreach (var value in array)
		{
			var scaled = value / maximumMagnitude;
			var next = sum + scaled;

			// Neumaier compensated summation.
			correction += Math.Abs(sum) >= Math.Abs(scaled)
				? sum - next + scaled
				: scaled - next + sum;

			sum = next;
		}

		var average = (sum + correction) / array.Length;

		return Math.Clamp(average, -1d, 1d) * maximumMagnitude;
	}

	/// <summary>
	/// Calculates the average of a nonempty Int32 array using four independent widened vector accumulators.
	/// </summary>
	/// <param name="array">The source array.</param>
	/// <returns>The arithmetic mean as a Double.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static double FastAverageInt32(int[] array)
	{
		// Every partial sum of a valid Int32 array fits in Int64:
		// abs(element) <= 2^31 and array.Length <= Int32.MaxValue.
		// The loop bounds also prove that every index and vector load is in range.
		unchecked
		{
			const int width = 8;
			const int unrollWidth = width * 2;

			var length = array.Length;
			var index = 0;
			ref var first = ref MemoryMarshal.GetArrayDataReference(array);
			var sum0 = Vector256<long>.Zero;
			var sum1 = Vector256<long>.Zero;
			var sum2 = Vector256<long>.Zero;
			var sum3 = Vector256<long>.Zero;

			for (; index <= length - unrollWidth; index += unrollWidth)
			{
				var (lower0, upper0) = Vector256.Widen(Vector256.LoadUnsafe(ref first, (nuint)index));
				var (lower1, upper1) = Vector256.Widen(Vector256.LoadUnsafe(ref first, (nuint)(index + width)));

				sum0 += lower0;
				sum1 += upper0;
				sum2 += lower1;
				sum3 += upper1;
			}

			for (; index <= length - width; index += width)
			{
				var (lower, upper) = Vector256.Widen(Vector256.LoadUnsafe(ref first, (nuint)index));

				sum0 += lower;
				sum1 += upper;
			}

			var sum = Vector256.Sum(sum0 + sum1 + (sum2 + sum3));
			for (; index < length; index++)
			{
				sum += array[index];
			}

			return (double)sum / length;
		}
	}

	/// <summary>
	/// Loads eight Single elements and combines the widened vector halves.
	/// </summary>
	/// <param name="first">A reference to the first element of the source array.</param>
	/// <param name="index">The zero-based index at which processing begins.</param>
	/// <returns>Four Double lanes containing pairwise sums.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static Vector256<double> FastAverageLoadSingle(ref float first, int index)
	{
		// All callers prove that index is nonnegative and a complete vector is available.
		var values = Vector256.LoadUnsafe(ref first, unchecked((nuint)index));
		var (lower, upper) = Vector256.Widen(values);

		return lower + upper;
	}

	/// <summary>
	/// Calculates the average of a nonempty Single array using Double vector accumulators.
	/// </summary>
	/// <param name="array">The source array.</param>
	/// <returns>The arithmetic mean rounded to Single precision.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static float FastAverageSingle(float[] array)
	{
		// Loop guards bound every offset and increment; floating-point grouping is unchanged.
		unchecked
		{
			const int width = 8;
			const int unrollWidth = width * 2;

			var length = array.Length;
			var index = 0;
			ref var first = ref MemoryMarshal.GetArrayDataReference(array);

			var sum0 = Vector256<double>.Zero;
			var sum1 = Vector256<double>.Zero;

			for (; index <= length - unrollWidth; index += unrollWidth)
			{
				sum0 += FastAverageLoadSingle(ref first, index);
				sum1 += FastAverageLoadSingle(ref first, index + width);
			}

			sum0 += sum1;

			for (; index <= length - width; index += width)
			{
				sum0 += FastAverageLoadSingle(ref first, index);
			}

			var sum = Vector256.Sum(sum0);

			for (; index < length; index++)
			{
				sum += array[index];
			}

			return (float)(sum / length);
		}
	}

	/// <summary>
	/// Counts differing Byte elements using periodic vector counter reductions.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <returns>The number of differing element pairs.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static int FastCountDifferencesBytePeriodic<T>(T[] left, T[] right)
		where T : unmanaged, INumber<T>
	{
		const int width = 32;
		const int maxGroups = 255;
		ref var firstLeft = ref MemoryMarshal.GetArrayDataReference(left);
		ref var firstRight = ref MemoryMarshal.GetArrayDataReference(right);
		var index = 0;
		var total = Vector256<ulong>.Zero;

		// Each byte lane accumulates at most 255 equality masks before widening.
		for (; index <= left.Length - (4 * width);)
		{
			var groups = Math.Min(maxGroups, (left.Length - index) / (4 * width));
			var end = index + (groups * 4 * width);
			var count0 = Vector256<byte>.Zero;
			var count1 = Vector256<byte>.Zero;
			var count2 = Vector256<byte>.Zero;
			var count3 = Vector256<byte>.Zero;

			for (; index < end; index += 4 * width)
			{
				var a0 = Vector256.LoadUnsafe(ref firstLeft, (nuint)index).AsByte();
				var b0 = Vector256.LoadUnsafe(ref firstRight, (nuint)index).AsByte();
				count0 -= Avx2.CompareEqual(a0, b0);
				var a1 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + width)).AsByte();
				var b1 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + width)).AsByte();
				count1 -= Avx2.CompareEqual(a1, b1);
				var a2 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (2 * width))).AsByte();
				var b2 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (2 * width))).AsByte();
				count2 -= Avx2.CompareEqual(a2, b2);
				var a3 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (3 * width))).AsByte();
				var b3 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (3 * width))).AsByte();
				count3 -= Avx2.CompareEqual(a3, b3);
			}

			// Reduce each accumulator separately: adding byte vectors could overflow.
			total += Avx2.SumAbsoluteDifferences(count0, Vector256<byte>.Zero).AsUInt64();
			total += Avx2.SumAbsoluteDifferences(count1, Vector256<byte>.Zero).AsUInt64();
			total += Avx2.SumAbsoluteDifferences(count2, Vector256<byte>.Zero).AsUInt64();
			total += Avx2.SumAbsoluteDifferences(count3, Vector256<byte>.Zero).AsUInt64();
		}

		for (; index <= left.Length - width; index += width)
		{
			var a = Vector256.LoadUnsafe(ref firstLeft, (nuint)index).AsByte();
			var b = Vector256.LoadUnsafe(ref firstRight, (nuint)index).AsByte();
			var equal = Vector256<byte>.Zero - Avx2.CompareEqual(a, b);
			total += Avx2.SumAbsoluteDifferences(equal, Vector256<byte>.Zero).AsUInt64();
		}

		return index - int.CreateChecked(Vector256.Sum(total)) + FastCountDifferencesScalar(left, right, index);
	}

	/// <summary>
	/// Counts differing Byte elements using vector equality masks and population counts.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <returns>The number of differing element pairs.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static int FastCountDifferencesBytePopCount<T>(T[] left, T[] right)
		where T : unmanaged, INumber<T>
	{
		const int width = 32;
		ref var firstLeft = ref MemoryMarshal.GetArrayDataReference(left);
		ref var firstRight = ref MemoryMarshal.GetArrayDataReference(right);
		var index = 0;
		var count = 0;

		for (; index <= left.Length - width; index += width)
		{
			var a = Vector256.LoadUnsafe(ref firstLeft, (nuint)index).AsByte();
			var b = Vector256.LoadUnsafe(ref firstRight, (nuint)index).AsByte();
			count += width - BitOperations.PopCount(Vector256.Equals(a, b).ExtractMostSignificantBits());
		}

		return count + FastCountDifferencesScalar(left, right, index);
	}

	/// <summary>
	/// Counts differing Byte elements using vector masks and sums of absolute differences.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <returns>The number of differing element pairs.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static int FastCountDifferencesByteSad<T>(T[] left, T[] right)
		where T : unmanaged, INumber<T>
	{
		// Called only for Byte on AVX2. SAD sums 0/1 lanes into 64-bit groups.
		const int width = 32;
		ref var firstLeft = ref MemoryMarshal.GetArrayDataReference(left);
		ref var firstRight = ref MemoryMarshal.GetArrayDataReference(right);
		var index = 0;
		var count0 = Vector256<ulong>.Zero;
		var count1 = Vector256<ulong>.Zero;
		var count2 = Vector256<ulong>.Zero;
		var count3 = Vector256<ulong>.Zero;
		var one = Vector256.Create<byte>(1);

		for (; index <= left.Length - (4 * width); index += 4 * width)
		{
			var a0 = Vector256.LoadUnsafe(ref firstLeft, (nuint)index).AsByte();
			var b0 = Vector256.LoadUnsafe(ref firstRight, (nuint)index).AsByte();
			count0 += Avx2.SumAbsoluteDifferences(~Vector256.Equals(a0, b0) & one, Vector256<byte>.Zero).AsUInt64();
			var a1 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + width)).AsByte();
			var b1 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + width)).AsByte();
			count1 += Avx2.SumAbsoluteDifferences(~Vector256.Equals(a1, b1) & one, Vector256<byte>.Zero).AsUInt64();
			var a2 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (2 * width))).AsByte();
			var b2 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (2 * width))).AsByte();
			count2 += Avx2.SumAbsoluteDifferences(~Vector256.Equals(a2, b2) & one, Vector256<byte>.Zero).AsUInt64();
			var a3 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (3 * width))).AsByte();
			var b3 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (3 * width))).AsByte();
			count3 += Avx2.SumAbsoluteDifferences(~Vector256.Equals(a3, b3) & one, Vector256<byte>.Zero).AsUInt64();
		}

		count0 = count0 + count1 + (count2 + count3);

		for (; index <= left.Length - width; index += width)
		{
			var a = Vector256.LoadUnsafe(ref firstLeft, (nuint)index).AsByte();
			var b = Vector256.LoadUnsafe(ref firstRight, (nuint)index).AsByte();
			count0 += Avx2.SumAbsoluteDifferences(~Vector256.Equals(a, b) & one, Vector256<byte>.Zero).AsUInt64();
		}

		return int.CreateChecked(Vector256.Sum(count0)) + FastCountDifferencesScalar(left, right, index);
	}

	/// <summary>
	/// Counts differing Int32 elements using explicit AVX2 comparisons and vector accumulation.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <returns>The number of differing element pairs.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static int FastCountDifferencesInt32Explicit<T>(T[] left, T[] right)
		where T : unmanaged, INumber<T>
	{
		const int width = 8;
		ref var firstLeft = ref MemoryMarshal.GetArrayDataReference(left);
		ref var firstRight = ref MemoryMarshal.GetArrayDataReference(right);
		var index = 0;
		var count0 = Vector256<int>.Zero;
		var count1 = Vector256<int>.Zero;
		var count2 = Vector256<int>.Zero;
		var count3 = Vector256<int>.Zero;

		for (; index <= left.Length - (4 * width); index += 4 * width)
		{
			var a0 = Vector256.LoadUnsafe(ref firstLeft, (nuint)index).AsInt32();
			var b0 = Vector256.LoadUnsafe(ref firstRight, (nuint)index).AsInt32();
			count0 -= Avx2.CompareEqual(a0, b0);
			var a1 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + width)).AsInt32();
			var b1 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + width)).AsInt32();
			count1 -= Avx2.CompareEqual(a1, b1);
			var a2 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (2 * width))).AsInt32();
			var b2 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (2 * width))).AsInt32();
			count2 -= Avx2.CompareEqual(a2, b2);
			var a3 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (3 * width))).AsInt32();
			var b3 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (3 * width))).AsInt32();
			count3 -= Avx2.CompareEqual(a3, b3);
		}

		count0 = count0 + count1 + (count2 + count3);

		for (; index <= left.Length - width; index += width)
		{
			var a0 = Vector256.LoadUnsafe(ref firstLeft, (nuint)index).AsInt32();
			var b0 = Vector256.LoadUnsafe(ref firstRight, (nuint)index).AsInt32();
			count0 -= Avx2.CompareEqual(a0, b0);
		}

		return index - Vector256.Sum(count0) + FastCountDifferencesScalar(left, right, index);
	}

	/// <summary>
	/// Counts differing Int32 elements using eight independent vector accumulators.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <returns>The number of differing element pairs.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static int FastCountDifferencesInt32Unrolled8<T>(T[] left, T[] right)
		where T : unmanaged, INumber<T>
	{
		var width = Vector256<T>.Count;
		ref var firstLeft = ref MemoryMarshal.GetArrayDataReference(left);
		ref var firstRight = ref MemoryMarshal.GetArrayDataReference(right);
		var index = 0;
		var count0 = Vector256<int>.Zero;
		var count1 = Vector256<int>.Zero;
		var count2 = Vector256<int>.Zero;
		var count3 = Vector256<int>.Zero;
		var count4 = Vector256<int>.Zero;
		var count5 = Vector256<int>.Zero;
		var count6 = Vector256<int>.Zero;
		var count7 = Vector256<int>.Zero;

		// Unequal lanes become all-one integer masks. Subtract to increment.
		for (; index <= left.Length - (8 * width); index += 8 * width)
		{
			var a0 = Vector256.LoadUnsafe(ref firstLeft, (nuint)index);
			var b0 = Vector256.LoadUnsafe(ref firstRight, (nuint)index);
			count0 -= (~Vector256.Equals(a0, b0)).AsInt32();
			var a1 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + width));
			var b1 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + width));
			count1 -= (~Vector256.Equals(a1, b1)).AsInt32();
			var a2 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (2 * width)));
			var b2 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (2 * width)));
			count2 -= (~Vector256.Equals(a2, b2)).AsInt32();
			var a3 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (3 * width)));
			var b3 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (3 * width)));
			count3 -= (~Vector256.Equals(a3, b3)).AsInt32();
			var a4 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (4 * width)));
			var b4 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (4 * width)));
			count4 -= (~Vector256.Equals(a4, b4)).AsInt32();
			var a5 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (5 * width)));
			var b5 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (5 * width)));
			count5 -= (~Vector256.Equals(a5, b5)).AsInt32();
			var a6 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (6 * width)));
			var b6 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (6 * width)));
			count6 -= (~Vector256.Equals(a6, b6)).AsInt32();
			var a7 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (7 * width)));
			var b7 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (7 * width)));
			count7 -= (~Vector256.Equals(a7, b7)).AsInt32();
		}

		count0 = count0 + count1 + (count2 + count3) + (count4 + count5 + (count6 + count7));

		for (; index <= left.Length - width; index += width)
		{
			var a = Vector256.LoadUnsafe(ref firstLeft, (nuint)index);
			var b = Vector256.LoadUnsafe(ref firstRight, (nuint)index);
			count0 -= (~Vector256.Equals(a, b)).AsInt32();
		}

		return Vector256.Sum(count0) + FastCountDifferencesScalar(left, right, index);
	}

	/// <summary>
	/// Creates a floating-point inequality mask that treats two NaN values as equal.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="left">The first floating-point vector.</param>
	/// <param name="right">The second floating-point vector.</param>
	/// <returns>A vector with all bits set in differing lanes and zero in equal lanes.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static Vector256<T> FastCountDifferencesMask<T>(Vector256<T> left, Vector256<T> right)
		where T : unmanaged, INumber<T>
	{
		if (typeof(T) == typeof(float))
		{
			var a = left.AsSingle();
			var b = right.AsSingle();
			var different = Avx.Compare(a, b, FloatComparisonMode.OrderedNotEqualNonSignaling);
			var leftNaN = Avx.Compare(a, a, FloatComparisonMode.UnorderedNonSignaling);
			var rightNaN = Avx.Compare(b, b, FloatComparisonMode.UnorderedNonSignaling);
			return (different | (leftNaN ^ rightNaN)).As<float, T>();
		}

		var leftDouble = left.AsDouble();
		var rightDouble = right.AsDouble();
		var differentDouble = Avx.Compare(leftDouble, rightDouble, FloatComparisonMode.OrderedNotEqualNonSignaling);
		var leftDoubleNaN = Avx.Compare(leftDouble, leftDouble, FloatComparisonMode.UnorderedNonSignaling);
		var rightDoubleNaN = Avx.Compare(rightDouble, rightDouble, FloatComparisonMode.UnorderedNonSignaling);
		return (differentDouble | (leftDoubleNaN ^ rightDoubleNaN)).As<double, T>();
	}

	/// <summary>
	/// Counts differing floating-point elements using ordered comparisons and NaN masks.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <typeparam name="TCounter">The signed integer accumulator type with the same lane width as the input.</typeparam>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <returns>The number of differing element pairs.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static int FastCountDifferencesOrderedNaN<T, TCounter>(T[] left, T[] right)
		where T : unmanaged, INumber<T>
		where TCounter : unmanaged, IBinaryInteger<TCounter>
	{
		var width = Vector256<T>.Count;
		ref var firstLeft = ref MemoryMarshal.GetArrayDataReference(left);
		ref var firstRight = ref MemoryMarshal.GetArrayDataReference(right);
		var index = 0;
		var count0 = Vector256<TCounter>.Zero;
		var count1 = Vector256<TCounter>.Zero;
		var count2 = Vector256<TCounter>.Zero;
		var count3 = Vector256<TCounter>.Zero;

		// Ordered inequality includes finite/infinite differences; XOR includes exactly one NaN.
		for (; index <= left.Length - (4 * width); index += 4 * width)
		{
			var a0 = Vector256.LoadUnsafe(ref firstLeft, (nuint)index);
			var b0 = Vector256.LoadUnsafe(ref firstRight, (nuint)index);
			count0 -= FastCountDifferencesMask(a0, b0).As<T, TCounter>();
			var a1 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + width));
			var b1 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + width));
			count1 -= FastCountDifferencesMask(a1, b1).As<T, TCounter>();
			var a2 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (2 * width)));
			var b2 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (2 * width)));
			count2 -= FastCountDifferencesMask(a2, b2).As<T, TCounter>();
			var a3 = Vector256.LoadUnsafe(ref firstLeft, (nuint)(index + (3 * width)));
			var b3 = Vector256.LoadUnsafe(ref firstRight, (nuint)(index + (3 * width)));
			count3 -= FastCountDifferencesMask(a3, b3).As<T, TCounter>();
		}

		count0 = count0 + count1 + (count2 + count3);

		for (; index <= left.Length - width; index += width)
		{
			var a = Vector256.LoadUnsafe(ref firstLeft, (nuint)index);
			var b = Vector256.LoadUnsafe(ref firstRight, (nuint)index);
			count0 -= FastCountDifferencesMask(a, b).As<T, TCounter>();
		}

		return int.CreateChecked(Vector256.Sum(count0)) + FastCountDifferencesScalar(left, right, index);
	}

	/// <summary>
	/// Counts differing element pairs from the specified index using numeric equality.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <param name="index">The zero-based index at which processing begins.</param>
	/// <returns>The number of differing pairs in the remaining elements.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int FastCountDifferencesScalar<T>(T[] left, T[] right, int index)
		where T : unmanaged, INumber<T>
	{
		var count = 0;

		for (; index < left.Length; index++)
		{
			count += left[index].Equals(right[index]) ? 0 : 1;
		}

		return count;
	}

	/// <summary>
	/// Counts Int32, Single or Double matches using vector comparison masks and integer accumulators.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <typeparam name="TCounter">The signed integer accumulator type with the same lane width as the input.</typeparam>
	/// <param name="array">The source array.</param>
	/// <param name="value">The value to locate or count.</param>
	/// <returns>The number of matching elements.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static int FastCountVector256<T, TCounter>(T[] array, T value)
		where T : unmanaged, INumber<T>
		where TCounter : unmanaged, IBinaryInteger<TCounter>
	{
		// Every load is guarded by length minus the full block width. Offsets and
		// increments stay in [0, length]. The final narrowing conversion stays checked.
		unchecked
		{
			// Int32 and Single use Int32 counters. Double uses Int64 counters.
			var width = Vector256<T>.Count;
			var unrollWidth = 4 * width;
			var length = array.Length;
			var target = Vector256.Create(value);
			ref var first = ref MemoryMarshal.GetArrayDataReference(array);
			var index = 0;
			var count0 = Vector256<TCounter>.Zero;
			var count1 = Vector256<TCounter>.Zero;
			var count2 = Vector256<TCounter>.Zero;
			var count3 = Vector256<TCounter>.Zero;

			// Matching lanes contain all-one bits (-1 when reinterpreted as integers).
			// Subtracting the mask increments matching lanes without scalar popcounts.
			for (; index <= length - unrollWidth; index += unrollWidth)
			{
				var values0 = Vector256.LoadUnsafe(ref first, (nuint)index);
				count0 -= Vector256.Equals(values0, target).As<T, TCounter>();
				var values1 = Vector256.LoadUnsafe(ref first, (nuint)(index + width));
				count1 -= Vector256.Equals(values1, target).As<T, TCounter>();
				var values2 = Vector256.LoadUnsafe(ref first, (nuint)(index + (2 * width)));
				count2 -= Vector256.Equals(values2, target).As<T, TCounter>();
				var values3 = Vector256.LoadUnsafe(ref first, (nuint)(index + (3 * width)));
				count3 -= Vector256.Equals(values3, target).As<T, TCounter>();
			}

			count0 = count0 + count1 + (count2 + count3);

			// Process remaining complete vectors without reading beyond the array.
			for (; index <= length - width; index += width)
			{
				var values = Vector256.LoadUnsafe(ref first, (nuint)index);
				count0 -= Vector256.Equals(values, target).As<T, TCounter>();
			}

			// Every lane, partial sum, and final count is bounded by array.Length.
			var count = int.CreateChecked(Vector256.Sum(count0));

			// The caller routes NaN targets to MemoryExtensions.Count. For the remaining
			// inputs, == and Equals agree, including positive and negative zero.
			for (; index < length; index++)
			{
				count += array[index] == value ? 1 : 0;
			}

			return count;
		}
	}

	/// <summary>
	/// Calculates a Byte dot product using AVX2 and periodic Int32 accumulator reduction.
	/// </summary>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <returns>The exact dot product as an Int64 value.</returns>
	/// <remarks>Requires AVX2 support. Each block is limited to 32,768 elements. Four independent accumulators are used for larger inputs and widened before horizontal reduction.</remarks>
	private static long FastDotProductByte(byte[] left, byte[] right)
	{
		// 1024 vectors * 4 products per lane * 255^2 fits in Int32.
		// The entire Byte dot product fits in Int64, including the scalar tail.
		unchecked
		{
			const int width = 32;
			const int blockVectors = 1024;
			const int unrollThreshold = 256;
			var length = left.Length;
			ref var a = ref MemoryMarshal.GetArrayDataReference(left);
			ref var b = ref MemoryMarshal.GetArrayDataReference(right);
			var index = 0;
			long sum = 0;

			while (index <= length - width)
			{
				var vectors = Math.Min(blockVectors, (length - index) / width);
				var end = index + (vectors * width);
				var sum0 = Vector256<int>.Zero;

				if (length >= unrollThreshold)
				{
					var sum1 = Vector256<int>.Zero;
					var sum2 = Vector256<int>.Zero;
					var sum3 = Vector256<int>.Zero;

					for (; index <= end - (4 * width); index += 4 * width)
					{
						sum0 += FastDotProductByteProducts(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index));
						sum1 += FastDotProductByteProducts(ref Unsafe.Add(ref a, index + width), ref Unsafe.Add(ref b, index + width));
						sum2 += FastDotProductByteProducts(ref Unsafe.Add(ref a, index + (2 * width)), ref Unsafe.Add(ref b, index + (2 * width)));
						sum3 += FastDotProductByteProducts(ref Unsafe.Add(ref a, index + (3 * width)), ref Unsafe.Add(ref b, index + (3 * width)));
					}

					sum0 = sum0 + sum1 + (sum2 + sum3);
				}

				for (; index < end; index += width)
				{
					sum0 += FastDotProductByteProducts(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index));
				}

				// Each lane of the combined vector includes at most 1024 groups of four products.
				var (low, high) = Vector256.Widen(sum0);
				sum += Vector256.Sum(low + high);
			}

			return FastDotProductScalarInteger(left, right, index, sum);
		}
	}

	/// <summary>
	/// Multiplies 32 pairs of Byte elements and combines their products into eight Int32 lanes.
	/// </summary>
	/// <param name="left">A reference to the first element of the first vector-sized input block.</param>
	/// <param name="right">A reference to the first element of the second vector-sized input block.</param>
	/// <returns>Eight Int32 lanes, each containing the sum of four products.</returns>
	/// <remarks>Requires AVX2 support and a complete vector-sized block in both inputs.</remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static Vector256<int> FastDotProductByteProducts(ref byte left, ref byte right)
	{
		// Widen full unsigned-byte halves directly from 128-bit loads.
		// VPMADDWD is safe: both signed Int16 operands are in the range 0..255.
		var lo = Avx2.MultiplyAddAdjacent(
			Avx2.ConvertToVector256Int16(Vector128.LoadUnsafe(ref left)),
			Avx2.ConvertToVector256Int16(Vector128.LoadUnsafe(ref right)));
		var hi = Avx2.MultiplyAddAdjacent(
			Avx2.ConvertToVector256Int16(Vector128.LoadUnsafe(ref left, 16)),
			Avx2.ConvertToVector256Int16(Vector128.LoadUnsafe(ref right, 16)));

		return lo + hi;
	}

	/// <summary>
	/// Calculates a native-precision dot product using two independent FMA vector accumulators.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <returns>The dot product in the original floating-point precision.</returns>
	/// <remarks>Requires FMA support and Single or Double operands. Floating-point accumulation is not guaranteed to match sequential arithmetic bit for bit.</remarks>
	private static T FastDotProductFma2<T>(T[] left, T[] right)
		where T : unmanaged, IFloatingPointIeee754<T>
	{
		// Equal-length inputs and complete-vector loop guards bound all offsets and increments.
		unchecked
		{
			ref var a = ref MemoryMarshal.GetArrayDataReference(left);
			ref var b = ref MemoryMarshal.GetArrayDataReference(right);
			var width = Vector256<T>.Count;
			var index = 0;
			var sum0 = Vector256<T>.Zero;
			var sum1 = Vector256<T>.Zero;

			for (; index <= left.Length - (width * 2); index += width * 2)
			{
				sum0 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index), sum0);
				sum1 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index + width), ref Unsafe.Add(ref b, index + width), sum1);
			}

			for (; index <= left.Length - width; index += width)
			{
				sum0 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index), sum0);
			}

			return FastDotProductScalarFloating(left, right, index, Vector256.Sum(sum0 + sum1));
		}
	}

	/// <summary>
	/// Calculates a native-precision dot product using four independent FMA vector accumulators.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <returns>The dot product in the original floating-point precision.</returns>
	/// <remarks>Requires FMA support and Single or Double operands. Floating-point accumulation is not guaranteed to match sequential arithmetic bit for bit.</remarks>
	private static T FastDotProductFma4<T>(T[] left, T[] right)
		where T : unmanaged, IFloatingPointIeee754<T>
	{
		// Equal-length inputs and complete-vector loop guards bound all offsets and increments.
		unchecked
		{
			ref var a = ref MemoryMarshal.GetArrayDataReference(left);
			ref var b = ref MemoryMarshal.GetArrayDataReference(right);
			var width = Vector256<T>.Count;
			var index = 0;
			var sum0 = Vector256<T>.Zero;
			var sum1 = Vector256<T>.Zero;
			var sum2 = Vector256<T>.Zero;
			var sum3 = Vector256<T>.Zero;

			for (; index <= left.Length - (width * 4); index += width * 4)
			{
				sum0 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index), sum0);
				sum1 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index + width), ref Unsafe.Add(ref b, index + width), sum1);
				sum2 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index + (width * 2)), ref Unsafe.Add(ref b, index + (width * 2)), sum2);
				sum3 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index + (width * 3)), ref Unsafe.Add(ref b, index + (width * 3)), sum3);
			}

			for (; index <= left.Length - width; index += width)
			{
				sum0 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index), sum0);
			}

			return FastDotProductScalarFloating(left, right, index, Vector256.Sum(sum0 + sum1 + (sum2 + sum3)));
		}
	}

	/// <summary>
	/// Calculates a native-precision dot product using eight independent FMA vector accumulators.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <returns>The dot product in the original floating-point precision.</returns>
	/// <remarks>Requires FMA support and Single or Double operands. Floating-point accumulation is not guaranteed to match sequential arithmetic bit for bit.</remarks>
	private static T FastDotProductFma8<T>(T[] left, T[] right)
		where T : unmanaged, IFloatingPointIeee754<T>
	{
		// Equal-length inputs and complete-vector loop guards bound all offsets and increments.
		unchecked
		{
			ref var a = ref MemoryMarshal.GetArrayDataReference(left);
			ref var b = ref MemoryMarshal.GetArrayDataReference(right);
			var width = Vector256<T>.Count;
			var index = 0;
			var sum0 = Vector256<T>.Zero;
			var sum1 = Vector256<T>.Zero;
			var sum2 = Vector256<T>.Zero;
			var sum3 = Vector256<T>.Zero;
			var sum4 = Vector256<T>.Zero;
			var sum5 = Vector256<T>.Zero;
			var sum6 = Vector256<T>.Zero;
			var sum7 = Vector256<T>.Zero;

			for (; index <= left.Length - (width * 8); index += width * 8)
			{
				sum0 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index), sum0);
				sum1 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index + width), ref Unsafe.Add(ref b, index + width), sum1);
				sum2 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index + (width * 2)), ref Unsafe.Add(ref b, index + (width * 2)), sum2);
				sum3 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index + (width * 3)), ref Unsafe.Add(ref b, index + (width * 3)), sum3);
				sum4 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index + (width * 4)), ref Unsafe.Add(ref b, index + (width * 4)), sum4);
				sum5 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index + (width * 5)), ref Unsafe.Add(ref b, index + (width * 5)), sum5);
				sum6 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index + (width * 6)), ref Unsafe.Add(ref b, index + (width * 6)), sum6);
				sum7 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index + (width * 7)), ref Unsafe.Add(ref b, index + (width * 7)), sum7);
			}

			for (; index <= left.Length - width; index += width)
			{
				sum0 = FastDotProductFusedProducts(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index), sum0);
			}

			return FastDotProductScalarFloating(left, right, index, Vector256.Sum(sum0 + sum1 + (sum2 + sum3) + (sum4 + sum5 + (sum6 + sum7))));
		}
	}

	/// <summary>
	/// Loads corresponding floating-point vectors and accumulates their products using fused multiply-add.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="left">A reference to the first element of the first vector-sized input block.</param>
	/// <param name="right">A reference to the first element of the second vector-sized input block.</param>
	/// <param name="accumulator">The current vector accumulator.</param>
	/// <returns>The updated native-precision vector accumulator.</returns>
	/// <remarks>Requires FMA support and Single or Double operands. Floating-point accumulation is not guaranteed to match sequential arithmetic bit for bit.</remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static Vector256<T> FastDotProductFusedProducts<T>(ref T left, ref T right, Vector256<T> accumulator)
		where T : unmanaged, IFloatingPointIeee754<T>
	{
		if (typeof(T) == typeof(float))
		{
			var result = Fma.MultiplyAdd(Vector256.LoadUnsafe(ref Unsafe.As<T, float>(ref left)), Vector256.LoadUnsafe(ref Unsafe.As<T, float>(ref right)), Unsafe.As<Vector256<T>, Vector256<float>>(ref accumulator));
			return Unsafe.As<Vector256<float>, Vector256<T>>(ref result);
		}

		var doubleResult = Fma.MultiplyAdd(Vector256.LoadUnsafe(ref Unsafe.As<T, double>(ref left)), Vector256.LoadUnsafe(ref Unsafe.As<T, double>(ref right)), Unsafe.As<Vector256<T>, Vector256<double>>(ref accumulator));
		return Unsafe.As<Vector256<double>, Vector256<T>>(ref doubleResult);
	}

	/// <summary>
	/// Calculates an Int32 dot product using independent even and odd AVX2 widening accumulators.
	/// </summary>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <param name="unroll">True to process two vectors per iteration with four independent accumulators.</param>
	/// <returns>The dot product as an Int64 value, with wraparound on overflow.</returns>
	/// <remarks>Requires AVX2 support. The input arrays must have equal lengths.</remarks>
	private static long FastDotProductInt32(int[] left, int[] right, bool unroll)
	{
		// Each signed Int32 product fits in Int64. Vector and scalar additions deliberately
		// wrap modulo 2^64, matching the documented API contract on all hardware.
		unchecked
		{
			const int width = 8;
			var length = left.Length;
			ref var a = ref MemoryMarshal.GetArrayDataReference(left);
			ref var b = ref MemoryMarshal.GetArrayDataReference(right);
			var index = 0;
			var even0 = Vector256<long>.Zero;
			var odd0 = Vector256<long>.Zero;

			if (unroll)
			{
				var even1 = Vector256<long>.Zero;
				var odd1 = Vector256<long>.Zero;

				for (; index <= length - (2 * width); index += 2 * width)
				{
					FastDotProductInt32Accumulate(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index), ref even0, ref odd0);
					FastDotProductInt32Accumulate(ref Unsafe.Add(ref a, index + width), ref Unsafe.Add(ref b, index + width), ref even1, ref odd1);
				}

				even0 += even1;
				odd0 += odd1;
			}

			for (; index <= length - width; index += width)
			{
				FastDotProductInt32Accumulate(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index), ref even0, ref odd0);
			}

			return FastDotProductScalarInteger(left, right, index, Vector256.Sum(even0 + odd0));
		}
	}

	/// <summary>
	/// Accumulates the even and odd signed Int32 products in independent Int64 vectors.
	/// </summary>
	/// <remarks>Requires AVX2 and a complete vector in both input arrays.</remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void FastDotProductInt32Accumulate(ref int left, ref int right, ref Vector256<long> even, ref Vector256<long> odd)
	{
		var a = Vector256.LoadUnsafe(ref left);
		var b = Vector256.LoadUnsafe(ref right);
		even += Avx2.Multiply(a, b);
		odd += Avx2.Multiply((a.AsUInt64() >>> 32).AsInt32(), (b.AsUInt64() >>> 32).AsInt32());
	}

	/// <summary>
	/// Accumulates the remaining floating-point products using native-precision scalar arithmetic.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <param name="index">The zero-based index at which processing begins.</param>
	/// <param name="sum">The sum accumulated before processing the remaining elements.</param>
	/// <returns>The updated floating-point dot product.</returns>
	private static T FastDotProductScalarFloating<T>(T[] left, T[] right, int index, T sum)
		where T : unmanaged, IFloatingPointIeee754<T>
	{
		// The index starts within the validated equal-length input arrays.
		unchecked
		{
			for (; index < left.Length; index++)
			{
				sum += left[index] * right[index];
			}

			return sum;
		}
	}

	/// <summary>
	/// Accumulates remaining integer products after widening operands to Int64.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="left">The first input array.</param>
	/// <param name="right">The second input array, with the same length as the first.</param>
	/// <param name="index">The zero-based index at which processing begins.</param>
	/// <param name="sum">The sum accumulated before processing the remaining elements.</param>
	/// <returns>The updated Int64 dot product, with wraparound on overflow.</returns>
	private static long FastDotProductScalarInteger<T>(T[] left, T[] right, int index, long sum)
		where T : unmanaged, INumber<T>
	{
		// The index starts within the validated equal-length input arrays.
		unchecked
		{
			for (; index < left.Length; index++)
			{
				sum = unchecked(sum + (long.CreateChecked(left[index]) * long.CreateChecked(right[index])));
			}

			return sum;
		}
	}

	/// <summary>
	/// Fills the destination with consecutive zero-based indexes.
	/// </summary>
	/// <param name="destination">The destination array for the indexes.</param>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static void FastIndexesOfSequential(int[] destination)
	{
		// The loop guards keep every store and index increment within the array length.
		unchecked
		{
			var length = destination.Length;
			var index = 0;

			if (Vector256.IsHardwareAccelerated && length >= 64)
			{
				var width = Vector256<int>.Count;
				var indexes = Vector256.Create(0, 1, 2, 3, 4, 5, 6, 7);
				var increment = Vector256.Create(width);
				ref var first = ref MemoryMarshal.GetArrayDataReference(destination);

				for (; index <= length - width; index += width)
				{
					indexes.StoreUnsafe(ref first, (nuint)index);
					indexes += increment;
				}
			}

			for (; index < length; index++)
			{
				destination[index] = index;
			}
		}
	}

	/// <summary>
	/// Finds matching element indexes using vector comparison masks and scalar remainder processing.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="array">The source array.</param>
	/// <param name="value">The value to locate or count.</param>
	/// <param name="destination">The destination array for the indexes.</param>
	/// <returns>The number of indexes written to the destination.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static int FastIndexesOfVector256<T>(T[] array, T value, int[] destination)
		where T : unmanaged, INumber<T>
	{
		// Each load fits in the source, and each element contributes at most one index.
		unchecked
		{
			var width = Vector256<T>.Count;
			var unrollWidth = 4 * width;
			var length = array.Length;
			var target = Vector256.Create(value);
			ref var first = ref MemoryMarshal.GetArrayDataReference(array);
			var index = 0;
			var written = 0;

			// Extract four independent comparison masks and write indexes in source order.
			for (; index <= length - unrollWidth; index += unrollWidth)
			{
				var values0 = Vector256.LoadUnsafe(ref first, (nuint)index);
				var values1 = Vector256.LoadUnsafe(ref first, (nuint)(index + width));
				var values2 = Vector256.LoadUnsafe(ref first, (nuint)(index + (2 * width)));
				var values3 = Vector256.LoadUnsafe(ref first, (nuint)(index + (3 * width)));
				var mask0 = Vector256.Equals(values0, target).ExtractMostSignificantBits();
				var mask1 = Vector256.Equals(values1, target).ExtractMostSignificantBits();
				var mask2 = Vector256.Equals(values2, target).ExtractMostSignificantBits();
				var mask3 = Vector256.Equals(values3, target).ExtractMostSignificantBits();

				written = FastIndexesOfWriteMask(mask0, index, destination, written);
				written = FastIndexesOfWriteMask(mask1, index + width, destination, written);
				written = FastIndexesOfWriteMask(mask2, index + (2 * width), destination, written);
				written = FastIndexesOfWriteMask(mask3, index + (3 * width), destination, written);
			}

			// Process remaining complete vectors without reading beyond the array.
			for (; index <= length - width; index += width)
			{
				var values = Vector256.LoadUnsafe(ref first, (nuint)index);
				var mask = Vector256.Equals(values, target).ExtractMostSignificantBits();
				written = FastIndexesOfWriteMask(mask, index, destination, written);
			}

			for (; index < length; index++)
			{
				if (array[index].Equals(value))
				{
					destination[written++] = index;
				}
			}

			return written;
		}
	}

	/// <summary>
	/// Writes indexes represented by set bits in a comparison mask in ascending order.
	/// </summary>
	/// <param name="mask">The bit mask identifying matching elements.</param>
	/// <param name="offset">The source index corresponding to the lowest bit of the mask.</param>
	/// <param name="destination">The destination array for the indexes.</param>
	/// <param name="written">The number of indexes already written.</param>
	/// <returns>The total number of indexes written after processing the mask.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int FastIndexesOfWriteMask(uint mask, int offset, int[] destination, int written)
	{
		// Each set bit identifies a valid source lane. Array writes retain their bounds checks.
		unchecked
		{
			while (mask != 0)
			{
				destination[written++] = offset + BitOperations.TrailingZeroCount(mask);
				mask &= mask - 1u;
			}
		}

		return written;
	}


	//!
	/// <summary>
	/// Finds the minimum and maximum floating-point values using AVX comparisons.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="array">The source array.</param>
	/// <returns>The minimum and maximum values.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static (T Minimum, T Maximum) FastMinMaxFloatingPoint<T>(T[] array)
		where T : unmanaged, INumber<T>
	{
		var width = Vector256<T>.Count;
		var length = array.Length;
		ref var first = ref MemoryMarshal.GetArrayDataReference(array);
		var initial = Vector256.LoadUnsafe(ref first);
		var minimum = initial;
		var maximum = initial;
		var index = width;

		if (typeof(T) == typeof(float))
		{
			var nanMask = Avx.CompareUnordered(initial.AsSingle(), initial.AsSingle());

			for (; index <= length - width; index += width)
			{
				var values = Vector256.LoadUnsafe(ref first, (nuint)index).AsSingle();
				minimum = Avx.Min(minimum.AsSingle(), values).As<float, T>();
				maximum = Avx.Max(maximum.AsSingle(), values).As<float, T>();
				nanMask |= Avx.CompareUnordered(values, values);
			}

			if (Avx.MoveMask(nanMask) != 0)
			{
				return FastMinMaxScalar(array);
			}
		}
		else
		{
			var nanMask = Avx.CompareUnordered(initial.AsDouble(), initial.AsDouble());

			for (; index <= length - width; index += width)
			{
				var values = Vector256.LoadUnsafe(ref first, (nuint)index).AsDouble();
				minimum = Avx.Min(minimum.AsDouble(), values).As<double, T>();
				maximum = Avx.Max(maximum.AsDouble(), values).As<double, T>();
				nanMask |= Avx.CompareUnordered(values, values);
			}

			if (Avx.MoveMask(nanMask) != 0)
			{
				return FastMinMaxScalar(array);
			}
		}

		var result = FastMinMaxReduce(array, index, minimum, maximum);

		// Native AVX min/max may select either sign of zero on a tie.
		// Recompute when zero is an extremum to preserve generic math semantics.
		return T.IsZero(result.Minimum) || T.IsZero(result.Maximum)
			? FastMinMaxScalar(array)
			: result;
	}

	/// <summary>
	/// Finds the minimum and maximum integer values using vector comparisons and loop unrolling.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="array">The source array.</param>
	/// <param name="unroll">The number of independent vector accumulator groups to use.</param>
	/// <returns>The minimum and maximum values.</returns>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static (T Minimum, T Maximum) FastMinMaxInteger<T>(T[] array, int unroll)
		where T : unmanaged, INumber<T>
	{
		var width = Vector256<T>.Count;
		var length = array.Length;
		ref var first = ref MemoryMarshal.GetArrayDataReference(array);
		var initial = Vector256.LoadUnsafe(ref first);
		var min0 = initial;
		var max0 = initial;
		var index = width;

		if (unroll == 4)
		{
			var min1 = initial;
			var max1 = initial;
			var min2 = initial;
			var max2 = initial;
			var min3 = initial;
			var max3 = initial;

			for (; index <= length - (4 * width); index += 4 * width)
			{
				var values0 = Vector256.LoadUnsafe(ref first, (nuint)index);
				min0 = Vector256.Min(min0, values0);
				max0 = Vector256.Max(max0, values0);
				var values1 = Vector256.LoadUnsafe(ref first, (nuint)(index + width));
				min1 = Vector256.Min(min1, values1);
				max1 = Vector256.Max(max1, values1);
				var values2 = Vector256.LoadUnsafe(ref first, (nuint)(index + (2 * width)));
				min2 = Vector256.Min(min2, values2);
				max2 = Vector256.Max(max2, values2);
				var values3 = Vector256.LoadUnsafe(ref first, (nuint)(index + (3 * width)));
				min3 = Vector256.Min(min3, values3);
				max3 = Vector256.Max(max3, values3);
			}

			min0 = Vector256.Min(Vector256.Min(min0, min1), Vector256.Min(min2, min3));
			max0 = Vector256.Max(Vector256.Max(max0, max1), Vector256.Max(max2, max3));
		}
		else if (unroll == 2)
		{
			var min1 = initial;
			var max1 = initial;

			for (; index <= length - (2 * width); index += 2 * width)
			{
				var values0 = Vector256.LoadUnsafe(ref first, (nuint)index);
				min0 = Vector256.Min(min0, values0);
				max0 = Vector256.Max(max0, values0);

				var values1 = Vector256.LoadUnsafe(ref first, (nuint)(index + width));
				min1 = Vector256.Min(min1, values1);
				max1 = Vector256.Max(max1, values1);
			}

			min0 = Vector256.Min(min0, min1);
			max0 = Vector256.Max(max0, max1);
		}

		// Process remaining complete vectors.
		for (; index <= length - width; index += width)
		{
			var values = Vector256.LoadUnsafe(ref first, (nuint)index);
			min0 = Vector256.Min(min0, values);
			max0 = Vector256.Max(max0, values);
		}

		return FastMinMaxReduce(array, index, min0, max0);
	}

	/// <summary>
	/// Reduces the accumulated vector minimum and maximum values and processes any remaining scalar elements.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="array">The source array.</param>
	/// <param name="index">The zero-based index of the first remaining unprocessed element.</param>
	/// <param name="minimumVector">The vector containing the accumulated minimum values.</param>
	/// <param name="maximumVector">The vector containing the accumulated maximum values.</param>
	/// <returns>A tuple containing the minimum and maximum values in the array.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static (T Minimum, T Maximum) FastMinMaxReduce<T>(T[] array, int index,
		Vector256<T> minimumVector, Vector256<T> maximumVector)
		where T : unmanaged, INumber<T>
	{
		// All callers require SSE2. Combine halves, then reduce toward lane zero.
		var min = Vector128.Min(minimumVector.GetLower(), minimumVector.GetUpper());
		var max = Vector128.Max(maximumVector.GetLower(), maximumVector.GetUpper());
		min = Vector128.Min(min, Sse2.ShiftRightLogical128BitLane(min.AsByte(), 8).As<byte, T>());
		max = Vector128.Max(max, Sse2.ShiftRightLogical128BitLane(max.AsByte(), 8).As<byte, T>());

		if (Unsafe.SizeOf<T>() <= 4)
		{
			min = Vector128.Min(min, Sse2.ShiftRightLogical128BitLane(min.AsByte(), 4).As<byte, T>());
			max = Vector128.Max(max, Sse2.ShiftRightLogical128BitLane(max.AsByte(), 4).As<byte, T>());
		}

		if (Unsafe.SizeOf<T>() <= 2)
		{
			min = Vector128.Min(min, Sse2.ShiftRightLogical128BitLane(min.AsByte(), 2).As<byte, T>());
			max = Vector128.Max(max, Sse2.ShiftRightLogical128BitLane(max.AsByte(), 2).As<byte, T>());
		}

		if (Unsafe.SizeOf<T>() == 1)
		{
			min = Vector128.Min(min, Sse2.ShiftRightLogical128BitLane(min.AsByte(), 1).As<byte, T>());
			max = Vector128.Max(max, Sse2.ShiftRightLogical128BitLane(max.AsByte(), 1).As<byte, T>());
		}

		// Zero-filled upper lanes cannot reach lane zero in this reduction tree.
		var minimum = min.GetElement(0);
		var maximum = max.GetElement(0);

		for (; index < array.Length; index++)
		{
			minimum = T.Min(minimum, array[index]);
			maximum = T.Max(maximum, array[index]);
		}

		return (minimum, maximum);
	}

	/// <summary>
	/// Finds the minimum and maximum values of a nonempty array using scalar comparisons.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="array">The source array.</param>
	/// <returns>The minimum and maximum values.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static (T Minimum, T Maximum) FastMinMaxScalar<T>(T[] array)
		where T : unmanaged, INumber<T>
	{
		var minimum = array[0];
		var maximum = minimum;

		for (var index = 1; index < array.Length; index++)
		{
			var value = array[index];
			minimum = T.Min(minimum, value);
			maximum = T.Max(maximum, value);
		}

		return (minimum, maximum);
	}

	/// <summary>
	/// Replaces matching values in a Single or Double vector using an ordered equality comparison.
	/// </summary>
	/// <typeparam name="T">The floating-point element type.</typeparam>
	/// <param name="first">A reference to the first element of a complete vector.</param>
	/// <param name="oldVector">The vector containing the value to replace.</param>
	/// <param name="newVector">The vector containing the replacement value.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void FastReplaceVector256Block<T>(ref T first, Vector256<T> oldVector, Vector256<T> newVector)
		where T : unmanaged, INumber<T>
	{
		var value = Vector256.LoadUnsafe(ref first);
		var mask = Vector256.Equals(value, oldVector);
		Vector256.ConditionalSelect(mask, newVector, value).StoreUnsafe(ref first);
	}

	/// <summary>
	/// Replaces NaN values in a Single or Double array using four-way unrolled 256-bit SIMD processing.
	/// </summary>
	/// <typeparam name="T">The floating-point element type.</typeparam>
	/// <param name="array">The array to modify.</param>
	/// <param name="newValue">The replacement value.</param>
	/// <remarks>Requires hardware-accelerated Vector256 support and a Single or Double array.</remarks>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static void FastReplaceVector256NaN<T>(T[] array, T newValue)
		where T : unmanaged, INumber<T>
	{
		ref var first = ref MemoryMarshal.GetArrayDataReference(array);
		var newVector = Vector256.Create(newValue);
		var width = Vector256<T>.Count;
		var blockSize = width * 4;
		var length = array.Length;
		var index = 0;

		for (; index <= length - blockSize; index += blockSize)
		{
			FastReplaceVector256NaNBlock(ref Unsafe.Add(ref first, index), newVector);
			FastReplaceVector256NaNBlock(ref Unsafe.Add(ref first, index + width), newVector);
			FastReplaceVector256NaNBlock(ref Unsafe.Add(ref first, index + (width * 2)), newVector);
			FastReplaceVector256NaNBlock(ref Unsafe.Add(ref first, index + (width * 3)), newVector);
		}

		for (; index <= length - width; index += width)
		{
			FastReplaceVector256NaNBlock(ref Unsafe.Add(ref first, index), newVector);
		}

		for (; index < length; index++)
		{
			if (T.IsNaN(array[index]))
			{
				array[index] = newValue;
			}
		}
	}

	/// <summary>
	/// Replaces NaN values in a Single or Double vector by identifying elements that are unequal to themselves.
	/// </summary>
	/// <typeparam name="T">The floating-point element type.</typeparam>
	/// <param name="first">A reference to the first element of a complete vector.</param>
	/// <param name="newVector">The vector containing the replacement value.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void FastReplaceVector256NaNBlock<T>(ref T first, Vector256<T> newVector)
		where T : unmanaged, INumber<T>
	{
		var value = Vector256.LoadUnsafe(ref first);
		var mask = ~Vector256.Equals(value, value);
		Vector256.ConditionalSelect(mask, newVector, value).StoreUnsafe(ref first);
	}

	/// <summary>
	/// Replaces a non-NaN value in a Single or Double array using eight-way unrolled 256-bit SIMD processing.
	/// </summary>
	/// <typeparam name="T">The floating-point element type.</typeparam>
	/// <param name="array">The array to modify.</param>
	/// <param name="oldValue">The non-NaN value to replace.</param>
	/// <param name="newValue">The replacement value.</param>
	/// <remarks>Requires hardware-accelerated Vector256 support and a Single or Double array.</remarks>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static void FastReplaceVector256Unrolled8<T>(T[] array, T oldValue, T newValue)
		where T : unmanaged, INumber<T>
	{
		ref var first = ref MemoryMarshal.GetArrayDataReference(array);
		var oldVector = Vector256.Create(oldValue);
		var newVector = Vector256.Create(newValue);
		var width = Vector256<T>.Count;
		var blockSize = width * 8;
		var length = array.Length;
		var index = 0;

		for (; index <= length - blockSize; index += blockSize)
		{
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index + width), oldVector, newVector);
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 2)), oldVector, newVector);
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 3)), oldVector, newVector);
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 4)), oldVector, newVector);
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 5)), oldVector, newVector);
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 6)), oldVector, newVector);
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 7)), oldVector, newVector);
		}

		for (; index <= length - width; index += width)
		{
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
		}

		for (; index < length; index++)
		{
			if (array[index].Equals(oldValue))
			{
				array[index] = newValue;
			}
		}
	}

	/// <summary>
	/// Calculates the sum of a validated byte array, preserving the AVX2, SSE2, and scalar paths.
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static long FastSumByteCore(byte[] array)
	{
		// 255 * Int32.MaxValue fits in Int64. Each vector load is bounded by
		// length - width (or length - unrollWidth), and each index stays nonnegative.
		unchecked
		{
			var length = array.Length;
			var index = 0;
			long sum = 0;

			if (Avx2.IsSupported && length >= Vector256<byte>.Count)
			{
				const int width = 32;
				const int unrollWidth = width * 4;
				const int unrollThreshold = 256;

				var accumulator = Vector256<ulong>.Zero;
				var zero = Vector256<byte>.Zero;

				ref var first = ref MemoryMarshal.GetArrayDataReference(array);

				// Use four independent accumulators for larger arrays.
				if (length >= unrollThreshold)
				{
					var accumulator1 = Vector256<ulong>.Zero;
					var accumulator2 = Vector256<ulong>.Zero;
					var accumulator3 = Vector256<ulong>.Zero;

					for (; index <= length - unrollWidth;
						index += unrollWidth)
					{
						accumulator += Avx2.SumAbsoluteDifferences(
							Vector256.LoadUnsafe(ref first, (nuint)index),
							zero).AsUInt64();

						accumulator1 += Avx2.SumAbsoluteDifferences(
							Vector256.LoadUnsafe(ref first, (nuint)(index + width)),
							zero).AsUInt64();

						accumulator2 += Avx2.SumAbsoluteDifferences(
							Vector256.LoadUnsafe(ref first, (nuint)(index + (2 * width))),
							zero).AsUInt64();

						accumulator3 += Avx2.SumAbsoluteDifferences(
							Vector256.LoadUnsafe(ref first, (nuint)(index + (3 * width))),
							zero).AsUInt64();
					}

					// Combine the four independent accumulators.
					accumulator = accumulator + accumulator1 +
						(accumulator2 + accumulator3);
				}

				// Process any remaining complete 256-bit vectors.
				for (; index <= length - width; index += width)
				{
					var values = Vector256.LoadUnsafe(ref first, (nuint)index);

					accumulator += Avx2.SumAbsoluteDifferences(
						values, zero).AsUInt64();
				}

				sum = (long)Vector256.Sum(accumulator);
			}
			else if (Sse2.IsSupported && length >= Vector128<byte>.Count)
			{
				var accumulator = Vector128<ulong>.Zero;
				var zero = Vector128<byte>.Zero;

				ref var first = ref MemoryMarshal.GetArrayDataReference(array);

				for (; index <= length - Vector128<byte>.Count;
					index += Vector128<byte>.Count)
				{
					var values = Vector128.LoadUnsafe(ref first, (nuint)index);

					accumulator += Sse2.SumAbsoluteDifferences(
						values, zero).AsUInt64();
				}

				sum = (long)Vector128.Sum(accumulator);
			}

			// Process remaining elements or use the managed fallback.
			for (; index < length; index++)
			{
				sum += array[index];
			}

			return sum;
		}
	}

	/// <summary>
	/// Determines whether the byte array contains only zero values using progressively smaller SIMD blocks.
	/// </summary>
	/// <param name="array">The source array, containing at least 16 elements.</param>
	/// <returns><see langword="true"/> if all elements are zero; otherwise, <see langword="false"/>.</returns>
	/// <remarks>Each vector load is bounded by the remaining array length. Bitwise OR combines vectors without losing nonzero bits.</remarks>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static bool IsAllZeroVectorized(byte[] array)
	{
		ref var first = ref MemoryMarshal.GetArrayDataReference(array);
		var length = array.Length;
		var index = 0;

		if (Vector256.IsHardwareAccelerated)
		{
			var width = Vector256<byte>.Count;

			for (; index <= (length - (width * 8)); index += width * 8)
			{
				var v0 = Vector256.LoadUnsafe(ref first, (nuint)index);
				var v1 = Vector256.LoadUnsafe(ref first, (nuint)(index + width));
				var v2 = Vector256.LoadUnsafe(ref first, (nuint)(index + (width * 2)));
				var v3 = Vector256.LoadUnsafe(ref first, (nuint)(index + (width * 3)));
				var v4 = Vector256.LoadUnsafe(ref first, (nuint)(index + (width * 4)));
				var v5 = Vector256.LoadUnsafe(ref first, (nuint)(index + (width * 5)));
				var v6 = Vector256.LoadUnsafe(ref first, (nuint)(index + (width * 6)));
				var v7 = Vector256.LoadUnsafe(ref first, (nuint)(index + (width * 7)));
				var combined = v0 | v1 | (v2 | v3) | (v4 | v5 | (v6 | v7));

				if (!Vector256.EqualsAll(combined, Vector256<byte>.Zero))
				{
					return false;
				}
			}

			for (; index <= (length - (width * 4)); index += width * 4)
			{
				var v0 = Vector256.LoadUnsafe(ref first, (nuint)index);
				var v1 = Vector256.LoadUnsafe(ref first, (nuint)(index + width));
				var v2 = Vector256.LoadUnsafe(ref first, (nuint)(index + (width * 2)));
				var v3 = Vector256.LoadUnsafe(ref first, (nuint)(index + (width * 3)));
				var combined = v0 | v1 | (v2 | v3);

				if (!Vector256.EqualsAll(combined, Vector256<byte>.Zero))
				{
					return false;
				}
			}

			for (; index <= (length - (width * 2)); index += width * 2)
			{
				var v0 = Vector256.LoadUnsafe(ref first, (nuint)index);
				var v1 = Vector256.LoadUnsafe(ref first, (nuint)(index + width));
				var combined = v0 | v1;

				if (!Vector256.EqualsAll(combined, Vector256<byte>.Zero))
				{
					return false;
				}
			}

			for (; index <= (length - width); index += width)
			{
				var v0 = Vector256.LoadUnsafe(ref first, (nuint)index);

				if (!Vector256.EqualsAll(v0, Vector256<byte>.Zero))
				{
					return false;
				}
			}
		}

		if (Vector128.IsHardwareAccelerated)
		{
			var width = Vector128<byte>.Count;

			for (; index <= (length - width); index += width)
			{
				var value = Vector128.LoadUnsafe(ref first, (nuint)index);

				if (!Vector128.EqualsAll(value, Vector128<byte>.Zero))
				{
					return false;
				}
			}
		}

		for (; index < length; index++)
		{
			if (array[index] != 0)
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>Validates and resolves the requested concurrency.</summary>
	private static int ResolveParallelDegree(int maxDegreeOfParallelism)
	{
		if (maxDegreeOfParallelism == -1)
		{
			return Environment.ProcessorCount;
		}

		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDegreeOfParallelism);

		return maxDegreeOfParallelism;
	}

	/// <summary>
	/// Provides extension methods for arrays of unmanaged numeric types.
	/// </summary>
	/// <typeparam name="T">The numeric element type.</typeparam>
	/// <param name="array">The source array.</param>
	extension<T>([DisallowNull] T[] array) where T : unmanaged, INumber<T>
	{
		/// <summary>
		/// Counts occurrences of the specified numeric value in the array using
		/// hardware acceleration when beneficial and available.
		/// </summary>
		/// <param name="value">The numeric value to count.</param>
		/// <returns>The number of matching elements, or zero if the array is empty or no elements match.</returns>
		/// <remarks>
		/// <para>On AVX2 hardware, Single and Double arrays of at least 8 elements and
		/// Int32 arrays of at least 128 elements use 256-bit SIMD comparisons. Matching
		/// lanes are counted with integer accumulators. A scalar loop handles any
		/// elements left after the last complete vector.</para>
		/// <para>Shorter arrays, other numeric types (including Byte), NaN search values,
		/// and platforms without AVX2 use MemoryExtensions.Count.</para>
		/// <para>Equality follows <see cref="IEquatable{T}.Equals(T)"/> semantics.
		/// Positive and negative zero compare equal, and a NaN search value matches
		/// NaN elements through the built-in fallback. Infinity is compared normally.</para>
		/// <para>The method does not modify the array, requires no intermediate arrays
		/// or unsafe pointer declarations, and uses O(n) time and O(1) auxiliary space.
		/// For built-in numeric types, successful calls are designed to avoid managed
		/// allocations. Actual performance depends on hardware and runtime.</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = [10, 42, 20, 42, 30, 42];
		/// var count = numbers.FastCount(42); // 3
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastCount), author: "David McCarter", createdOn: "12/11/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public int FastCount(T value)
		{
			array = array.ArgumentNotNull();

			const int floatingPointThreshold = 8;
			const int int32Threshold = 128;
			var length = array.Length;

			if (Avx2.IsSupported && Vector256.IsHardwareAccelerated)
			{
				if (typeof(T) == typeof(int) && length >= int32Threshold)
				{
					return FastCountVector256<T, int>(array, value);
				}

				if (typeof(T) == typeof(float) && length >= floatingPointThreshold && !T.IsNaN(value))
				{
					return FastCountVector256<T, int>(array, value);
				}

				if (typeof(T) == typeof(double) && length >= floatingPointThreshold && !T.IsNaN(value))
				{
					return FastCountVector256<T, long>(array, value);
				}
			}

			return System.MemoryExtensions.Count((ReadOnlySpan<T>)array, value);
		}

		/// <summary>
		/// Counts the elements that differ at corresponding indexes in two numeric arrays using hardware acceleration when available.
		/// </summary>
		/// <param name="other">The numeric array to compare with this array.</param>
		/// <returns>The number of differing elements, or zero if both arrays are equal.</returns>
		/// <remarks>
		/// <para>Both arrays must have the same length. Empty arrays and identical array references return zero.</para>
		/// <para>On AVX2 hardware, Byte arrays use population counting, four-way SAD accumulation, or periodic
		/// Byte accumulation depending on their length. Int32 arrays use explicit AVX2 or eight-way vector
		/// accumulation. Single and Double arrays use ordered inequality and NaN-aware vector accumulation.</para>
		/// <para>Equality follows <see cref="IEquatable{T}.Equals(T)"/> semantics: NaN equals NaN and positive
		/// and negative zero compare equal. Floating-point comparisons do not use a tolerance.</para>
		/// <para>Short arrays, unsupported hardware, and other unmanaged numeric types use a managed loop.
		/// The SIMD thresholds are based on benchmark results and may vary in effectiveness across processors.</para>
		/// <para>Neither array is modified. Callers must not modify either array concurrently. The method uses
		/// O(n) time and O(1) auxiliary space and is designed to avoid managed allocations for valid built-in numeric inputs.</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when either array is null.</exception>
		/// <exception cref="ArgumentException">Thrown when the arrays have different lengths.</exception>
		/// <example>
		/// <code>
		/// int[] first = [10, 20, 30, 40, 50];
		/// int[] second = [10, 25, 30, 45, 50];
		/// var differences = first.FastCountDifferences(second); // 2
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastCountDifferences), author: "David McCarter", createdOn: "12/14/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.Available)]
		public int FastCountDifferences([DisallowNull] T[] other)
		{
			array = array.ArgumentNotNull();
			other = other.ArgumentNotNull();

			if (array.Length != other.Length)
			{

				ExceptionThrower.ThrowArgumentNullException(Resources.ErrorArraysMustHaveSameLength, nameof(other));
			}

			if (array.Length == 0 || ReferenceEquals(array, other))
			{
				return 0;
			}

			if (Avx2.IsSupported && Vector256.IsHardwareAccelerated)
			{
				if (typeof(T) == typeof(byte) && array.Length >= 32)
				{
					return array.Length >= 512
						? FastCountDifferencesBytePeriodic(array, other)
						: array.Length >= 128 ? FastCountDifferencesByteSad(array, other) : FastCountDifferencesBytePopCount(array, other);
				}

				if (array.Length >= 64)
				{
					if (typeof(T) == typeof(int))
					{
						return array.Length >= 8192 ? FastCountDifferencesInt32Unrolled8(array, other) : FastCountDifferencesInt32Explicit(array, other);
					}

					if (typeof(T) == typeof(float))
					{
						return FastCountDifferencesOrderedNaN<T, int>(array, other);
					}

					if (typeof(T) == typeof(double))
					{
						return FastCountDifferencesOrderedNaN<T, long>(array, other);
					}
				}
			}

			return FastCountDifferencesScalar(array, other, 0);
		}

		/// <summary>
		/// Finds all zero-based indexes of the specified numeric value in the array using hardware acceleration when available.
		/// </summary>
		/// <param name="value">The numeric value to locate.</param>
		/// <returns>An array of matching indexes in ascending order, or an empty array if no elements match.</returns>
		/// <remarks>
		/// <para>Uses FastCount to determine the exact result length. When no elements match,
		/// returns a shared empty array. When all elements match, generates sequential indexes
		/// using 256-bit SIMD operations when beneficial and available.</para>
		/// <para>Partially matching Byte, Int32, Single, and Double arrays containing at least
		/// 64 elements use four-way unrolled 256-bit SIMD comparisons and mask extraction on
		/// AVX2 hardware. Shorter arrays, other numeric types, unsupported hardware, and NaN
		/// search values use an equality-aware scalar search. The threshold is provisional.</para>
		/// <para>Equality follows <see cref="IEquatable{T}.Equals(T)"/> semantics. Positive and
		/// negative zero compare equal, and a NaN search value matches NaN elements.</para>
		/// <para>Allocates only the result array for successful nonempty results with built-in
		/// numeric types. The result may be allocated without zero initialization; every index
		/// is initialized before it is returned. The method does not modify the source array.
		/// Time complexity is O(n), with O(k) result space for k matches and O(1) auxiliary space.</para>
		/// <para>The source array must not be modified concurrently while this method executes.
		/// The counting and extraction passes require a stable source array.</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <exception cref="InvalidOperationException">Thrown when fewer matches are extracted than were counted.</exception>
		/// <exception cref="IndexOutOfRangeException">Thrown when more matches are extracted than were counted.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = [10, 42, 20, 42, 30, 42];
		/// var indexes = numbers.FastIndexesOf(42); // [1, 3, 5]
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastIndexesOf), author: "David McCarter", createdOn: "12/13/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public int[] FastIndexesOf(T value)
		{
			// FastCount validates the array before either pass reads its length.
			var count = array.FastCount(value);

			if (count == 0)
			{
				return [];
			}

			var result = GC.AllocateUninitializedArray<int>(count);

			if (count == array.Length)
			{
				FastIndexesOfSequential(result);

				return result;
			}

			var written = 0;

			if (array.Length >= 64 && Avx2.IsSupported && Vector256.IsHardwareAccelerated && (typeof(T) == typeof(byte) || typeof(T) == typeof(int) || typeof(T) == typeof(float) || typeof(T) == typeof(double)) && !T.IsNaN(value))
			{
				written = FastIndexesOfVector256(array, value, result);
			}
			else
			{
				for (var index = 0; index < array.Length; index++)
				{
					if (array[index].Equals(value))
					{
						result[written++] = index;
					}
				}
			}

			// Never return a partially initialized result if the match count changed.
			if (written != count)
			{
				ExceptionThrower.ThrowInvalidOperationException(Resources.ErrorMatchingElementsChanged);
			}

			return result;
		}


		//!![](426EF16F5A18CA3B063EE51163E9FFE7.png)
		/// <summary>
		/// Finds the minimum and maximum values in the array using hardware acceleration when available.
		/// </summary>
		/// <returns>A value tuple containing the minimum and maximum values.</returns>
		/// <remarks>
		/// <para>Byte and Int32 arrays use AVX2-supported Vector256 operations, optimized horizontal
		/// reduction, and adaptive loop unrolling. Single and Double arrays use AVX min/max
		/// instructions with NaN detection and signed-zero correction.</para>
		/// <para>Other unmanaged numeric types, short arrays, and unsupported hardware use a scalar
		/// implementation. Floating-point results follow the semantics of generic math Min and Max:
		/// NaN propagates to both results; negative zero sorts below positive zero.</para>
		/// <para>Dispatch thresholds are based on algorithm benchmarks and require validation of this
		/// production implementation. The method does not modify the array or require intermediate
		/// allocations. Time complexity is O(n), with O(1) auxiliary space.</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <exception cref="ArgumentException">Thrown when the array is empty.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = [10, -5, 30, 42];
		/// var (minimum, maximum) = numbers.FastMinMax();
		/// // minimum: -5; maximum: 42
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastMinMax), author: "David McCarter", createdOn: "12/10/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.Available)]
		public (T Minimum, T Maximum) FastMinMax()
		{
			array = array.ArgumentItemsExists();

			var length = array.Length;

			if (length == 1)
			{
				return (array[0], array[0]);
			}

			if (Avx2.IsSupported && Sse2.IsSupported)
			{
				if (typeof(T) == typeof(byte) && length >= 32)
				{
					var unroll = length >= 2048 ? 4 : length >= 512 ? 2 : 1;
					return FastMinMaxInteger(array, unroll);
				}

				if (typeof(T) == typeof(int) && length >= 8)
				{
					var unroll = length >= 256 ? 4 : length >= 24 ? 2 : 1;
					return FastMinMaxInteger(array, unroll);
				}
			}

			return Avx.IsSupported && Sse2.IsSupported &&
				((typeof(T) == typeof(float) && length >= 8) ||
				 (typeof(T) == typeof(double) && length >= 4))
				? FastMinMaxFloatingPoint(array)
				: FastMinMaxScalar(array);
		}

		/// <summary>
		/// Replaces all occurrences of the specified numeric value in the array using hardware acceleration when beneficial and available.
		/// </summary>
		/// <param name="oldValue">The numeric value to replace.</param>
		/// <param name="newValue">The replacement value.</param>
		/// <remarks>
		/// <para>Single and Double arrays containing at least 64 elements use eight-way unrolled 256-bit SIMD
		/// comparisons and conditional selection when hardware acceleration is available. When <paramref name="oldValue"/>
		/// is NaN, a dedicated four-way unrolled SIMD implementation identifies all NaN values.</para>
		/// <para>Other unmanaged numeric types, shorter arrays, and platforms without hardware-accelerated 256-bit vectors
		/// use the built-in span replacement method. An empty array is left unchanged.</para>
		/// <para>Equality follows <see cref="IEquatable{T}.Equals(T)"/> semantics: NaN equals NaN, and positive
		/// and negative zero compare equal. Floating-point comparisons do not use a tolerance. Matching elements
		/// are assigned the replacement value even when the old and new values compare equal.</para>
		/// <para>The array is modified in place. Callers must not modify the array concurrently.
		/// Time complexity is O(n), with O(1) auxiliary space. No intermediate arrays are allocated.</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// float[] numbers = [1f, 2f, 1f, 3f];
		/// numbers.FastReplace(1f, 10f);
		/// // numbers: 10, 2, 10, 3
		/// </code>
		/// </example>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastReplace), author: "David McCarter", createdOn: "12/18/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.Available)]
		public void FastReplace(T oldValue, T newValue)
		{
			array = array.ArgumentNotNull();

			if (Vector256.IsHardwareAccelerated && array.Length >= 64 &&
				(typeof(T) == typeof(float) || typeof(T) == typeof(double)))
			{
				if (T.IsNaN(oldValue))
				{
					FastReplaceVector256NaN(array, newValue);
				}
				else
				{
					FastReplaceVector256Unrolled8(array, oldValue, newValue);
				}
			}
			else
			{
				System.MemoryExtensions.Replace(array.AsSpan(), oldValue, newValue);
			}
		}
	}

	/// <summary>
	/// Provides extension methods for arrays of unmanaged types.
	/// </summary>
	/// <typeparam name="T">The unmanaged element type.</typeparam>
	/// <param name="array">The source array.</param>
	extension<T>([DisallowNull] T[] array) where T : unmanaged
	{
		/// <summary>
		/// Converts an unmanaged array to its native-endian byte
		/// representation using optimized bulk memory copying.
		/// </summary>
		/// <returns>
		/// A byte array containing the binary representation of the
		/// source array, or an empty array if the source array is empty.
		/// </returns>
		/// <remarks>
		/// Uses <see cref="MemoryMarshal.Cast{TFrom, TTo}(Span{TFrom})"/>
		/// to reinterpret the destination byte array as a span of
		/// <typeparamref name="T"/> elements, enabling efficient bulk
		/// memory copying without intermediate allocations.
		/// <para>
		/// The resulting bytes use the system's native endianness and
		/// reflect the in-memory layout of the source elements,
		/// including any structure padding.
		/// </para>
		/// <para>
		/// This method is not intended for platform-independent
		/// binary serialization.
		/// </para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">
		/// Thrown when the array is null.
		/// </exception>
		/// <exception cref="OverflowException">
		/// Thrown when the required byte length exceeds
		/// <see cref="int.MaxValue"/>.
		/// </exception>
		/// <example>
		/// <code>
		/// int[] numbers = [1, 2, 3, 4, 5];
		/// byte[] bytes = numbers.FastConvertToBytes();
		/// Console.WriteLine(bytes.Length); // Output: 20
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastConvertToBytes), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public byte[] FastConvertToBytes()
		{
			array = array.ArgumentNotNull();

			if (array.Length == 0)
			{
				return [];
			}

			var bytes = new byte[checked(array.Length * Unsafe.SizeOf<T>())];
			var destination = MemoryMarshal.Cast<byte, T>(bytes.AsSpan());

			array.AsSpan().CopyTo(destination);

			return bytes;
		}
	}

	/// <summary>
	/// Provides extension methods for <see cref="byte"/> arrays.
	/// </summary>
	/// <param name="array">The byte array instance.</param>
	extension([DisallowNull] byte[] array)
	{
		/// <summary>
		/// Returns a <see cref="string"/> representation of this byte array using <see cref="FastStringBuilder"/> with a pooled <see cref="System.Text.StringBuilder"/> for improved performance.
		/// </summary>
		/// <returns>A <see cref="string"/> that represents the byte array.</returns>
		/// <remarks>
		/// Internally delegates to <see cref="FastStringBuilder"/>, which uses pooled
		/// <see cref="System.Text.StringBuilder"/> instances to avoid per-call heap allocations.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// byte[] data = { 65, 66, 67 };
		/// string result = data.BytesToString();
		/// Console.WriteLine(result); // Output: ABC
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(BytesToString), "David McCarter", "11/21/2020", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.Available)]
		public string BytesToString()
		{
			return FastStringBuilder.BytesToString(ref array);
		}

		/// <summary>
		/// Calculates the arithmetic mean of all elements in the byte array.
		/// </summary>
		/// <returns>The arithmetic mean as a <see cref="double"/>.</returns>
		/// <remarks>
		/// Uses the same hardware-accelerated summation kernel as <see cref="FastSum"/> without repeating validation.
		/// <para>Uses O(n) time and O(1) auxiliary space without modifying the array.</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null or empty.</exception>
		/// <example>
		/// <code>
		/// byte[] numbers = [10, 20, 30, 40, 50];
		/// var average = numbers.FastAverage(); // 30
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastAverage), author: "David McCarter", createdOn: "12/11/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public double FastAverage()
		{
			array = array.ArgumentItemsExists();

			return (double)FastSumByteCore(array) / array.Length;
		}

		/// <summary>
		/// Calculates the dot product of two byte arrays using hardware acceleration when available.
		/// </summary>
		/// <param name="other">The second array, with the same length as the source array.</param>
		/// <returns>The sum of corresponding element products, or zero for empty arrays.</returns>
		/// <remarks>
		/// <para>Products are accumulated using bounded Int32 vector blocks and reduced into Int64 values; all possible byte-array dot products fit in Int64.</para>
		/// <para>Uses O(n) time and O(1) auxiliary space without modifying either array.</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Either array is null.</exception>
		/// <exception cref="ArgumentException">The arrays have different lengths.</exception>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastDotProduct), author: "David McCarter", createdOn: "12/15/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public long FastDotProduct([DisallowNull] byte[] other)
		{
			array = array.ArgumentNotNull();
			other = other.ArgumentNotNull();


			if (array.Length != other.Length)
			{
				ExceptionThrower.ThrowArgumentException(Resources.ErrorArraysMustHaveSameLength, nameof(other));
			}

			return Avx2.IsSupported && array.Length >= 64
				? FastDotProductByte(array, other)
				: FastDotProductScalarInteger(array, other, 0, 0);
		}

		/// <summary>
		/// Calculates the sum of all elements in a byte array using
		/// hardware-accelerated SIMD instructions when available.
		/// </summary>
		/// <returns>
		/// The sum of all elements as a 64-bit signed integer.
		/// Returns zero if the array is empty.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Uses AVX2 with four independent 256-bit vector accumulators
		/// for larger arrays to improve instruction-level parallelism
		/// and reduce loop overhead.
		/// </para>
		/// <para>
		/// Smaller arrays use a single vector accumulator. On processors
		/// without AVX2 support, the method uses SSE2 when available,
		/// otherwise falling back to a managed loop.
		/// </para>
		/// <para>
		/// Uses 64-bit accumulators to prevent arithmetic overflow.
		/// This method does not modify the source array or allocate
		/// managed memory.
		/// </para>
		/// <para>
		/// This is an O(n) operation with O(1) auxiliary space.
		/// Actual performance depends on processor architecture,
		/// hardware capabilities, array size, and JIT optimization.
		/// </para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">
		/// Thrown when the array is null.
		/// </exception>
		/// <example>
		/// <code>
		/// byte[] numbers = [10, 20, 30, 40, 50];
		/// long sum = numbers.FastSum();
		/// Console.WriteLine(sum); // Output: 150
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastSum), author: "David McCarter", createdOn: "12/9/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public long FastSum()
		{
			array = array.ArgumentNotNull();

			return FastSumByteCore(array);
		}

		/// <summary>
		/// Computes a SHA-256 hash of the byte array using <see cref="SHA256"/>.
		/// </summary>
		/// <returns>A new byte array containing the 32-byte SHA-256 hash.</returns>
		/// <remarks>
		/// Delegates directly to <see cref="SHA256.HashData(ReadOnlySpan{byte})"/>, which uses
		/// hardware acceleration when available. The returned array is always 32 rom in length.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// byte[] data = System.Text.Encoding.UTF8.GetBytes("hello");
		/// byte[] hash = data.FastHashData();
		/// Console.WriteLine(hash.Length); // Output: 32
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastHashData), author: "David McCarter", createdOn: "3/11/2024", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public byte[] FastHashData()
		{
			return SHA256.HashData(array);
		}
		/// <summary>
		/// Determines whether the byte array contains only zero values.
		/// </summary>
		/// <returns><see langword="true"/> if the array is empty or every element is zero; otherwise, <see langword="false"/>.</returns>
		/// <remarks>
		/// <para>Checks the first byte before scanning the remaining data. When hardware acceleration is available,
		/// uses 256-bit SIMD with eight-, four-, and two-way loop unrolling, followed by smaller vector blocks
		/// and scalar remainder processing. Uses the built-in span search when SIMD is unavailable.</para>
		/// <para>Does not modify the array or allocate managed memory on successful execution.
		/// Best-case time complexity is O(1), worst-case time complexity is O(n), and auxiliary space complexity is O(1).</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// byte[] data = [0, 0, 0];
		/// bool result = data.IsAllZero(); // true
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(IsAllZero), author: "David McCarter", createdOn: "12/16/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.Available)]
		public bool IsAllZero()
		{
			array = array.ArgumentNotNull();

			if (array.Length == 0)
			{
				return true;
			}

			if (array[0] != 0)
			{
				return false;
			}

			if ((array.Length >= 16) && (Vector256.IsHardwareAccelerated || Vector128.IsHardwareAccelerated))
			{
				return IsAllZeroVectorized(array);
			}

			if (array.Length < 16)
			{
				for (var index = 1; index < array.Length; index++)
				{
					if (array[index] != 0)
					{
						return false;
					}
				}

				return true;
			}

			return !System.MemoryExtensions.ContainsAnyExcept<byte>(array.AsSpan(), 0);
		}

	}

	/// <summary>
	/// Provides extension methods for <see cref="int"/> arrays.
	/// </summary>
	/// <param name="array">The source array.</param>
	extension([DisallowNull] int[] array)
	{
		/// <summary>
		/// Calculates the arithmetic mean of all elements in the int array.
		/// </summary>
		/// <returns>The arithmetic mean as a <see cref="double"/>.</returns>
		/// <remarks>
		/// <para>Uses four independent 256-bit Int64 vector accumulators, processing two
		/// widened Int32 vectors per iteration. All possible sums of a valid Int32 array fit
		/// in Int64, including partial sums.</para>
		/// <para>Arrays shorter than 64 elements and unsupported hardware use LINQ
		/// for the initial calculation. The SIMD threshold is provisional.</para>
		/// <para>Uses O(n) time and O(1) auxiliary space without modifying the array.</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null or empty.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = [10, 20, 30, 40, 50];
		/// var average = numbers.FastAverage(); // 30
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastAverage), author: "David McCarter", createdOn: "12/11/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public double FastAverage()
		{
			array = array.ArgumentItemsExists();

			return Vector256.IsHardwareAccelerated && array.Length >= 64
				? FastAverageInt32(array)
				: Enumerable.Average(array);
		}

		/// <summary>
		/// Calculates the dot product of two int arrays using hardware acceleration when available.
		/// </summary>
		/// <param name="other">The second array, with the same length as the source array.</param>
		/// <returns>The sum of corresponding element products, or zero for empty arrays.</returns>
		/// <remarks>
		/// <para>Integer products are widened before multiplication. Int64 accumulation wraps on overflow.</para>
		/// <para>Uses O(n) time and O(1) auxiliary space without modifying either array.</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Either array is null.</exception>
		/// <exception cref="ArgumentException">The arrays have different lengths.</exception>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastDotProduct), author: "David McCarter", createdOn: "12/15/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public long FastDotProduct([DisallowNull] int[] other)
		{
			array = array.ArgumentNotNull();
			other = other.ArgumentNotNull();

			if (array.Length != other.Length)
			{
				ExceptionThrower.ThrowArgumentException(Resources.ErrorArraysMustHaveSameLength, nameof(other));
			}

			return Avx2.IsSupported && array.Length >= 64
				? FastDotProductInt32(array, other, array.Length >= 128)
				: FastDotProductScalarInteger(array, other, 0, 0);
		}
	}

	/// <summary>
	/// Provides extension methods for <see cref="float"/> arrays.
	/// </summary>
	/// <param name="array">The source array.</param>
	extension([DisallowNull] float[] array)
	{
		/// <summary>
		/// Calculates the arithmetic mean of all elements in the float array.
		/// </summary>
		/// <returns>The arithmetic mean as a <see cref="float"/>.</returns>
		/// <remarks>
		/// <para>Uses two independent 256-bit double-precision vector accumulators
		/// to reduce rounding errors and prevent finite Single summation overflow.</para>
		/// <para>Arrays shorter than 64 elements and unsupported hardware use LINQ
		/// for the initial calculation. The SIMD threshold is provisional.</para>
		/// <para>Floating-point addition is not associative. Results can differ from LINQ;
		/// correct rounding and elimination of catastrophic cancellation are not guaranteed.</para>
		/// <para>Uses O(n) time and O(1) auxiliary space without modifying the array.</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null or empty.</exception>
		/// <example>
		/// <code>
		/// float[] numbers = [10, 20, 30, 40, 50];
		/// var average = numbers.FastAverage(); // 30
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastAverage), author: "David McCarter", createdOn: "12/11/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public float FastAverage()
		{
			array = array.ArgumentItemsExists();

			return Vector256.IsHardwareAccelerated && array.Length >= 64
				? FastAverageSingle(array)
				: Enumerable.Average(array);
		}

		/// <summary>
		/// Calculates the dot product of two float arrays using hardware acceleration when available.
		/// </summary>
		/// <param name="other">The second array, with the same length as the source array.</param>
		/// <returns>The sum of corresponding element products, or zero for empty arrays.</returns>
		/// <remarks>
		/// <para>Uses native-precision SIMD fused multiply-add when available. Rounding, cancellation, overflow, underflow, and special-value results can differ from sequential multiplication and summation. Results are not guaranteed to be correctly rounded or bitwise identical across hardware architectures or array lengths.</para>
		/// <para>Uses O(n) time and O(1) auxiliary space without modifying either array.</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Either array is null.</exception>
		/// <exception cref="ArgumentException">The arrays have different lengths.</exception>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastDotProduct), author: "David McCarter", createdOn: "12/15/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public float FastDotProduct([DisallowNull] float[] other)
		{
			array = array.ArgumentNotNull();
			other = other.ArgumentNotNull();

			if (array.Length != other.Length)
			{
				ExceptionThrower.ThrowArgumentException(Resources.ErrorArraysMustHaveSameLength, nameof(other));
			}

			return !Fma.IsSupported || array.Length < 64
				? FastDotProductScalarFloating(array, other, 0, 0f)
				: array.Length < 256 ? FastDotProductFma2(array, other)
				: array.Length < 8192 ? FastDotProductFma4(array, other) : FastDotProductFma8(array, other);
		}
	}

	/// <summary>
	/// Provides extension methods for <see cref="double"/> arrays.
	/// </summary>
	/// <param name="array">The source array.</param>
	extension([DisallowNull] double[] array)
	{
		/// <summary>
		/// Calculates the arithmetic mean of all elements in the double array.
		/// </summary>
		/// <returns>The arithmetic mean as a <see cref="double"/>.</returns>
		/// <remarks>
		/// <para>Uses four independent 256-bit vector accumulators. Nonfinite intermediate
		/// results trigger a scaled compensated summation fallback with explicit NaN and
		/// infinity handling.</para>
		/// <para>Scaling can lose extremely small contributions during overflow recovery.</para>
		/// <para>Arrays shorter than 64 elements and unsupported hardware use LINQ
		/// for the initial calculation. The SIMD threshold is provisional.</para>
		/// <para>Floating-point addition is not associative. Results can differ from LINQ;
		/// correct rounding and elimination of catastrophic cancellation are not guaranteed.</para>
		/// <para>Uses O(n) time and O(1) auxiliary space without modifying the array.</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null or empty.</exception>
		/// <example>
		/// <code>
		/// double[] numbers = [10, 20, 30, 40, 50];
		/// var average = numbers.FastAverage(); // 30
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastAverage), author: "David McCarter", createdOn: "12/11/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public double FastAverage()
		{
			array = array.ArgumentItemsExists();

			var average = Vector256.IsHardwareAccelerated && array.Length >= 64
				? FastAverageDouble(array)
				: Enumerable.Average(array);

			return double.IsFinite(average) ? average : FastAverageDoubleExceptional(array);
		}

		/// <summary>
		/// Calculates the dot product of two double arrays using hardware acceleration when available.
		/// </summary>
		/// <param name="other">The second array, with the same length as the source array.</param>
		/// <returns>The sum of corresponding element products, or zero for empty arrays.</returns>
		/// <remarks>
		/// <para>Uses native-precision SIMD fused multiply-add when available. Rounding, cancellation, overflow, underflow, and special-value results can differ from sequential multiplication and summation. Results are not guaranteed to be correctly rounded or bitwise identical across hardware architectures or array lengths.</para>
		/// <para>Uses O(n) time and O(1) auxiliary space without modifying either array.</para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Either array is null.</exception>
		/// <exception cref="ArgumentException">The arrays have different lengths.</exception>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastDotProduct), author: "David McCarter", createdOn: "12/15/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public double FastDotProduct([DisallowNull] double[] other)
		{
			array = array.ArgumentNotNull();
			other = other.ArgumentNotNull();

			if (array.Length != other.Length)
			{
				ExceptionThrower.ThrowArgumentException(Resources.ErrorArraysMustHaveSameLength, nameof(other));
			}

			return !Fma.IsSupported || array.Length < 64
				? FastDotProductScalarFloating(array, other, 0, 0d)
				: array.Length < 256 ? FastDotProductFma2(array, other) : FastDotProductFma8(array, other);
		}
	}

	/// <summary>
	/// Provides extension methods for arrays of type <typeparamref name="T"/>.
	/// </summary>
	/// <typeparam name="T">The type of elements in the array.</typeparam>
	/// <param name="array">The array instance.</param>
	extension<T>([DisallowNull] T[] array)
	{
		/// <summary>Enumerates zero-copy batches of the source array.</summary>
		/// <param name="batchSize">Maximum number of elements in each batch; must be positive.</param>
		/// <returns>A sequence of read-only memory views.</returns>
		/// <remarks>Views share the source array. Do not modify the array while consumers use the views. An empty array yields no batches.</remarks>
		/// <exception cref="ArgumentNullException">A required argument is null.</exception>
		[Information(nameof(FastBatch), author: "David McCarter", createdOn: "12/25/2026", UnitTestStatus = UnitTestStatus.None, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.New)]
		public IEnumerable<ReadOnlyMemory<T>> FastBatch(int batchSize)
		{
			ArgumentNullException.ThrowIfNull(array);
			ArgumentOutOfRangeException.ThrowIfNegativeOrZero(batchSize);
			return EnumerateBatches(array, batchSize);
		}

		/// <summary>Transforms array elements into a new array in source order.</summary>
		/// <typeparam name="TResult">The result element type.</typeparam>
		/// <param name="selector">Transformation delegate.</param>
		/// <param name="maxDegreeOfParallelism">Maximum concurrency; -1 uses the processor count.</param>
		/// <param name="parallelThreshold">Minimum length for parallel execution.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		/// <returns>The transformed array.</returns>
		/// <remarks>Parallel delegates must be thread-safe. The threshold is a tuning parameter, not a universal performance guarantee.</remarks>
		/// <exception cref="ArgumentNullException">A required argument is null.</exception>
		[Information(nameof(FastTransform), author: "David McCarter", createdOn: "12/25/2026", UnitTestStatus = UnitTestStatus.None, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.New)]
		public TResult[] FastTransform<TResult>([DisallowNull] Func<T, TResult> selector, int maxDegreeOfParallelism = -1, int parallelThreshold = 256, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(array);
			ArgumentNullException.ThrowIfNull(selector);
			ArgumentOutOfRangeException.ThrowIfNegativeOrZero(parallelThreshold);

			var degree = ResolveParallelDegree(maxDegreeOfParallelism);

			cancellationToken.ThrowIfCancellationRequested();

			if (array.Length == 0)
			{
				return [];
			}

			var results = new TResult[array.Length];

			if (degree == 1 || array.Length < parallelThreshold)
			{
				for (var index = 0; index < array.Length; index++)
				{
					cancellationToken.ThrowIfCancellationRequested();
					results[index] = selector(array[index]);
				}
			}
			else
			{
				_ = Parallel.For(0, array.Length, new ParallelOptions { MaxDegreeOfParallelism = degree, CancellationToken = cancellationToken }, index => results[index] = selector(array[index]));
			}

			return results;
		}

		/// <summary>Asynchronously transforms array elements in source order.</summary>
		/// <typeparam name="TResult">The result element type.</typeparam>
		/// <param name="selector">Asynchronous transformation delegate.</param>
		/// <param name="maxDegreeOfParallelism">Maximum concurrency; -1 uses the processor count.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		/// <returns>A task containing the transformed array.</returns>
		/// <remarks>Delegates must be thread-safe. Cancellation is cooperative. No partial result is returned on failure.</remarks>
		/// <exception cref="ArgumentNullException">A required argument is null.</exception>
		[Information(nameof(FastTransformAsync), author: "David McCarter", createdOn: "12/25/2026", UnitTestStatus = UnitTestStatus.None, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.New)]
		public async Task<TResult[]> FastTransformAsync<TResult>([DisallowNull] Func<T, CancellationToken, ValueTask<TResult>> selector, int maxDegreeOfParallelism = -1, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(array);
			ArgumentNullException.ThrowIfNull(selector);

			var degree = ResolveParallelDegree(maxDegreeOfParallelism);

			cancellationToken.ThrowIfCancellationRequested();

			if (array.Length == 0)
			{
				return [];
			}

			var results = new TResult[array.Length];

			if (degree == 1 || array.Length == 1)
			{
				for (var index = 0; index < array.Length; index++)
				{
					cancellationToken.ThrowIfCancellationRequested();
					results[index] = await selector(array[index], cancellationToken).ConfigureAwait(false);
				}
			}
			else
			{
				await Parallel.ForEachAsync(Enumerable.Range(0, array.Length), new ParallelOptions { MaxDegreeOfParallelism = degree, CancellationToken = cancellationToken }, async (index, token) =>
				{
					results[index] = await selector(array[index], token).ConfigureAwait(false);
				}).ConfigureAwait(false);
			}

			return results;
		}

		/// <summary>Processes array elements asynchronously without allocating a result array.</summary>
		/// <param name="action">Asynchronous processing delegate.</param>
		/// <param name="maxDegreeOfParallelism">Maximum concurrency; -1 uses the processor count.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		/// <returns>A task representing completion.</returns>
		/// <remarks>Delegates must be thread-safe. Side effects may already have occurred if processing fails.</remarks>
		/// <exception cref="ArgumentNullException">A required argument is null.</exception>
		[Information(nameof(FastProcessorAsync), author: "David McCarter", createdOn: "12/25/2026", UnitTestStatus = UnitTestStatus.None, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.New)]
		public async Task FastProcessorAsync([DisallowNull] Func<T, CancellationToken, ValueTask> action, int maxDegreeOfParallelism = -1, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(array);
			ArgumentNullException.ThrowIfNull(action);

			var degree = ResolveParallelDegree(maxDegreeOfParallelism);

			cancellationToken.ThrowIfCancellationRequested();

			if (degree == 1 || array.Length <= 1)
			{
				foreach (var item in array)
				{
					cancellationToken.ThrowIfCancellationRequested();
					await action(item, cancellationToken).ConfigureAwait(false);
				}

				return;
			}

			await Parallel.ForEachAsync(array, new ParallelOptions { MaxDegreeOfParallelism = degree, CancellationToken = cancellationToken }, action).ConfigureAwait(false);
		}

		/// <summary>Distributes every array element to each synchronous consumer.</summary>
		/// <param name="consumers">Consumer delegates.</param>
		/// <param name="maxDegreeOfParallelism">Maximum concurrent consumers; -1 uses the processor count.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		/// <remarks>Each consumer receives elements in source order. Consumers can run concurrently and must not modify the source array. Failure can leave partial delivery.</remarks>
		/// <exception cref="ArgumentNullException">A required argument is null.</exception>
		[Information(nameof(FastDistribute), author: "David McCarter", createdOn: "12/25/2026", UnitTestStatus = UnitTestStatus.None, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.New)]
		public void FastDistribute([DisallowNull] IReadOnlyList<Action<T>> consumers, int maxDegreeOfParallelism = -1, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(array);
			ArgumentNullException.ThrowIfNull(consumers);

			var degree = ResolveParallelDegree(maxDegreeOfParallelism);
			var targets = consumers.ToArray();

			foreach (var target in targets)
			{
				ArgumentNullException.ThrowIfNull(target);
			}

			cancellationToken.ThrowIfCancellationRequested();

			if (array.Length == 0 || targets.Length == 0)
			{
				return;
			}

			_ = Parallel.For(0, targets.Length, new ParallelOptions { MaxDegreeOfParallelism = degree, CancellationToken = cancellationToken }, index =>
			{
				var target = targets[index];
				foreach (var item in array)
				{
					cancellationToken.ThrowIfCancellationRequested();
					target(item);
				}
			});
		}

		/// <summary>
		/// Adds an item to the beginning of the specified array.
		/// </summary>
		/// <param name="item">The item to add to the array.</param>
		/// <returns>A new array with the item prepended. Returns the original array unchanged when <paramref name="item"/> is null.</returns>
		/// <remarks>
		/// Allocates a new array of length + 1, places <paramref name="item"/> at index 0, then copies
		/// the original elements using <see cref="System.MemoryExtensions.AsSpan{T}(T[])"/> for efficient bulk transfer.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 2, 3, 4 };
		/// int[] result = numbers.AddFirst(1);
		/// // result: { 1, 2, 3, 4 }
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(AddFirst), author: "David McCarter", createdOn: "7/15/2020", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public T[] AddFirst([AllowNull] in T item)
		{
			array = array.ArgumentNotNull();

			if (item is null)
			{
				return array;
			}

			var length = array.Length;
			var result = new T[length + 1];
			result[0] = item;

			// SUGGESTION FROM COPILOT SLOWER
			Array.Copy(array, 0, result, 1, length);

			return result;
		}


		/// <summary>
		/// Searches for the specified item and returns the zero-based index of its first occurrence in the array.
		/// </summary>
		/// <param name="item">The item to locate in the array.</param>
		/// <returns>
		/// The zero-based index of the first occurrence of <paramref name="item"/> within the entire array, if found; otherwise, -1.
		/// </returns>
		/// <remarks>
		/// This method uses <see cref="System.MemoryExtensions.IndexOf{T}(Span{T}, T)"/> for optimal performance,
		/// which leverages vectorization when possible and provides better performance than <see cref="Array.IndexOf{T}(T[], T)"/>,
		/// especially for larger arrays.
		/// The method performs an equality comparison using <see cref="EqualityComparer{T}.Default"/>.
		/// If type <typeparamref name="T"/> overrides the <see cref="object.Equals(object)"/> method, that override is used for the comparison.
		/// This is an O(n) operation, where n is the length of the array.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when <c>array</c> or <paramref name="item"/> is null.</exception>
		/// <example>
		/// This example shows how to find the index of an item in an array.
		/// <code>
		/// int[] numbers = { 10, 20, 30, 40, 50 };
		/// int index = numbers.IndexOf(30);
		/// Console.WriteLine(index); // Output: 2
		///
		/// int notFound = numbers.IndexOf(99);
		/// Console.WriteLine(notFound); // Output: -1
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(IndexOf), "David McCarter", "1/3/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public int IndexOf([DisallowNull] T item)
		{
			array = array.ArgumentNotNull();
			item = item.ArgumentNotNull();

			return array.AsSpan().IndexOf(item);
		}

		/// <summary>
		/// Searches for the specified item and returns the zero-based index of its last occurrence in the array.
		/// </summary>
		/// <param name="item">The item to locate in the array.</param>
		/// <returns>
		/// The zero-based index of the last occurrence of <paramref name="item"/> within the entire array, if found; otherwise, -1.
		/// </returns>
		/// <remarks>
		/// Uses <see cref="Array.LastIndexOf{T}(T[], T)"/> which benchmarks faster than
		/// <see cref="System.MemoryExtensions.LastIndexOf{T}(Span{T}, T)"/> for reference-type arrays.
		/// The array is searched backward from the last element to the first.
		/// Equality is determined using <see cref="EqualityComparer{T}.Default"/>; if <typeparamref name="T"/>
		/// overrides <see cref="object.Equals(object)"/> that override is applied.
		/// This is an O(n) operation.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array or <paramref name="item"/> is null.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 10, 20, 30, 20, 50 };
		/// int index = numbers.LastIndexOf(20);
		/// Console.WriteLine(index); // Output: 3
		///
		/// int notFound = numbers.LastIndexOf(99);
		/// Console.WriteLine(notFound); // Output: -1
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(LastIndexOf), "David McCarter", "1/3/2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public int LastIndexOf([DisallowNull] T item)
		{
			item = item.ArgumentNotNull();

			// SUGGESTION FROM COPILOT SLOWER
			return Array.LastIndexOf(array, item);
		}

		/// <summary>
		/// Adds an item to the end of the array when <paramref name="condition"/> is <see langword="true"/>.
		/// </summary>
		/// <param name="item">The item to conditionally add to the array.</param>
		/// <param name="condition">When <see langword="true"/>, the item is appended; otherwise the original array is returned.</param>
		/// <returns>
		/// A new array with <paramref name="item"/> appended when <paramref name="condition"/> is <see langword="true"/>.
		/// Returns the original array unchanged when <paramref name="item"/> is null or <paramref name="condition"/> is <see langword="false"/>.
		/// </returns>
		/// <remarks>
		/// Internally delegates to <see cref="AddLast"/> when the condition is met, so the same
		/// span-based allocation strategy applies.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 1, 2, 3 };
		/// int[] result = numbers.AddIf(4, condition: true);
		/// // result: { 1, 2, 3, 4 }
		///
		/// int[] unchanged = numbers.AddIf(4, condition: false);
		/// // unchanged: { 1, 2, 3 }
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(AddIf), author: "David McCarter", createdOn: "4/28/2021", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.Available)]
		public T[] AddIf([AllowNull] in T item, bool condition)
		{
			return item is null ? array : condition ? array.AddLast(item) : array;
		}

		/// <summary>
		/// Returns a new array containing a contiguous range of elements from the source array.
		/// </summary>
		/// <param name="startIndex">The zero-based index of the first element to include.</param>
		/// <param name="count">The number of elements to include.</param>
		/// <returns>A new array containing the <paramref name="count"/> elements starting at <paramref name="startIndex"/>.</returns>
		/// <remarks>
		/// Uses <see cref="ArraySegment{T}"/> to create a zero-copy view of the source array before
		/// materializing the result. Both <paramref name="startIndex"/> and <paramref name="count"/> are
		/// validated with <see cref="Validator"/> before the slice is performed.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="startIndex"/> is less than 0 or greater than Length - 1.</exception>
		/// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is less than 1 or exceeds the remaining elements from <paramref name="startIndex"/>.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 10, 20, 30, 40, 50, 60, 70 };
		/// int[] subset = numbers.FastSelectItems(2, 3);
		/// // subset: { 30, 40, 50 }
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastSelectItems), author: "David McCarter", createdOn: "7/28/2025", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public T[] FastSelectItems(int startIndex, int count)
		{
			array = array.ArgumentNotNull();

			var length = array.Length;
			startIndex = startIndex.ArgumentInRange(0, max: length - 1);
			count = count.ArgumentInRange(min: 1, max: length - startIndex);


			// Retain the existing ArraySegment copy implementation.
			return new ArraySegment<T>(array, startIndex, count).ToArray();
		}

		/// <summary>
		/// Adds an item to the end of the specified array.
		/// </summary>
		/// <param name="item">The item to append to the array.</param>
		/// <returns>A new array with <paramref name="item"/> appended. Returns the original array unchanged when <paramref name="item"/> is null.</returns>
		/// <remarks>
		/// Allocates a new array of length + 1, copies the original elements using
		/// <see cref="System.MemoryExtensions.AsSpan{T}(T[])"/>, then assigns <paramref name="item"/> to the last slot.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 1, 2, 3 };
		/// int[] result = numbers.AddLast(4);
		/// // result: { 1, 2, 3, 4 }
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(AddLast), author: "David McCarter", createdOn: "7/15/2020", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public T[] AddLast([AllowNull] in T item)
		{
			array = array.ArgumentNotNull();

			if (item is null)
			{
				return array;
			}

			// SUGGESTION FROM COPILOT SLOWER
			var length = array.Length;
			var result = new T[length + 1];

			Array.Copy(array, 0, result, 0, length);

			result[length] = item;

			return result;
		}

		/// <summary>
		/// Determines whether two arrays contain the same elements in the same order.
		/// </summary>
		/// <param name="arrayToCheck">The array to compare against the current array.</param>
		/// <returns><see langword="true"/> if both arrays have identical length and elements; otherwise <see langword="false"/>. Also returns <see langword="false"/> when either array is null.</returns>
		/// <remarks>
		/// Uses <see cref="System.MemoryExtensions.SequenceEqual{T}(Span{T}, ReadOnlySpan{T})"/> for element-wise
		/// comparison, with a reference-equality shortcut.
		/// <para><b>⚠ This method is NOT suitable for timing-sensitive security comparisons</b> (e.g., HMAC
		/// validation, token equality). Use
		/// <see cref="CryptographicOperations.FixedTimeEquals(ReadOnlySpan{byte}, ReadOnlySpan{byte})"/> for <c>byte[]</c> inputs that require constant-time comparison.</para>
		/// </remarks>
		/// <example>
		/// <code>
		/// int[] a = { 1, 2, 3 };
		/// int[] b = { 1, 2, 3 };
		/// bool equal = a.AreEqual(b);    // true
		///
		/// int[] c = { 1, 2, 99 };
		/// bool notEqual = a.AreEqual(c); // false
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(AreEqual), author: "David McCarter", createdOn: "7/15/2020", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public bool AreEqual([AllowNull] in T[] arrayToCheck)
		{
			return array is null || arrayToCheck is null
				? false
				: ReferenceEquals(array, arrayToCheck) ? true : ((ReadOnlySpan<T>)array).SequenceEqual(arrayToCheck);
		}

		/// <summary>
		/// Converts an array to <see cref="ReadOnlySpan{T}"/> for high-performance read-only access.
		/// </summary>
		/// <returns>A <see cref="ReadOnlySpan{T}"/> over the array.</returns>
		/// <remarks>
		/// This method provides a zero-allocation, high-performance view of the array for read-only operations.
		/// The returned <see cref="ReadOnlySpan{T}"/> is a stack-only type that enables efficient iteration
		/// and slicing without heap allocations.
		/// Use this when you need to pass array data to methods that accept <see cref="ReadOnlySpan{T}"/>
		/// or when you want to ensure the array cannot be modified.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// This example shows how to convert an array to ReadOnlySpan for read-only processing.
		/// <code>
		/// int[] numbers = { 1, 2, 3, 4, 5 };
		/// ReadOnlySpan&lt;int&gt; span = numbers.AsReadOnlySpan();
		/// // Process span without risk of modification
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(AsReadOnlySpan), "David McCarter", "5/30/2023", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public ReadOnlySpan<T> AsReadOnlySpan()
		{
			array = array.ArgumentNotNull();

			return array;
		}

		/// <summary>
		/// Creates a shallow copy of the array.
		/// </summary>
		/// <returns>A new array containing all elements of the original array in the same order.</returns>
		/// <remarks>
		/// Uses <see cref="Array.Clone"/> to preserve the runtime array type and shallow-copy semantics.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// int[] original = { 1, 2, 3 };
		/// int[] clone = original.FastClone();
		/// clone[0] = 99;
		/// Console.WriteLine(original[0]); // Output: 1 (original unchanged)
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastClone), author: "David McCarter", createdOn: "7/30/2020", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public T[] FastClone()
		{
			array = array.ArgumentNotNull();

			return (T[])array.Clone();
		}

		/// <summary>
		/// Creates a new array containing a shallow copy of the elements in the source array
		/// using span-based copying.
		/// </summary>
		/// <param name="result">
		/// When this method returns, contains a new array of type <typeparamref name="T"/>
		/// with the same length and elements as the source array. This parameter is passed
		/// uninitialized.
		/// </param>
		/// <exception cref="ArgumentNullException">
		/// The source array is <see langword="null"/>.
		/// </exception>
		/// <remarks>
		/// <para>
		/// This method uses <see cref="Span{T}.CopyTo(Span{T})"/> to efficiently copy
		/// elements while preserving their original order.
		/// </para>
		/// <para>
		/// For reference types, only the references are copied, not the referenced objects.
		/// For value types, the values are copied.
		/// </para>
		/// <para>
		/// The time complexity is O(n), and the space complexity is O(n),
		/// where n is the length of the source array.
		/// </para>
		/// </remarks>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastCopy), author: "David McCarter", createdOn: "12/24/2026", UnitTestStatus = UnitTestStatus.None, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.New)]
		public void FastCopy(out T[] result)
		{
			array = array.ArgumentNotNull();

			result = new T[array.Length];

			array.AsSpan().CopyTo(result);
		}

		/// <summary>
		/// Returns the total number of elements in the array as a <see cref="long"/>.
		/// </summary>
		/// <returns>The total number of elements as a <see cref="long"/>.</returns>
		/// <remarks>
		/// Uses <see cref="Array.LongLength"/> which supports arrays larger than <see cref="int.MaxValue"/>
		/// elements on 64-bit platforms.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 1, 2, 3 };
		/// long count = numbers.FastLongCount();
		/// Console.WriteLine(count); // Output: 3
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastLongCount), "David McCarter", "1/9/2023", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public long FastLongCount()
		{
			array = array.ArgumentNotNull();

			return array.LongLength;
		}

		/// <summary>
		/// Processes each element in the array with the specified action using optimized memory access.
		/// </summary>
		/// <param name="action">The action to apply to each element of the array.</param>
		/// <remarks>
		/// This method uses high-performance techniques to iterate through array elements:
		/// <list type="bullet">
		/// <item><description><see cref="MemoryMarshal.GetArrayDataReference{T}(T[])"/> - Obtains a direct reference to the first array element, bypassing the array object header.</description></item>
		/// <item><description><see cref="Unsafe.Add{T}(ref T, int)"/> - Performs pointer arithmetic without bounds checking for maximum iteration speed.</description></item>
		/// </list>
		/// This implementation avoids explicit per-element array bounds checks. Actual performance depends on
		/// the runtime, element type, and action delegate.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when array or <paramref name="action"/> is null.</exception>
		/// <example>
		/// This example shows how to use FastProcessor to process all elements in an array.
		/// <code>
		/// int[] numbers = { 1, 2, 3, 4, 5 };
		/// numbers.FastProcessor(n => Console.WriteLine(n * 2));
		/// // Output: 2, 4, 6, 8, 10
		/// </code>
		/// </example>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastProcessor), author: "David McCarter", createdOn: "11/8/2021", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public void FastProcessor([DisallowNull] Action<T> action)
		{
			array = array.ArgumentNotNull();
			action = action.ArgumentNotNull();

			ref var arrayStart = ref MemoryMarshal.GetArrayDataReference(array);
			var arrayLength = array.Length;

			for (var index = 0; index < arrayLength; index++)
			{
				action(Unsafe.Add(ref arrayStart, index));
			}
		}

		/// <summary>
		/// Computes a hash code that represents the contents of the entire array.
		/// </summary>
		/// <returns>An <see cref="int"/> hash code derived from all elements of the array.</returns>
		/// <remarks>
		/// Uses <see cref="HashCode"/> with <see cref="MemoryMarshal.GetArrayDataReference{T}(T[])"/> and
		/// <see cref="Unsafe.Add{T}(ref T, int)"/> to iterate without bounds-check overhead.
		/// Null elements contribute a zero hash.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 1, 2, 3 };
		/// int hash = numbers.GenerateHashCode();
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(GenerateHashCode), author: "David McCarter", createdOn: "7/15/2020", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public int GenerateHashCode()
		{
			array = array.ArgumentNotNull();

			var hashSeed = 6551;
			var comparer = EqualityComparer<T>.Default;

			ref var start = ref MemoryMarshal.GetArrayDataReference(array);
			var length = array.Length;

			for (var index = 0; index < length; index++)
			{
				ref var element = ref Unsafe.Add(ref start, index);

				if (element is not null)
				{
					hashSeed ^= (hashSeed << 5) ^ comparer.GetHashCode(element);
				}
			}

			return hashSeed;
		}

		/// <summary>
		/// Determines whether the specified array contains any elements.
		/// </summary>
		/// <returns>
		/// <c>true</c> if the array is not null and contains at least one element; otherwise, <c>false</c>.
		/// </returns>
		/// <remarks>
		/// This method provides a safe way to check if an array has elements without throwing exceptions.
		/// It returns <c>false</c> if the array reference is null, making it suitable for defensive programming patterns.
		/// The method uses <see cref="Array.Length"/> to check the element count with optimal performance.
		/// This is the inverse operation of IsEmpty.
		/// </remarks>
		/// <example>
		/// This example shows how to use IsNotEmpty() to check if an array has elements.
		/// <code>
		/// int[] numbers = { 1, 2, 3 };
		/// bool hasItems = numbers.IsNotEmpty();
		/// Console.WriteLine(hasItems); // Output: True
		///
		/// int[] emptyArray = Array.Empty&lt;int&gt;();
		/// bool isEmpty = emptyArray.IsNotEmpty();
		/// Console.WriteLine(isEmpty); // Output: False
		///
		/// int[] nullArray = null;
		/// bool isNull = nullArray.IsNotEmpty();
		/// Console.WriteLine(isNull); // Output: False
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(IsNotEmpty), author: "David McCarter", createdOn: "6/15/2022", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public bool IsNotEmpty()
		{
			return array is not null && array.Length > 0;
		}

		/// <summary>
		/// Determines whether the array contains any elements that satisfy the specified condition.
		/// </summary>
		/// <param name="actionFunction">A predicate to test each element against a condition.</param>
		/// <returns>
		/// <see langword="true"/> if at least one element satisfies <paramref name="actionFunction"/>; otherwise <see langword="false"/>.
		/// Also returns <see langword="false"/> when the array or <paramref name="actionFunction"/> is null.
		/// </returns>
		/// <remarks>
		/// Iterates the array using <see cref="System.MemoryExtensions.AsSpan{T}(T[])"/> for allocation-free
		/// enumeration, short-circuiting on the first element that matches the predicate.
		/// Suitable for defensive programming patterns because it does not throw when either argument is null.
		/// </remarks>
		/// <example>
		/// <code>
		/// int[] numbers = { 1, 2, 3, 4, 5 };
		/// bool hasEven = numbers.IsNotEmpty(n => n % 2 == 0);
		/// Console.WriteLine(hasEven); // Output: True
		///
		/// int[] odds = { 1, 3, 5 };
		/// bool noEven = odds.IsNotEmpty(n => n % 2 == 0);
		/// Console.WriteLine(noEven); // Output: False
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(IsNotEmpty), author: "David McCarter", createdOn: "6/15/2022", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public bool IsNotEmpty(in Func<T, bool> actionFunction)
		{
			if (array is null || actionFunction is null)
			{
				return false;
			}

			var span = array.AsSpan();

			for (var index = 0; index < span.Length; index++)
			{
				if (actionFunction(span[index]))
				{
					return true;
				}
			}

			return false;
		}

		/// <summary>
		/// Determines whether the array length exactly matches the specified count.
		/// </summary>
		/// <param name="count">The expected number of elements in the array.</param>
		/// <returns>
		/// <c>true</c> if the array is not null and its length equals the specified <paramref name="count"/>; otherwise, <c>false</c>.
		/// </returns>
		/// <remarks>
		/// This method provides a safe way to verify that an array has an exact number of elements without throwing exceptions.
		/// It returns <c>false</c> if the array reference is null, making it suitable for defensive programming patterns.
		/// The method uses <see cref="Array.Length"/> to compare against the specified <paramref name="count"/>.
		/// This is useful for validation scenarios where you need to ensure an array has a specific size before processing.
		/// </remarks>
		/// <example>
		/// This example shows how to use IsNotEmpty with a count parameter to verify array size.
		/// <code>
		/// int[] numbers = { 1, 2, 3 };
		/// bool hasThreeItems = numbers.IsNotEmpty(3);
		/// Console.WriteLine(hasThreeItems); // Output: True
		///
		/// bool hasFiveItems = numbers.IsNotEmpty(5);
		/// Console.WriteLine(hasFiveItems); // Output: False
		///
		/// int[] nullArray = null;
		/// bool result = nullArray.IsNotEmpty(3);
		/// Console.WriteLine(result); // Output: False
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(IsNotEmpty), author: "David McCarter", createdOn: "6/15/2022", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public bool IsNotEmpty(int count)
		{
			return array is null ? false : array.Length == count;
		}

		/// <summary>
		/// Performs the specified action on each element of the array.
		/// </summary>
		/// <param name="action">The action to perform on each element.</param>
		/// <remarks>
		/// This method iterates sequentially over the array using <see cref="System.MemoryExtensions.AsSpan{T}(T[])"/>
		/// for efficient, bounds-checked access. The action delegate is invoked once per element in array order.
		/// For higher-throughput iteration that bypasses bounds checking, consider using <c>FastProcessor</c> instead.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when array or <paramref name="action"/> is null.</exception>
		/// <example>
		/// This example shows how to use PerformAction to process all elements in an array.
		/// <code>
		/// int[] numbers = { 1, 2, 3, 4, 5 };
		/// numbers.PerformAction(n => Console.WriteLine(n * 2));
		/// // Output: 2, 4, 6, 8, 10
		/// </code>
		/// </example>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(PerformAction), "David McCarter", "1/4/2023", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
		public void PerformAction([DisallowNull] Action<T> action)
		{
			action = action.ArgumentNotNull();

			var span = array.AsSpan();
			var length = span.Length;

			for (var index = 0; index < length; index++)
			{
				action(span[index]);
			}
		}

		/// <summary>
		/// Returns a new array with the first element removed.
		/// </summary>
		/// <returns>A new array containing all elements except the first.</returns>
		/// <remarks>
		/// Allocates a new array of length - 1 and copies elements starting from index 1 using
		/// <see cref="System.MemoryExtensions.AsSpan{T}(T[], int, int)"/> for efficient bulk transfer.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null or empty.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 1, 2, 3, 4 };
		/// int[] result = numbers.RemoveFirst();
		/// // result: { 2, 3, 4 }
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(RemoveFirst), author: "David McCarter", createdOn: "7/15/2020", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public T[] RemoveFirst()
		{
			array = array.ArgumentItemsExists();

			// SUGGESTION FROM COPILOT SLOWER
			var newLength = array.Length - 1;
			var result = new T[newLength];

			array.AsSpan(1, newLength).CopyTo(result);

			return result;
		}

		/// <summary>
		/// Returns a new array with the last element removed.
		/// </summary>
		/// <returns>A new array containing all elements except the last.</returns>
		/// <remarks>
		/// Allocates a new array of length - 1 and copies elements from index 0 through length - 2 using
		/// <see cref="System.MemoryExtensions.AsSpan{T}(T[], int, int)"/> for efficient bulk transfer.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null or empty.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 1, 2, 3, 4 };
		/// int[] result = numbers.RemoveLast();
		/// // result: { 1, 2, 3 }
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(RemoveLast), author: "David McCarter", createdOn: "7/15/2020", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public T[] RemoveLast()
		{
			array = array.ArgumentItemsExists();

			var newLength = array.Length - 1;

			// SUGGESTION FROM COPILOT SLOWER
			var result = new T[newLength];

			array.AsSpan(0, newLength).CopyTo(result);

			return result;
		}

		/// <summary>
		/// Returns a new array containing only the distinct elements of the source array.
		/// </summary>
		/// <param name="comparer">
		/// An optional <see cref="IEqualityComparer{T}"/> used for element comparison.
		/// When null, <see cref="EqualityComparer{T}.Default"/> is used.
		/// </param>
		/// <returns>A new array with duplicate elements removed.</returns>
		/// <remarks>
		/// Internally uses a <see cref="HashSet{T}"/> pre-allocated to the source array's length to
		/// track seen elements. Elements are iterated via <see cref="System.MemoryExtensions.AsSpan{T}(T[])"/>
		/// to avoid enumerator allocation. Insertion order is not guaranteed.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 1, 2, 2, 3, 3, 4 };
		/// int[] distinct = numbers.ToDistinct();
		/// // distinct contains: { 1, 2, 3, 4 } (order may vary)
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(ToDistinct), "David McCarter", "11/21/2020", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public T[] ToDistinct(IEqualityComparer<T>? comparer = null)
		{
			array = array.ArgumentNotNull();

			// SUGGESTION FROM COPILOT SLOWER
			var seen = new HashSet<T>(array.Length, comparer);

			var span = array.AsSpan();

			for (var index = 0; index < span.Length; index++)
			{
				_ = seen.Add(span[index]);
			}

			return [.. seen];
		}

		/// <summary>
		/// Converts the array to a <see cref="FrozenSet{T}"/>, an immutable read-optimized set.
		/// </summary>
		/// <param name="comparer">
		/// An optional <see cref="IEqualityComparer{T}"/> used for element comparison.
		/// When null, <see cref="EqualityComparer{T}.Default"/> is used.
		/// </param>
		/// <returns>A <see cref="FrozenSet{T}"/> containing the distinct elements of the array.</returns>
		/// <remarks>
		/// <see cref="FrozenSet{T}"/> is optimized for scenarios where the set is built once and then
		/// queried many times. Lookups are typically faster than <see cref="HashSet{T}"/> due to
		/// internal layout optimizations applied at construction time.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 1, 2, 2, 3 };
		/// FrozenSet&lt;int&gt; frozenSet = numbers.ToFrozenSet();
		/// Console.WriteLine(frozenSet.Contains(2)); // Output: True
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(ToFrozenSet), "David McCarter", "6/3/2024", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public FrozenSet<T> ToFrozenSet(IEqualityComparer<T>? comparer = null)
		{
			return FrozenSet.ToFrozenSet(array, comparer);
		}

		/// <summary>
		/// Creates a <see cref="Memory{T}"/> slice over a contiguous range of the source array.
		/// </summary>
		/// <param name="start">The zero-based index at which the slice begins.</param>
		/// <param name="length">The number of elements in the slice.</param>
		/// <returns>
		/// A <see cref="Memory{T}"/> that represents the requested range of the source array without copying data.
		/// </returns>
		/// <remarks>
		/// This method provides a zero-allocation view over the existing array storage and is useful when APIs require
		/// <see cref="Memory{T}"/> rather than <see cref="ReadOnlySpan{T}"/>. The returned memory remains valid as long
		/// as the underlying array remains alive.
		/// </remarks>
		/// <exception cref="ArgumentOutOfRangeException">
		/// Thrown when <paramref name="start"/> or <paramref name="length"/> is negative, or when the specified range
		/// exceeds the bounds of the source array.
		/// </exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 10, 20, 30, 40, 50 };
		/// Memory&lt;int&gt; middle = numbers.FastSliceToMemory(1, 3);
		/// // middle represents { 20, 30, 40 }
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastSliceToMemory), "David McCarter", "7/2/2025", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public Memory<T> FastSliceToMemory(int start, int length)
		{
			return array.AsMemory(start, length);
		}

		/// <summary>
		/// Creates a <see cref="ReadOnlyMemory{T}"/> slice over a contiguous range of the source array.
		/// </summary>
		/// <param name="start">The zero-based index at which the slice begins.</param>
		/// <param name="length">The number of elements in the slice.</param>
		/// <returns>
		/// A <see cref="ReadOnlyMemory{T}"/> that represents the requested range of the source array without copying data.
		/// </returns>
		/// <remarks>
		/// This method provides a zero-allocation, read-only memory view over the existing array storage.
		/// </remarks>
		/// <exception cref="ArgumentOutOfRangeException">
		/// Thrown when <paramref name="start"/> or <paramref name="length"/> is negative, or when the specified range
		/// exceeds the bounds of the source array.
		/// </exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 10, 20, 30, 40, 50 };
		/// ReadOnlyMemory&lt;int&gt; middle = numbers.FastSliceToReadOnlyMemory(1, 3);
		/// // middle represents { 20, 30, 40 }
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastSliceToReadOnlyMemory), "David McCarter", "7/2/2025", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public ReadOnlyMemory<T> FastSliceToReadOnlyMemory(int start, int length)
		{
			return array.AsMemory(start, length);
		}

		/// <summary>
		/// Creates a <see cref="Span{T}"/> slice over a contiguous range of the source array.
		/// </summary>
		/// <param name="start">The zero-based index at which the slice begins.</param>
		/// <param name="length">The number of elements in the slice.</param>
		/// <returns>
		/// A <see cref="Span{T}"/> that represents the requested range of the source array without copying data.
		/// </returns>
		/// <remarks>
		/// This method provides a zero-allocation, mutable span view over the existing array storage for
		/// high-performance operations on a subsection of elements.
		/// </remarks>
		/// <exception cref="ArgumentOutOfRangeException">
		/// Thrown when <paramref name="start"/> or <paramref name="length"/> is negative, or when the specified range
		/// exceeds the bounds of the source array.
		/// </exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 10, 20, 30, 40, 50 };
		/// Span&lt;int&gt; middle = numbers.FastSliceToSpan(1, 3);
		/// // middle represents { 20, 30, 40 }
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastSliceToSpan), "David McCarter", "7/2/2025", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public Span<T> FastSliceToSpan(int start, int length)
		{
			return new Span<T>(array, start, length);
		}

		/// <summary>
		/// Creates a <see cref="ReadOnlySpan{T}"/> slice over a contiguous range of the source array.
		/// </summary>
		/// <param name="start">The zero-based index at which the slice begins.</param>
		/// <param name="length">The number of elements in the slice.</param>
		/// <returns>
		/// A <see cref="ReadOnlySpan{T}"/> that represents the requested range of the source array without copying data.
		/// </returns>
		/// <remarks>
		/// This method provides a zero-allocation, read-only span view over the existing array storage for
		/// high-performance operations on a subsection of elements.
		/// </remarks>
		/// <exception cref="ArgumentOutOfRangeException">
		/// Thrown when <paramref name="start"/> or <paramref name="length"/> is negative, or when the specified range
		/// exceeds the bounds of the source array.
		/// </exception>
		/// <example>
		/// <code>
		/// int[] numbers = { 10, 20, 30, 40, 50 };
		/// ReadOnlySpan&lt;int&gt; middle = numbers.FastSliceToReadOnlySpan(1, 3);
		/// // middle represents { 20, 30, 40 }
		/// </code>
		/// </example>
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastSliceToReadOnlySpan), "David McCarter", "7/2/2025", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public ReadOnlySpan<T> FastSliceToReadOnlySpan(int start, int length)
		{
			return array.AsSpan(start, length);
		}

		/// <summary>
		/// Inserts or replaces an item in the array.
		/// </summary>
		/// <param name="item">The item to insert or update. When null, the original array is returned unchanged.</param>
		/// <returns>A new array with <paramref name="item"/> updated in-place if it already exists, or appended if it does not.</returns>
		/// <remarks>
		/// Uses <see cref="System.MemoryExtensions.IndexOf{T}(Span{T}, T)"/> to locate an existing element.
		/// When found, the result array is a copy with the element at that index replaced by <paramref name="item"/>.
		/// When not found, delegates to <see cref="AddLast"/> to append <paramref name="item"/>.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the array is null.</exception>
		/// <example>
		/// <code>
		/// string[] names = { "Alice", "Bob" };
		/// string[] updated = names.Upsert("Bob");  // replaces existing
		/// string[] added   = names.Upsert("Carol"); // appends new
		/// </code>
		/// </example>
		[Pure]
		[return: NotNull]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(Upsert), author: "David McCarter", createdOn: "4/28/2021", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public T[] Upsert([AllowNull] in T item)
		{
			array = array.ArgumentNotNull();

			if (item is null)
			{
				return array;
			}

			var index = array.AsSpan().IndexOf(item);

			if (index < 0)
			{
				return array.AddLast(item);
			}

			var result = new T[array.Length];
			array.AsSpan().CopyTo(result);
			result[index] = item;

			return result;
		}

	}

}
