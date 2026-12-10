// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.Tests
// Author           : David McCarter
// Created          : 12-17-2020
//
// Last Modified By : David McCarter
// Last Modified On : 12-10-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsTests.cs" company="dotNetTips.com - McCarter Consulting">
//     Copyright (c) David McCarter - dotNetTips.com. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Extensions;
using DotNetTips.Spargine.Tester;
using DotNetTips.Spargine.Tester.Models.RefTypes;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.Tests;

[ExcludeFromCodeCoverage]
[TestClass]
public class ArrayExtensionsTests
{

	[TestMethod]
	public void AddFirst_NullArray_ThrowsArgumentNullException()
	{
		Person[] array = null;
		var person = RandomData.GeneratePerson<Person>();

		Assert.ThrowsExactly<ArgumentNullException>(() => array.AddFirst(person));
	}

	[TestMethod]
	public void AddFirstNullTest()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();

		var result = people.AddFirst(null);

		Assert.AreEqual(10, result.Length);
	}

	[TestMethod]
	public void AddFirstTest()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();
		var person = RandomData.GeneratePerson<Person>();

		var result = people.AddFirst(person);

		Assert.AreEqual(11, result.Length);
	}

	[TestMethod]
	public void AddIf_ConditionFalse_ReturnsOriginalArray()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();
		var person = RandomData.GeneratePerson<Person>();

		var result = people.AddIf(person, false);

		Assert.AreSame(people, result);
		Assert.AreEqual(10, result.Length);
	}

	[TestMethod]
	public void AddIfNullTest()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();

		var result = people.AddIf(null, people.Length == 10);

		Assert.AreEqual(10, result.Length);
	}

	[TestMethod]
	public void AddIfTest()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();
		var person = RandomData.GeneratePerson<Person>();

		var result = people.AddIf(person, people.Length == 10);

		Assert.AreEqual(11, result.Length);
	}

	[TestMethod]
	public void AddLast_NullArray_ThrowsArgumentNullException()
	{
		Person[] array = null;
		var person = RandomData.GeneratePerson<Person>();

		Assert.ThrowsExactly<ArgumentNullException>(() => array.AddLast(person));
	}

	[TestMethod]
	public void AddLastTest()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();
		var person = RandomData.GeneratePerson<Person>();

		var result = people.AddLast(person);

		Assert.AreEqual(11, result.Length);
		Assert.IsTrue(result.Last() == person);

		Assert.AreEqual(11, result.AddLast(null).Length);
	}

	[TestMethod]
	public void AreEqual_BothNullArrays_ReturnsFalse()
	{
		// Arrange
		int[] array1 = null;
		int[] array2 = null;

		// Act
		var result = array1.AreEqual(array2);

		// Assert
		Assert.IsFalse(result);
	}

	[TestMethod]
	public void AreEqual_DifferentArrays_ReturnsFalse()
	{
		// Arrange
		var array1 = new[] { 1, 2, 3, 4, 5 };
		var array2 = new[] { 1, 2, 3, 4, 6 };

		// Act
		var result = array1.AreEqual(array2);

		// Assert
		Assert.IsFalse(result);
	}

	[TestMethod]
	public void AreEqual_DifferentLengths_ReturnsFalse()
	{
		// Arrange
		var array1 = new[] { 1, 2, 3, 4, 5 };
		var array2 = new[] { 1, 2, 3, 4 };

		// Act
		var result = array1.AreEqual(array2);

		// Assert
		Assert.IsFalse(result);
	}

	[TestMethod]
	public void AreEqual_NullArray_ReturnsFalse()
	{
		// Arrange
		int[] array1 = null;
		var array2 = new[] { 1, 2, 3, 4, 5 };

		// Act
		var result = array1.AreEqual(array2);

		// Assert
		Assert.IsFalse(result);
	}

	[TestMethod]
	public void AreEqual_SameArrays_ReturnsTrue()
	{
		// Arrange
		var array1 = new[] { 1, 2, 3, 4, 5 };
		var array2 = new[] { 1, 2, 3, 4, 5 };

		// Act
		var result = array1.AreEqual(array2);

		// Assert
		Assert.IsTrue(result);
	}

	[TestMethod]
	public void AreEqual_SecondArrayNull_ReturnsFalse()
	{
		var array1 = new[] { 1, 2, 3 };
		int[] array2 = null;

		var result = array1.AreEqual(array2);

		Assert.IsFalse(result);
	}

	[TestMethod]
	public void AreEqualTest()
	{
		var people1 = RandomData.GeneratePersonRefCollection(10).ToArray();
		var people2 = people1;
		var people3 = RandomData.GeneratePersonRefCollection(10).ToArray();

		Assert.IsFalse(people1.AreEqual(people3));

		Assert.IsTrue(people1.AreEqual(people2));

		Assert.IsFalse(people1.AreEqual(arrayToCheck: null));
	}


	[TestMethod]
	public void AsReadOnlySpan_NullArray_ThrowsArgumentNullException()
	{
		string[] array = null;

		Assert.ThrowsExactly<ArgumentNullException>(() => array.AsReadOnlySpan());
	}

	[TestMethod]
	public void AsReadOnlySpanTest()
	{
		var words = RandomData.GenerateWords(10, 10, 100).ToArray();

		var result = words.AsReadOnlySpan();

		Assert.AreEqual(10, result.Length);
	}

	[TestMethod]
	public void AsReadOnlyTest()
	{
		var words = RandomData.GenerateWords(10, 10, 100).ToArray();

		var result = words.AsReadOnly();

		Assert.IsNotNull(result);
		Assert.AreEqual(10, result.Count);
	}

	[TestMethod]
	public void BytesToString_EmptyByteArray_ReturnsEmptyString()
	{
		// Arrange
		var byteArray = new byte[0];

		// Act
		var result = byteArray.BytesToString();

		// Assert
		Assert.AreEqual(string.Empty, result);
	}

	[TestMethod]
	public void BytesToString_ValidByteArray_ReturnsHexString()
	{
		// Arrange
		var byteArray = new byte[] { 0x0F, 0xA0, 0xB1, 0xC2 };

		// Act
		var result = byteArray.BytesToString();

		// Assert
		Assert.AreEqual("0FA0B1C2", result);
	}

	[TestMethod]
	public void BytesToStringTest()
	{
		var bytes = RandomData.GenerateByteArray(100);

		var result = bytes.BytesToString();

		Assert.IsGreaterThan(100, result.Length);
	}

	[TestMethod]
	public void CloneFastCloneTest()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();

		var result = people.FastClone();

		Assert.IsTrue(people.AreEqual(result));
	}

	[TestMethod]
	public void ContainsAnyTest()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();
		var person = RandomData.GeneratePerson<Person>();

		Assert.IsFalse(people.ContainsAny(new[] { person }));

		Assert.IsTrue(people.ContainsAny(new[] { people.Last() }));
	}

	[TestMethod]
	public void FastClone_NullArray_ThrowsArgumentNullException()
	{
		Person[] array = null;

		Assert.ThrowsExactly<ArgumentNullException>(() => array.FastClone());
	}

	[TestMethod]
	public void FastConvertToBytes_EmptyArray_ReturnsEmptyArray()
	{
		// Arrange
		int[] array = [];

		// Act
		var result = array.FastConvertToBytes();

		// Assert
		Assert.IsNotNull(result);
		Assert.IsEmpty(result);
	}

	[TestMethod]
	public void FastConvertToBytes_IntegerArray_ReturnsNativeEndianBytes()
	{
		// Arrange
		int[] array = [1, -2];
		var expected = new byte[array.Length * sizeof(int)];
		Buffer.BlockCopy(array, 0, expected, 0, expected.Length);

		// Act
		var result = array.FastConvertToBytes();

		// Assert
		Assert.HasCount(expected.Length, result);
		CollectionAssert.AreEqual(expected, result);
	}

	[TestMethod]
	public void FastConvertToBytes_NullArray_ThrowsArgumentNullException()
	{
		// Arrange
		int[] array = null;

		// Act
		var exception = Assert.ThrowsExactly<ArgumentNullException>(() => array.FastConvertToBytes());

		// Assert
		Assert.IsNotNull(exception);
	}


	[TestMethod]
	public void FastHashData_ValidData_ReturnsHash()
	{
		// Arrange
		var data = Encoding.UTF8.GetBytes("Test data");

		// Act
		var result = data.FastHashData();

		// Assert
		Assert.IsNotNull(result);
		Assert.IsNotEmpty(result);
	}

	[TestMethod]
	public void FastLongCount_NullArray_ThrowsArgumentNullException()
	{
		int[] array = null;

		Assert.ThrowsExactly<ArgumentNullException>(() => array.FastLongCount());
	}

	[TestMethod]
	public void FastLongCount_ReturnsCorrectLength()
	{
		var arr = new[] { 1, 2, 3, 4, 5 };

		Assert.AreEqual(5L, arr.FastLongCount());
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(8)]
	[DataRow(64)]
	[DataRow(8193)]
	public void FastMinMax_AllNaN_ReturnsNaNForBothResults(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(singles, float.NaN);
		Array.Fill(doubles, double.NaN);

		var singleResult = singles.FastMinMax();
		var doubleResult = doubles.FastMinMax();

		Assert.IsTrue(float.IsNaN(singleResult.Minimum));
		Assert.IsTrue(float.IsNaN(singleResult.Maximum));

		Assert.IsTrue(double.IsNaN(doubleResult.Minimum));
		Assert.IsTrue(double.IsNaN(doubleResult.Maximum));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(8)]
	[DataRow(64)]
	[DataRow(8193)]
	public void FastMinMax_AllNegativeZero_PreservesNegativeZero(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(singles, BitConverter.Int32BitsToSingle(int.MinValue));
		Array.Fill(doubles, BitConverter.Int64BitsToDouble(long.MinValue));

		var singleResult = singles.FastMinMax();
		var doubleResult = doubles.FastMinMax();

		Assert.AreEqual(
			int.MinValue,
			BitConverter.SingleToInt32Bits(singleResult.Minimum));

		Assert.AreEqual(
			int.MinValue,
			BitConverter.SingleToInt32Bits(singleResult.Maximum));

		Assert.AreEqual(
			long.MinValue,
			BitConverter.DoubleToInt64Bits(doubleResult.Minimum));

		Assert.AreEqual(
			long.MinValue,
			BitConverter.DoubleToInt64Bits(doubleResult.Maximum));
	}

	[TestMethod]
	public void FastMinMax_AllPossibleByteValues_ReturnsCorrectExtremes()
	{
		var array = Enumerable.Range(0, 256)
			.Select(static value => (byte)value)
			.ToArray();

		var result = array.FastMinMax();

		Assert.AreEqual(byte.MinValue, result.Minimum);
		Assert.AreEqual(byte.MaxValue, result.Maximum);
	}

	[TestMethod]
	[DataRow(64)]
	[DataRow(512)]
	[DataRow(2048)]
	[DataRow(8192)]
	public void FastMinMax_AlternatingExtremeValues_ReturnsCorrectResult(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		for (var index = 0; index < count; index++)
		{
			var isEven = index % 2 == 0;

			bytes[index] = isEven ? byte.MinValue : byte.MaxValue;
			integers[index] = isEven ? int.MinValue : int.MaxValue;
			singles[index] = isEven ? float.MinValue : float.MaxValue;
			doubles[index] = isEven ? double.MinValue : double.MaxValue;
		}

		Assert.AreEqual((byte.MinValue, byte.MaxValue), bytes.FastMinMax());
		Assert.AreEqual((int.MinValue, int.MaxValue), integers.FastMinMax());
		Assert.AreEqual((float.MinValue, float.MaxValue), singles.FastMinMax());
		Assert.AreEqual((double.MinValue, double.MaxValue), doubles.FastMinMax());
	}

	[TestMethod]
	public void FastMinMax_DoesNotModifySourceArrays()
	{
		var random = new Random(12345);

		var bytes = new byte[8193];
		random.NextBytes(bytes);

		var integers = Enumerable.Range(0, 8193)
			.Select(_ => random.Next(int.MinValue, int.MaxValue))
			.ToArray();

		var singles = Enumerable.Range(0, 8193)
			.Select(_ => (float)(random.NextDouble() * 20000.0 - 10000.0))
			.ToArray();

		var doubles = Enumerable.Range(0, 8193)
			.Select(_ => random.NextDouble() * 20000.0 - 10000.0)
			.ToArray();

		var originalBytes = (byte[])bytes.Clone();
		var originalIntegers = (int[])integers.Clone();
		var originalSingles = (float[])singles.Clone();
		var originalDoubles = (double[])doubles.Clone();

		_ = bytes.FastMinMax();
		_ = integers.FastMinMax();
		_ = singles.FastMinMax();
		_ = doubles.FastMinMax();

		CollectionAssert.AreEqual(originalBytes, bytes);
		CollectionAssert.AreEqual(originalIntegers, integers);
		CollectionAssert.AreEqual(originalSingles, singles);
		CollectionAssert.AreEqual(originalDoubles, doubles);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(3)]
	[DataRow(4)]
	[DataRow(5)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastMinMax_DoubleNaN_PropagatesToBothResults(int count)
	{
		var array = new double[count];

		foreach (var position in new[] { 0, count / 2, count - 1 })
		{
			Array.Fill(array, 42.5);
			array[position] = double.NaN;

			var result = array.FastMinMax();

			Assert.IsTrue(double.IsNaN(result.Minimum));
			Assert.IsTrue(double.IsNaN(result.Maximum));
		}
	}

	[TestMethod]
	public void FastMinMax_EmptyArray_ThrowsArgumentException()
	{
		byte[] bytes = [];
		int[] integers = [];
		float[] singles = [];
		double[] doubles = [];

		Assert.ThrowsExactly<ArgumentNullException>(() => bytes.FastMinMax());
		Assert.ThrowsExactly<ArgumentNullException>(() => integers.FastMinMax());
		Assert.ThrowsExactly<ArgumentNullException>(() => singles.FastMinMax());
		Assert.ThrowsExactly<ArgumentNullException>(() => doubles.FastMinMax());
	}

	[TestMethod]
	[DataRow(513)]
	[DataRow(2049)]
	[DataRow(8193)]
	public void FastMinMax_ExtremesInEveryUnrolledAccumulator_ReturnsCorrectResult(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];

		// Verify that extrema are preserved in each independent accumulator.
		for (var accumulator = 0; accumulator < 4; accumulator++)
		{
			Array.Fill(bytes, (byte)100);
			Array.Fill(integers, 100);

			var byteOffset = 32 + accumulator * 32;
			var intOffset = 8 + accumulator * 8;

			bytes[byteOffset] = byte.MinValue;
			bytes[byteOffset + 1] = byte.MaxValue;

			integers[intOffset] = int.MinValue;
			integers[intOffset + 1] = int.MaxValue;

			Assert.AreEqual(
				(byte.MinValue, byte.MaxValue),
				bytes.FastMinMax());

			Assert.AreEqual(
				(int.MinValue, int.MaxValue),
				integers.FastMinMax());
		}
	}

	[TestMethod]
	[DataRow(64)]
	[DataRow(512)]
	[DataRow(2048)]
	[DataRow(8193)]
	public void FastMinMax_ExtremesInEveryVectorLane_ReturnsCorrectResult(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		// Exercise every possible lane in a 256-bit byte vector.
		for (var lane = 0; lane < 32; lane++)
		{
			Array.Fill(bytes, (byte)100);

			bytes[lane] = byte.MinValue;
			bytes[lane + 32] = byte.MaxValue;

			Assert.AreEqual(
				(byte.MinValue, byte.MaxValue),
				bytes.FastMinMax());
		}

		// Exercise every possible lane in a 256-bit Int32 or Single vector.
		for (var lane = 0; lane < 8; lane++)
		{
			Array.Fill(integers, 100);
			Array.Fill(singles, 100f);

			integers[lane] = int.MinValue;
			integers[lane + 8] = int.MaxValue;

			singles[lane] = float.MinValue;
			singles[lane + 8] = float.MaxValue;

			Assert.AreEqual(
				(int.MinValue, int.MaxValue),
				integers.FastMinMax());

			Assert.AreEqual(
				(float.MinValue, float.MaxValue),
				singles.FastMinMax());
		}

		// Exercise every possible lane in a 256-bit Double vector.
		for (var lane = 0; lane < 4; lane++)
		{
			Array.Fill(doubles, 100d);

			doubles[lane] = double.MinValue;
			doubles[lane + 4] = double.MaxValue;

			Assert.AreEqual(
				(double.MinValue, double.MaxValue),
				doubles.FastMinMax());
		}
	}

	[TestMethod]
	[DataRow(33)]
	[DataRow(65)]
	[DataRow(257)]
	[DataRow(513)]
	[DataRow(2049)]
	[DataRow(8193)]
	public void FastMinMax_ExtremeValues_ReturnsNumericLimits(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(bytes, (byte)100);
		Array.Fill(integers, 100);
		Array.Fill(singles, 100f);
		Array.Fill(doubles, 100d);

		bytes[0] = byte.MinValue;
		bytes[^1] = byte.MaxValue;

		integers[0] = int.MinValue;
		integers[^1] = int.MaxValue;

		singles[0] = float.MinValue;
		singles[^1] = float.MaxValue;

		doubles[0] = double.MinValue;
		doubles[^1] = double.MaxValue;

		Assert.AreEqual((byte.MinValue, byte.MaxValue), bytes.FastMinMax());
		Assert.AreEqual((int.MinValue, int.MaxValue), integers.FastMinMax());
		Assert.AreEqual((float.MinValue, float.MaxValue), singles.FastMinMax());
		Assert.AreEqual((double.MinValue, double.MaxValue), doubles.FastMinMax());

		// Verify that reversing the extreme values does not affect the result.
		Array.Reverse(bytes);
		Array.Reverse(integers);
		Array.Reverse(singles);
		Array.Reverse(doubles);

		Assert.AreEqual((byte.MinValue, byte.MaxValue), bytes.FastMinMax());
		Assert.AreEqual((int.MinValue, int.MaxValue), integers.FastMinMax());
		Assert.AreEqual((float.MinValue, float.MaxValue), singles.FastMinMax());
		Assert.AreEqual((double.MinValue, double.MaxValue), doubles.FastMinMax());
	}

	[TestMethod]
	public void FastMinMax_FloatingPointFallback_DoesNotModifySpecialValues()
	{
		var singles = new float[65];
		var doubles = new double[65];

		singles[0] = float.NaN;
		singles[1] = BitConverter.Int32BitsToSingle(int.MinValue);
		singles[2] = float.PositiveInfinity;
		singles[3] = float.NegativeInfinity;

		doubles[0] = double.NaN;
		doubles[1] = BitConverter.Int64BitsToDouble(long.MinValue);
		doubles[2] = double.PositiveInfinity;
		doubles[3] = double.NegativeInfinity;

		var originalSingles = singles
			.Select(BitConverter.SingleToInt32Bits)
			.ToArray();

		var originalDoubles = doubles
			.Select(BitConverter.DoubleToInt64Bits)
			.ToArray();

		_ = singles.FastMinMax();
		_ = doubles.FastMinMax();

		CollectionAssert.AreEqual(
			originalSingles,
			singles.Select(BitConverter.SingleToInt32Bits).ToArray());

		CollectionAssert.AreEqual(
			originalDoubles,
			doubles.Select(BitConverter.DoubleToInt64Bits).ToArray());
	}

	[TestMethod]
	[DataRow(2)]
	[DataRow(8)]
	[DataRow(9)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastMinMax_FloatingPointInfinity_ReturnsCorrectExtremes(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(singles, 42.5f);
		Array.Fill(doubles, 42.5);

		singles[0] = float.NegativeInfinity;
		singles[^1] = float.PositiveInfinity;

		doubles[0] = double.NegativeInfinity;
		doubles[^1] = double.PositiveInfinity;

		Assert.AreEqual(
			(float.NegativeInfinity, float.PositiveInfinity),
			singles.FastMinMax());

		Assert.AreEqual(
			(double.NegativeInfinity, double.PositiveInfinity),
			doubles.FastMinMax());

		Array.Reverse(singles);
		Array.Reverse(doubles);

		Assert.AreEqual(
			(float.NegativeInfinity, float.PositiveInfinity),
			singles.FastMinMax());

		Assert.AreEqual(
			(double.NegativeInfinity, double.PositiveInfinity),
			doubles.FastMinMax());
	}

	[TestMethod]
	public void FastMinMax_HalfArray_UsesManagedFallback()
	{
		Half[] array = [Half.MinValue, (Half)0, Half.MaxValue];

		var result = array.FastMinMax();

		Assert.AreEqual(Half.MinValue, result.Minimum);
		Assert.AreEqual(Half.MaxValue, result.Maximum);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(8)]
	[DataRow(64)]
	[DataRow(8193)]
	public void FastMinMax_IdenticalInfinities_ReturnsCorrectResult(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(singles, float.PositiveInfinity);
		Array.Fill(doubles, double.PositiveInfinity);

		Assert.AreEqual(
			(float.PositiveInfinity, float.PositiveInfinity),
			singles.FastMinMax());

		Assert.AreEqual(
			(double.PositiveInfinity, double.PositiveInfinity),
			doubles.FastMinMax());

		Array.Fill(singles, float.NegativeInfinity);
		Array.Fill(doubles, double.NegativeInfinity);

		Assert.AreEqual(
			(float.NegativeInfinity, float.NegativeInfinity),
			singles.FastMinMax());

		Assert.AreEqual(
			(double.NegativeInfinity, double.NegativeInfinity),
			doubles.FastMinMax());
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(8)]
	[DataRow(32)]
	[DataRow(64)]
	[DataRow(256)]
	[DataRow(512)]
	[DataRow(2048)]
	[DataRow(8193)]
	public void FastMinMax_IdenticalValues_ReturnsSameMinimumAndMaximum(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(bytes, (byte)42);
		Array.Fill(integers, -42);
		Array.Fill(singles, 42.5f);
		Array.Fill(doubles, -42.5);

		Assert.AreEqual(((byte)42, (byte)42), bytes.FastMinMax());
		Assert.AreEqual((-42, -42), integers.FastMinMax());
		Assert.AreEqual((42.5f, 42.5f), singles.FastMinMax());
		Assert.AreEqual((-42.5, -42.5), doubles.FastMinMax());
	}

	[TestMethod]
	public void FastMinMax_KnownValues_ReturnsCorrectMinimumAndMaximum()
	{
		byte[] bytes = [10, 20, 5, 100, 42];
		int[] integers = [-100, 20, 50, 200, -50];
		float[] singles = [1.5f, -2.5f, 3.75f, 0.5f];
		double[] doubles = [100.25, -50.75, 200.50, 25.25];

		Assert.AreEqual(((byte)5, (byte)100), bytes.FastMinMax());
		Assert.AreEqual((-100, 200), integers.FastMinMax());
		Assert.AreEqual((-2.5f, 3.75f), singles.FastMinMax());
		Assert.AreEqual((-50.75, 200.50), doubles.FastMinMax());
	}

	[TestMethod]
	[DataRow(9)]
	[DataRow(33)]
	[DataRow(257)]
	[DataRow(513)]
	[DataRow(2049)]
	[DataRow(8193)]
	public void FastMinMax_NegativeOnlyValues_DoesNotIntroduceZero(int count)
	{
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		for (var index = 0; index < count; index++)
		{
			integers[index] = -(index + 1);
			singles[index] = -(index + 0.5f);
			doubles[index] = -(index + 0.5);
		}

		Assert.AreEqual((-count, -1), integers.FastMinMax());
		Assert.AreEqual((-(count - 0.5f), -0.5f), singles.FastMinMax());
		Assert.AreEqual((-(count - 0.5), -0.5), doubles.FastMinMax());
	}

	[TestMethod]
	public void FastMinMax_NullArray_ThrowsArgumentNullException()
	{
		byte[] bytes = null;
		int[] integers = null;
		float[] singles = null;
		double[] doubles = null;

		Assert.ThrowsExactly<ArgumentNullException>(() => bytes.FastMinMax());
		Assert.ThrowsExactly<ArgumentNullException>(() => integers.FastMinMax());
		Assert.ThrowsExactly<ArgumentNullException>(() => singles.FastMinMax());
		Assert.ThrowsExactly<ArgumentNullException>(() => doubles.FastMinMax());
	}

	[TestMethod]
	public void FastMinMax_OtherNumericTypes_UsesManagedFallback()
	{
		sbyte[] signedBytes = [sbyte.MinValue, 0, sbyte.MaxValue];
		short[] shorts = [short.MinValue, 0, short.MaxValue];
		ushort[] unsignedShorts = [ushort.MinValue, 100, ushort.MaxValue];
		uint[] unsignedIntegers = [uint.MinValue, 100, uint.MaxValue];
		long[] longs = [long.MinValue, 0, long.MaxValue];
		ulong[] unsignedLongs = [ulong.MinValue, 100, ulong.MaxValue];
		decimal[] decimals = [decimal.MinValue, 0m, decimal.MaxValue];

		Assert.AreEqual(
			(sbyte.MinValue, sbyte.MaxValue),
			signedBytes.FastMinMax());

		Assert.AreEqual(
			(short.MinValue, short.MaxValue),
			shorts.FastMinMax());

		Assert.AreEqual(
			(ushort.MinValue, ushort.MaxValue),
			unsignedShorts.FastMinMax());

		Assert.AreEqual(
			(uint.MinValue, uint.MaxValue),
			unsignedIntegers.FastMinMax());

		Assert.AreEqual(
			(long.MinValue, long.MaxValue),
			longs.FastMinMax());

		Assert.AreEqual(
			(ulong.MinValue, ulong.MaxValue),
			unsignedLongs.FastMinMax());

		Assert.AreEqual(
			(decimal.MinValue, decimal.MaxValue),
			decimals.FastMinMax());
	}

	[TestMethod]
	[DataRow(33)]
	[DataRow(64)]
	[DataRow(257)]
	[DataRow(513)]
	[DataRow(2049)]
	[DataRow(8193)]
	public void FastMinMax_PositiveOnlyValues_DoesNotIntroduceZero(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		for (var index = 0; index < count; index++)
		{
			bytes[index] = (byte)(index % 100 + 1);
			integers[index] = index + 1;
			singles[index] = index + 0.5f;
			doubles[index] = index + 0.5;
		}

		Assert.AreEqual(
			(Enumerable.Min(bytes), Enumerable.Max(bytes)),
			bytes.FastMinMax());

		Assert.AreEqual((1, count), integers.FastMinMax());
		Assert.AreEqual((0.5f, count - 0.5f), singles.FastMinMax());
		Assert.AreEqual((0.5, count - 0.5), doubles.FastMinMax());
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(2)]
	[DataRow(15)]
	[DataRow(16)]
	[DataRow(17)]
	[DataRow(31)]
	[DataRow(32)]
	[DataRow(33)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(159)]
	[DataRow(160)]
	[DataRow(161)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(511)]
	[DataRow(512)]
	[DataRow(513)]
	[DataRow(1024)]
	[DataRow(2047)]
	[DataRow(2048)]
	[DataRow(2049)]
	[DataRow(4096)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(65536)]
	[DataRow(1_000_000)]
	public void FastMinMax_RandomByteArray_MatchesLinq(int count)
	{
		var array = new byte[count];
		var random = new Random(12345);

		random.NextBytes(array);

		var expectedMinimum = Enumerable.Min(array);
		var expectedMaximum = Enumerable.Max(array);

		var result = array.FastMinMax();

		Assert.AreEqual(expectedMinimum, result.Minimum);
		Assert.AreEqual(expectedMaximum, result.Maximum);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(2)]
	[DataRow(3)]
	[DataRow(4)]
	[DataRow(5)]
	[DataRow(7)]
	[DataRow(8)]
	[DataRow(9)]
	[DataRow(15)]
	[DataRow(16)]
	[DataRow(17)]
	[DataRow(31)]
	[DataRow(32)]
	[DataRow(33)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(256)]
	[DataRow(512)]
	[DataRow(1024)]
	[DataRow(2048)]
	[DataRow(4096)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(65536)]
	[DataRow(1_000_000)]
	public void FastMinMax_RandomDoubleArray_MatchesLinq(int count)
	{
		var array = new double[count];
		var random = new Random(12345);

		for (var index = 0; index < array.Length; index++)
		{
			array[index] = random.NextDouble() * 20000.0 - 10000.0;
		}

		var expectedMinimum = Enumerable.Min(array);
		var expectedMaximum = Enumerable.Max(array);

		var result = array.FastMinMax();

		Assert.AreEqual(expectedMinimum, result.Minimum);
		Assert.AreEqual(expectedMaximum, result.Maximum);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(2)]
	[DataRow(7)]
	[DataRow(8)]
	[DataRow(9)]
	[DataRow(15)]
	[DataRow(16)]
	[DataRow(17)]
	[DataRow(23)]
	[DataRow(24)]
	[DataRow(25)]
	[DataRow(31)]
	[DataRow(32)]
	[DataRow(33)]
	[DataRow(39)]
	[DataRow(40)]
	[DataRow(41)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(512)]
	[DataRow(1024)]
	[DataRow(2048)]
	[DataRow(4096)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(65536)]
	[DataRow(1_000_000)]
	public void FastMinMax_RandomInt32Array_MatchesLinq(int count)
	{
		var array = new int[count];
		var random = new Random(12345);

		for (var index = 0; index < array.Length; index++)
		{
			array[index] = random.Next(int.MinValue, int.MaxValue);
		}

		var expectedMinimum = Enumerable.Min(array);
		var expectedMaximum = Enumerable.Max(array);

		var result = array.FastMinMax();

		Assert.AreEqual(expectedMinimum, result.Minimum);
		Assert.AreEqual(expectedMaximum, result.Maximum);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(2)]
	[DataRow(7)]
	[DataRow(8)]
	[DataRow(9)]
	[DataRow(15)]
	[DataRow(16)]
	[DataRow(17)]
	[DataRow(31)]
	[DataRow(32)]
	[DataRow(33)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(256)]
	[DataRow(512)]
	[DataRow(1024)]
	[DataRow(2048)]
	[DataRow(4096)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(65536)]
	[DataRow(1_000_000)]
	public void FastMinMax_RandomSingleArray_MatchesLinq(int count)
	{
		var array = new float[count];
		var random = new Random(12345);

		for (var index = 0; index < array.Length; index++)
		{
			array[index] = (float)(random.NextDouble() * 20000.0 - 10000.0);
		}

		var expectedMinimum = Enumerable.Min(array);
		var expectedMaximum = Enumerable.Max(array);

		var result = array.FastMinMax();

		Assert.AreEqual(expectedMinimum, result.Minimum);
		Assert.AreEqual(expectedMaximum, result.Maximum);
	}

	[TestMethod]
	public void FastMinMax_RepeatedCalls_ReturnConsistentResults()
	{
		var random = new Random(12345);

		var bytes = new byte[8193];
		random.NextBytes(bytes);

		var integers = Enumerable.Range(0, 8193)
			.Select(_ => random.Next(int.MinValue, int.MaxValue))
			.ToArray();

		var singles = Enumerable.Range(0, 8193)
			.Select(_ => (float)(random.NextDouble() * 20000.0 - 10000.0))
			.ToArray();

		var doubles = Enumerable.Range(0, 8193)
			.Select(_ => random.NextDouble() * 20000.0 - 10000.0)
			.ToArray();

		var expectedBytes = (Enumerable.Min(bytes), Enumerable.Max(bytes));
		var expectedIntegers = (Enumerable.Min(integers), Enumerable.Max(integers));
		var expectedSingles = (Enumerable.Min(singles), Enumerable.Max(singles));
		var expectedDoubles = (Enumerable.Min(doubles), Enumerable.Max(doubles));

		for (var iteration = 0; iteration < 10; iteration++)
		{
			Assert.AreEqual(expectedBytes, bytes.FastMinMax());
			Assert.AreEqual(expectedIntegers, integers.FastMinMax());
			Assert.AreEqual(expectedSingles, singles.FastMinMax());
			Assert.AreEqual(expectedDoubles, doubles.FastMinMax());
		}
	}

	[TestMethod]
	[DataRow(33)]
	[DataRow(65)]
	[DataRow(129)]
	[DataRow(257)]
	[DataRow(513)]
	[DataRow(2049)]
	[DataRow(8193)]
	public void FastMinMax_ScalarRemainder_FindsExtremeValues(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(bytes, (byte)100);
		Array.Fill(integers, 100);
		Array.Fill(singles, 100f);
		Array.Fill(doubles, 100d);

		// Place the maximum exclusively in the scalar remainder.
		bytes[^1] = byte.MaxValue;
		integers[^1] = int.MaxValue;
		singles[^1] = float.MaxValue;
		doubles[^1] = double.MaxValue;

		Assert.AreEqual(((byte)100, byte.MaxValue), bytes.FastMinMax());
		Assert.AreEqual((100, int.MaxValue), integers.FastMinMax());
		Assert.AreEqual((100f, float.MaxValue), singles.FastMinMax());
		Assert.AreEqual((100d, double.MaxValue), doubles.FastMinMax());

		// Place the minimum exclusively in the scalar remainder.
		bytes[^1] = byte.MinValue;
		integers[^1] = int.MinValue;
		singles[^1] = float.MinValue;
		doubles[^1] = double.MinValue;

		Assert.AreEqual((byte.MinValue, (byte)100), bytes.FastMinMax());
		Assert.AreEqual((int.MinValue, 100), integers.FastMinMax());
		Assert.AreEqual((float.MinValue, 100f), singles.FastMinMax());
		Assert.AreEqual((double.MinValue, 100d), doubles.FastMinMax());
	}

	[TestMethod]
	[DataRow(2)]
	[DataRow(3)]
	[DataRow(4)]
	[DataRow(5)]
	[DataRow(8)]
	[DataRow(9)]
	[DataRow(32)]
	[DataRow(33)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastMinMax_SignedZero_PreservesCorrectSigns(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		var negativeSingleZero = BitConverter.Int32BitsToSingle(int.MinValue);
		var negativeDoubleZero = BitConverter.Int64BitsToDouble(long.MinValue);

		singles[0] = negativeSingleZero;
		doubles[0] = negativeDoubleZero;

		var singleResult = singles.FastMinMax();
		var doubleResult = doubles.FastMinMax();

		// Compare bit representations because -0.0 == +0.0.
		Assert.AreEqual(
			int.MinValue,
			BitConverter.SingleToInt32Bits(singleResult.Minimum));

		Assert.AreEqual(
			0,
			BitConverter.SingleToInt32Bits(singleResult.Maximum));

		Assert.AreEqual(
			long.MinValue,
			BitConverter.DoubleToInt64Bits(doubleResult.Minimum));

		Assert.AreEqual(
			0L,
			BitConverter.DoubleToInt64Bits(doubleResult.Maximum));

		// Move negative zero to the end of the array.
		Array.Reverse(singles);
		Array.Reverse(doubles);

		singleResult = singles.FastMinMax();
		doubleResult = doubles.FastMinMax();

		Assert.AreEqual(
			int.MinValue,
			BitConverter.SingleToInt32Bits(singleResult.Minimum));

		Assert.AreEqual(
			0,
			BitConverter.SingleToInt32Bits(singleResult.Maximum));

		Assert.AreEqual(
			long.MinValue,
			BitConverter.DoubleToInt64Bits(doubleResult.Minimum));

		Assert.AreEqual(
			0L,
			BitConverter.DoubleToInt64Bits(doubleResult.Maximum));
	}

	[TestMethod]
	[DataRow(8)]
	[DataRow(9)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastMinMax_SignedZeroWithNonZeroValues_PreservesExtremumSign(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		var negativeSingleZero = BitConverter.Int32BitsToSingle(int.MinValue);
		var negativeDoubleZero = BitConverter.Int64BitsToDouble(long.MinValue);

		// Zero is the minimum.
		Array.Fill(singles, 42.5f);
		Array.Fill(doubles, 42.5);

		singles[0] = 0f;
		singles[^1] = negativeSingleZero;

		doubles[0] = 0d;
		doubles[^1] = negativeDoubleZero;

		var singleResult = singles.FastMinMax();
		var doubleResult = doubles.FastMinMax();

		Assert.AreEqual(
			int.MinValue,
			BitConverter.SingleToInt32Bits(singleResult.Minimum));

		Assert.AreEqual(42.5f, singleResult.Maximum);

		Assert.AreEqual(
			long.MinValue,
			BitConverter.DoubleToInt64Bits(doubleResult.Minimum));

		Assert.AreEqual(42.5, doubleResult.Maximum);

		// Zero is the maximum.
		Array.Fill(singles, -42.5f);
		Array.Fill(doubles, -42.5);

		singles[0] = negativeSingleZero;
		singles[^1] = 0f;

		doubles[0] = negativeDoubleZero;
		doubles[^1] = 0d;

		singleResult = singles.FastMinMax();
		doubleResult = doubles.FastMinMax();

		Assert.AreEqual(-42.5f, singleResult.Minimum);

		Assert.AreEqual(
			0,
			BitConverter.SingleToInt32Bits(singleResult.Maximum));

		Assert.AreEqual(-42.5, doubleResult.Minimum);

		Assert.AreEqual(
			0L,
			BitConverter.DoubleToInt64Bits(doubleResult.Maximum));
	}

	[TestMethod]
	public void FastMinMax_SingleElement_ReturnsElementAsMinimumAndMaximum()
	{
		byte[] bytes = [42];
		int[] integers = [-42];
		float[] singles = [42.5f];
		double[] doubles = [-42.5];

		Assert.AreEqual(((byte)42, (byte)42), bytes.FastMinMax());
		Assert.AreEqual((-42, -42), integers.FastMinMax());
		Assert.AreEqual((42.5f, 42.5f), singles.FastMinMax());
		Assert.AreEqual((-42.5, -42.5), doubles.FastMinMax());
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(3)]
	[DataRow(8)]
	[DataRow(9)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastMinMax_SingleNaN_PropagatesToBothResults(int count)
	{
		var array = new float[count];

		// Test NaN in the initial vector, later vectors, and scalar remainder.
		foreach (var position in new[] { 0, count / 2, count - 1 })
		{
			Array.Fill(array, 42.5f);
			array[position] = float.NaN;

			var result = array.FastMinMax();

			Assert.IsTrue(float.IsNaN(result.Minimum));
			Assert.IsTrue(float.IsNaN(result.Maximum));
		}
	}

	[TestMethod]
	public void FastMinMax_SortedAndReverseSortedArrays_ReturnCorrectResult()
	{
		var bytes = Enumerable.Range(0, 256)
			.Select(static value => (byte)value)
			.ToArray();

		var integers = Enumerable.Range(-4096, 8193).ToArray();

		var singles = integers
			.Select(static value => (float)value)
			.ToArray();

		var doubles = integers
			.Select(static value => (double)value)
			.ToArray();

		Assert.AreEqual((byte.MinValue, byte.MaxValue), bytes.FastMinMax());
		Assert.AreEqual((-4096, 4096), integers.FastMinMax());
		Assert.AreEqual((-4096f, 4096f), singles.FastMinMax());
		Assert.AreEqual((-4096d, 4096d), doubles.FastMinMax());

		Array.Reverse(bytes);
		Array.Reverse(integers);
		Array.Reverse(singles);
		Array.Reverse(doubles);

		Assert.AreEqual((byte.MinValue, byte.MaxValue), bytes.FastMinMax());
		Assert.AreEqual((-4096, 4096), integers.FastMinMax());
		Assert.AreEqual((-4096f, 4096f), singles.FastMinMax());
		Assert.AreEqual((-4096d, 4096d), doubles.FastMinMax());
	}

	[TestMethod]
	[DataRow(2)]
	[DataRow(8)]
	[DataRow(9)]
	[DataRow(64)]
	[DataRow(8193)]
	public void FastMinMax_SubnormalFloatingPointValues_ReturnsCorrectExtremes(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(singles, float.Epsilon);
		Array.Fill(doubles, double.Epsilon);

		singles[0] = -float.Epsilon;
		doubles[0] = -double.Epsilon;

		Assert.AreEqual(
			(-float.Epsilon, float.Epsilon),
			singles.FastMinMax());

		Assert.AreEqual(
			(-double.Epsilon, double.Epsilon),
			doubles.FastMinMax());
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(8)]
	[DataRow(32)]
	[DataRow(64)]
	[DataRow(512)]
	[DataRow(2048)]
	[DataRow(8193)]
	public void FastMinMax_ZeroFilledArrays_ReturnsZero(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		Assert.AreEqual(((byte)0, (byte)0), bytes.FastMinMax());
		Assert.AreEqual((0, 0), integers.FastMinMax());
		Assert.AreEqual((0f, 0f), singles.FastMinMax());
		Assert.AreEqual((0d, 0d), doubles.FastMinMax());
	}

	[TestMethod]
	public void FastProcessor_NullAction_ThrowsArgumentNullException()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();

		Assert.ThrowsExactly<ArgumentNullException>(() => people.FastProcessor((Action<Person>)null));
	}

	[TestMethod]
	public void FastProcessor_NullArray_ThrowsArgumentNullException()
	{
		Person[] array = null;

		Assert.ThrowsExactly<ArgumentNullException>(() => array.FastProcessor(p => { }));
	}

	[TestMethod]
	public void FastProcessorTest()
	{
		var people = RandomData.GeneratePersonRefCollection(10000).ToArray();

		people.FastProcessor((Person person) => person.LastName = "TEST NAME");

		Assert.IsTrue(people.All(p => p.LastName == "TEST NAME"));
	}

	[TestMethod]
	public void FastSelectItems_InvalidCount_ThrowsArgumentOutOfRangeException()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();

		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => people.FastSelectItems(0, 11));
	}

	[TestMethod]
	public void FastSelectItems_InvalidStartIndex_ThrowsArgumentOutOfRangeException()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();

		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => people.FastSelectItems(-1, 2));
	}

	[TestMethod]
	public void FastSelectItems_NullArray_ThrowsArgumentNullException()
	{
		Person[] array = null;

		Assert.ThrowsExactly<ArgumentNullException>(() => array.FastSelectItems(0, 1));
	}

	[TestMethod]
	public void FastSelectItemsTest()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();

		var result = people.FastSelectItems(0, 2);

		Assert.AreEqual(2, result.Length);
	}

	[TestMethod]
	public void FastSliceToMemory_InvalidRange_ThrowsArgumentOutOfRangeException()
	{
		var numbers = new[] { 10, 20, 30, 40, 50 };

		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => numbers.FastSliceToMemory(4, 2));
	}

	[TestMethod]
	public void FastSliceToMemory_ReturnsExpectedSlice()
	{
		var numbers = new[] { 10, 20, 30, 40, 50 };

		var result = numbers.FastSliceToMemory(1, 3);

		CollectionAssert.AreEqual(new[] { 20, 30, 40 }, result.ToArray());
	}

	[TestMethod]
	public void FastSliceToReadOnlyMemory_InvalidRange_ThrowsArgumentOutOfRangeException()
	{
		var numbers = new[] { 10, 20, 30, 40, 50 };

		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => numbers.FastSliceToReadOnlyMemory(4, 2));
	}

	[TestMethod]
	public void FastSliceToReadOnlyMemory_ReturnsExpectedSlice()
	{
		var numbers = new[] { 10, 20, 30, 40, 50 };

		var result = numbers.FastSliceToReadOnlyMemory(1, 3);

		CollectionAssert.AreEqual(new[] { 20, 30, 40 }, result.ToArray());
	}

	[TestMethod]
	public void FastSliceToReadOnlySpan_InvalidRange_ThrowsArgumentOutOfRangeException()
	{
		var numbers = new[] { 10, 20, 30, 40, 50 };

		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
		{
			_ = numbers.FastSliceToReadOnlySpan(4, 2);
		});
	}

	[TestMethod]
	public void FastSliceToReadOnlySpan_ReturnsExpectedSlice()
	{
		var numbers = new[] { 10, 20, 30, 40, 50 };

		var result = numbers.FastSliceToReadOnlySpan(1, 3);

		CollectionAssert.AreEqual(new[] { 20, 30, 40 }, result.ToArray());
	}

	[TestMethod]
	public void FastSliceToSpan_InvalidRange_ThrowsArgumentOutOfRangeException()
	{
		var numbers = new[] { 10, 20, 30, 40, 50 };

		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
		{
			_ = numbers.FastSliceToSpan(4, 2);
		});
	}

	[TestMethod]
	public void FastSliceToSpan_ReturnsExpectedSlice()
	{
		var numbers = new[] { 10, 20, 30, 40, 50 };

		var result = numbers.FastSliceToSpan(1, 3);

		CollectionAssert.AreEqual(new[] { 20, 30, 40 }, result.ToArray());
	}

	[TestMethod]
	public void FastSum_AllPossibleByteValues_ReturnsCorrectSum()
	{
		// Arrange
		var array = Enumerable.Range(0, 256)
			.Select(static value => (byte)value)
			.ToArray();

		// Act
		var result = array.FastSum();

		// Assert
		Assert.AreEqual(32_640L, result);
	}

	[TestMethod]
	[DataRow(16)]
	[DataRow(32)]
	[DataRow(33)]
	[DataRow(8192)]
	[DataRow(8193)]
	public void FastSum_AlternatingByteValues_ReturnsCorrectSum(int count)
	{
		// Arrange
		var array = new byte[count];

		for (var index = 0; index < array.Length; index++)
		{
			array[index] = index % 2 == 0
				? byte.MaxValue
				: byte.MinValue;
		}

		var expected = Enumerable.Sum(
			array, static value => (long)value);

		// Act
		var result = array.FastSum();

		// Assert
		Assert.AreEqual(expected, result);
	}

	[TestMethod]
	public void FastSum_DoesNotModifySourceArray()
	{
		// Arrange
		var array = new byte[8193];
		var random = new Random(12345);

		random.NextBytes(array);

		var original = (byte[])array.Clone();

		// Act
		_ = array.FastSum();

		// Assert
		CollectionAssert.AreEqual(original, array);
	}

	[TestMethod]
	public void FastSum_EmptyArray_ReturnsZero()
	{
		// Arrange
		byte[] array = [];

		// Act
		var result = array.FastSum();

		// Assert
		Assert.AreEqual(0L, result);
	}

	[TestMethod]
	public void FastSum_KnownValues_ReturnsCorrectSum()
	{
		// Arrange
		byte[] array = [10, 20, 30, 40, 50];

		// Act
		var result = array.FastSum();

		// Assert
		Assert.AreEqual(150L, result);
	}

	[TestMethod]
	public void FastSum_LargeArray_ExceedsIntMaxValueWithoutOverflow()
	{
		// Arrange
		const int count = 10_000_000;

		var array = new byte[count];
		Array.Fill(array, byte.MaxValue);

		// Act
		var result = array.FastSum();

		// Assert
		Assert.AreEqual(2_550_000_000L, result);
		Assert.IsTrue(result > int.MaxValue);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(15)]
	[DataRow(16)]
	[DataRow(17)]
	[DataRow(31)]
	[DataRow(32)]
	[DataRow(33)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(4095)]
	[DataRow(4096)]
	[DataRow(4097)]
	[DataRow(8191)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(65536)]
	public void FastSum_MaximumByteValues_ReturnsCorrectSum(int count)
	{
		// Arrange
		var array = new byte[count];
		Array.Fill(array, byte.MaxValue);

		var expected = (long)count * byte.MaxValue;

		// Act
		var result = array.FastSum();

		// Assert
		Assert.AreEqual(expected, result);
	}

	[TestMethod]
	[DataRow(17)]
	[DataRow(33)]
	[DataRow(65)]
	[DataRow(129)]
	[DataRow(8193)]
	public void FastSum_NonZeroRemainder_ReturnsCorrectSum(int count)
	{
		// Arrange
		var array = new byte[count];

		array[^1] = byte.MaxValue;

		// Act
		var result = array.FastSum();

		// Assert
		Assert.AreEqual(255L, result);
	}

	[TestMethod]
	public void FastSum_NullArray_ThrowsArgumentNullException()
	{
		// Arrange
		byte[] array = null;

		// Act & Assert
		Assert.ThrowsExactly<ArgumentNullException>(
			() => array.FastSum());
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(15)]
	[DataRow(16)]
	[DataRow(17)]
	[DataRow(31)]
	[DataRow(32)]
	[DataRow(33)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(256)]
	[DataRow(512)]
	[DataRow(1024)]
	[DataRow(2048)]
	[DataRow(4096)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(65536)]
	public void FastSum_RandomByteValues_MatchesEnumerableSum(int count)
	{
		// Arrange
		var array = new byte[count];
		var random = new Random(12345);

		random.NextBytes(array);

		var expected = Enumerable.Sum(
			array, static value => (long)value);

		// Act
		var result = array.FastSum();

		// Assert
		Assert.AreEqual(expected, result);
	}

	[TestMethod]
	public void FastSum_RepeatedCalls_ReturnConsistentResults()
	{
		// Arrange
		var array = new byte[8193];
		var random = new Random(12345);

		random.NextBytes(array);

		var expected = Enumerable.Sum(
			array, static value => (long)value);

		// Act
		var firstResult = array.FastSum();
		var secondResult = array.FastSum();

		// Assert
		Assert.AreEqual(expected, firstResult);
		Assert.AreEqual(firstResult, secondResult);
	}

	[TestMethod]
	public void FastSum_SingleElement_ReturnsElementValue()
	{
		// Arrange
		byte[] array = [byte.MaxValue];

		// Act
		var result = array.FastSum();

		// Assert
		Assert.AreEqual(255L, result);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(15)]
	[DataRow(16)]
	[DataRow(17)]
	[DataRow(31)]
	[DataRow(32)]
	[DataRow(33)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8192)]
	public void FastSum_ZeroFilledArray_ReturnsZero(int count)
	{
		// Arrange
		var array = new byte[count];

		// Act
		var result = array.FastSum();

		// Assert
		Assert.AreEqual(0L, result);
	}

	[TestMethod]
	public void GenerateHashCode_ArrayWithNullElements_ReturnsHashCode()
	{
		var arrayWithNullElements = new string[] { "a", null, "c" };
		var arrayWithoutNullElements = new string[] { "a", "c" };

		var hashCodeWithNullElements = arrayWithNullElements.GenerateHashCode();
		var hashCodeWithoutNullElements = arrayWithoutNullElements.GenerateHashCode();

		Assert.AreEqual(hashCodeWithoutNullElements, hashCodeWithNullElements);
	}

	[TestMethod]
	public void GenerateHashCode_NullArray_ThrowsArgumentNullException()
	{
		string[] array = null;

		Assert.ThrowsExactly<ArgumentNullException>(() => array.GenerateHashCode());
	}

	[TestMethod]
	public void GenerateHashCode_ReturnsConsistentValue()
	{
		var arr1 = new[] { "a", "b", "c" };
		var arr2 = new[] { "a", "b", "c" };
		var arr3 = new[] { "a", "b", "d" };

		var hash1 = arr1.GenerateHashCode();
		var hash2 = arr2.GenerateHashCode();
		var hash3 = arr3.GenerateHashCode();

		Assert.AreEqual(hash1, hash2);
		Assert.AreNotEqual(hash1, hash3);
	}

	[TestMethod]
	public void IndexOf_DuplicateItems_ReturnsFirstOccurrence()
	{
		// Arrange
		var numbers = new[] { 10, 20, 30, 20, 50 };

		// Act
		var result = numbers.IndexOf(20);

		// Assert
		Assert.AreEqual(1, result);
	}

	[TestMethod]
	public void IndexOf_EmptyArray_ReturnsMinusOne()
	{
		// Arrange
		var array = new int[0];

		// Act
		var result = array.IndexOf(5);

		// Assert
		Assert.AreEqual(-1, result);
	}

	[TestMethod]
	public void IndexOf_FirstItem_ReturnsZero()
	{
		// Arrange
		var numbers = new[] { 10, 20, 30, 40, 50 };

		// Act
		var result = numbers.IndexOf(10);

		// Assert
		Assert.AreEqual(0, result);
	}

	[TestMethod]
	public void IndexOf_ItemExists_ReturnsCorrectIndex()
	{
		// Arrange
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();
		var targetPerson = people[5];

		// Act
		var result = people.IndexOf(targetPerson);

		// Assert
		Assert.AreEqual(5, result);
	}

	[TestMethod]
	public void IndexOf_ItemNotFound_ReturnsMinusOne()
	{
		// Arrange
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();
		var newPerson = RandomData.GeneratePerson<Person>();

		// Act
		var result = people.IndexOf(newPerson);

		// Assert
		Assert.AreEqual(-1, result);
	}

	[TestMethod]
	public void IndexOf_LargeArray_FindsItem()
	{
		// Arrange
		var people = RandomData.GeneratePersonRefCollection(1000).ToArray();
		var targetPerson = people[750];

		// Act
		var result = people.IndexOf(targetPerson);

		// Assert
		Assert.AreEqual(750, result);
	}

	[TestMethod]
	public void IndexOf_LastItem_ReturnsLastIndex()
	{
		// Arrange
		var numbers = new[] { 10, 20, 30, 40, 50 };

		// Act
		var result = numbers.IndexOf(50);

		// Assert
		Assert.AreEqual(4, result);
	}

	[TestMethod]
	public void IndexOf_MiddleItem_ReturnsCorrectIndex()
	{
		// Arrange
		var numbers = new[] { 10, 20, 30, 40, 50 };

		// Act
		var result = numbers.IndexOf(30);

		// Assert
		Assert.AreEqual(2, result);
	}

	[TestMethod]
	public void IndexOf_NullArray_ThrowsArgumentNullException()
	{
		// Arrange
		int[] array = null;

		// Act & Assert
		Assert.ThrowsExactly<ArgumentNullException>(() => array.IndexOf(5));
	}

	[TestMethod]
	public void IndexOf_NullItem_ThrowsArgumentNullException()
	{
		// Arrange
		var array = new Person[] { RandomData.GeneratePerson<Person>() };

		// Act & Assert
		Assert.ThrowsExactly<ArgumentNullException>(() => array.IndexOf(null));
	}

	[TestMethod]
	public void IndexOf_SingleElementArray_Found()
	{
		// Arrange
		var array = new[] { 42 };

		// Act
		var result = array.IndexOf(42);

		// Assert
		Assert.AreEqual(0, result);
	}

	[TestMethod]
	public void IndexOf_SingleElementArray_NotFound()
	{
		// Arrange
		var array = new[] { 42 };

		// Act
		var result = array.IndexOf(99);

		// Assert
		Assert.AreEqual(-1, result);
	}

	[TestMethod]
	public void IndexOf_StringArray_FindsItem()
	{
		// Arrange
		var words = new[] { "apple", "banana", "cherry", "date" };

		// Act
		var result = words.IndexOf("cherry");

		// Assert
		Assert.AreEqual(2, result);
	}

	[TestMethod]
	public void IndexOf_StringArray_ItemNotFound()
	{
		// Arrange
		var words = new[] { "apple", "banana", "cherry" };

		// Act
		var result = words.IndexOf("grape");

		// Assert
		Assert.AreEqual(-1, result);
	}

	[TestMethod]
	public void IndexOf_ValueTypeArray_FindsItem()
	{
		// Arrange
		var numbers = Enumerable.Range(1, 100).ToArray();

		// Act
		var result = numbers.IndexOf(50);

		// Assert
		Assert.AreEqual(49, result);
	}

	[TestMethod]
	public void IsNotEmpty_EmptyArray_ReturnsFalse()
	{
		var arr = Array.Empty<int>();

		Assert.IsFalse(arr.IsNotEmpty());
	}

	[TestMethod]
	public void IsNotEmpty_WithCount_ReturnsExpected()
	{
		var arr = new[] { 1, 2, 3 };

		Assert.IsTrue(arr.IsNotEmpty(3));
		Assert.IsFalse(arr.IsNotEmpty(2));
	}

	[TestMethod]
	public void IsNotEmpty_WithFunc_ReturnsExpected()
	{
		var arr = new[] { 1, 2, 3, 4 };

		Assert.IsTrue(arr.IsNotEmpty(x => x > 2));
		Assert.IsFalse(arr.IsNotEmpty(x => x > 10));
	}

	[TestMethod]
	public void IsNotEmpty_WithNullArray_ReturnsFalse()
	{
		int[] arr = null;

		Assert.IsFalse(arr.IsNotEmpty());
	}

	[TestMethod]
	public void IsNotEmpty_WithNullFunc_ReturnsFalse()
	{
		var arr = new[] { 1, 2, 3 };

#pragma warning disable CS8604 // Possible null reference argument.
		Assert.IsFalse(arr.IsNotEmpty(null as Func<int, bool>));
#pragma warning restore CS8604 // Possible null reference argument.
	}

	[TestMethod]
	public void IsNotEmptyTest()
	{
		var people1 = RandomData.GeneratePersonRefCollection(10).ToArray();
		Person[] nullPeople = null;

		Assert.IsTrue(people1.IsNotEmpty());

		Assert.IsFalse(nullPeople.IsNotEmpty());
	}

	[TestMethod]
	public void IsNotEmptyTestWithCount()
	{
		var people1 = RandomData.GeneratePersonRefCollection(10).ToArray();
		Person[] nullPeople = null;

		Assert.IsTrue(people1.IsNotEmpty(10));

		Assert.IsFalse(people1.IsNotEmpty(100));

		Assert.IsFalse(nullPeople.IsNotEmpty(10));

	}

	[TestMethod]
	public void IsNotEmptyTestWithFunction()
	{
		var collection = RandomData.GeneratePersonRefCollection(10).ToArray();
		Person[] nullCollection = null;

		Func<Person, bool> selector = (person) => person.Email.IsNotNull();

		Assert.IsTrue(collection.IsNotEmpty(selector));

		Assert.IsFalse(nullCollection.IsNotEmpty(selector));

		Assert.IsFalse(nullCollection.IsNotEmpty(null));
	}

	[TestMethod]
	public void LastIndexOf_DuplicateItems_ReturnsLastOccurrence()
	{
		var numbers = new[] { 10, 20, 30, 20, 50 };

		var result = numbers.LastIndexOf(20);

		Assert.AreEqual(3, result);
	}

	[TestMethod]
	public void LastIndexOf_EmptyJaggedArray_ReturnsMinusOne()
	{
		// Arrange
		var array = new int[0][];
		var target = new[] { 1, 2 };

		// Act
		var result = array.LastIndexOf(target);

		// Assert
		Assert.AreEqual(-1, result);
	}

	[TestMethod]
	public void LastIndexOf_ItemNotFound_ReturnsMinusOne()
	{
		var numbers = new[] { 10, 20, 30, 40, 50 };

		var result = numbers.LastIndexOf(99);

		Assert.AreEqual(-1, result);
	}

	[TestMethod]
	public void LastIndexOf_JaggedArray_FirstElement_ReturnsZero()
	{
		// Arrange
		var target = new[] { 10, 20 };
		var array = new int[][]
		{
		target,
		new[] { 1, 2 },
		new[] { 3, 4 }
		};

		// Act
		var result = array.LastIndexOf(target);

		// Assert
		Assert.AreEqual(0, result);
	}

	[TestMethod]
	public void LastIndexOf_JaggedArray_ItemExists_ReturnsLastIndex()
	{
		// Arrange
		var target = new[] { 10, 20 };
		var array = new int[][]
		{
		new[] { 1, 2 },
		target,
		new[] { 3, 4 },
		target,
		new[] { 5, 6 }
		};

		// Act
		var result = array.LastIndexOf(target);

		// Assert
		Assert.AreEqual(3, result);
	}

	[TestMethod]
	public void LastIndexOf_JaggedArray_ItemNotFound_ReturnsMinusOne()
	{
		// Arrange
		var array = new int[][]
		{
		new[] { 1, 2 },
		new[] { 3, 4 },
		new[] { 5, 6 }
		};
		var notInArray = new[] { 7, 8 };

		// Act
		var result = array.LastIndexOf(notInArray);

		// Assert
		Assert.AreEqual(-1, result);
	}

	[TestMethod]
	public void LastIndexOf_JaggedArray_LastElement_ReturnsLastIndex()
	{
		// Arrange
		var target = new[] { 10, 20 };
		var array = new int[][]
		{
		new[] { 1, 2 },
		new[] { 3, 4 },
		new[] { 5, 6 },
		target
		};

		// Act
		var result = array.LastIndexOf(target);

		// Assert
		Assert.AreEqual(3, result);
	}

	[TestMethod]
	public void LastIndexOf_JaggedArray_SingleOccurrence_ReturnsIndex()
	{
		// Arrange
		var target = new[] { 10, 20 };
		var array = new int[][]
		{
		new[] { 1, 2 },
		new[] { 3, 4 },
		target,
		new[] { 5, 6 }
		};

		// Act
		var result = array.LastIndexOf(target);

		// Assert
		Assert.AreEqual(2, result);
	}


	[TestMethod]
	public void LastIndexOf_NullItem_ThrowsArgumentNullException()
	{
		// Arrange
		var array = new int[][] { new[] { 1, 2 }, new[] { 3, 4 } };

		// Act & Assert
		Assert.ThrowsExactly<ArgumentNullException>(() => array.LastIndexOf(null));
	}

	[TestMethod]
	public void LastIndexOf_SingleElementJaggedArray_Found()
	{
		// Arrange
		var target = new[] { 42 };
		var array = new int[][] { target };

		// Act
		var result = array.LastIndexOf(target);

		// Assert
		Assert.AreEqual(0, result);
	}

	[TestMethod]
	public void LastIndexOf_SingleElementJaggedArray_NotFound()
	{
		// Arrange
		var array = new int[][] { new[] { 42 } };
		var target = new[] { 99 };

		// Act
		var result = array.LastIndexOf(target);

		// Assert
		Assert.AreEqual(-1, result);
	}

	[TestMethod]
	public void LastIndexOf_StringJaggedArray_ReturnsLastIndex()
	{
		// Arrange
		var target = new[] { "apple", "banana" };
		var array = new string[][]
		{
		new[] { "cat", "dog" },
		target,
		new[] { "fish", "bird" },
		target
		};

		// Act
		var result = array.LastIndexOf(target);

		// Assert
		Assert.AreEqual(3, result);
	}

	[TestMethod]
	public void PerformAction_ActionWithMultipleAppends_ReturnsConcatenatedString()
	{
		// Arrange
		Action<StringBuilder> action = sb =>
		{
			sb.Append("First part. ");
			sb.Append("Second part. ");
			sb.Append("Third part.");
		};

		// Act
		var result = FastStringBuilder.PerformAction(action);

		// Assert
		Assert.AreEqual("First part. Second part. Third part.", result);
	}

	[TestMethod]
	public void PerformAction_EmptyAction_ReturnsEmptyString()
	{
		// Arrange
		Action<StringBuilder> action = sb => { };

		// Act
		var result = FastStringBuilder.PerformAction(action);

		// Assert
		Assert.AreEqual(string.Empty, result);
	}

	[TestMethod]
	public void PerformAction_NullAction_ReturnsEmptyString()
	{
		// Arrange
		Action<StringBuilder> action = null;

		// Act
		var result = FastStringBuilder.PerformAction(action);

		// Assert
		Assert.AreEqual(string.Empty, result);
	}

	[TestMethod]
	public void PerformAction_NullActionOnArray_ThrowsArgumentNullException()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();

		Assert.ThrowsExactly<ArgumentNullException>(() => people.PerformAction(null));
	}

	[TestMethod]
	public void PerformAction_NullOrEmptyArray_DoesNothing()
	{
		// Arrange
		int[] arr = null;

		// Act & Assert
		Assert.ThrowsExactly<ArgumentNullException>(() => arr.PerformAction(x => Assert.Fail("Should not be called")));
	}

	[TestMethod]
	public void PerformAction_ValidAction_ReturnsExpectedString()
	{
		// Arrange
		Action<StringBuilder> action = sb =>
		{
			sb.Append("Hello, ");
			sb.Append("world!");
		};

		// Act
		var result = FastStringBuilder.PerformAction(action);

		// Assert
		Assert.AreEqual("Hello, world!", result);
	}

	[TestMethod]
	public void PerformActionTest_Ref()
	{
		var people = RandomData.GeneratePersonRefCollection(10000).ToArray();
		var sb = new StringBuilder();

		people.PerformAction((person) => _ = sb.Append($"{person.ToString()}|"));

		Assert.IsGreaterThan(1000, sb.Length);
	}

	[TestMethod]
	public void PerformActionTest_Val()
	{
		var people = RandomData.GeneratePersonValCollection(10000).ToArray();
		var sb = new StringBuilder();

		people.PerformAction((person) => _ = sb.Append($"{person.ToString()}|"));

		Assert.IsGreaterThan(100, sb.Length);
	}

	[TestMethod]
	public void RemoveFirst_EmptyArray_ThrowsArgumentNullException()
	{
		var array = Array.Empty<int>();

		Assert.ThrowsExactly<ArgumentNullException>(() => array.RemoveFirst());
	}

	[TestMethod]
	public void RemoveFirst_NullArray_ThrowsArgumentNullException()
	{
		// Arrange
		int[] array = null;

		// Act & Assert
		Assert.ThrowsExactly<ArgumentNullException>(() => array.RemoveFirst());
	}

	[TestMethod]
	public void RemoveFirst_SingleElementArray_ReturnsEmptyArray()
	{
		// Arrange
		var array = new[] { 1 };

		// Act
		var result = array.RemoveFirst();

		// Assert
		Assert.IsEmpty(result);
	}

	[TestMethod]
	public void RemoveFirst_ValidArray_RemovesFirstElement()
	{
		// Arrange
		var array = new[] { 1, 2, 3, 4, 5 };

		// Act
		var result = array.RemoveFirst();

		// Assert
		Assert.HasCount(4, result);
		CollectionAssert.AreEqual(new[] { 2, 3, 4, 5 }, result);
	}


	[TestMethod]
	public void RemoveLast_EmptyArray_ThrowsArgumentNullException()
	{
		// Arrange
		var array = new int[0];

		// Act
		_ = Assert.ThrowsExactly<ArgumentNullException>(() => array.RemoveLast());
	}

	[TestMethod]
	public void RemoveLast_NullArray_ThrowsArgumentNullException()
	{
		// Arrange
		int[] array = null;

		// Act
		_ = Assert.ThrowsExactly<ArgumentNullException>(() => array.RemoveLast());
	}

	[TestMethod]
	public void RemoveLast_SingleElementArray_ReturnsEmptyArray()
	{
		// Arrange
		var array = new[] { 1 };

		// Act
		var result = array.RemoveLast();

		// Assert
		Assert.IsEmpty(result);
	}

	[TestMethod]
	public void RemoveLast_ValidArray_RemovesLastElement()
	{
		// Arrange
		var array = new[] { 1, 2, 3, 4, 5 };

		// Act
		var result = array.RemoveLast();

		// Assert
		Assert.HasCount(4, result);
		CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, result);
	}

	[TestMethod]
	public void RemoveLastTest()
	{
		var people = RandomData.GeneratePersonRefCollection(100).ToArray();

		var result = people.RemoveLast();

		Assert.AreEqual(99, result.FastLongCount());
	}

	[TestMethod]
	public void ToDistinct_NullArray_ThrowsArgumentNullException()
	{
		string[] array = null;

		Assert.ThrowsExactly<ArgumentNullException>(() => array.ToDistinct());
	}

	[TestMethod]
	public void ToDistinct_RemovesDuplicates()
	{
		var arr = new[] { 1, 2, 2, 3, 3, 3 };
		var result = arr.ToDistinct();

		CollectionAssert.AreEquivalent(new[] { 1, 2, 3 }, result);
	}

	[TestMethod]
	public void ToDistinct_WithComparer_RemovesDuplicates()
	{
		var arr = new[] { "hello", "HELLO", "world", "World" };
		var result = arr.ToDistinct(StringComparer.OrdinalIgnoreCase);

		Assert.AreEqual(2, result.Length);
	}

	[TestMethod]
	public void ToDistinctTest()
	{
		var words = RandomData.GenerateWords(10, 10, 100).ToArray();

		words = words.AddLast(words.First());

		Assert.AreEqual(10, words.ToDistinct().Length);
	}

	[TestMethod]
	public void ToFrozenSet_NullArray_ThrowsArgumentNullException()
	{
		string[] array = null;

		Assert.ThrowsExactly<ArgumentNullException>(() => array.ToFrozenSet());
	}

	[TestMethod]
	public void ToFrozenSet_ReturnsFrozenSet()
	{
		var arr = new[] { 1, 2, 3 };
		var frozen = arr.ToFrozenSet();

		Assert.Contains(2, frozen);
		Assert.HasCount(3, frozen);
	}

	[TestMethod]
	public void ToFrozenSet_WithComparer_ReturnsCorrectSet()
	{
		var arr = new[] { "alpha", "ALPHA", "beta", "Beta" };
		var result = arr.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

		Assert.HasCount(2, result);
		Assert.IsTrue(result.Contains("alpha"));
		Assert.IsTrue(result.Contains("beta"));
	}

	[TestMethod]
	public void ToFrozenSetTest()
	{
		var words = RandomData.GenerateWords(10, 10, 100).ToArray();

		var result = words.ToFrozenSet();

		Assert.IsNotNull(result);
		Assert.AreEqual(10, result.Count);
	}

	[TestMethod]
	public void Upsert_ExistingItem_UpdatesArray()
	{
		// Arrange
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();
		var existingPerson = people.First();
		existingPerson.Phone = "1234567890"; // Modify a property to check for update

		// Act
		var result = people.Upsert(existingPerson);

		// Assert
		Assert.HasCount(people.Length, result, "The length of the array should remain unchanged when upserting an existing item.");

		Assert.AreEqual("1234567890", result.First().Phone, "The existing item should be updated in the array.");
	}

	[TestMethod]
	public void Upsert_ExistingItemById_UpdatesArray()
	{
		// Arrange
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();
		var existingPerson = people.First();
		existingPerson.Phone = "1234567890"; // Modify a property to check for update

		// Act
		var result = people.Upsert(existingPerson);

		// Assert
		Assert.HasCount(people.Length, result, "The length of the array should remain unchanged when upserting an existing item.");
		Assert.AreEqual("1234567890", result.First(p => p.Id == existingPerson.Id).Phone, "The existing item should be updated in the array.");
	}

	[TestMethod]
	public void Upsert_NewItem_AddsToArray()
	{
		// Arrange
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();
		var newPerson = RandomData.GeneratePerson<Person>();

		// Act
		var result = people.Upsert(newPerson);

		// Assert
		Assert.HasCount(people.Length + 1, result, "The length of the array should increase by one when upserting a new item.");
		Assert.IsTrue(result.Contains(newPerson), "The new item should be present in the array after upserting.");
	}

	[TestMethod]
	public void Upsert_NullArray_ThrowsArgumentNullException()
	{
		Person[] array = null;
		var person = RandomData.GeneratePerson<Person>();

		Assert.ThrowsExactly<ArgumentNullException>(() => array.Upsert(person));
	}

	[TestMethod]
	public void Upsert_NullItem_ReturnsOriginalArray()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();

		var result = people.Upsert(null);

		Assert.AreSame(people, result, "Upsert should return the original array instance when the item is null.");
		Assert.HasCount(10, result);
	}

	[TestMethod]
	public void UpsertTest01()
	{
		var people = RandomData.GeneratePersonRefCollection(10).ToArray();
		var personFromCollection = people.Shuffle().First();
		_ = personFromCollection.Phone = "1234567890";
		var person = RandomData.GeneratePerson<Person>();

		var result = people.Upsert(personFromCollection);

		Assert.AreEqual(10, result.FastLongCount());

		result = people.Upsert(person);

		Assert.AreEqual(11, result.FastLongCount());

		result = people.Upsert(personFromCollection);

		Assert.AreEqual(10, result.FastLongCount());

		result = people.Upsert(null);

		Assert.AreEqual(10, result.FastLongCount());
	}
}
