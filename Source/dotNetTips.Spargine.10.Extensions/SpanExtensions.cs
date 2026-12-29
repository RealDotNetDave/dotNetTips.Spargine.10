// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Extensions
// Author           : David McCarter
// Created          : 12-28-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-29-2026
// ***********************************************************************
// <copyright file="SpanExtensions.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

using DotNetTips.Spargine.Core;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions;

/// <summary>Provides in-place operations on writable spans.</summary>
[Information(nameof(SpanExtensions), author: "David McCarter", createdOn: "12/28/2026", Status = Status.NeedsDocumentation)]
public static class SpanExtensions
{
	/// <summary>Shares the replacement implementation with numeric arrays.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void FastReplaceCore<T>(Span<T> span, T oldValue, T newValue)
		where T : unmanaged, INumber<T>
	{
		if ((typeof(T) != typeof(float) && typeof(T) != typeof(double)) ||
			!Vector256.IsHardwareAccelerated || span.Length < Vector256<T>.Count)
		{
			span.Replace(oldValue, newValue);
			return;
		}

		if (T.IsNaN(oldValue))
		{
			FastReplaceVector256NaN(span, newValue);
		}
		else
		{
			FastReplaceVector256Unrolled4(span, oldValue, newValue);
		}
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
	/// Replaces NaN values in a Single or Double span using four-way unrolled 256-bit SIMD processing.
	/// </summary>
	/// <typeparam name="T">The floating-point element type.</typeparam>
	/// <param name="span">The span to modify.</param>
	/// <param name="newValue">The replacement value.</param>
	/// <remarks>Requires hardware-accelerated Vector256 support and a Single or Double span.</remarks>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static void FastReplaceVector256NaN<T>(Span<T> span, T newValue)
		where T : unmanaged, INumber<T>
	{
		ref var first = ref MemoryMarshal.GetReference(span);
		var newVector = Vector256.Create(newValue);
		var width = Vector256<T>.Count;
		var blockSize = width * 4;
		var length = span.Length;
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
			if (T.IsNaN(span[index]))
			{
				span[index] = newValue;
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
	/// Replaces a non-NaN value in a Single or Double span using four-way unrolled 256-bit SIMD processing.
	/// </summary>
	/// <typeparam name="T">The floating-point element type.</typeparam>
	/// <param name="span">The span to modify.</param>
	/// <param name="oldValue">The non-NaN value to replace.</param>
	/// <param name="newValue">The replacement value.</param>
	/// <remarks>Requires hardware-accelerated Vector256 support and a Single or Double span.</remarks>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static void FastReplaceVector256Unrolled4<T>(Span<T> span, T oldValue, T newValue)
		where T : unmanaged, INumber<T>
	{
		ref var first = ref MemoryMarshal.GetReference(span);
		var oldVector = Vector256.Create(oldValue);
		var newVector = Vector256.Create(newValue);
		var width = Vector256<T>.Count;
		var blockSize = width * 4;
		var length = span.Length;
		var index = 0;

		for (; index <= length - blockSize; index += blockSize)
		{
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index + width), oldVector, newVector);
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 2)), oldVector, newVector);
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 3)), oldVector, newVector);
		}

		for (; index <= length - width; index += width)
		{
			FastReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
		}

		for (; index < length; index++)
		{
			if (span[index].Equals(oldValue))
			{
				span[index] = newValue;
			}
		}
	}

	extension(Span<float> span)
	{
		/// <summary>Replaces every occurrence of a value within the current span in place.</summary>
		/// <param name="oldValue">The value to find. A NaN matches all NaNs.</param>
		/// <param name="newValue">The value to write to each matching element.</param>
		/// <remarks>
		/// Positive and negative zero compare equal. Matching elements receive the exact replacement
		/// bits, even when the values compare equal. Empty spans are unchanged.
		/// Spans of at least eight elements use 256-bit SIMD when available.
		/// The operation takes O(n) time and O(1) additional space.
		/// </remarks>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastReplace), author: "David McCarter", createdOn: "12/28/2026", Status = Status.New)]
		public void FastReplace(float oldValue, float newValue)
		{
			FastReplaceCore(span, oldValue, newValue);
		}
	}

	extension(Span<double> span)
	{
		/// <summary>Replaces every occurrence of a value within the current span in place.</summary>
		/// <param name="oldValue">The value to find. A NaN matches all NaNs.</param>
		/// <param name="newValue">The value to write to each matching element.</param>
		/// <remarks>
		/// Positive and negative zero compare equal. Matching elements receive the exact replacement
		/// bits, even when the values compare equal. Empty spans are unchanged.
		/// Spans of at least four elements use 256-bit SIMD when available.
		/// The operation takes O(n) time and O(1) additional space.
		/// </remarks>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Information(nameof(FastReplace), author: "David McCarter", createdOn: "12/28/2026", Status = Status.New)]
		public void FastReplace(double oldValue, double newValue)
		{
			FastReplaceCore(span, oldValue, newValue);
		}
	}
}
