// Copyright (c) David McCarter - dotNetTips.com. All rights reserved.
using System;
using System.Numerics;
using System.Runtime.InteropServices;
using DotNetTips.Spargine.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.Tests;

[TestClass]
public sealed class FastReplaceTests
{
	[TestMethod]
	public void FastReplaceSingleTest()
	{
		Check<float>(BitConverter.Int32BitsToSingle(0x7FC00042),
			static (span, oldValue, newValue) => span.FastReplace(oldValue, newValue));
	}

	[TestMethod]
	public void FastReplaceDoubleTest()
	{
		Check<double>(BitConverter.Int64BitsToDouble(0x7FF8000000000042L),
			static (span, oldValue, newValue) => span.FastReplace(oldValue, newValue));
	}

	[TestMethod]
	public void FastReplaceNumericFallbackTest()
	{
		decimal[] values = [1m, 2m, 1m];
		values.FastReplace(1m, 3m);
		CollectionAssert.AreEqual(new decimal[] { 3m, 2m, 3m }, values);
		int[] numbers = [1, 2, 1];
		numbers.FastReplace(1, 3);
		CollectionAssert.AreEqual(new[] { 3, 2, 3 }, numbers);
	}

	[TestMethod]
	public void FastReplaceNullTest()
	{
		float[] array = null!;
		Assert.ThrowsExactly<ArgumentNullException>(() => array.FastReplace(1f, 2f));
	}

	private static void Check<T>(T otherNaN, Action<Span<T>, T, T> replace)
		where T : unmanaged, IFloatingPointIeee754<T>
	{
		T[] values = [T.Zero, T.NegativeZero, T.NaN, otherNaN, T.PositiveInfinity,
			T.NegativeInfinity, T.One, -T.One, T.Epsilon];
		for (var size = 0; size <= 99; size++)
		{
			var length = size switch { 97 => 1024, 98 => 1025, 99 => 8192, _ => size };
			var data = new T[length];
			for (var i = 0; i < length; i++)
			{
				data[i] = values[i % values.Length];
			}

			foreach (var target in values)
			{
				foreach (var replacement in values)
				{
					var expected = (T[])data.Clone();
					expected.AsSpan().Replace(target, replacement);
					var actual = (T[])data.Clone();
					actual.FastReplace(target, replacement);
					CheckBits(expected, actual);

					// A matching guard on each side exposes writes beyond the slice.
					var guarded = new T[length + 2];
					guarded[0] = guarded[^1] = target;
					data.CopyTo(guarded, 1);
					var reference = (T[])guarded.Clone();
					reference.AsSpan(1, length).Replace(target, replacement);
					replace(guarded.AsSpan(1, length), target, replacement);
					CheckBits(reference, guarded);
				}
			}
		}
	}

	private static void CheckBits<T>(T[] expected, T[] actual) where T : unmanaged
	{
		Assert.IsTrue(MemoryMarshal.AsBytes(expected.AsSpan()).SequenceEqual(MemoryMarshal.AsBytes(actual.AsSpan())),
			$"Bitwise mismatch for {typeof(T).Name} with buffer length {actual.Length}.");
	}
}
