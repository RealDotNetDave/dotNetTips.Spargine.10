// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.Tests
// Author           : David McCarter
// Created          : 12-17-2020
//
// Last Modified By : David McCarter
// Last Modified On : 12-25-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsTests.cs" company="dotNetTips.com - McCarter Consulting">
//     Copyright (c) David McCarter - dotNetTips.com. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Numerics;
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
	public void FastAverage_AllPossibleByteValues_ReturnsCorrectAverage()
	{
		var array = Enumerable.Range(0, 256).Select(static value => (byte)value).ToArray();

		Assert.AreEqual(127.5d, array.FastAverage());
	}

	[TestMethod]
	public void FastAverage_DoesNotModifyExceptionalFloatingPointValues()
	{
		var singles = new float[65];
		var doubles = new double[65];

		singles[0] = BitConverter.Int32BitsToSingle(0x7FC00001);
		singles[1] = BitConverter.Int32BitsToSingle(int.MinValue);
		singles[^1] = float.PositiveInfinity;
		Array.Fill(doubles, double.MaxValue);

		var originalSingles = singles.Select(BitConverter.SingleToInt32Bits).ToArray();
		var originalDoubles = doubles.Select(BitConverter.DoubleToInt64Bits).ToArray();

		_ = singles.FastAverage();
		_ = doubles.FastAverage();

		CollectionAssert.AreEqual(originalSingles, singles.Select(BitConverter.SingleToInt32Bits).ToArray());
		CollectionAssert.AreEqual(originalDoubles, doubles.Select(BitConverter.DoubleToInt64Bits).ToArray());

		doubles[0] = BitConverter.Int64BitsToDouble(0x7FF8000000000001L);
		doubles[1] = BitConverter.Int64BitsToDouble(long.MinValue);
		doubles[^1] = double.NegativeInfinity;
		originalDoubles = doubles.Select(BitConverter.DoubleToInt64Bits).ToArray();

		_ = doubles.FastAverage();

		CollectionAssert.AreEqual(originalDoubles, doubles.Select(BitConverter.DoubleToInt64Bits).ToArray());
	}

	[TestMethod]
	public void FastAverage_DoesNotModifySourceArrays()
	{
		const int count = 8193;
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];
		var random = new Random(12345);
		random.NextBytes(bytes);

		for (var index = 0; index < count; index++)
		{
			integers[index] = random.Next(-1000, 1001);
			singles[index] = random.Next(-1000, 1001) * 0.25f;
			doubles[index] = random.Next(-1000, 1001) * 0.25d;
		}

		var originalBytes = (byte[])bytes.Clone();
		var originalIntegers = (int[])integers.Clone();
		var originalSingles = singles.Select(BitConverter.SingleToInt32Bits).ToArray();
		var originalDoubles = doubles.Select(BitConverter.DoubleToInt64Bits).ToArray();

		_ = bytes.FastAverage();
		_ = integers.FastAverage();
		_ = singles.FastAverage();
		_ = doubles.FastAverage();

		CollectionAssert.AreEqual(originalBytes, bytes);
		CollectionAssert.AreEqual(originalIntegers, integers);
		CollectionAssert.AreEqual(originalSingles, singles.Select(BitConverter.SingleToInt32Bits).ToArray());
		CollectionAssert.AreEqual(originalDoubles, doubles.Select(BitConverter.DoubleToInt64Bits).ToArray());
	}

	[TestMethod]
	[DataRow(2)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastAverage_DoubleLimits_RecoversFromIntermediateOverflow(int count)
	{
		var array = new double[count];
		Array.Fill(array, double.MaxValue);

		Assert.AreEqual(double.MaxValue, array.FastAverage());

		Array.Fill(array, double.MinValue);

		Assert.AreEqual(double.MinValue, array.FastAverage());
	}

	[TestMethod]
	[DataRow(4)]
	[DataRow(5)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(256)]
	[DataRow(257)]
	public void FastAverage_DoubleMixedExtremes_RecoversFiniteAverage(int count)
	{
		var array = new double[count];
		Array.Fill(array, double.MaxValue);

		for (var index = 0; index < count / 2; index++)
		{
			array[index] = -double.MaxValue;
		}

		// Even lengths cancel exactly; odd lengths leave one maximum value.
		var expected = count % 2 == 0 ? 0d : double.MaxValue / count;
		var result = array.FastAverage();

		Assert.IsTrue(double.IsFinite(result));
		Assert.AreEqual(expected, result, Math.Abs(expected) * 1e-14);
	}

	[TestMethod]
	public void FastAverage_EmptyArray_ThrowsArgumentNullException()
	{
		byte[] bytes = [];
		int[] integers = [];
		float[] singles = [];
		double[] doubles = [];

		Assert.ThrowsExactly<ArgumentNullException>(() => bytes.FastAverage());
		Assert.ThrowsExactly<ArgumentNullException>(() => integers.FastAverage());
		Assert.ThrowsExactly<ArgumentNullException>(() => singles.FastAverage());
		Assert.ThrowsExactly<ArgumentNullException>(() => doubles.FastAverage());
	}

	[TestMethod]
	[DataRow(2)]
	[DataRow(3)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastAverage_InfinityValues_PreservesNonfiniteSemantics(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		foreach (var position in new[] { 0, count / 2, count - 1 })
		{
			Array.Fill(singles, 42f);
			Array.Fill(doubles, double.MaxValue);
			singles[position] = float.PositiveInfinity;
			doubles[position] = double.PositiveInfinity;

			Assert.IsTrue(float.IsPositiveInfinity(singles.FastAverage()));
			Assert.IsTrue(double.IsPositiveInfinity(doubles.FastAverage()));

			singles[position] = float.NegativeInfinity;
			doubles[position] = double.NegativeInfinity;

			Assert.IsTrue(float.IsNegativeInfinity(singles.FastAverage()));
			Assert.IsTrue(double.IsNegativeInfinity(doubles.FastAverage()));

			var other = (position + 1) % count;
			singles[other] = float.PositiveInfinity;
			doubles[other] = double.PositiveInfinity;

			Assert.IsTrue(float.IsNaN(singles.FastAverage()));
			Assert.IsTrue(double.IsNaN(doubles.FastAverage()));

			singles[position] = float.NaN;
			doubles[position] = double.NaN;

			Assert.IsTrue(float.IsNaN(singles.FastAverage()));
			Assert.IsTrue(double.IsNaN(doubles.FastAverage()));
		}
	}

	[TestMethod]
	[DataRow(2)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(8193)]
	[DataRow(1000000)]
	public void FastAverage_IntegerLimits_DoesNotOverflow(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];

		Array.Fill(bytes, byte.MaxValue);
		Array.Fill(integers, int.MaxValue);

		Assert.AreEqual((double)byte.MaxValue, bytes.FastAverage());
		Assert.AreEqual((double)int.MaxValue, integers.FastAverage());

		Array.Fill(integers, int.MinValue);

		Assert.AreEqual((double)int.MinValue, integers.FastAverage());

		for (var index = 0; index < count; index++)
		{
			integers[index] = index % 2 == 0 ? int.MaxValue : int.MinValue;
		}

		var expected = (double)Enumerable.Sum(integers, static value => (long)value) / count;

		Assert.AreEqual(expected, integers.FastAverage());
	}

	[TestMethod]
	public void FastAverage_KnownValues_ReturnsCorrectAverage()
	{
		byte[] bytes = [1, 2];
		int[] integers = [-4, 1];
		float[] singles = [-1.25f, 2.5f, 3.25f];
		double[] doubles = [-1.25d, 2.5d, 3.25d];

		double byteResult = bytes.FastAverage();
		double integerResult = integers.FastAverage();
		float singleResult = singles.FastAverage();
		double doubleResult = doubles.FastAverage();

		Assert.AreEqual(1.5d, byteResult);
		Assert.AreEqual(-1.5d, integerResult);
		Assert.AreEqual(1.5f, singleResult);
		Assert.AreEqual(1.5d, doubleResult);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(3)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(79)]
	public void FastAverage_NaN_PropagatesInEveryPosition(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		for (var index = 0; index < count; index++)
		{
			singles[index] = float.NaN;
			doubles[index] = double.NaN;

			Assert.IsTrue(float.IsNaN(singles.FastAverage()));
			Assert.IsTrue(double.IsNaN(doubles.FastAverage()));

			singles[index] = 0f;
			doubles[index] = 0d;
		}
	}

	[TestMethod]
	public void FastAverage_NullArray_ThrowsArgumentNullException()
	{
		byte[] bytes = null;
		int[] integers = null;
		float[] singles = null;
		double[] doubles = null;

		Assert.ThrowsExactly<ArgumentNullException>(() => bytes.FastAverage());
		Assert.ThrowsExactly<ArgumentNullException>(() => integers.FastAverage());
		Assert.ThrowsExactly<ArgumentNullException>(() => singles.FastAverage());
		Assert.ThrowsExactly<ArgumentNullException>(() => doubles.FastAverage());
	}

	[TestMethod]
	[DataRow(1)]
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
	[DataRow(71)]
	[DataRow(72)]
	[DataRow(73)]
	[DataRow(79)]
	[DataRow(80)]
	[DataRow(81)]
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(287)]
	[DataRow(288)]
	[DataRow(289)]
	[DataRow(319)]
	[DataRow(320)]
	[DataRow(321)]
	[DataRow(383)]
	[DataRow(384)]
	[DataRow(385)]
	[DataRow(512)]
	[DataRow(1024)]
	[DataRow(2048)]
	[DataRow(4096)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(65537)]
	[DataRow(1000000)]
	public void FastAverage_RandomArrays_MatchesIndependentReference(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];
		var random = new Random(12345);

		random.NextBytes(bytes);

		long byteSum = 0;
		long integerSum = 0;
		long singleQuarterSum = 0;
		long doubleQuarterSum = 0;

		for (var index = 0; index < count; index++)
		{
			integers[index] = (int)random.NextInt64(int.MinValue, (long)int.MaxValue + 1);
			var singleQuarter = random.Next(-400000, 400001);
			var doubleQuarter = random.Next(-400000, 400001);
			singles[index] = singleQuarter * 0.25f;
			doubles[index] = doubleQuarter * 0.25d;
			byteSum += bytes[index];
			integerSum += integers[index];
			singleQuarterSum += singleQuarter;
			doubleQuarterSum += doubleQuarter;
		}

		Assert.AreEqual((double)byteSum / count, bytes.FastAverage());
		Assert.AreEqual((double)integerSum / count, integers.FastAverage());
		Assert.AreEqual((float)(singleQuarterSum * 0.25d / count), singles.FastAverage());
		Assert.AreEqual(doubleQuarterSum * 0.25d / count, doubles.FastAverage());
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastAverage_RepeatedFraction_ReturnsAverageWithinTolerance(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(singles, 0.1f);
		Array.Fill(doubles, 0.1d);

		Assert.AreEqual(0.1f, singles.FastAverage());
		Assert.AreEqual(0.1d, doubles.FastAverage(), 1e-12);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(3)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastAverage_SignedZero_ReturnsNumericalZero(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(singles, BitConverter.Int32BitsToSingle(int.MinValue));
		Array.Fill(doubles, BitConverter.Int64BitsToDouble(long.MinValue));

		Assert.AreEqual(0f, singles.FastAverage());
		Assert.AreEqual(0d, doubles.FastAverage());

		singles[^1] = 0f;
		doubles[^1] = 0d;

		Assert.AreEqual(0f, singles.FastAverage());
		Assert.AreEqual(0d, doubles.FastAverage());
	}

	[TestMethod]
	public void FastAverage_SingleElement_ReturnsElement()
	{
		byte[] bytes = [255];
		int[] integers = [int.MinValue];
		float[] singles = [-42.25f];
		double[] doubles = [double.MaxValue];

		Assert.AreEqual(255d, bytes.FastAverage());
		Assert.AreEqual((double)int.MinValue, integers.FastAverage());
		Assert.AreEqual(-42.25f, singles.FastAverage());
		Assert.AreEqual(double.MaxValue, doubles.FastAverage());
	}

	[TestMethod]
	[DataRow(2)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastAverage_SingleLimits_DoesNotOverflow(int count)
	{
		var array = new float[count];
		Array.Fill(array, float.MaxValue);

		Assert.AreEqual(float.MaxValue, array.FastAverage());

		Array.Fill(array, float.MinValue);

		Assert.AreEqual(float.MinValue, array.FastAverage());
	}

	[TestMethod]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(79)]
	[DataRow(95)]
	[DataRow(127)]
	[DataRow(129)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(287)]
	[DataRow(319)]
	[DataRow(383)]
	public void FastAverage_SingleNonzeroElementInEveryPosition_ReturnsCorrectAverage(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		for (var index = 0; index < count; index++)
		{
			bytes[index] = 255;
			integers[index] = -42;
			singles[index] = 42.25f;
			doubles[index] = -42.25d;

			Assert.AreEqual(255d / count, bytes.FastAverage());
			Assert.AreEqual(-42d / count, integers.FastAverage());
			Assert.AreEqual((float)(42.25d / count), singles.FastAverage());
			Assert.AreEqual(-42.25d / count, doubles.FastAverage());

			bytes[index] = 0;
			integers[index] = 0;
			singles[index] = 0f;
			doubles[index] = 0d;
		}
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(3)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastAverage_SubnormalValues_ReturnsCorrectAverage(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(singles, float.Epsilon);
		Array.Fill(doubles, double.Epsilon);

		Assert.AreEqual(float.Epsilon, singles.FastAverage());
		Assert.AreEqual(double.Epsilon, doubles.FastAverage());

		Array.Fill(singles, -float.Epsilon);
		Array.Fill(doubles, -double.Epsilon);

		Assert.AreEqual(-float.Epsilon, singles.FastAverage());
		Assert.AreEqual(-double.Epsilon, doubles.FastAverage());
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastAverage_ZeroFilledArrays_ReturnsZero(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		Assert.AreEqual(0d, bytes.FastAverage());
		Assert.AreEqual(0d, integers.FastAverage());
		Assert.AreEqual(0f, singles.FastAverage());
		Assert.AreEqual(0d, doubles.FastAverage());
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
	[DataRow(1)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastCount_AllNaN_ReturnsCorrectCount(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(singles, float.NaN);
		Array.Fill(doubles, double.NaN);

		Assert.AreEqual(count, singles.FastCount(float.NaN));
		Assert.AreEqual(count, doubles.FastCount(double.NaN));

		Assert.AreEqual(0, singles.FastCount(42f));
		Assert.AreEqual(0, doubles.FastCount(42d));

		Assert.AreEqual(0, singles.FastCount(0f));
		Assert.AreEqual(0, doubles.FastCount(0d));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastCount_AllNegativeZero_ReturnsArrayLength(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		var negativeSingleZero =
			BitConverter.Int32BitsToSingle(int.MinValue);

		var negativeDoubleZero =
			BitConverter.Int64BitsToDouble(long.MinValue);

		Array.Fill(singles, negativeSingleZero);
		Array.Fill(doubles, negativeDoubleZero);

		Assert.AreEqual(count, singles.FastCount(0f));
		Assert.AreEqual(count, singles.FastCount(negativeSingleZero));

		Assert.AreEqual(count, doubles.FastCount(0d));
		Assert.AreEqual(count, doubles.FastCount(negativeDoubleZero));
	}

	[TestMethod]
	public void FastCount_AllPossibleByteValues_ReturnsCorrectCount()
	{
		var array = Enumerable.Range(0, 256)
			.Select(static value => (byte)value)
			.ToArray();

		for (var value = 0; value <= byte.MaxValue; value++)
		{
			Assert.AreEqual(1, array.FastCount((byte)value));
		}
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(4)]
	[DataRow(8)]
	[DataRow(16)]
	[DataRow(32)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(65537)]
	[DataRow(1_000_000)]
	public void FastCount_AllValuesMatch_ReturnsArrayLength(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(bytes, byte.MaxValue);
		Array.Fill(integers, int.MinValue);
		Array.Fill(singles, -42.5f);
		Array.Fill(doubles, -42.5);

		Assert.AreEqual(count, bytes.FastCount(byte.MaxValue));
		Assert.AreEqual(count, integers.FastCount(int.MinValue));
		Assert.AreEqual(count, singles.FastCount(-42.5f));
		Assert.AreEqual(count, doubles.FastCount(-42.5));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(8)]
	[DataRow(32)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(8192)]
	[DataRow(8193)]
	public void FastCount_AlternatingValues_ReturnsCorrectCount(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		for (var index = 0; index < count; index++)
		{
			var isMatch = index % 2 == 0;

			bytes[index] = isMatch ? (byte)42 : (byte)10;
			integers[index] = isMatch ? 42 : 10;
			singles[index] = isMatch ? 42.5f : 10f;
			doubles[index] = isMatch ? 42.5 : 10d;
		}

		var expected = (count + 1) / 2;

		Assert.AreEqual(expected, bytes.FastCount((byte)42));
		Assert.AreEqual(expected, integers.FastCount(42));
		Assert.AreEqual(expected, singles.FastCount(42.5f));
		Assert.AreEqual(expected, doubles.FastCount(42.5));

		// Verify the complementary match count.
		Assert.AreEqual(count - expected, bytes.FastCount((byte)10));
		Assert.AreEqual(count - expected, integers.FastCount(10));
		Assert.AreEqual(count - expected, singles.FastCount(10f));
		Assert.AreEqual(count - expected, doubles.FastCount(10d));
	}

	[TestMethod]
	public void FastCount_DecimalDifferentScales_TreatsValuesAsEqual()
	{
		decimal[] array = [1m, 1.0m, 1.00m, 2m, 1.000m];

		Assert.AreEqual(4, array.FastCount(1m));
		Assert.AreEqual(4, array.FastCount(1.0000m));
		Assert.AreEqual(1, array.FastCount(2m));
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastCount_DifferentNaNBitPatterns_TreatsNaNsAsEqual(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		// Create NaNs with different payloads and signs.
		var singleNaN1 = BitConverter.Int32BitsToSingle(0x7FC00001);
		var singleNaN2 = BitConverter.Int32BitsToSingle(0x7FC00002);
		var singleNaN3 = BitConverter.Int32BitsToSingle(
			unchecked((int)0xFFC00003));

		var doubleNaN1 = BitConverter.Int64BitsToDouble(
			0x7FF8000000000001L);

		var doubleNaN2 = BitConverter.Int64BitsToDouble(
			0x7FF8000000000002L);

		var doubleNaN3 = BitConverter.Int64BitsToDouble(
			unchecked((long)0xFFF8000000000003UL));

		Array.Fill(singles, 42f);
		Array.Fill(doubles, 42d);

		singles[0] = singleNaN1;
		singles[count / 2] = singleNaN2;
		singles[^1] = singleNaN3;

		doubles[0] = doubleNaN1;
		doubles[count / 2] = doubleNaN2;
		doubles[^1] = doubleNaN3;

		Assert.AreEqual(3, singles.FastCount(float.NaN));
		Assert.AreEqual(3, singles.FastCount(singleNaN1));
		Assert.AreEqual(3, singles.FastCount(singleNaN2));
		Assert.AreEqual(3, singles.FastCount(singleNaN3));

		Assert.AreEqual(3, doubles.FastCount(double.NaN));
		Assert.AreEqual(3, doubles.FastCount(doubleNaN1));
		Assert.AreEqual(3, doubles.FastCount(doubleNaN2));
		Assert.AreEqual(3, doubles.FastCount(doubleNaN3));
	}

	[TestMethod]
	public void FastCount_DoesNotModifySourceArrays()
	{
		var random = new Random(12345);

		var bytes = new byte[8193];
		random.NextBytes(bytes);

		var integers = Enumerable.Range(0, 8193)
			.Select(_ => random.Next(-100, 101))
			.ToArray();

		var singles = Enumerable.Range(0, 8193)
			.Select(_ => random.Next(-20, 21) * 0.5f)
			.ToArray();

		var doubles = Enumerable.Range(0, 8193)
			.Select(_ => random.Next(-20, 21) * 0.25)
			.ToArray();

		var originalBytes = (byte[])bytes.Clone();
		var originalIntegers = (int[])integers.Clone();
		var originalSingles = (float[])singles.Clone();
		var originalDoubles = (double[])doubles.Clone();

		_ = bytes.FastCount((byte)42);
		_ = integers.FastCount(42);
		_ = singles.FastCount(1.5f);
		_ = doubles.FastCount(1.25);

		CollectionAssert.AreEqual(originalBytes, bytes);
		CollectionAssert.AreEqual(originalIntegers, integers);
		CollectionAssert.AreEqual(originalSingles, singles);
		CollectionAssert.AreEqual(originalDoubles, doubles);
	}

	[TestMethod]
	public void FastCount_DoesNotModifySpecialFloatingPointValues()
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

		// Exercise both the SIMD and NaN fallback paths.
		_ = singles.FastCount(0f);
		_ = singles.FastCount(float.NaN);

		_ = doubles.FastCount(0d);
		_ = doubles.FastCount(double.NaN);

		CollectionAssert.AreEqual(originalSingles, singles.Select(BitConverter.SingleToInt32Bits).ToArray());

		CollectionAssert.AreEqual(originalDoubles, doubles.Select(BitConverter.DoubleToInt64Bits).ToArray());
	}

	[TestMethod]
	public void FastCount_EmptyArray_ReturnsZero()
	{
		byte[] bytes = [];
		int[] integers = [];
		float[] singles = [];
		double[] doubles = [];

		Assert.AreEqual(0, bytes.FastCount((byte)42));
		Assert.AreEqual(0, integers.FastCount(42));
		Assert.AreEqual(0, singles.FastCount(42f));
		Assert.AreEqual(0, doubles.FastCount(42d));
	}

	[TestMethod]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(256)]
	[DataRow(8193)]
	public void FastCount_EveryUnrolledAccumulator_ReturnsCorrectCount(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		const int singleVectorWidth = 8;
		const int doubleVectorWidth = 4;

		for (var accumulator = 0; accumulator < 4; accumulator++)
		{
			Array.Clear(singles);
			Array.Clear(doubles);

			// Populate only the selected independent accumulator.
			for (var index = accumulator * singleVectorWidth;
				index < count;
				index += 4 * singleVectorWidth)
			{
				var end = Math.Min(index + singleVectorWidth, count);

				for (var lane = index; lane < end; lane++)
				{
					singles[lane] = 42f;
				}
			}

			for (var index = accumulator * doubleVectorWidth;
				index < count;
				index += 4 * doubleVectorWidth)
			{
				var end = Math.Min(index + doubleVectorWidth, count);

				for (var lane = index; lane < end; lane++)
				{
					doubles[lane] = 42d;
				}
			}

			var expectedSingles = Enumerable.Count(
				singles, static value => value.Equals(42f));

			var expectedDoubles = Enumerable.Count(
				doubles, static value => value.Equals(42d));

			Assert.AreEqual(expectedSingles, singles.FastCount(42f));
			Assert.AreEqual(expectedDoubles, doubles.FastCount(42d));
		}
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastCount_FloatingPointEquality_RequiresExactMatch(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(singles, 1f);
		Array.Fill(doubles, 1d);

		singles[0] = MathF.BitIncrement(1f);
		singles[^1] = MathF.BitDecrement(1f);

		doubles[0] = Math.BitIncrement(1d);
		doubles[^1] = Math.BitDecrement(1d);

		Assert.AreEqual(count - 2, singles.FastCount(1f));
		Assert.AreEqual(1, singles.FastCount(MathF.BitIncrement(1f)));
		Assert.AreEqual(1, singles.FastCount(MathF.BitDecrement(1f)));

		Assert.AreEqual(count - 2, doubles.FastCount(1d));
		Assert.AreEqual(1, doubles.FastCount(Math.BitIncrement(1d)));
		Assert.AreEqual(1, doubles.FastCount(Math.BitDecrement(1d)));
	}

	[TestMethod]
	public void FastCount_HalfSpecialValues_PreservesEqualitySemantics()
	{
		Half[] array =
		[
			Half.NaN,
		(Half)0,
		(Half)(-0.0f),
		Half.PositiveInfinity,
		Half.NegativeInfinity,
		Half.NaN
		];

		Assert.AreEqual(2, array.FastCount(Half.NaN));
		Assert.AreEqual(2, array.FastCount((Half)0));
		Assert.AreEqual(1, array.FastCount(Half.PositiveInfinity));
		Assert.AreEqual(1, array.FastCount(Half.NegativeInfinity));
	}

	[TestMethod]
	[DataRow(4)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastCount_InfinityValues_ReturnsCorrectCount(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(singles, 42f);
		Array.Fill(doubles, 42d);

		singles[0] = float.PositiveInfinity;
		singles[1] = float.NegativeInfinity;
		singles[^2] = float.PositiveInfinity;
		singles[^1] = float.NegativeInfinity;

		doubles[0] = double.PositiveInfinity;
		doubles[1] = double.NegativeInfinity;
		doubles[^2] = double.PositiveInfinity;
		doubles[^1] = double.NegativeInfinity;

		Assert.AreEqual(2, singles.FastCount(float.PositiveInfinity));
		Assert.AreEqual(2, singles.FastCount(float.NegativeInfinity));

		Assert.AreEqual(2, doubles.FastCount(double.PositiveInfinity));
		Assert.AreEqual(2, doubles.FastCount(double.NegativeInfinity));

		Assert.AreEqual(count - 4, singles.FastCount(42f));
		Assert.AreEqual(count - 4, doubles.FastCount(42d));
	}

	[TestMethod]
	public void FastCount_KnownValues_ReturnsCorrectCount()
	{
		byte[] bytes = [10, 42, 20, 42, 30, 42];
		int[] integers = [-42, 20, -42, 30, -42];
		float[] singles = [1.5f, 2.5f, 1.5f, 3.5f, 1.5f];
		double[] doubles = [1.25, 2.25, 1.25, 3.25, 1.25];

		Assert.AreEqual(3, bytes.FastCount((byte)42));
		Assert.AreEqual(3, integers.FastCount(-42));
		Assert.AreEqual(3, singles.FastCount(1.5f));
		Assert.AreEqual(3, doubles.FastCount(1.25));
	}

	[TestMethod]
	public void FastCount_LargeSingleArray_DoesNotLosePrecision()
	{
		// Exceeds the largest consecutive integer exactly
		// representable by a Single.
		const int count = 16_777_217;

		var array = new float[count];

		Array.Fill(array, 42f);

		Assert.AreEqual(count, array.FastCount(42f));

		array[^1] = 10f;

		Assert.AreEqual(count - 1, array.FastCount(42f));
		Assert.AreEqual(1, array.FastCount(10f));
	}

	[TestMethod]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastCount_NaNNotPresent_ReturnsZero(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(singles, 42f);
		Array.Fill(doubles, 42d);

		Assert.AreEqual(0, singles.FastCount(float.NaN));
		Assert.AreEqual(0, doubles.FastCount(double.NaN));
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastCount_NaNSearchValue_CountsNaNOccurrences(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(singles, 42f);
		Array.Fill(doubles, 42d);

		singles[0] = float.NaN;
		singles[count / 2] = float.NaN;
		singles[^1] = float.NaN;

		doubles[0] = double.NaN;
		doubles[count / 2] = double.NaN;
		doubles[^1] = double.NaN;

		Assert.AreEqual(3, singles.FastCount(float.NaN));
		Assert.AreEqual(3, doubles.FastCount(double.NaN));

		Assert.AreEqual(count - 3, singles.FastCount(42f));
		Assert.AreEqual(count - 3, doubles.FastCount(42d));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(4)]
	[DataRow(8)]
	[DataRow(16)]
	[DataRow(32)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(256)]
	[DataRow(512)]
	[DataRow(2048)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(65537)]
	public void FastCount_NoMatchingValues_ReturnsZero(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(bytes, (byte)10);
		Array.Fill(integers, 10);
		Array.Fill(singles, 10f);
		Array.Fill(doubles, 10d);

		Assert.AreEqual(0, bytes.FastCount((byte)42));
		Assert.AreEqual(0, integers.FastCount(42));
		Assert.AreEqual(0, singles.FastCount(42f));
		Assert.AreEqual(0, doubles.FastCount(42d));
	}

	[TestMethod]
	public void FastCount_NullArray_ThrowsArgumentNullException()
	{
		byte[] bytes = null;
		int[] integers = null;
		float[] singles = null;
		double[] doubles = null;

		Assert.ThrowsExactly<ArgumentNullException>(
			() => bytes.FastCount((byte)42));

		Assert.ThrowsExactly<ArgumentNullException>(
			() => integers.FastCount(42));

		Assert.ThrowsExactly<ArgumentNullException>(
			() => singles.FastCount(42f));

		Assert.ThrowsExactly<ArgumentNullException>(
			() => doubles.FastCount(42d));
	}

	[TestMethod]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastCount_NumericLimits_ReturnsCorrectCount(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(bytes, (byte)42);
		Array.Fill(integers, 42);
		Array.Fill(singles, 42f);
		Array.Fill(doubles, 42d);

		bytes[0] = byte.MinValue;
		bytes[^1] = byte.MaxValue;

		integers[0] = int.MinValue;
		integers[^1] = int.MaxValue;

		singles[0] = float.MinValue;
		singles[^1] = float.MaxValue;

		doubles[0] = double.MinValue;
		doubles[^1] = double.MaxValue;

		Assert.AreEqual(1, bytes.FastCount(byte.MinValue));
		Assert.AreEqual(1, bytes.FastCount(byte.MaxValue));

		Assert.AreEqual(1, integers.FastCount(int.MinValue));
		Assert.AreEqual(1, integers.FastCount(int.MaxValue));

		Assert.AreEqual(1, singles.FastCount(float.MinValue));
		Assert.AreEqual(1, singles.FastCount(float.MaxValue));

		Assert.AreEqual(1, doubles.FastCount(double.MinValue));
		Assert.AreEqual(1, doubles.FastCount(double.MaxValue));
	}

	[TestMethod]
	public void FastCount_OtherNumericTypes_ReturnsCorrectCount()
	{
		sbyte[] signedBytes = [-42, 10, -42];
		short[] shorts = [-42, 10, -42];
		ushort[] unsignedShorts = [42, 10, 42];
		uint[] unsignedIntegers = [42, 10, 42];
		long[] longs = [-42, 10, -42];
		ulong[] unsignedLongs = [42, 10, 42];
		decimal[] decimals = [42.5m, 10m, 42.5m];
		Half[] halves = [(Half)42, (Half)10, (Half)42];

		Assert.AreEqual(2, signedBytes.FastCount((sbyte)-42));
		Assert.AreEqual(2, shorts.FastCount((short)-42));
		Assert.AreEqual(2, unsignedShorts.FastCount((ushort)42));
		Assert.AreEqual(2, unsignedIntegers.FastCount(42u));
		Assert.AreEqual(2, longs.FastCount(-42L));
		Assert.AreEqual(2, unsignedLongs.FastCount(42UL));
		Assert.AreEqual(2, decimals.FastCount(42.5m));
		Assert.AreEqual(2, halves.FastCount((Half)42));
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
	[DataRow(65537)]
	[DataRow(1_000_000)]
	public void FastCount_RandomByteArray_MatchesLinq(int count)
	{
		var array = new byte[count];
		var random = new Random(12345);

		random.NextBytes(array);

		// Ensure at least one matching element.
		array[^1] = 42;

		var expected = Enumerable.Count(
			array, static value => value.Equals((byte)42));

		Assert.AreEqual(expected, array.FastCount((byte)42));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(3)]
	[DataRow(4)]
	[DataRow(5)]
	[DataRow(15)]
	[DataRow(16)]
	[DataRow(17)]
	[DataRow(31)]
	[DataRow(32)]
	[DataRow(33)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(67)]
	[DataRow(68)]
	[DataRow(69)]
	[DataRow(79)]
	[DataRow(80)]
	[DataRow(81)]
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
	[DataRow(65537)]
	[DataRow(1_000_000)]
	public void FastCount_RandomDoubleArray_MatchesLinq(int count)
	{
		var array = new double[count];
		var random = new Random(12345);

		for (var index = 0; index < array.Length; index++)
		{
			array[index] = random.Next(-20, 21) * 0.25;
		}

		array[^1] = -1.25;

		var expected = Enumerable.Count(
			array, static value => value.Equals(-1.25));

		Assert.AreEqual(expected, array.FastCount(-1.25));
	}

	[TestMethod]
	[DataRow(1)]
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
	[DataRow(65537)]
	[DataRow(1_000_000)]
	public void FastCount_RandomInt32Array_MatchesLinq(int count)
	{
		var array = new int[count];
		var random = new Random(12345);

		for (var index = 0; index < array.Length; index++)
		{
			array[index] = random.Next(-100, 101);
		}

		array[^1] = -42;

		var expected = Enumerable.Count(
			array, static value => value.Equals(-42));

		Assert.AreEqual(expected, array.FastCount(-42));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(7)]
	[DataRow(8)]
	[DataRow(9)]
	[DataRow(31)]
	[DataRow(32)]
	[DataRow(33)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(71)]
	[DataRow(72)]
	[DataRow(73)]
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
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
	[DataRow(65537)]
	[DataRow(1_000_000)]
	public void FastCount_RandomSingleArray_MatchesLinq(int count)
	{
		var array = new float[count];
		var random = new Random(12345);

		for (var index = 0; index < array.Length; index++)
		{
			array[index] = random.Next(-20, 21) * 0.5f;
		}

		array[^1] = -1.5f;

		var expected = Enumerable.Count(
			array, static value => value.Equals(-1.5f));

		Assert.AreEqual(expected, array.FastCount(-1.5f));
	}

	[TestMethod]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(72)]
	[DataRow(80)]
	[DataRow(88)]
	[DataRow(95)]
	[DataRow(127)]
	public void FastCount_RemainingCompleteVectors_ReturnsCorrectCount(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		// Determine where the four-way unrolled loop ends.
		var singleStart = count / 32 * 32;
		var doubleStart = count / 16 * 16;

		// Populate only complete vectors following the unrolled loop.
		var singleEnd = count / 8 * 8;
		var doubleEnd = count / 4 * 4;

		for (var index = singleStart; index < singleEnd; index++)
		{
			singles[index] = 42f;
		}

		for (var index = doubleStart; index < doubleEnd; index++)
		{
			doubles[index] = 42d;
		}

		Assert.AreEqual(
			singleEnd - singleStart,
			singles.FastCount(42f));

		Assert.AreEqual(
			doubleEnd - doubleStart,
			doubles.FastCount(42d));
	}

	[TestMethod]
	public void FastCount_RepeatedCalls_ReturnConsistentResults()
	{
		var random = new Random(12345);

		var bytes = new byte[8193];
		random.NextBytes(bytes);

		var integers = Enumerable.Range(0, 8193)
			.Select(_ => random.Next(-100, 101))
			.ToArray();

		var singles = Enumerable.Range(0, 8193)
			.Select(_ => random.Next(-20, 21) * 0.5f)
			.ToArray();

		var doubles = Enumerable.Range(0, 8193)
			.Select(_ => random.Next(-20, 21) * 0.25)
			.ToArray();

		var expectedBytes = Enumerable.Count(
			bytes, static value => value.Equals((byte)42));

		var expectedIntegers = Enumerable.Count(
			integers, static value => value.Equals(42));

		var expectedSingles = Enumerable.Count(
			singles, static value => value.Equals(1.5f));

		var expectedDoubles = Enumerable.Count(
			doubles, static value => value.Equals(1.25));

		for (var iteration = 0; iteration < 10; iteration++)
		{
			Assert.AreEqual(expectedBytes, bytes.FastCount((byte)42));
			Assert.AreEqual(expectedIntegers, integers.FastCount(42));
			Assert.AreEqual(expectedSingles, singles.FastCount(1.5f));
			Assert.AreEqual(expectedDoubles, doubles.FastCount(1.25));
		}
	}

	[TestMethod]
	[DataRow(65)]
	[DataRow(66)]
	[DataRow(67)]
	[DataRow(68)]
	[DataRow(69)]
	[DataRow(70)]
	[DataRow(71)]
	[DataRow(73)]
	[DataRow(129)]
	[DataRow(8193)]
	public void FastCount_ScalarRemainder_FindsMatchingValues(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		var singleRemainder = count % 8;
		var doubleRemainder = count % 4;

		// Place matching values exclusively in the scalar remainder.
		for (var index = count - singleRemainder;
			index < count; index++)
		{
			singles[index] = 42f;
		}

		for (var index = count - doubleRemainder;
			index < count; index++)
		{
			doubles[index] = 42d;
		}

		Assert.AreEqual(singleRemainder, singles.FastCount(42f));
		Assert.AreEqual(doubleRemainder, doubles.FastCount(42d));
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastCount_SignedZero_TreatsBothSignsAsEqual(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		var negativeSingleZero =
			BitConverter.Int32BitsToSingle(int.MinValue);

		var negativeDoubleZero =
			BitConverter.Int64BitsToDouble(long.MinValue);

		Array.Fill(singles, 42f);
		Array.Fill(doubles, 42d);

		singles[0] = 0f;
		singles[^1] = negativeSingleZero;

		doubles[0] = 0d;
		doubles[^1] = negativeDoubleZero;

		Assert.AreEqual(2, singles.FastCount(0f));
		Assert.AreEqual(2, singles.FastCount(negativeSingleZero));

		Assert.AreEqual(2, doubles.FastCount(0d));
		Assert.AreEqual(2, doubles.FastCount(negativeDoubleZero));
	}

	[TestMethod]
	public void FastCount_SingleElement_ReturnsCorrectCount()
	{
		byte[] bytes = [42];
		int[] integers = [42];
		float[] singles = [42f];
		double[] doubles = [42d];

		Assert.AreEqual(1, bytes.FastCount((byte)42));
		Assert.AreEqual(1, integers.FastCount(42));
		Assert.AreEqual(1, singles.FastCount(42f));
		Assert.AreEqual(1, doubles.FastCount(42d));

		Assert.AreEqual(0, bytes.FastCount((byte)99));
		Assert.AreEqual(0, integers.FastCount(99));
		Assert.AreEqual(0, singles.FastCount(99f));
		Assert.AreEqual(0, doubles.FastCount(99d));
	}

	[TestMethod]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
	[DataRow(128)]
	[DataRow(129)]
	public void FastCount_SingleMatchInEveryPosition_ReturnsOne(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		// Independently test every possible element position.
		for (var index = 0; index < count; index++)
		{
			bytes[index] = 42;
			integers[index] = 42;
			singles[index] = 42f;
			doubles[index] = 42d;

			Assert.AreEqual(1, bytes.FastCount((byte)42));
			Assert.AreEqual(1, integers.FastCount(42));
			Assert.AreEqual(1, singles.FastCount(42f));
			Assert.AreEqual(1, doubles.FastCount(42d));

			bytes[index] = 0;
			integers[index] = 0;
			singles[index] = 0f;
			doubles[index] = 0d;
		}
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastCount_SubnormalValues_ReturnsCorrectCount(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		singles[0] = float.Epsilon;
		singles[count / 2] = -float.Epsilon;
		singles[^1] = float.Epsilon;

		doubles[0] = double.Epsilon;
		doubles[count / 2] = -double.Epsilon;
		doubles[^1] = double.Epsilon;

		Assert.AreEqual(2, singles.FastCount(float.Epsilon));
		Assert.AreEqual(1, singles.FastCount(-float.Epsilon));

		Assert.AreEqual(2, doubles.FastCount(double.Epsilon));
		Assert.AreEqual(1, doubles.FastCount(-double.Epsilon));

		Assert.AreEqual(count - 3, singles.FastCount(0f));
		Assert.AreEqual(count - 3, doubles.FastCount(0d));
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(1)]
	[DataRow(10)]
	[DataRow(50)]
	[DataRow(90)]
	[DataRow(99)]
	[DataRow(100)]
	public void FastCount_VaryingMatchFrequencies_ReturnsCorrectCount(
		int matchPercent)
	{
		const int count = 8193;

		var random = new Random(12345);
		var matches = new bool[count];

		var expected = count * matchPercent / 100;

		for (var index = 0; index < expected; index++)
		{
			matches[index] = true;
		}

		// Randomize the matching element positions.
		for (var index = matches.Length - 1; index > 0; index--)
		{
			var other = random.Next(index + 1);

			(matches[index], matches[other]) =
				(matches[other], matches[index]);
		}

		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		for (var index = 0; index < count; index++)
		{
			bytes[index] = matches[index] ? (byte)42 : (byte)10;
			integers[index] = matches[index] ? 42 : 10;
			singles[index] = matches[index] ? 42f : 10f;
			doubles[index] = matches[index] ? 42d : 10d;
		}

		Assert.AreEqual(expected, bytes.FastCount((byte)42));
		Assert.AreEqual(expected, integers.FastCount(42));
		Assert.AreEqual(expected, singles.FastCount(42f));
		Assert.AreEqual(expected, doubles.FastCount(42d));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastCount_ZeroFilledArrays_ReturnsArrayLength(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		Assert.AreEqual(count, bytes.FastCount((byte)0));
		Assert.AreEqual(count, integers.FastCount(0));
		Assert.AreEqual(count, singles.FastCount(0f));
		Assert.AreEqual(count, doubles.FastCount(0d));
	}


	[TestMethod]
	public void FastCountDifferences_AllPossibleByteValues_ReturnsCorrectCount()
	{
		var left = Enumerable.Range(0, 256).Select(static value => (byte)value).ToArray();
		var right = new byte[left.Length];

		for (var value = 0; value <= byte.MaxValue; value++)
		{
			Array.Fill(right, (byte)value);
			Assert.AreEqual(255, left.FastCountDifferences(right));
		}

		Array.Reverse(left);
		Assert.AreEqual(255, left.FastCountDifferences(right));
	}

	[TestMethod]
	[DataRow(32639)]
	[DataRow(32640)]
	[DataRow(32641)]
	[DataRow(32767)]
	[DataRow(32768)]
	[DataRow(32769)]
	[DataRow(65279)]
	[DataRow(65280)]
	[DataRow(65281)]
	[DataRow(97921)]
	[DataRow(1000000)]
	public void FastCountDifferences_ByteAccumulatorBoundaries_DoesNotOverflow(int count)
	{
		var left = new byte[count];
		var right = new byte[count];
		Array.Fill(left, byte.MaxValue);
		Array.Fill(right, byte.MaxValue);

		Assert.AreEqual(0, left.FastCountDifferences(right));

		right[^1] = 0;
		Assert.AreEqual(1, left.FastCountDifferences(right));

		var expected = 0;
		for (var index = 0; index < count; index++)
		{
			right[index] = index % 3 == 0 ? byte.MinValue : byte.MaxValue;
			expected += index % 3 == 0 ? 1 : 0;
		}

		Assert.AreEqual(expected, left.FastCountDifferences(right));
		Assert.AreEqual(expected, right.FastCountDifferences(left));

		Array.Fill(right, byte.MinValue);
		Assert.AreEqual(count, left.FastCountDifferences(right));
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(1)]
	[DataRow(3)]
	[DataRow(4)]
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
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(383)]
	[DataRow(384)]
	[DataRow(385)]
	[DataRow(511)]
	[DataRow(512)]
	[DataRow(513)]
	[DataRow(543)]
	[DataRow(544)]
	[DataRow(545)]
	[DataRow(8191)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(8223)]
	[DataRow(8224)]
	[DataRow(8225)]
	[DataRow(8255)]
	[DataRow(8256)]
	[DataRow(8257)]
	public void FastCountDifferences_DispatchBoundaries_IdenticalAndDifferentArrays_ReturnCorrectCount(int count)
	{
		var bytes = new byte[count];
		var otherBytes = new byte[count];
		Array.Fill(bytes, byte.MaxValue);
		Array.Fill(otherBytes, byte.MaxValue);
		Assert.AreEqual(0, bytes.FastCountDifferences(otherBytes));
		Array.Fill(otherBytes, byte.MinValue);
		Assert.AreEqual(count, bytes.FastCountDifferences(otherBytes));
		Assert.AreEqual(count, otherBytes.FastCountDifferences(bytes));

		var integers = new int[count];
		var otherIntegers = new int[count];
		Array.Fill(integers, int.MaxValue);
		Array.Fill(otherIntegers, int.MaxValue);
		Assert.AreEqual(0, integers.FastCountDifferences(otherIntegers));
		Array.Fill(otherIntegers, int.MinValue);
		Assert.AreEqual(count, integers.FastCountDifferences(otherIntegers));
		Assert.AreEqual(count, otherIntegers.FastCountDifferences(integers));

		var singles = new float[count];
		var otherSingles = new float[count];
		Array.Fill(singles, float.MaxValue);
		Array.Fill(otherSingles, float.MaxValue);
		Assert.AreEqual(0, singles.FastCountDifferences(otherSingles));
		Array.Fill(otherSingles, float.MinValue);
		Assert.AreEqual(count, singles.FastCountDifferences(otherSingles));
		Assert.AreEqual(count, otherSingles.FastCountDifferences(singles));

		var doubles = new double[count];
		var otherDoubles = new double[count];
		Array.Fill(doubles, double.MaxValue);
		Array.Fill(otherDoubles, double.MaxValue);
		Assert.AreEqual(0, doubles.FastCountDifferences(otherDoubles));
		Array.Fill(otherDoubles, double.MinValue);
		Assert.AreEqual(count, doubles.FastCountDifferences(otherDoubles));
		Assert.AreEqual(count, otherDoubles.FastCountDifferences(doubles));
	}

	[TestMethod]
	public void FastCountDifferences_EmptyArrays_ReturnZero()
	{
		byte[] bytes = [];
		int[] integers = [];
		float[] singles = [];
		double[] doubles = [];

		Assert.AreEqual(0, bytes.FastCountDifferences(Array.Empty<byte>()));
		Assert.AreEqual(0, integers.FastCountDifferences(Array.Empty<int>()));
		Assert.AreEqual(0, singles.FastCountDifferences(Array.Empty<float>()));
		Assert.AreEqual(0, doubles.FastCountDifferences(Array.Empty<double>()));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(13)]
	[DataRow(31)]
	[DataRow(32)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(8193)]
	public void FastCountDifferences_FloatingPointSpecialValues_PreserveEqualitySemantics(int count)
	{
		var singleNaN = BitConverter.Int32BitsToSingle(0x7FC00001);
		var doubleNaN = BitConverter.Int64BitsToDouble(0x7FF8000000000001L);
		var negativeSingleNaN = BitConverter.Int32BitsToSingle(unchecked((int)0xFFC00002));
		var negativeDoubleNaN = BitConverter.Int64BitsToDouble(unchecked((long)0xFFF8000000000002UL));
		var negativeSingleZero = BitConverter.Int32BitsToSingle(int.MinValue);
		var negativeDoubleZero = BitConverter.Int64BitsToDouble(long.MinValue);
		float[] singleLeft = [singleNaN, float.NaN, 1f, 0f, negativeSingleZero, float.PositiveInfinity, float.NegativeInfinity, float.PositiveInfinity, float.Epsilon, 1f, 1f, negativeSingleNaN, float.NegativeInfinity];
		float[] singleRight = [negativeSingleNaN, 1f, singleNaN, negativeSingleZero, 0f, float.PositiveInfinity, float.NegativeInfinity, float.NegativeInfinity, 0f, MathF.BitIncrement(1f), MathF.BitDecrement(1f), singleNaN, 1f];
		double[] doubleLeft = [doubleNaN, double.NaN, 1d, 0d, negativeDoubleZero, double.PositiveInfinity, double.NegativeInfinity, double.PositiveInfinity, double.Epsilon, 1d, 1d, negativeDoubleNaN, double.NegativeInfinity];
		double[] doubleRight = [negativeDoubleNaN, 1d, doubleNaN, negativeDoubleZero, 0d, double.PositiveInfinity, double.NegativeInfinity, double.NegativeInfinity, 0d, Math.BitIncrement(1d), Math.BitDecrement(1d), doubleNaN, 1d];
		var singles = new float[count];
		var otherSingles = new float[count];
		var doubles = new double[count];
		var otherDoubles = new double[count];
		var expected = 0;

		for (var index = 0; index < count; index++)
		{
			var pattern = index % singleLeft.Length;
			singles[index] = singleLeft[pattern];
			otherSingles[index] = singleRight[pattern];
			doubles[index] = doubleLeft[pattern];
			otherDoubles[index] = doubleRight[pattern];
			expected += pattern is 1 or 2 or 7 or 8 or 9 or 10 or 12 ? 1 : 0;
		}

		var originalSingles = singles.Select(static value => BitConverter.SingleToInt32Bits(value)).ToArray();
		var originalOtherSingles = otherSingles.Select(static value => BitConverter.SingleToInt32Bits(value)).ToArray();
		var originalDoubles = doubles.Select(static value => BitConverter.DoubleToInt64Bits(value)).ToArray();
		var originalOtherDoubles = otherDoubles.Select(static value => BitConverter.DoubleToInt64Bits(value)).ToArray();

		Assert.AreEqual(expected, singles.FastCountDifferences(otherSingles));
		Assert.AreEqual(expected, otherSingles.FastCountDifferences(singles));
		Assert.AreEqual(expected, doubles.FastCountDifferences(otherDoubles));
		Assert.AreEqual(expected, otherDoubles.FastCountDifferences(doubles));

		CollectionAssert.AreEqual(originalSingles, singles.Select(static value => BitConverter.SingleToInt32Bits(value)).ToArray());
		CollectionAssert.AreEqual(originalOtherSingles, otherSingles.Select(static value => BitConverter.SingleToInt32Bits(value)).ToArray());
		CollectionAssert.AreEqual(originalDoubles, doubles.Select(static value => BitConverter.DoubleToInt64Bits(value)).ToArray());
		CollectionAssert.AreEqual(originalOtherDoubles, otherDoubles.Select(static value => BitConverter.DoubleToInt64Bits(value)).ToArray());
	}

	[TestMethod]
	public void FastCountDifferences_KnownValues_ReturnCorrectCount()
	{
		byte[] bytes = [0, 255, 42, 7];
		byte[] otherBytes = [255, 255, 42, 0];
		int[] integers = [int.MinValue, -42, 0, int.MaxValue];
		int[] otherIntegers = [int.MaxValue, -42, 1, int.MaxValue];
		float[] singles = [1.5f, -2.5f, 0f, 4f];
		float[] otherSingles = [1.5f, 2.5f, 0f, 5f];
		double[] doubles = [1.25d, -2.25d, 0d, 4d];
		double[] otherDoubles = [1.25d, 2.25d, 0d, 5d];

		Assert.AreEqual(2, bytes.FastCountDifferences(otherBytes));
		Assert.AreEqual(2, integers.FastCountDifferences(otherIntegers));
		Assert.AreEqual(2, singles.FastCountDifferences(otherSingles));
		Assert.AreEqual(2, doubles.FastCountDifferences(otherDoubles));
	}

	[TestMethod]
	[DataRow(17, 50)]
	[DataRow(64, 50)]
	[DataRow(129, 50)]
	[DataRow(8193, 0)]
	[DataRow(8193, 10)]
	[DataRow(8193, 50)]
	[DataRow(8193, 100)]
	public void FastCountDifferences_ManagedAllocation_Byte_AllocatesNothing(int count, int differencePercent)
	{
		const int iterations = 32;
		var left = new byte[count];
		var right = new byte[count];
		Array.Fill(left, byte.MaxValue);
		Array.Fill(right, byte.MaxValue);
		var expected = count * differencePercent / 100;
		Array.Fill(right, byte.MinValue, 0, expected);
		var total = 0;

		for (var iteration = 0; iteration < 128; iteration++)
		{
			total += left.FastCountDifferences(right);
		}

		Assert.AreEqual(expected * 128, total);
		total = 0;
		var before = GC.GetAllocatedBytesForCurrentThread();

		for (var iteration = 0; iteration < iterations; iteration++)
		{
			total += left.FastCountDifferences(right);
		}

		var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

		Assert.AreEqual(expected * iterations, total);
		Assert.AreEqual(0L, allocated);
	}

	[TestMethod]
	[DataRow(17, 50)]
	[DataRow(64, 50)]
	[DataRow(129, 50)]
	[DataRow(8193, 0)]
	[DataRow(8193, 10)]
	[DataRow(8193, 50)]
	[DataRow(8193, 100)]
	public void FastCountDifferences_ManagedAllocation_Double_AllocatesNothing(int count, int differencePercent)
	{
		const int iterations = 32;
		var left = new double[count];
		var right = new double[count];
		Array.Fill(left, double.MaxValue);
		Array.Fill(right, double.MaxValue);
		var expected = count * differencePercent / 100;
		Array.Fill(right, double.MinValue, 0, expected);
		var total = 0;

		for (var iteration = 0; iteration < 128; iteration++)
		{
			total += left.FastCountDifferences(right);
		}

		Assert.AreEqual(expected * 128, total);
		total = 0;
		var before = GC.GetAllocatedBytesForCurrentThread();

		for (var iteration = 0; iteration < iterations; iteration++)
		{
			total += left.FastCountDifferences(right);
		}

		var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

		Assert.AreEqual(expected * iterations, total);
		Assert.AreEqual(0L, allocated);
	}

	[TestMethod]
	[DataRow(17, 50)]
	[DataRow(64, 50)]
	[DataRow(129, 50)]
	[DataRow(8193, 0)]
	[DataRow(8193, 10)]
	[DataRow(8193, 50)]
	[DataRow(8193, 100)]
	public void FastCountDifferences_ManagedAllocation_Int32_AllocatesNothing(int count, int differencePercent)
	{
		const int iterations = 32;
		var left = new int[count];
		var right = new int[count];
		Array.Fill(left, int.MaxValue);
		Array.Fill(right, int.MaxValue);
		var expected = count * differencePercent / 100;
		Array.Fill(right, int.MinValue, 0, expected);
		var total = 0;

		for (var iteration = 0; iteration < 128; iteration++)
		{
			total += left.FastCountDifferences(right);
		}

		Assert.AreEqual(expected * 128, total);
		total = 0;
		var before = GC.GetAllocatedBytesForCurrentThread();

		for (var iteration = 0; iteration < iterations; iteration++)
		{
			total += left.FastCountDifferences(right);
		}

		var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

		Assert.AreEqual(expected * iterations, total);
		Assert.AreEqual(0L, allocated);
	}

	[TestMethod]
	[DataRow(17, 50)]
	[DataRow(64, 50)]
	[DataRow(129, 50)]
	[DataRow(8193, 0)]
	[DataRow(8193, 10)]
	[DataRow(8193, 50)]
	[DataRow(8193, 100)]
	public void FastCountDifferences_ManagedAllocation_Single_AllocatesNothing(int count, int differencePercent)
	{
		const int iterations = 32;
		var left = new float[count];
		var right = new float[count];
		Array.Fill(left, float.MaxValue);
		Array.Fill(right, float.MaxValue);
		var expected = count * differencePercent / 100;
		Array.Fill(right, float.MinValue, 0, expected);
		var total = 0;

		for (var iteration = 0; iteration < 128; iteration++)
		{
			total += left.FastCountDifferences(right);
		}

		Assert.AreEqual(expected * 128, total);
		total = 0;
		var before = GC.GetAllocatedBytesForCurrentThread();

		for (var iteration = 0; iteration < iterations; iteration++)
		{
			total += left.FastCountDifferences(right);
		}

		var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

		Assert.AreEqual(expected * iterations, total);
		Assert.AreEqual(0L, allocated);
	}

	[TestMethod]
	public void FastCountDifferences_NullArrays_ThrowArgumentNullException()
	{
		byte[] bytes = null;
		byte[] validBytes = [byte.MaxValue];
		Assert.ThrowsExactly<ArgumentNullException>(() => bytes.FastCountDifferences(validBytes));
		Assert.ThrowsExactly<ArgumentNullException>(() => validBytes.FastCountDifferences(bytes));
		Assert.ThrowsExactly<ArgumentNullException>(() => bytes.FastCountDifferences(bytes));

		int[] integers = null;
		int[] validIntegers = [int.MaxValue];
		Assert.ThrowsExactly<ArgumentNullException>(() => integers.FastCountDifferences(validIntegers));
		Assert.ThrowsExactly<ArgumentNullException>(() => validIntegers.FastCountDifferences(integers));
		Assert.ThrowsExactly<ArgumentNullException>(() => integers.FastCountDifferences(integers));

		float[] singles = null;
		float[] validSingles = [float.MaxValue];
		Assert.ThrowsExactly<ArgumentNullException>(() => singles.FastCountDifferences(validSingles));
		Assert.ThrowsExactly<ArgumentNullException>(() => validSingles.FastCountDifferences(singles));
		Assert.ThrowsExactly<ArgumentNullException>(() => singles.FastCountDifferences(singles));

		double[] doubles = null;
		double[] validDoubles = [double.MaxValue];
		Assert.ThrowsExactly<ArgumentNullException>(() => doubles.FastCountDifferences(validDoubles));
		Assert.ThrowsExactly<ArgumentNullException>(() => validDoubles.FastCountDifferences(doubles));
		Assert.ThrowsExactly<ArgumentNullException>(() => doubles.FastCountDifferences(doubles));
	}

	[TestMethod]
	public void FastCountDifferences_OtherNumericTypes_ReturnCorrectCount()
	{
		short[] shorts = [short.MinValue, 1, short.MaxValue];
		short[] otherShorts = [short.MaxValue, 1, short.MinValue];
		long[] longs = [long.MinValue, 1, long.MaxValue];
		long[] otherLongs = [long.MaxValue, 1, long.MinValue];
		uint[] unsignedIntegers = [uint.MinValue, 1, uint.MaxValue];
		uint[] otherUnsignedIntegers = [uint.MaxValue, 1, uint.MinValue];
		decimal[] decimals = [1.0m, 2m, 3m];
		decimal[] otherDecimals = [1.000m, 2m, 4m];
		Half[] halves = [Half.NaN, Half.Zero, Half.PositiveInfinity, Half.NegativeInfinity];
		Half[] otherHalves = [Half.NaN, -Half.Zero, Half.NegativeInfinity, Half.PositiveInfinity];

		Assert.AreEqual(2, shorts.FastCountDifferences(otherShorts));
		Assert.AreEqual(2, longs.FastCountDifferences(otherLongs));
		Assert.AreEqual(2, unsignedIntegers.FastCountDifferences(otherUnsignedIntegers));
		Assert.AreEqual(1, decimals.FastCountDifferences(otherDecimals));
		Assert.AreEqual(2, halves.FastCountDifferences(otherHalves));

		var largeDecimals = Enumerable.Repeat(1.0m, 8193).ToArray();
		var otherLargeDecimals = Enumerable.Repeat(1.000m, 8193).ToArray();
		otherLargeDecimals[^1] = 2m;
		Assert.AreEqual(1, largeDecimals.FastCountDifferences(otherLargeDecimals));
	}

	[TestMethod]
	[DataRow(64, 0)]
	[DataRow(64, 10)]
	[DataRow(64, 50)]
	[DataRow(64, 100)]
	[DataRow(129, 0)]
	[DataRow(129, 10)]
	[DataRow(129, 50)]
	[DataRow(129, 100)]
	[DataRow(513, 0)]
	[DataRow(513, 10)]
	[DataRow(513, 50)]
	[DataRow(513, 100)]
	[DataRow(8193, 0)]
	[DataRow(8193, 10)]
	[DataRow(8193, 50)]
	[DataRow(8193, 100)]
	[DataRow(1000000, 0)]
	[DataRow(1000000, 10)]
	[DataRow(1000000, 50)]
	[DataRow(1000000, 100)]
	public void FastCountDifferences_RandomArrays_MatchIndependentReferenceAndRemainUnchanged(int count, int differencePercent)
	{
		var random = new Random(12345);
		var bytes = new byte[count];
		var otherBytes = new byte[count];
		var integers = new int[count];
		var otherIntegers = new int[count];
		var singles = new float[count];
		var otherSingles = new float[count];
		var doubles = new double[count];
		var otherDoubles = new double[count];
		var expected = count * differencePercent / 100;
		var positions = Enumerable.Range(0, count).ToArray();

		for (var index = 0; index < count; index++)
		{
			bytes[index] = (byte)random.Next(0, 256);
			integers[index] = random.Next(int.MinValue, int.MaxValue);
			singles[index] = random.Next(-10000, 10001) / 4f;
			doubles[index] = random.Next(-10000, 10001) / 4d;
			otherBytes[index] = bytes[index];
			otherIntegers[index] = integers[index];
			otherSingles[index] = singles[index];
			otherDoubles[index] = doubles[index];
		}

		for (var index = count - 1; index > 0; index--)
		{
			var swap = random.Next(index + 1);
			(positions[index], positions[swap]) = (positions[swap], positions[index]);
		}

		for (var index = 0; index < expected; index++)
		{
			var position = positions[index];
			otherBytes[position] = bytes[position] == byte.MaxValue ? byte.MinValue : (byte)(bytes[position] + 1);
			otherIntegers[position] = integers[position] == int.MaxValue ? int.MinValue : integers[position] + 1;
			otherSingles[position] = MathF.BitIncrement(singles[position]);
			otherDoubles[position] = Math.BitIncrement(doubles[position]);
		}

		var originalBytes = bytes.ToArray();
		var originalOtherBytes = otherBytes.ToArray();
		Assert.AreEqual(expected, Enumerable.Count(Enumerable.Zip(bytes, otherBytes), static pair => !pair.First.Equals(pair.Second)));
		Assert.AreEqual(expected, bytes.FastCountDifferences(otherBytes));
		Assert.AreEqual(expected, otherBytes.FastCountDifferences(bytes));
		CollectionAssert.AreEqual(originalBytes, bytes);
		CollectionAssert.AreEqual(originalOtherBytes, otherBytes);

		var originalIntegers = integers.ToArray();
		var originalOtherIntegers = otherIntegers.ToArray();
		Assert.AreEqual(expected, Enumerable.Count(Enumerable.Zip(integers, otherIntegers), static pair => !pair.First.Equals(pair.Second)));
		Assert.AreEqual(expected, integers.FastCountDifferences(otherIntegers));
		Assert.AreEqual(expected, otherIntegers.FastCountDifferences(integers));
		CollectionAssert.AreEqual(originalIntegers, integers);
		CollectionAssert.AreEqual(originalOtherIntegers, otherIntegers);

		var originalSingles = singles.ToArray();
		var originalOtherSingles = otherSingles.ToArray();
		Assert.AreEqual(expected, Enumerable.Count(Enumerable.Zip(singles, otherSingles), static pair => !pair.First.Equals(pair.Second)));
		Assert.AreEqual(expected, singles.FastCountDifferences(otherSingles));
		Assert.AreEqual(expected, otherSingles.FastCountDifferences(singles));
		CollectionAssert.AreEqual(originalSingles, singles);
		CollectionAssert.AreEqual(originalOtherSingles, otherSingles);

		var originalDoubles = doubles.ToArray();
		var originalOtherDoubles = otherDoubles.ToArray();
		Assert.AreEqual(expected, Enumerable.Count(Enumerable.Zip(doubles, otherDoubles), static pair => !pair.First.Equals(pair.Second)));
		Assert.AreEqual(expected, doubles.FastCountDifferences(otherDoubles));
		Assert.AreEqual(expected, otherDoubles.FastCountDifferences(doubles));
		CollectionAssert.AreEqual(originalDoubles, doubles);
		CollectionAssert.AreEqual(originalOtherDoubles, otherDoubles);
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(1)]
	[DataRow(64)]
	[DataRow(512)]
	[DataRow(8193)]
	public void FastCountDifferences_SameReference_ReturnsZero(int count)
	{
		var bytes = new byte[count];
		Assert.AreEqual(0, bytes.FastCountDifferences(bytes));
		var integers = new int[count];
		Assert.AreEqual(0, integers.FastCountDifferences(integers));
		var singles = new float[count];
		Assert.AreEqual(0, singles.FastCountDifferences(singles));
		var doubles = new double[count];
		Assert.AreEqual(0, doubles.FastCountDifferences(doubles));
		Array.Fill(singles, float.NaN);
		Array.Fill(doubles, double.NaN);
		Assert.AreEqual(0, singles.FastCountDifferences(singles));
		Assert.AreEqual(0, doubles.FastCountDifferences(doubles));
	}

	[TestMethod]
	[DataRow(31)]
	[DataRow(32)]
	[DataRow(33)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(511)]
	[DataRow(512)]
	[DataRow(513)]
	[DataRow(8193)]
	public void FastCountDifferences_SingleDifferenceAtEveryPosition_ReturnsOne(int count)
	{
		var bytes = new byte[count];
		var otherBytes = new byte[count];

		var integers = new int[count];
		var otherIntegers = new int[count];

		var singles = new float[count];
		var otherSingles = new float[count];

		var doubles = new double[count];
		var otherDoubles = new double[count];

		for (var index = 0; index < count; index++)
		{
			otherBytes[index] = byte.MaxValue;
			Assert.AreEqual(1, bytes.FastCountDifferences(otherBytes));
			otherBytes[index] = 0;

			otherIntegers[index] = int.MaxValue;
			Assert.AreEqual(1, integers.FastCountDifferences(otherIntegers));
			otherIntegers[index] = 0;

			otherSingles[index] = float.MaxValue;
			Assert.AreEqual(1, singles.FastCountDifferences(otherSingles));
			otherSingles[index] = 0;

			otherDoubles[index] = double.MaxValue;
			Assert.AreEqual(1, doubles.FastCountDifferences(otherDoubles));
			otherDoubles[index] = 0;
		}
	}

	[TestMethod]
	[DataRow(0, 1)]
	[DataRow(1, 0)]
	[DataRow(1, 2)]
	[DataRow(2, 1)]
	[DataRow(64, 65)]
	[DataRow(8193, 8192)]
	public void FastCountDifferences_UnequalLengths_ThrowArgumentException(int firstCount, int secondCount)
	{
		var bytes = new byte[firstCount];
		var otherBytes = new byte[secondCount];
		Assert.ThrowsExactly<ArgumentNullException>(() => bytes.FastCountDifferences(otherBytes));

		var integers = new int[firstCount];
		var otherIntegers = new int[secondCount];
		Assert.ThrowsExactly<ArgumentNullException>(() => integers.FastCountDifferences(otherIntegers));

		var singles = new float[firstCount];
		var otherSingles = new float[secondCount];
		Assert.ThrowsExactly<ArgumentNullException>(() => singles.FastCountDifferences(otherSingles));

		var doubles = new double[firstCount];
		var otherDoubles = new double[secondCount];
		Assert.ThrowsExactly<ArgumentNullException>(() => doubles.FastCountDifferences(otherDoubles));
	}

	[TestMethod]
	[DataRow(31)]
	[DataRow(32)]
	[DataRow(33)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(32767)]
	[DataRow(32768)]
	[DataRow(32769)]
	[DataRow(33025)]
	[DataRow(65535)]
	[DataRow(65536)]
	[DataRow(65537)]
	[DataRow(98303)]
	[DataRow(98304)]
	[DataRow(98305)]
	[DataRow(1000000)]
	public void FastDotProduct_Byte_AccumulatorBoundaries_ReturnExactResult(int count)
	{
		var left = new byte[count];
		var right = new byte[count];
		Array.Fill(left, byte.MaxValue);
		Array.Fill(right, byte.MaxValue);
		var expected = count * 65025L;

		Assert.AreEqual(expected, left.FastDotProduct(right));

		right[^1] = 1;
		Assert.AreEqual(expected - 64770L, left.FastDotProduct(right));
		Assert.AreEqual(expected - 64770L, right.FastDotProduct(left));
	}

	[TestMethod]
	public void FastDotProduct_Byte_AllPossibleOperandValues_ReturnExactResult()
	{
		var left = new byte[65536];
		var right = new byte[left.Length];

		for (var index = 0; index < left.Length; index++)
		{
			left[index] = (byte)(index / 256);
			right[index] = (byte)(index % 256);
		}

		// Every ordered pair of Byte values occurs once: (0 + ... + 255)^2.
		const long Expected = 32640L * 32640L;
		Assert.AreEqual(Expected, left.FastDotProduct(right));
		Assert.AreEqual(Expected, right.FastDotProduct(left));
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(1)]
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
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(287)]
	[DataRow(288)]
	[DataRow(289)]
	[DataRow(1024)]
	[DataRow(1025)]
	[DataRow(4095)]
	[DataRow(4096)]
	[DataRow(4097)]
	[DataRow(8191)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(8223)]
	[DataRow(8224)]
	[DataRow(8225)]
	[DataRow(8255)]
	[DataRow(8256)]
	[DataRow(8257)]
	public void FastDotProduct_Byte_DispatchBoundaries_ReturnCorrectResult(int count)
	{
		var left = new byte[count];
		var right = new byte[count];
		var expected = 0L;

		for (var index = 0; index < count; index++)
		{
			left[index] = (byte)(((index * 17) + 3) % 256);
			right[index] = (byte)(((index * 29) + 11) % 256);
			expected += (long)left[index] * right[index];
		}

		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(expected, right.FastDotProduct(left));
	}

	[TestMethod]
	public void FastDotProduct_Byte_EmptyArrays_ReturnZero()
	{
		byte[] left = [];
		byte[] right = [];

		Assert.AreEqual(0L, left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(17)]
	[DataRow(64)]
	[DataRow(129)]
	[DataRow(257)]
	[DataRow(8193)]
	[DataRow(32769)]
	public void FastDotProduct_Byte_ManagedAllocation_AllocatesNothing(int count)
	{
		const int Iterations = 32;
		var left = new byte[count];
		var right = new byte[count];
		Array.Fill(left, (byte)2);
		Array.Fill(right, (byte)3);
		var expected = count * 6L;
		var total = 0L;

		for (var iteration = 0; iteration < 128; iteration++)
		{
			total += left.FastDotProduct(right);
		}

		Assert.AreEqual(expected * 128, total);
		total = 0L;
		var before = GC.GetAllocatedBytesForCurrentThread();

		for (var iteration = 0; iteration < Iterations; iteration++)
		{
			total += left.FastDotProduct(right);
		}

		var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

		Assert.AreEqual(expected * Iterations, total);
		Assert.AreEqual(0L, allocated);
	}

	[TestMethod]
	public void FastDotProduct_Byte_NullArrays_ThrowArgumentNullException()
	{
		byte[] missing = null;
		byte[] valid = [3];

		Assert.ThrowsExactly<ArgumentNullException>(() => missing.FastDotProduct(valid));
		Assert.ThrowsExactly<ArgumentNullException>(() => valid.FastDotProduct(missing));
		Assert.ThrowsExactly<ArgumentNullException>(() => missing.FastDotProduct(missing));
	}

	[TestMethod]
	[DataRow(17)]
	[DataRow(65)]
	[DataRow(129)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_Byte_RepeatedAndAliasedInputs_PreserveArrays(int count)
	{
		var left = new byte[count];
		var right = new byte[count];
		var expected = 0L;
		var selfExpected = 0L;

		for (var index = 0; index < count; index++)
		{
			left[index] = (byte)(index % 17);
			right[index] = (byte)(index % 19);
			expected += (long)left[index] * right[index];
			selfExpected += (long)left[index] * left[index];
		}

		var originalLeft = left.ToArray();
		var originalRight = right.ToArray();

		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(selfExpected, left.FastDotProduct(left));
		CollectionAssert.AreEqual(originalLeft, left);
		CollectionAssert.AreEqual(originalRight, right);
	}

	[TestMethod]
	public void FastDotProduct_Byte_SingleElement_ReturnsProduct()
	{
		byte[] left = [3];
		byte[] right = [4];

		Assert.AreEqual(12L, left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(0, 1)]
	[DataRow(1, 0)]
	[DataRow(1, 2)]
	[DataRow(2, 1)]
	[DataRow(64, 65)]
	[DataRow(8193, 8192)]
	public void FastDotProduct_Byte_UnequalLengths_ThrowArgumentException(int firstCount, int secondCount)
	{
		var left = new byte[firstCount];
		var right = new byte[secondCount];

		Assert.ThrowsExactly<ArgumentException>(() => left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastDotProduct_Byte_ZeroFilledArray_ReturnsZero(int count)
	{
		var left = new byte[count];
		var right = new byte[count];
		Array.Fill(right, (byte)2);

		Assert.AreEqual(0L, left.FastDotProduct(right));
		Assert.AreEqual(0L, right.FastDotProduct(left));
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(1)]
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
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(287)]
	[DataRow(288)]
	[DataRow(289)]
	[DataRow(1024)]
	[DataRow(1025)]
	[DataRow(4095)]
	[DataRow(4096)]
	[DataRow(4097)]
	[DataRow(8191)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(8223)]
	[DataRow(8224)]
	[DataRow(8225)]
	[DataRow(8255)]
	[DataRow(8256)]
	[DataRow(8257)]
	public void FastDotProduct_Double_DispatchBoundaries_ReturnCorrectResult(int count)
	{
		var left = new double[count];
		var right = new double[count];
		var expected = 0d;

		for (var index = 0; index < count; index++)
		{
			left[index] = ((index % 17) - 8) * 0.25d;
			right[index] = ((index % 19) - 9) * 0.5d;
			expected += left[index] * right[index];
		}

		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(expected, right.FastDotProduct(left));
	}

	[TestMethod]
	public void FastDotProduct_Double_EmptyArrays_ReturnZero()
	{
		double[] left = [];
		double[] right = [];

		Assert.AreEqual(0d, left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_Double_FiniteOverflow_ProducesInfinity(int count)
	{
		var left = new double[count];
		var right = new double[count];
		left[^1] = double.MaxValue;
		right[^1] = 2d;

		Assert.AreEqual(double.PositiveInfinity, left.FastDotProduct(right));

		right[^1] = -2d;
		Assert.AreEqual(double.NegativeInfinity, left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(17)]
	[DataRow(64)]
	[DataRow(129)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_Double_ManagedAllocation_AllocatesNothing(int count)
	{
		const int Iterations = 32;
		var left = new double[count];
		var right = new double[count];
		Array.Fill(left, 2d);
		Array.Fill(right, 3d);
		var expected = count * 6d;
		var total = 0d;

		for (var iteration = 0; iteration < 128; iteration++)
		{
			total += left.FastDotProduct(right);
		}

		Assert.AreEqual(expected * 128, total);
		total = 0d;
		var before = GC.GetAllocatedBytesForCurrentThread();

		for (var iteration = 0; iteration < Iterations; iteration++)
		{
			total += left.FastDotProduct(right);
		}

		var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

		Assert.AreEqual(expected * Iterations, total);
		Assert.AreEqual(0L, allocated);
	}

	[TestMethod]
	[DataRow(3, false)]
	[DataRow(3, true)]
	[DataRow(64, false)]
	[DataRow(64, true)]
	[DataRow(65, false)]
	[DataRow(65, true)]
	[DataRow(257, false)]
	[DataRow(257, true)]
	[DataRow(8193, false)]
	[DataRow(8193, true)]
	public void FastDotProduct_Double_NonFiniteValues_FollowIeeeArithmetic(int count, bool useLastPosition)
	{
		var left = new double[count];
		var right = new double[count];
		Array.Fill(right, 1d);
		var index = useLastPosition ? count - 1 : 0;
		left[index] = double.NaN;

		Assert.IsTrue(double.IsNaN(left.FastDotProduct(right)));

		left[index] = double.PositiveInfinity;
		Assert.AreEqual(double.PositiveInfinity, left.FastDotProduct(right));

		left[index] = double.NegativeInfinity;
		Assert.AreEqual(double.NegativeInfinity, left.FastDotProduct(right));

		right[index] = 0d;
		Assert.IsTrue(double.IsNaN(left.FastDotProduct(right)));

		right[index] = 1d;
		left[index == 0 ? count - 1 : 0] = double.PositiveInfinity;
		Assert.IsTrue(double.IsNaN(left.FastDotProduct(right)));
	}

	[TestMethod]
	public void FastDotProduct_Double_NullArrays_ThrowArgumentNullException()
	{
		double[] missing = null;
		double[] valid = [-3d];

		Assert.ThrowsExactly<ArgumentNullException>(() => missing.FastDotProduct(valid));
		Assert.ThrowsExactly<ArgumentNullException>(() => valid.FastDotProduct(missing));
		Assert.ThrowsExactly<ArgumentNullException>(() => missing.FastDotProduct(missing));
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(128)]
	[DataRow(256)]
	[DataRow(1025)]
	[DataRow(4096)]
	[DataRow(8193)]
	public void FastDotProduct_Double_RandomFractions_AgreeWithinRoundingTolerance(int count)
	{
		var left = new double[count];
		var right = new double[count];
		var random = new Random(12345);
		var expected = 0d;
		var absoluteProducts = 0d;
		var compensation = 0d;

		for (var index = 0; index < count; index++)
		{
			left[index] = (random.NextDouble() * 2d) - 1d;
			right[index] = (random.NextDouble() * 2d) - 1d;
			var product = left[index] * right[index];
			// Compensated reference accumulation in Double precision.
			var corrected = product - compensation;
			var next = expected + corrected;
			compensation = (next - expected) - corrected;
			expected = next;
			absoluteProducts += Math.Abs(product);
		}

		// Conservative bound that allows sequential accumulation as well as SIMD/FMA.
		const double UnitRoundoff = 1.1102230246251565e-16;
		var errorFactor = (count + 2) * UnitRoundoff;
		var tolerance = 2d * (errorFactor / (1d - errorFactor)) * absoluteProducts;
		var actual = left.FastDotProduct(right);

		Assert.IsTrue(double.IsFinite(actual));
		Assert.AreEqual(expected, actual, tolerance);
	}

	[TestMethod]
	[DataRow(17)]
	[DataRow(65)]
	[DataRow(129)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_Double_RepeatedAndAliasedInputs_PreserveArrays(int count)
	{
		var left = new double[count];
		var right = new double[count];
		var expected = 0d;
		var selfExpected = 0d;

		for (var index = 0; index < count; index++)
		{
			left[index] = ((index % 17) - 8) * 0.25d;
			right[index] = ((index % 19) - 9) * 0.5d;
			expected += left[index] * right[index];
			selfExpected += left[index] * left[index];
		}

		var originalLeft = left.ToArray();
		var originalRight = right.ToArray();

		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(selfExpected, left.FastDotProduct(left));
		CollectionAssert.AreEqual(originalLeft, left);
		CollectionAssert.AreEqual(originalRight, right);
	}

	[TestMethod]
	public void FastDotProduct_Double_SingleElement_ReturnsProduct()
	{
		double[] left = [-3d];
		double[] right = [4d];

		Assert.AreEqual(-12d, left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_Double_SubnormalAndSignedZeroValues_ReturnExpectedResult(int count)
	{
		var left = new double[count];
		var right = new double[count];
		Array.Fill(left, -0d);
		Array.Fill(right, 1d);

		// The sign of a zero result is not part of the public contract.
		Assert.AreEqual(0d, left.FastDotProduct(right));

		left[0] = double.Epsilon;
		Assert.AreEqual(double.Epsilon, left.FastDotProduct(right));

		left[0] = 0d;
		left[^1] = -double.Epsilon;
		Assert.AreEqual(-double.Epsilon, left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(0, 1)]
	[DataRow(1, 0)]
	[DataRow(1, 2)]
	[DataRow(2, 1)]
	[DataRow(64, 65)]
	[DataRow(8193, 8192)]
	public void FastDotProduct_Double_UnequalLengths_ThrowArgumentException(int firstCount, int secondCount)
	{
		var left = new double[firstCount];
		var right = new double[secondCount];

		Assert.ThrowsExactly<ArgumentException>(() => left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastDotProduct_Double_ZeroFilledArray_ReturnsZero(int count)
	{
		var left = new double[count];
		var right = new double[count];
		Array.Fill(right, 2d);

		Assert.AreEqual(0d, left.FastDotProduct(right));
		Assert.AreEqual(0d, right.FastDotProduct(left));
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(128)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_FloatingPoint_ExactCancellation_ReturnsZero(int count)
	{
		var singles = new float[count];
		var otherSingles = new float[count];
		var doubles = new double[count];
		var otherDoubles = new double[count];

		for (var index = 0; index < count - 1; index += 2)
		{
			singles[index] = 1024f;
			singles[index + 1] = -1024f;
			otherSingles[index] = 0.5f;
			otherSingles[index + 1] = 0.5f;
			doubles[index] = 1024d;
			doubles[index + 1] = -1024d;
			otherDoubles[index] = 0.5d;
			otherDoubles[index + 1] = 0.5d;
		}

		Assert.AreEqual(0f, singles.FastDotProduct(otherSingles));
		Assert.AreEqual(0d, doubles.FastDotProduct(otherDoubles));
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(65)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_FloatingPoint_SpecialValues_PreserveInputBits(int count)
	{
		float[] singlePattern = [BitConverter.Int32BitsToSingle(0x7FC00001), BitConverter.Int32BitsToSingle(int.MinValue), float.PositiveInfinity, float.NegativeInfinity, float.Epsilon, 1f];
		double[] doublePattern = [BitConverter.Int64BitsToDouble(0x7FF8000000000001L), BitConverter.Int64BitsToDouble(long.MinValue), double.PositiveInfinity, double.NegativeInfinity, double.Epsilon, 1d];
		var singles = new float[count];
		var otherSingles = new float[count];
		var doubles = new double[count];
		var otherDoubles = new double[count];

		for (var index = 0; index < count; index++)
		{
			singles[index] = singlePattern[index % singlePattern.Length];
			otherSingles[index] = singlePattern[(index + 1) % singlePattern.Length];
			doubles[index] = doublePattern[index % doublePattern.Length];
			otherDoubles[index] = doublePattern[(index + 1) % doublePattern.Length];
		}

		var singleBits = singles.Select(static value => BitConverter.SingleToInt32Bits(value)).ToArray();
		var otherSingleBits = otherSingles.Select(static value => BitConverter.SingleToInt32Bits(value)).ToArray();
		var doubleBits = doubles.Select(static value => BitConverter.DoubleToInt64Bits(value)).ToArray();
		var otherDoubleBits = otherDoubles.Select(static value => BitConverter.DoubleToInt64Bits(value)).ToArray();

		Assert.IsTrue(float.IsNaN(singles.FastDotProduct(otherSingles)));
		Assert.IsTrue(double.IsNaN(doubles.FastDotProduct(otherDoubles)));
		CollectionAssert.AreEqual(singleBits, singles.Select(static value => BitConverter.SingleToInt32Bits(value)).ToArray());
		CollectionAssert.AreEqual(otherSingleBits, otherSingles.Select(static value => BitConverter.SingleToInt32Bits(value)).ToArray());
		CollectionAssert.AreEqual(doubleBits, doubles.Select(static value => BitConverter.DoubleToInt64Bits(value)).ToArray());
		CollectionAssert.AreEqual(otherDoubleBits, otherDoubles.Select(static value => BitConverter.DoubleToInt64Bits(value)).ToArray());
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(1)]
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
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(287)]
	[DataRow(288)]
	[DataRow(289)]
	[DataRow(1024)]
	[DataRow(1025)]
	[DataRow(4095)]
	[DataRow(4096)]
	[DataRow(4097)]
	[DataRow(8191)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(8223)]
	[DataRow(8224)]
	[DataRow(8225)]
	[DataRow(8255)]
	[DataRow(8256)]
	[DataRow(8257)]
	public void FastDotProduct_Int32_DispatchBoundaries_ReturnCorrectResult(int count)
	{
		var left = new int[count];
		var right = new int[count];
		var expected = 0L;

		for (var index = 0; index < count; index++)
		{
			left[index] = ((index % 17) - 8) * 100003;
			right[index] = ((index % 19) - 9) * 200003;
			expected += (long)left[index] * right[index];
		}

		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(expected, right.FastDotProduct(left));
	}

	[TestMethod]
	public void FastDotProduct_Int32_EmptyArrays_ReturnZero()
	{
		int[] left = [];
		int[] right = [];

		Assert.AreEqual(0L, left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(1025)]
	[DataRow(8193)]
	public void FastDotProduct_Int32_ExtremeOperands_MatchExactModuloReference(int count)
	{
		int[] values = [int.MinValue, int.MaxValue, -1, 0, 1, -100003, 200003];
		var left = new int[count];
		var right = new int[count];
		var random = new Random(12345);
		var exact = BigInteger.Zero;

		for (var index = 0; index < count; index++)
		{
			left[index] = values[random.Next(values.Length)];
			right[index] = values[random.Next(values.Length)];
			exact += (BigInteger)left[index] * right[index];
		}

		var modulus = BigInteger.One << 64;
		var wrapped = exact & (modulus - 1);

		if (wrapped > long.MaxValue)
		{
			wrapped -= modulus;
		}

		var expected = (long)wrapped;
		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(expected, right.FastDotProduct(left));
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(17)]
	[DataRow(64)]
	[DataRow(129)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_Int32_ManagedAllocation_AllocatesNothing(int count)
	{
		const int Iterations = 32;
		var left = new int[count];
		var right = new int[count];
		Array.Fill(left, 2);
		Array.Fill(right, 3);
		var expected = count * 6L;
		var total = 0L;

		for (var iteration = 0; iteration < 128; iteration++)
		{
			total += left.FastDotProduct(right);
		}

		Assert.AreEqual(expected * 128, total);
		total = 0L;
		var before = GC.GetAllocatedBytesForCurrentThread();

		for (var iteration = 0; iteration < Iterations; iteration++)
		{
			total += left.FastDotProduct(right);
		}

		var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

		Assert.AreEqual(expected * Iterations, total);
		Assert.AreEqual(0L, allocated);
	}

	[TestMethod]
	public void FastDotProduct_Int32_NullArrays_ThrowArgumentNullException()
	{
		int[] missing = null;
		int[] valid = [-3];

		Assert.ThrowsExactly<ArgumentNullException>(() => missing.FastDotProduct(valid));
		Assert.ThrowsExactly<ArgumentNullException>(() => valid.FastDotProduct(missing));
		Assert.ThrowsExactly<ArgumentNullException>(() => missing.FastDotProduct(missing));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(2)]
	[DataRow(3)]
	[DataRow(4)]
	[DataRow(5)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_Int32_Overflow_WrapsInBothDirections(int count)
	{
		var left = new int[count];
		var right = new int[count];
		Array.Fill(left, int.MinValue);
		Array.Fill(right, int.MinValue);
		var expected = unchecked(count * (1L << 62));

		Assert.AreEqual(expected, left.FastDotProduct(right));

		Array.Fill(right, int.MaxValue);
		expected = unchecked(count * ((long)int.MinValue * int.MaxValue));
		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(expected, right.FastDotProduct(left));
	}

	[TestMethod]
	[DataRow(17)]
	[DataRow(65)]
	[DataRow(129)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_Int32_RepeatedAndAliasedInputs_PreserveArrays(int count)
	{
		var left = new int[count];
		var right = new int[count];
		var expected = 0L;
		var selfExpected = 0L;

		for (var index = 0; index < count; index++)
		{
			left[index] = (index % 17) - 8;
			right[index] = (index % 19) - 9;
			expected += (long)left[index] * right[index];
			selfExpected += (long)left[index] * left[index];
		}

		var originalLeft = left.ToArray();
		var originalRight = right.ToArray();

		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(selfExpected, left.FastDotProduct(left));
		CollectionAssert.AreEqual(originalLeft, left);
		CollectionAssert.AreEqual(originalRight, right);
	}

	[TestMethod]
	public void FastDotProduct_Int32_SingleElement_ReturnsProduct()
	{
		int[] left = [-3];
		int[] right = [4];

		Assert.AreEqual(-12L, left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(0, 1)]
	[DataRow(1, 0)]
	[DataRow(1, 2)]
	[DataRow(2, 1)]
	[DataRow(64, 65)]
	[DataRow(8193, 8192)]
	public void FastDotProduct_Int32_UnequalLengths_ThrowArgumentException(int firstCount, int secondCount)
	{
		var left = new int[firstCount];
		var right = new int[secondCount];

		Assert.ThrowsExactly<ArgumentException>(() => left.FastDotProduct(right));
	}

	[TestMethod]
	public void FastDotProduct_Int32_WidenedMultiplication_ReturnsInt64Result()
	{
		int[] left = [100000, 200000];
		int[] right = [200000, 300000];

		Assert.AreEqual(80000000000L, left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastDotProduct_Int32_ZeroFilledArray_ReturnsZero(int count)
	{
		var left = new int[count];
		var right = new int[count];
		Array.Fill(right, 2);

		Assert.AreEqual(0L, left.FastDotProduct(right));
		Assert.AreEqual(0L, right.FastDotProduct(left));
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(1)]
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
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(287)]
	[DataRow(288)]
	[DataRow(289)]
	[DataRow(1024)]
	[DataRow(1025)]
	[DataRow(4095)]
	[DataRow(4096)]
	[DataRow(4097)]
	[DataRow(8191)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(8223)]
	[DataRow(8224)]
	[DataRow(8225)]
	[DataRow(8255)]
	[DataRow(8256)]
	[DataRow(8257)]
	public void FastDotProduct_Single_DispatchBoundaries_ReturnCorrectResult(int count)
	{
		var left = new float[count];
		var right = new float[count];
		var expected = 0f;

		for (var index = 0; index < count; index++)
		{
			left[index] = ((index % 17) - 8) * 0.25f;
			right[index] = ((index % 19) - 9) * 0.5f;
			expected += left[index] * right[index];
		}

		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(expected, right.FastDotProduct(left));
	}

	[TestMethod]
	public void FastDotProduct_Single_EmptyArrays_ReturnZero()
	{
		float[] left = [];
		float[] right = [];

		Assert.AreEqual(0f, left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_Single_FiniteOverflow_ProducesInfinity(int count)
	{
		var left = new float[count];
		var right = new float[count];
		left[^1] = float.MaxValue;
		right[^1] = 2f;

		Assert.AreEqual(float.PositiveInfinity, left.FastDotProduct(right));

		right[^1] = -2f;
		Assert.AreEqual(float.NegativeInfinity, left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(17)]
	[DataRow(64)]
	[DataRow(129)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_Single_ManagedAllocation_AllocatesNothing(int count)
	{
		const int Iterations = 32;
		var left = new float[count];
		var right = new float[count];
		Array.Fill(left, 2f);
		Array.Fill(right, 3f);
		var expected = count * 6f;
		var total = 0f;

		for (var iteration = 0; iteration < 128; iteration++)
		{
			total += left.FastDotProduct(right);
		}

		Assert.AreEqual(expected * 128, total);
		total = 0f;
		var before = GC.GetAllocatedBytesForCurrentThread();

		for (var iteration = 0; iteration < Iterations; iteration++)
		{
			total += left.FastDotProduct(right);
		}

		var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

		Assert.AreEqual(expected * Iterations, total);
		Assert.AreEqual(0L, allocated);
	}

	[TestMethod]
	[DataRow(3, false)]
	[DataRow(3, true)]
	[DataRow(64, false)]
	[DataRow(64, true)]
	[DataRow(65, false)]
	[DataRow(65, true)]
	[DataRow(257, false)]
	[DataRow(257, true)]
	[DataRow(8193, false)]
	[DataRow(8193, true)]
	public void FastDotProduct_Single_NonFiniteValues_FollowIeeeArithmetic(int count, bool useLastPosition)
	{
		var left = new float[count];
		var right = new float[count];
		Array.Fill(right, 1f);
		var index = useLastPosition ? count - 1 : 0;
		left[index] = float.NaN;

		Assert.IsTrue(float.IsNaN(left.FastDotProduct(right)));

		left[index] = float.PositiveInfinity;
		Assert.AreEqual(float.PositiveInfinity, left.FastDotProduct(right));

		left[index] = float.NegativeInfinity;
		Assert.AreEqual(float.NegativeInfinity, left.FastDotProduct(right));

		right[index] = 0f;
		Assert.IsTrue(float.IsNaN(left.FastDotProduct(right)));

		right[index] = 1f;
		left[index == 0 ? count - 1 : 0] = float.PositiveInfinity;
		Assert.IsTrue(float.IsNaN(left.FastDotProduct(right)));
	}

	[TestMethod]
	public void FastDotProduct_Single_NullArrays_ThrowArgumentNullException()
	{
		float[] missing = null;
		float[] valid = [-3f];

		Assert.ThrowsExactly<ArgumentNullException>(() => missing.FastDotProduct(valid));
		Assert.ThrowsExactly<ArgumentNullException>(() => valid.FastDotProduct(missing));
		Assert.ThrowsExactly<ArgumentNullException>(() => missing.FastDotProduct(missing));
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(128)]
	[DataRow(256)]
	[DataRow(1025)]
	[DataRow(4096)]
	[DataRow(8193)]
	public void FastDotProduct_Single_RandomFractions_AgreeWithinRoundingTolerance(int count)
	{
		var left = new float[count];
		var right = new float[count];
		var random = new Random(12345);
		var expected = 0d;
		var absoluteProducts = 0d;
		var compensation = 0d;

		for (var index = 0; index < count; index++)
		{
			left[index] = (float)((random.NextDouble() * 2d) - 1d);
			right[index] = (float)((random.NextDouble() * 2d) - 1d);
			var product = (double)left[index] * right[index];
			// Compensated reference accumulation in Double precision.
			var corrected = product - compensation;
			var next = expected + corrected;
			compensation = (next - expected) - corrected;
			expected = next;
			absoluteProducts += Math.Abs(product);
		}

		// Conservative bound that allows sequential accumulation as well as SIMD/FMA.
		const double UnitRoundoff = 5.960464477539063e-8;
		var errorFactor = (count + 2) * UnitRoundoff;
		var tolerance = 2d * (errorFactor / (1d - errorFactor)) * absoluteProducts;
		var actual = left.FastDotProduct(right);

		Assert.IsTrue(float.IsFinite(actual));
		Assert.AreEqual(expected, actual, tolerance);
	}

	[TestMethod]
	[DataRow(17)]
	[DataRow(65)]
	[DataRow(129)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_Single_RepeatedAndAliasedInputs_PreserveArrays(int count)
	{
		var left = new float[count];
		var right = new float[count];
		var expected = 0f;
		var selfExpected = 0f;

		for (var index = 0; index < count; index++)
		{
			left[index] = ((index % 17) - 8) * 0.25f;
			right[index] = ((index % 19) - 9) * 0.5f;
			expected += left[index] * right[index];
			selfExpected += left[index] * left[index];
		}

		var originalLeft = left.ToArray();
		var originalRight = right.ToArray();

		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(expected, left.FastDotProduct(right));
		Assert.AreEqual(selfExpected, left.FastDotProduct(left));
		CollectionAssert.AreEqual(originalLeft, left);
		CollectionAssert.AreEqual(originalRight, right);
	}

	[TestMethod]
	public void FastDotProduct_Single_SingleElement_ReturnsProduct()
	{
		float[] left = [-3f];
		float[] right = [4f];

		Assert.AreEqual(-12f, left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastDotProduct_Single_SubnormalAndSignedZeroValues_ReturnExpectedResult(int count)
	{
		var left = new float[count];
		var right = new float[count];
		Array.Fill(left, -0f);
		Array.Fill(right, 1f);

		// The sign of a zero result is not part of the public contract.
		Assert.AreEqual(0f, left.FastDotProduct(right));

		left[0] = float.Epsilon;
		Assert.AreEqual(float.Epsilon, left.FastDotProduct(right));

		left[0] = 0f;
		left[^1] = -float.Epsilon;
		Assert.AreEqual(-float.Epsilon, left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(0, 1)]
	[DataRow(1, 0)]
	[DataRow(1, 2)]
	[DataRow(2, 1)]
	[DataRow(64, 65)]
	[DataRow(8193, 8192)]
	public void FastDotProduct_Single_UnequalLengths_ThrowArgumentException(int firstCount, int secondCount)
	{
		var left = new float[firstCount];
		var right = new float[secondCount];

		Assert.ThrowsExactly<ArgumentException>(() => left.FastDotProduct(right));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastDotProduct_Single_ZeroFilledArray_ReturnsZero(int count)
	{
		var left = new float[count];
		var right = new float[count];
		Array.Fill(right, 2f);

		Assert.AreEqual(0f, left.FastDotProduct(right));
		Assert.AreEqual(0f, right.FastDotProduct(left));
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
	public void FastIndexesOf_AllPossibleByteValues_ReturnsCorrectIndex()
	{
		var array = Enumerable.Range(0, 256).Select(static value => (byte)value).ToArray();

		for (var value = 0; value <= byte.MaxValue; value++)
		{
			int[] expected = [value];
			CollectionAssert.AreEqual(expected, array.FastIndexesOf((byte)value));
		}
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(7)]
	[DataRow(8)]
	[DataRow(9)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(71)]
	[DataRow(72)]
	[DataRow(73)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(65537)]
	public void FastIndexesOf_AllValuesMatch_ReturnsSequentialIndexes(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		Array.Fill(bytes, (byte)42);
		Array.Fill(integers, -42);
		Array.Fill(singles, 42.5f);
		Array.Fill(doubles, -42.5d);

		var expected = Enumerable.Range(0, count).ToArray();

		CollectionAssert.AreEqual(expected, bytes.FastIndexesOf((byte)42));
		CollectionAssert.AreEqual(expected, integers.FastIndexesOf(-42));
		CollectionAssert.AreEqual(expected, singles.FastIndexesOf(42.5f));
		CollectionAssert.AreEqual(expected, doubles.FastIndexesOf(-42.5d));
	}

	[TestMethod]
	[DataRow(65)]
	[DataRow(129)]
	[DataRow(257)]
	[DataRow(8193)]
	public void FastIndexesOf_ContiguousMatchingBlocks_ReturnsCorrectIndexes(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		// Full and empty SIMD masks within the same partially matching array.
		var expected = Enumerable.Range(0, count).Where(static index => index / 32 % 2 == 0).ToArray();

		foreach (var index in expected)
		{
			bytes[index] = 42;
			integers[index] = -42;
			singles[index] = 42.5f;
			doubles[index] = -42.5d;
		}

		CollectionAssert.AreEqual(expected, bytes.FastIndexesOf((byte)42));
		CollectionAssert.AreEqual(expected, integers.FastIndexesOf(-42));
		CollectionAssert.AreEqual(expected, singles.FastIndexesOf(42.5f));
		CollectionAssert.AreEqual(expected, doubles.FastIndexesOf(-42.5d));
	}

	[TestMethod]
	public void FastIndexesOf_DoesNotModifySourceArrays()
	{
		var random = new Random(12345);
		var bytes = new byte[8193];
		random.NextBytes(bytes);
		var integers = Enumerable.Range(0, 8193).Select(_ => random.Next(-100, 101)).ToArray();
		var singles = Enumerable.Range(0, 8193).Select(_ => random.Next(-20, 21) * 0.5f).ToArray();
		var doubles = Enumerable.Range(0, 8193).Select(_ => random.Next(-20, 21) * 0.25d).ToArray();

		singles[0] = float.NaN;
		singles[1] = BitConverter.Int32BitsToSingle(int.MinValue);
		doubles[0] = double.NaN;
		doubles[1] = BitConverter.Int64BitsToDouble(long.MinValue);

		var originalBytes = (byte[])bytes.Clone();
		var originalIntegers = (int[])integers.Clone();
		var originalSingles = singles.Select(BitConverter.SingleToInt32Bits).ToArray();
		var originalDoubles = doubles.Select(BitConverter.DoubleToInt64Bits).ToArray();

		_ = bytes.FastIndexesOf((byte)42);
		_ = integers.FastIndexesOf(-42);
		_ = singles.FastIndexesOf(0f);
		_ = doubles.FastIndexesOf(0d);
		_ = singles.FastIndexesOf(float.NaN);
		_ = doubles.FastIndexesOf(double.NaN);

		CollectionAssert.AreEqual(originalBytes, bytes);
		CollectionAssert.AreEqual(originalIntegers, integers);
		CollectionAssert.AreEqual(originalSingles, singles.Select(BitConverter.SingleToInt32Bits).ToArray());
		CollectionAssert.AreEqual(originalDoubles, doubles.Select(BitConverter.DoubleToInt64Bits).ToArray());
	}

	[TestMethod]
	public void FastIndexesOf_EmptyArray_ReturnsEmptyArray()
	{
		byte[] bytes = [];
		int[] integers = [];
		float[] singles = [];
		double[] doubles = [];

		Assert.IsEmpty(bytes.FastIndexesOf((byte)42));
		Assert.IsEmpty(integers.FastIndexesOf(-42));
		Assert.IsEmpty(singles.FastIndexesOf(42.5f));
		Assert.IsEmpty(doubles.FastIndexesOf(-42.5d));
	}

	[TestMethod]
	[DataRow(8)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastIndexesOf_FloatingPointSpecialValues_PreservesEqualitySemantics(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];
		Array.Fill(singles, 42f);
		Array.Fill(doubles, 42d);

		var negativeSingleZero = BitConverter.Int32BitsToSingle(int.MinValue);
		var negativeDoubleZero = BitConverter.Int64BitsToDouble(long.MinValue);

		singles[0] = 0f;
		singles[1] = negativeSingleZero;
		singles[2] = float.PositiveInfinity;
		singles[3] = float.NegativeInfinity;
		singles[4] = float.Epsilon;
		singles[5] = -float.Epsilon;
		singles[6] = MathF.BitIncrement(42f);
		singles[^1] = float.PositiveInfinity;

		doubles[0] = 0d;
		doubles[1] = negativeDoubleZero;
		doubles[2] = double.PositiveInfinity;
		doubles[3] = double.NegativeInfinity;
		doubles[4] = double.Epsilon;
		doubles[5] = -double.Epsilon;
		doubles[6] = Math.BitIncrement(42d);
		doubles[^1] = double.PositiveInfinity;

		int[] zeros = [0, 1];
		int[] positiveInfinities = [2, count - 1];
		int[] negativeInfinities = [3];
		int[] subnormals = [4];
		int[] negativeSubnormals = [5];
		int[] adjacentValues = [6];

		CollectionAssert.AreEqual(zeros, singles.FastIndexesOf(0f));
		CollectionAssert.AreEqual(zeros, singles.FastIndexesOf(negativeSingleZero));
		CollectionAssert.AreEqual(zeros, doubles.FastIndexesOf(0d));
		CollectionAssert.AreEqual(zeros, doubles.FastIndexesOf(negativeDoubleZero));
		CollectionAssert.AreEqual(positiveInfinities, singles.FastIndexesOf(float.PositiveInfinity));
		CollectionAssert.AreEqual(positiveInfinities, doubles.FastIndexesOf(double.PositiveInfinity));
		CollectionAssert.AreEqual(negativeInfinities, singles.FastIndexesOf(float.NegativeInfinity));
		CollectionAssert.AreEqual(negativeInfinities, doubles.FastIndexesOf(double.NegativeInfinity));
		CollectionAssert.AreEqual(subnormals, singles.FastIndexesOf(float.Epsilon));
		CollectionAssert.AreEqual(subnormals, doubles.FastIndexesOf(double.Epsilon));
		CollectionAssert.AreEqual(negativeSubnormals, singles.FastIndexesOf(-float.Epsilon));
		CollectionAssert.AreEqual(negativeSubnormals, doubles.FastIndexesOf(-double.Epsilon));
		CollectionAssert.AreEqual(adjacentValues, singles.FastIndexesOf(MathF.BitIncrement(42f)));
		CollectionAssert.AreEqual(adjacentValues, doubles.FastIndexesOf(Math.BitIncrement(42d)));
		Assert.IsEmpty(singles.FastIndexesOf(float.NaN));
		Assert.IsEmpty(doubles.FastIndexesOf(double.NaN));
	}

	[TestMethod]
	public void FastIndexesOf_KnownValues_ReturnsAscendingIndexes()
	{
		byte[] bytes = [10, 42, 20, 42, 30, 42];
		int[] integers = [10, -42, 20, -42, 30, -42];
		float[] singles = [10f, 42.5f, 20f, 42.5f, 30f, 42.5f];
		double[] doubles = [10d, -42.5d, 20d, -42.5d, 30d, -42.5d];
		int[] expected = [1, 3, 5];

		CollectionAssert.AreEqual(expected, bytes.FastIndexesOf((byte)42));
		CollectionAssert.AreEqual(expected, integers.FastIndexesOf(-42));
		CollectionAssert.AreEqual(expected, singles.FastIndexesOf(42.5f));
		CollectionAssert.AreEqual(expected, doubles.FastIndexesOf(-42.5d));
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(10)]
	[DataRow(50)]
	[DataRow(100)]
	public void FastIndexesOf_ManagedAllocation_AllocatesOnlyResultArray(int matchPercent)
	{
		const int count = 8193;
		const int iterations = 32;
		var array = new int[count];
		var matchCount = count * matchPercent / 100;

		Array.Fill(array, 42, 0, matchCount);

		// Warm up both allocation paths before measuring the current thread.
		for (var iteration = 0; iteration < 64; iteration++)
		{
			GC.KeepAlive(array.FastIndexesOf(42));
			GC.KeepAlive(new int[matchCount]);
		}

		var before = GC.GetAllocatedBytesForCurrentThread();

		for (var iteration = 0; iteration < iterations; iteration++)
		{
			GC.KeepAlive(array.FastIndexesOf(42));
		}

		var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

		if (matchCount == 0)
		{
			Assert.AreEqual(0L, allocated);
			return;
		}

		// Measure an ordinary result array on this runtime instead of assuming its header size.
		before = GC.GetAllocatedBytesForCurrentThread();

		for (var iteration = 0; iteration < iterations; iteration++)
		{
			GC.KeepAlive(new int[matchCount]);
		}

		var expected = GC.GetAllocatedBytesForCurrentThread() - before;

		Assert.AreEqual(expected, allocated);
	}

	[TestMethod]
	[DataRow(3)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(8193)]
	public void FastIndexesOf_NaNValues_MatchesAllPayloads(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];
		Array.Fill(singles, 42f);
		Array.Fill(doubles, 42d);

		singles[0] = float.NaN;
		singles[count / 2] = BitConverter.Int32BitsToSingle(0x7FC00001);
		singles[^1] = BitConverter.Int32BitsToSingle(unchecked((int)0xFFC00002));
		doubles[0] = double.NaN;
		doubles[count / 2] = BitConverter.Int64BitsToDouble(0x7FF8000000000001L);
		doubles[^1] = BitConverter.Int64BitsToDouble(unchecked((long)0xFFF8000000000002UL));

		int[] expected = [0, count / 2, count - 1];

		CollectionAssert.AreEqual(expected, singles.FastIndexesOf(float.NaN));
		CollectionAssert.AreEqual(expected, singles.FastIndexesOf(singles[^1]));
		CollectionAssert.AreEqual(expected, doubles.FastIndexesOf(double.NaN));
		CollectionAssert.AreEqual(expected, doubles.FastIndexesOf(doubles[^1]));

		var finiteIndexes = Enumerable.Range(0, count).Except(expected).ToArray();
		CollectionAssert.AreEqual(finiteIndexes, singles.FastIndexesOf(42f));
		CollectionAssert.AreEqual(finiteIndexes, doubles.FastIndexesOf(42d));

		Array.Fill(singles, float.NaN);
		Array.Fill(doubles, double.NaN);
		var allIndexes = Enumerable.Range(0, count).ToArray();
		CollectionAssert.AreEqual(allIndexes, singles.FastIndexesOf(float.NaN));
		CollectionAssert.AreEqual(allIndexes, doubles.FastIndexesOf(double.NaN));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(8193)]
	public void FastIndexesOf_NoMatches_ReturnsEmptyArray(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		Assert.IsEmpty(bytes.FastIndexesOf((byte)42));
		Assert.IsEmpty(integers.FastIndexesOf(-42));
		Assert.IsEmpty(singles.FastIndexesOf(42.5f));
		Assert.IsEmpty(doubles.FastIndexesOf(-42.5d));
	}

	[TestMethod]
	public void FastIndexesOf_NullArray_ThrowsArgumentNullException()
	{
		byte[] bytes = null;
		int[] integers = null;
		float[] singles = null;
		double[] doubles = null;

		Assert.ThrowsExactly<ArgumentNullException>(() => bytes.FastIndexesOf((byte)42));
		Assert.ThrowsExactly<ArgumentNullException>(() => integers.FastIndexesOf(-42));
		Assert.ThrowsExactly<ArgumentNullException>(() => singles.FastIndexesOf(42.5f));
		Assert.ThrowsExactly<ArgumentNullException>(() => doubles.FastIndexesOf(-42.5d));
	}

	[TestMethod]
	public void FastIndexesOf_OtherNumericTypes_ReturnsCorrectIndexes()
	{
		sbyte[] signedBytes = [-42, 10, -42];
		short[] shorts = [-42, 10, -42];
		ushort[] unsignedShorts = [42, 10, 42];
		uint[] unsignedIntegers = [42, 10, 42];
		long[] longs = [-42, 10, -42];
		ulong[] unsignedLongs = [42, 10, 42];
		decimal[] decimals = [42m, 10m, 42.00m];
		Half[] halves = [Half.NaN, (Half)10, Half.NaN];
		int[] expected = [0, 2];

		CollectionAssert.AreEqual(expected, signedBytes.FastIndexesOf((sbyte)-42));
		CollectionAssert.AreEqual(expected, shorts.FastIndexesOf((short)-42));
		CollectionAssert.AreEqual(expected, unsignedShorts.FastIndexesOf((ushort)42));
		CollectionAssert.AreEqual(expected, unsignedIntegers.FastIndexesOf(42u));
		CollectionAssert.AreEqual(expected, longs.FastIndexesOf(-42L));
		CollectionAssert.AreEqual(expected, unsignedLongs.FastIndexesOf(42UL));
		CollectionAssert.AreEqual(expected, decimals.FastIndexesOf(42m));
		CollectionAssert.AreEqual(expected, halves.FastIndexesOf(Half.NaN));

		var largeDecimals = new decimal[8193];
		largeDecimals[0] = 42m;
		largeDecimals[^1] = 42.00m;
		int[] largeExpected = [0, 8192];
		CollectionAssert.AreEqual(largeExpected, largeDecimals.FastIndexesOf(42m));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(3)]
	[DataRow(4)]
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
	[DataRow(67)]
	[DataRow(68)]
	[DataRow(69)]
	[DataRow(71)]
	[DataRow(72)]
	[DataRow(73)]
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
	[DataRow(8192)]
	[DataRow(8193)]
	[DataRow(65537)]
	[DataRow(1000000)]
	public void FastIndexesOf_RandomArrays_MatchesIndependentReference(int count)
	{
		var random = new Random(12345);
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];
		var expected = new List<int>();

		for (var index = 0; index < count; index++)
		{
			var isMatch = random.Next(100) < 35;

			if (isMatch)
			{
				expected.Add(index);
			}

			bytes[index] = isMatch ? (byte)42 : (byte)10;
			integers[index] = isMatch ? -42 : int.MinValue;
			singles[index] = isMatch ? 42.5f : -10.25f;
			doubles[index] = isMatch ? -42.5d : 10.25d;
		}

		var expectedIndexes = expected.ToArray();

		CollectionAssert.AreEqual(expectedIndexes, bytes.FastIndexesOf((byte)42));
		CollectionAssert.AreEqual(expectedIndexes, integers.FastIndexesOf(-42));
		CollectionAssert.AreEqual(expectedIndexes, singles.FastIndexesOf(42.5f));
		CollectionAssert.AreEqual(expectedIndexes, doubles.FastIndexesOf(-42.5d));
	}

	[TestMethod]
	public void FastIndexesOf_RepeatedCalls_ReturnIndependentResults()
	{
		int[] array = [42, 0, 42, 0, 42];
		int[] expected = [0, 2, 4];
		var first = array.FastIndexesOf(42);
		var second = array.FastIndexesOf(42);

		Assert.AreNotSame(first, second);
		first[0] = -1;
		CollectionAssert.AreEqual(expected, second);
		CollectionAssert.AreEqual(expected, array.FastIndexesOf(42));

		Array.Fill(array, 42);
		first = array.FastIndexesOf(42);
		second = array.FastIndexesOf(42);
		Assert.AreNotSame(first, second);
		first[0] = -1;
		CollectionAssert.AreEqual(Enumerable.Range(0, array.Length).ToArray(), second);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(71)]
	[DataRow(72)]
	[DataRow(73)]
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	public void FastIndexesOf_SingleMatchInEveryPosition_ReturnsCorrectIndex(int count)
	{
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		for (var index = 0; index < count; index++)
		{
			bytes[index] = (byte)42;
			integers[index] = -42;
			singles[index] = 42.5f;
			doubles[index] = -42.5d;

			int[] expected = [index];
			CollectionAssert.AreEqual(expected, bytes.FastIndexesOf((byte)42));
			CollectionAssert.AreEqual(expected, integers.FastIndexesOf(-42));
			CollectionAssert.AreEqual(expected, singles.FastIndexesOf(42.5f));
			CollectionAssert.AreEqual(expected, doubles.FastIndexesOf(-42.5d));

			bytes[index] = (byte)0;
			integers[index] = 0;
			singles[index] = 0f;
			doubles[index] = 0d;
		}
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(1)]
	[DataRow(10)]
	[DataRow(50)]
	[DataRow(90)]
	[DataRow(99)]
	[DataRow(100)]
	public void FastIndexesOf_VaryingMatchFrequencies_ReturnsExactIndexes(int matchPercent)
	{
		const int count = 8193;
		var random = new Random(12345);
		var positions = Enumerable.Range(0, count).ToArray();
		var matchCount = count * matchPercent / 100;

		for (var index = positions.Length - 1; index > 0; index--)
		{
			var other = random.Next(index + 1);
			(positions[index], positions[other]) = (positions[other], positions[index]);
		}

		var expected = positions.Take(matchCount).OrderBy(static index => index).ToArray();
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		foreach (var index in expected)
		{
			bytes[index] = 42;
			integers[index] = -42;
			singles[index] = 42.5f;
			doubles[index] = -42.5d;
		}

		CollectionAssert.AreEqual(expected, bytes.FastIndexesOf((byte)42));
		CollectionAssert.AreEqual(expected, integers.FastIndexesOf(-42));
		CollectionAssert.AreEqual(expected, singles.FastIndexesOf(42.5f));
		CollectionAssert.AreEqual(expected, doubles.FastIndexesOf(-42.5d));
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
	public void FastReplace_AllPossibleByteValues_ReplacesOnlyMatchingValues()
	{
		var original = new byte[256];

		for (var index = 0; index < original.Length; index++)
		{
			original[index] = (byte)index;
		}

		for (var index = 0; index < original.Length; index++)
		{
			var data = (byte[])original.Clone();
			var replacement = (byte)(byte.MaxValue - index);
			AssertFastReplaceMatchesExpected(data, (byte)index, replacement);
		}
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
	[DataRow(71)]
	[DataRow(72)]
	[DataRow(73)]
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(1023)]
	[DataRow(1024)]
	[DataRow(1025)]
	[DataRow(8191)]
	[DataRow(8192)]
	[DataRow(8193)]
	public void FastReplace_DispatchAndVectorBoundaries_MatchesScalarReplacement(int count)
	{
		AssertFastReplaceDensities<byte>(count, 1, 2, 3);
		AssertFastReplaceDensities<int>(count, -1, 2, int.MinValue);
		AssertFastReplaceDensities<float>(count, -1.25f, 2.5f, float.MaxValue);
		AssertFastReplaceDensities<double>(count, -1.25d, 2.5d, double.MaxValue);
	}

	[TestMethod]
	public void FastReplace_EmptyArray_RemainsEmpty()
	{
		var bytes = Array.Empty<byte>();
		var integers = Array.Empty<int>();
		var singles = Array.Empty<float>();
		var doubles = Array.Empty<double>();

		bytes.FastReplace((byte)1, (byte)2);
		integers.FastReplace(1, 2);
		singles.FastReplace(float.NaN, 1f);
		doubles.FastReplace(1d, double.NaN);

		Assert.HasCount(0, bytes);
		Assert.HasCount(0, integers);
		Assert.HasCount(0, singles);
		Assert.HasCount(0, doubles);
	}

	[TestMethod]
	[DataRow(11)]
	[DataRow(17)]
	[DataRow(32)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(129)]
	[DataRow(1025)]
	[DataRow(8193)]
	public void FastReplace_FloatingPointSpecialValues_PreservesExactBits(int count)
	{
		var singleNaN = BitConverter.Int32BitsToSingle(0x7FC00001);
		var negativeSingleNaN = BitConverter.Int32BitsToSingle(unchecked((int)0xFFC00002));
		var doubleNaN = BitConverter.Int64BitsToDouble(0x7FF8000000000001L);
		var negativeDoubleNaN = BitConverter.Int64BitsToDouble(unchecked((long)0xFFF8000000000002UL));
		var negativeSingleZero = BitConverter.Int32BitsToSingle(int.MinValue);
		var negativeDoubleZero = BitConverter.Int64BitsToDouble(long.MinValue);
		float[] singlePattern = [0f, negativeSingleZero, singleNaN, negativeSingleNaN, float.PositiveInfinity, float.NegativeInfinity, float.Epsilon, -float.Epsilon, 1f, float.BitIncrement(1f), float.MaxValue];
		double[] doublePattern = [0d, negativeDoubleZero, doubleNaN, negativeDoubleNaN, double.PositiveInfinity, double.NegativeInfinity, double.Epsilon, -double.Epsilon, 1d, double.BitIncrement(1d), double.MaxValue];
		var singles = new float[count];
		var doubles = new double[count];

		for (var index = 0; index < count; index++)
		{
			singles[index] = singlePattern[index % singlePattern.Length];
			doubles[index] = doublePattern[index % doublePattern.Length];
		}

		// Compare bit representations to distinguish equal zeros and different NaN payloads.
		AssertFastReplaceBits(singles, 0f, negativeSingleZero, BitConverter.SingleToInt32Bits);
		AssertFastReplaceBits(singles, negativeSingleZero, 0f, BitConverter.SingleToInt32Bits);
		AssertFastReplaceBits(singles, float.NaN, 2f, BitConverter.SingleToInt32Bits);
		AssertFastReplaceBits(singles, singleNaN, negativeSingleNaN, BitConverter.SingleToInt32Bits);
		AssertFastReplaceBits(singles, 1f, singleNaN, BitConverter.SingleToInt32Bits);
		AssertFastReplaceBits(singles, float.PositiveInfinity, float.NegativeInfinity, BitConverter.SingleToInt32Bits);
		AssertFastReplaceBits(singles, float.NegativeInfinity, float.MaxValue, BitConverter.SingleToInt32Bits);
		AssertFastReplaceBits(singles, float.Epsilon, -float.Epsilon, BitConverter.SingleToInt32Bits);

		AssertFastReplaceBits(doubles, 0d, negativeDoubleZero, BitConverter.DoubleToInt64Bits);
		AssertFastReplaceBits(doubles, negativeDoubleZero, 0d, BitConverter.DoubleToInt64Bits);
		AssertFastReplaceBits(doubles, double.NaN, 2d, BitConverter.DoubleToInt64Bits);
		AssertFastReplaceBits(doubles, doubleNaN, negativeDoubleNaN, BitConverter.DoubleToInt64Bits);
		AssertFastReplaceBits(doubles, 1d, doubleNaN, BitConverter.DoubleToInt64Bits);
		AssertFastReplaceBits(doubles, double.PositiveInfinity, double.NegativeInfinity, BitConverter.DoubleToInt64Bits);
		AssertFastReplaceBits(doubles, double.NegativeInfinity, double.MaxValue, BitConverter.DoubleToInt64Bits);
		AssertFastReplaceBits(doubles, double.Epsilon, -double.Epsilon, BitConverter.DoubleToInt64Bits);
	}

	[TestMethod]
	public void FastReplace_KnownValues_ModifiesOriginalArray()
	{
		int[] data = [1, 2, 1, 3, 2];
		var alias = data;
		int[] expected = [10, 2, 10, 3, 2];

		data.FastReplace(1, 10);

		CollectionAssert.AreEqual(expected, alias);
	}

	[TestMethod]
	[DataRow(17)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(129)]
	[DataRow(1025)]
	[DataRow(8193)]
	public void FastReplace_ManagedAllocation_AllocatesNothing(int count)
	{
		AssertFastReplaceAllocatesNothing<byte>(count, 1, 2, 3);
		AssertFastReplaceAllocatesNothing<int>(count, -1, 2, 3);
		AssertFastReplaceAllocatesNothing<float>(count, 1f, 2f, 3f);
		AssertFastReplaceAllocatesNothing<double>(count, 1d, 2d, 3d);
		AssertFastReplaceAllocatesNothing<float>(count, float.NaN, 2f, 3f);
		AssertFastReplaceAllocatesNothing<double>(count, double.NaN, 2d, 3d);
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
	[DataRow(71)]
	[DataRow(72)]
	[DataRow(73)]
	[DataRow(95)]
	[DataRow(96)]
	[DataRow(97)]
	[DataRow(127)]
	[DataRow(128)]
	[DataRow(129)]
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(1023)]
	[DataRow(1024)]
	[DataRow(1025)]
	[DataRow(8191)]
	[DataRow(8192)]
	[DataRow(8193)]
	public void FastReplace_NaNMatchDensities_MatchesScalarReplacement(int count)
	{
		AssertFastReplaceDensities<float>(count, float.NaN, 2f, 1f);
		AssertFastReplaceDensities<double>(count, double.NaN, 2d, 1d);
	}

	[TestMethod]
	public void FastReplace_NullArray_ThrowsArgumentNullException()
	{
		byte[] bytes = null;
		int[] integers = null;
		float[] singles = null;
		double[] doubles = null;
		decimal[] decimals = null;

		Assert.ThrowsExactly<ArgumentNullException>(() => bytes.FastReplace((byte)1, (byte)2));
		Assert.ThrowsExactly<ArgumentNullException>(() => integers.FastReplace(1, 2));
		Assert.ThrowsExactly<ArgumentNullException>(() => singles.FastReplace(1f, 2f));
		Assert.ThrowsExactly<ArgumentNullException>(() => doubles.FastReplace(double.NaN, 2d));
		Assert.ThrowsExactly<ArgumentNullException>(() => decimals.FastReplace(1m, 2m));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(1025)]
	public void FastReplace_OtherNumericTypes_MatchesScalarReplacement(int count)
	{
		AssertFastReplaceDensities<sbyte>(count, sbyte.MinValue, sbyte.MaxValue, 0);
		AssertFastReplaceDensities<short>(count, short.MinValue, short.MaxValue, 0);
		AssertFastReplaceDensities<ushort>(count, 0, ushort.MaxValue, 1);
		AssertFastReplaceDensities<uint>(count, 0, uint.MaxValue, 1);
		AssertFastReplaceDensities<long>(count, long.MinValue, long.MaxValue, 0);
		AssertFastReplaceDensities<ulong>(count, 0, ulong.MaxValue, 1);
		AssertFastReplaceDensities<decimal>(count, decimal.MinValue, decimal.MaxValue, 0m);
		AssertFastReplaceDensities<Half>(count, Half.MinValue, Half.MaxValue, Half.Zero);
		AssertFastReplaceDensities<Half>(count, Half.NaN, Half.One, Half.Zero);
		AssertFastReplaceDensities<Int128>(count, Int128.MinValue, Int128.MaxValue, Int128.Zero);
		AssertFastReplaceDensities<UInt128>(count, UInt128.Zero, UInt128.MaxValue, UInt128.One);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(1025)]
	[DataRow(8193)]
	public void FastReplace_RandomValues_MatchesScalarReplacement(int count)
	{
		var random = new Random(12345);
		var bytes = new byte[count];
		var integers = new int[count];
		var singles = new float[count];
		var doubles = new double[count];

		for (var index = 0; index < count; index++)
		{
			var value = random.Next(0, 8);
			bytes[index] = (byte)value;
			integers[index] = value - 4;
			singles[index] = value * 0.25f;
			doubles[index] = value * 0.25d;
		}

		AssertFastReplaceMatchesExpected(bytes, (byte)3, byte.MaxValue);
		AssertFastReplaceMatchesExpected(integers, -1, int.MaxValue);
		AssertFastReplaceMatchesExpected(singles, 0.75f, float.NaN);
		AssertFastReplaceMatchesExpected(doubles, 0.75d, double.NaN);
	}

	[TestMethod]
	[DataRow(63)]
	[DataRow(64)]
	[DataRow(65)]
	[DataRow(129)]
	public void FastReplace_SingleMatchAtEveryPosition_ReplacesOnlyMatchingElement(int count)
	{
		var singles = new float[count];
		var doubles = new double[count];

		for (var index = 0; index < count; index++)
		{
			singles[index] = 1f;
			doubles[index] = 1d;
			AssertFastReplaceMatchesExpected(singles, 1f, 2f);
			AssertFastReplaceMatchesExpected(doubles, 1d, 2d);

			singles[index] = float.NaN;
			doubles[index] = double.NaN;
			AssertFastReplaceMatchesExpected(singles, float.NaN, 2f);
			AssertFastReplaceMatchesExpected(doubles, double.NaN, 2d);

			singles[index] = 0f;
			doubles[index] = 0d;
		}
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
	[DataRow(16)]
	[DataRow(32)]
	[DataRow(64)]
	[DataRow(128)]
	[DataRow(257)]
	[DataRow(513)]
	public void IsAllZero_AllNonzeroByteValues_ReturnFalse(int count)
	{
		var data = new byte[count];

		for (var index = 0; index < count; index++)
		{
			for (var value = 1; value <= byte.MaxValue; value++)
			{
				data[index] = (byte)value;
				Assert.IsFalse(data.IsAllZero());
			}

			data[index] = 0;
		}

		Assert.IsTrue(data.IsAllZero());
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(2)]
	[DataRow(7)]
	[DataRow(8)]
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
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(511)]
	[DataRow(512)]
	[DataRow(513)]
	[DataRow(1023)]
	[DataRow(1024)]
	[DataRow(1025)]
	[DataRow(4095)]
	[DataRow(4096)]
	[DataRow(4097)]
	[DataRow(8191)]
	[DataRow(8192)]
	[DataRow(8193)]
	public void IsAllZero_DispatchBoundaries_AllZero_ReturnsTrue(int count)
	{
		var data = new byte[count];

		Assert.IsTrue(data.IsAllZero());
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(2)]
	[DataRow(7)]
	[DataRow(8)]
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
	[DataRow(255)]
	[DataRow(256)]
	[DataRow(257)]
	[DataRow(511)]
	[DataRow(512)]
	[DataRow(513)]
	[DataRow(1023)]
	[DataRow(1024)]
	[DataRow(1025)]
	[DataRow(4095)]
	[DataRow(4096)]
	[DataRow(4097)]
	[DataRow(8191)]
	[DataRow(8192)]
	[DataRow(8193)]
	public void IsAllZero_DispatchBoundaries_NonzeroAtEveryPosition_ReturnsFalse(int count)
	{
		var data = new byte[count];

		for (var index = 0; index < count; index++)
		{
			data[index] = (byte)(1 << (index % 8));
			Assert.IsFalse(data.IsAllZero());
			data[index] = 0;
		}

		Assert.IsTrue(data.IsAllZero());
	}

	[TestMethod]
	public void IsAllZero_EmptyArray_ReturnsTrue()
	{
		Assert.IsTrue(Array.Empty<byte>().IsAllZero());
	}

	[TestMethod]
	[DataRow(15)]
	[DataRow(16)]
	[DataRow(32)]
	[DataRow(64)]
	[DataRow(128)]
	[DataRow(256)]
	[DataRow(8193)]
	[DataRow(1000000)]
	public void IsAllZero_InputArray_RemainsUnchanged(int count)
	{
		var data = new byte[count];
		var expected = new byte[count];

		Assert.IsTrue(data.IsAllZero());
		CollectionAssert.AreEqual(expected, data);

		data[count - 1] = byte.MaxValue;
		expected[count - 1] = byte.MaxValue;

		Assert.IsFalse(data.IsAllZero());
		CollectionAssert.AreEqual(expected, data);
	}

	[TestMethod]
	[DataRow(1, -1)]
	[DataRow(1, 0)]
	[DataRow(15, -1)]
	[DataRow(15, 0)]
	[DataRow(15, 1)]
	[DataRow(15, 2)]
	[DataRow(16, -1)]
	[DataRow(16, 0)]
	[DataRow(16, 1)]
	[DataRow(16, 2)]
	[DataRow(32, -1)]
	[DataRow(32, 0)]
	[DataRow(32, 1)]
	[DataRow(32, 2)]
	[DataRow(64, -1)]
	[DataRow(64, 0)]
	[DataRow(64, 1)]
	[DataRow(64, 2)]
	[DataRow(128, -1)]
	[DataRow(128, 0)]
	[DataRow(128, 1)]
	[DataRow(128, 2)]
	[DataRow(256, -1)]
	[DataRow(256, 0)]
	[DataRow(256, 1)]
	[DataRow(256, 2)]
	[DataRow(1025, -1)]
	[DataRow(1025, 0)]
	[DataRow(1025, 1)]
	[DataRow(1025, 2)]
	[DataRow(8193, -1)]
	[DataRow(8193, 0)]
	[DataRow(8193, 1)]
	[DataRow(8193, 2)]
	public void IsAllZero_ManagedAllocation_AllocatesNothing(int count, int position)
	{
		const int iterations = 32;
		var data = new byte[count];

		if (position >= 0)
		{
			var index = position switch
			{
				0 => 0,
				1 => count / 2,
				_ => count - 1,
			};
			data[index] = 1;
		}

		var expected = position == -1;
		var total = 0;

		for (var iteration = 0; iteration < 128; iteration++)
		{
			total += data.IsAllZero() ? 1 : 0;
		}

		Assert.AreEqual(expected ? 128 : 0, total);
		total = 0;
		var before = GC.GetAllocatedBytesForCurrentThread();

		for (var iteration = 0; iteration < iterations; iteration++)
		{
			total += data.IsAllZero() ? 1 : 0;
		}

		var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

		Assert.AreEqual(expected ? iterations : 0, total);
		Assert.AreEqual(0L, allocated);
	}

	[TestMethod]
	public void IsAllZero_NullArray_ThrowsArgumentNullException()
	{
		byte[] data = null;

		Assert.ThrowsExactly<ArgumentNullException>(() => data.IsAllZero());
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(15)]
	[DataRow(16)]
	[DataRow(32)]
	[DataRow(64)]
	[DataRow(128)]
	[DataRow(256)]
	[DataRow(1025)]
	[DataRow(8193)]
	[DataRow(1000000)]
	public void IsAllZero_RandomAndMixedValues_MatchesLinq(int count)
	{
		var random = new Random(12345);
		var data = new byte[count];

		Assert.AreEqual(data.All(static value => value == 0), data.IsAllZero());

		random.NextBytes(data);
		Assert.AreEqual(data.All(static value => value == 0), data.IsAllZero());

		Array.Clear(data);
		data[random.Next(count)] = 1;
		Assert.AreEqual(data.All(static value => value == 0), data.IsAllZero());

		Array.Fill(data, byte.MaxValue);
		Assert.IsFalse(data.IsAllZero());
	}

	[TestMethod]
	public void IsAllZero_SingleElement_AllPossibleValues_ReturnExpected()
	{
		var data = new byte[1];

		for (var value = 0; value <= byte.MaxValue; value++)
		{
			data[0] = (byte)value;
			Assert.AreEqual(value == 0, data.IsAllZero());
		}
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

	private static void AssertFastReplaceAllocatesNothing<T>(int count, T oldValue, T newValue, T nonmatchingValue)
		where T : unmanaged, INumber<T>
	{
		const int iterations = 32;
		var data = new T[count];

		for (var index = 0; index < count; index++)
		{
			data[index] = index % 2 == 0 ? oldValue : nonmatchingValue;
		}

		var original = (T[])data.Clone();

		for (var iteration = 0; iteration < 128; iteration++)
		{
			ArrayExtensions.FastReplace<T>(data, oldValue, newValue);
			ArrayExtensions.FastReplace<T>(data, newValue, oldValue);
		}

		var before = GC.GetAllocatedBytesForCurrentThread();

		for (var iteration = 0; iteration < iterations; iteration++)
		{
			ArrayExtensions.FastReplace<T>(data, oldValue, newValue);
			ArrayExtensions.FastReplace<T>(data, newValue, oldValue);
		}

		var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
		CollectionAssert.AreEqual(original, data);
		Assert.AreEqual(0L, allocated);
	}

	private static void AssertFastReplaceBits<T, TBits>(T[] original, T oldValue, T newValue, Func<T, TBits> getBits)
		where T : unmanaged, INumber<T>
	{
		var actual = (T[])original.Clone();
		var expected = original.Select(value => value.Equals(oldValue) ? newValue : value).Select(getBits).ToArray();

		ArrayExtensions.FastReplace<T>(actual, oldValue, newValue);

		CollectionAssert.AreEqual(expected, actual.Select(getBits).ToArray());
	}

	private static void AssertFastReplaceDensities<T>(int count, T oldValue, T newValue, T nonmatchingValue)
		where T : unmanaged, INumber<T>
	{
		var data = new T[count];

		Array.Fill(data, nonmatchingValue);
		AssertFastReplaceMatchesExpected(data, oldValue, newValue);

		for (var index = 0; index < count; index++)
		{
			data[index] = index % 2 == 0 ? oldValue : nonmatchingValue;
		}

		AssertFastReplaceMatchesExpected(data, oldValue, newValue);

		Array.Fill(data, oldValue);
		AssertFastReplaceMatchesExpected(data, oldValue, newValue);
		AssertFastReplaceMatchesExpected(data, oldValue, oldValue);
	}

	private static void AssertFastReplaceMatchesExpected<T>(T[] data, T oldValue, T newValue)
		where T : unmanaged, INumber<T>
	{
		var expected = data.Select(value => value.Equals(oldValue) ? newValue : value).ToArray();

		ArrayExtensions.FastReplace<T>(data, oldValue, newValue);

		CollectionAssert.AreEqual(expected, data);
	}

	[TestMethod]
	[DataRow(0, 3)]
	[DataRow(1, 3)]
	[DataRow(6, 3)]
	[DataRow(7, 3)]
	[DataRow(7, 1)]
	[DataRow(7, 20)]
	public void FastBatch_PreservesOrderAndPartialBatch(int count, int size)
	{
		var source = Enumerable.Range(0, count).ToArray();
		var batches = source.FastBatch(size).ToArray();
		Assert.AreEqual((count + size - 1) / size, batches.Length);
		CollectionAssert.AreEqual(source, batches.SelectMany(static batch => batch.ToArray()).ToArray());
		for (var index = 0; index < batches.Length; index++)
		{
			Assert.AreEqual(Math.Min(size, count - index * size), batches[index].Length);
		}
	}

	[TestMethod]
	public void FastBatch_ReferencesOriginalArray()
	{
		var source = new[] { 1, 2, 3, 4, 5 };
		var batches = source.FastBatch(2).ToArray();
		for (var index = 0; index < batches.Length; index++)
		{
			Assert.IsTrue(System.Runtime.InteropServices.MemoryMarshal.TryGetArray(batches[index], out var segment));
			Assert.AreSame(source, segment.Array);
			Assert.AreEqual(index * 2, segment.Offset);
		}
		source[2] = 42;
		Assert.AreEqual(42, batches[1].Span[0]);
	}

	[TestMethod]
	public void FastBatch_NullArray_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentNullException>(() => ((int[])null!).FastBatch(2));
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(-1)]
	public void FastBatch_InvalidSize_Throws(int size)
	{
		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new[] { 1 }.FastBatch(size));
	}

	[TestMethod]
	[DataRow(0, 1, 256)]
	[DataRow(1, 2, 256)]
	[DataRow(255, 2, 256)]
	[DataRow(256, 2, 256)]
	[DataRow(257, 2, 256)]
	[DataRow(1024, 1, 1)]
	[DataRow(1024, -1, 1)]
	public void FastTransform_PreservesOrder(int count, int degree, int threshold)
	{
		var source = Enumerable.Range(0, count).ToArray();
		var expected = source.Select(static value => value * 2).ToArray();
		var result = source.FastTransform(static value => value * 2, degree, threshold);
		CollectionAssert.AreEqual(expected, result);
		CollectionAssert.AreEqual(Enumerable.Range(0, count).ToArray(), source);
	}

	[TestMethod]
	public void FastTransform_NullArray_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentNullException>(() => ((int[])null!).FastTransform(static value => value));
	}

	[TestMethod]
	public void FastTransform_NullSelector_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentNullException>(() => new[] { 1 }.FastTransform((Func<int, int>)null!));
	}

	[TestMethod]
	public void FastTransform_InvalidDegree_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new[] { 1 }.FastTransform(static value => value, 0));
	}

	[TestMethod]
	public void FastTransform_InvalidThreshold_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new[] { 1 }.FastTransform(static value => value, parallelThreshold: 0));
	}

	[TestMethod]
	public void FastTransform_SequentialSelectorFailure_Throws()
	{
		_ = Assert.ThrowsExactly<InvalidOperationException>(() => new[] { 1 }.FastTransform((Func<int, int>)(static _ => throw new InvalidOperationException()), 1));
	}

	[TestMethod]
	public void FastTransform_PreCanceled_Throws()
	{
		_ = Assert.ThrowsExactly<OperationCanceledException>(() => new[] { 1 }.FastTransform(static value => value, cancellationToken: new CancellationToken(true)));
	}

	[TestMethod]
	public void FastTransform_ParallelSelectorFailure_ThrowsAggregate()
	{
		var error = Assert.ThrowsExactly<AggregateException>(() => new[] { 1, 2 }.FastTransform((Func<int, int>)(static _ => throw new InvalidOperationException()), 2, 1));
		Assert.IsTrue(error.Flatten().InnerExceptions.All(static exception => exception is InvalidOperationException));
	}

	[TestMethod]
	[Timeout(30000)]
	[DataRow(0, 2)]
	[DataRow(1, 2)]
	[DataRow(64, 1)]
	[DataRow(64, 4)]
	[DataRow(64, -1)]
	public async Task FastTransformAsync_PreservesOrder(int count, int degree)
	{
		var source = Enumerable.Range(0, count).ToArray();
		var result = await source.FastTransformAsync(async (value, token) =>
		{
			await Task.Yield();
			token.ThrowIfCancellationRequested();
			return value * 2;
		}, degree).WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		CollectionAssert.AreEqual(source.Select(static value => value * 2).ToArray(), result);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastTransformAsync_SynchronousValueTask_ReturnsResults()
	{
		var result = await new[] { 1, 2, 3 }.FastTransformAsync(static (value, _) => ValueTask.FromResult(value * 2), 2).WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		CollectionAssert.AreEqual(new[] { 2, 4, 6 }, result);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastTransformAsync_NullArray_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => (((int[])null!).FastTransformAsync(static (value, _) => ValueTask.FromResult(value))).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastTransformAsync_NullSelector_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => (new[] { 1 }.FastTransformAsync((Func<int, CancellationToken, ValueTask<int>>)null!)).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastTransformAsync_InvalidDegree_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => (new[] { 1 }.FastTransformAsync(static (value, _) => ValueTask.FromResult(value), -2)).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastTransformAsync_SelectorFailure_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => (new[] { 1, 2 }.FastTransformAsync(static (_, _) => ValueTask.FromException<int>(new InvalidOperationException()), 2)).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	[DataRow(0, 2)]
	[DataRow(1, 2)]
	[DataRow(64, 1)]
	[DataRow(64, 4)]
	[DataRow(64, -1)]
	public async Task FastProcessorAsync_ProcessesEveryItemOnce(int count, int degree)
	{
		var source = Enumerable.Range(0, count).ToArray();
		var visits = new int[count];
		await source.FastProcessorAsync(async (value, token) =>
		{
			await Task.Yield();
			token.ThrowIfCancellationRequested();
			_ = Interlocked.Increment(ref visits[value]);
		}, degree).WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		CollectionAssert.AreEqual(Enumerable.Repeat(1, count).ToArray(), visits);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastProcessorAsync_NullArray_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => (((int[])null!).FastProcessorAsync(static (_, _) => ValueTask.CompletedTask)).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastProcessorAsync_NullAction_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => (new[] { 1 }.FastProcessorAsync(null!)).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastProcessorAsync_InvalidDegree_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => (new[] { 1 }.FastProcessorAsync(static (_, _) => ValueTask.CompletedTask, 0)).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastProcessorAsync_ActionFailure_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => (new[] { 1, 2 }.FastProcessorAsync(static (_, _) => ValueTask.FromException(new InvalidOperationException()), 2)).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastTransformAsync_ConcurrencyIsBounded()
	{
		var source = Enumerable.Range(0, 16).ToArray();
		var entered = 0;
		var active = 0;
		var exceeded = 0;
		var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		var operation = source.FastTransformAsync(async (value, token) =>
		{
			if (Interlocked.Increment(ref active) > 2)
			{
				_ = Interlocked.Exchange(ref exceeded, 1);
			}
			if (Interlocked.Increment(ref entered) == 2)
			{
				_ = ready.TrySetResult();
			}
			try
			{
				await release.Task.WaitAsync(token).ConfigureAwait(false);
			}
			finally
			{
				_ = Interlocked.Decrement(ref active);
			}
			return value;
		}, 2);
		try
		{
			await ready.Task.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
			Assert.AreEqual(2, Volatile.Read(ref active));
		}
		finally
		{
			_ = release.TrySetResult();
			await operation.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		}
		Assert.AreEqual(0, exceeded);
		Assert.AreEqual(source.Length, entered);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastTransformAsync_CancellationDuringProcessing()
	{
		using var cancellation = new CancellationTokenSource();
		var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		var operation = new[] { 1, 2, 3 }.FastTransformAsync(async (value, token) =>
		{
			_ = started.TrySetResult();
			await Task.Delay(System.Threading.Timeout.InfiniteTimeSpan, token).ConfigureAwait(false);
			return value;
		}, 2, cancellation.Token);
		try
		{
			await started.Task.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		}
		finally
		{
			await cancellation.CancelAsync().ConfigureAwait(false);
		}
		try
		{
			await operation.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
			Assert.Fail("Expected cancellation.");
		}
		catch (OperationCanceledException)
		{
			Assert.IsTrue(operation.IsCanceled);
		}
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastProcessorAsync_ConcurrencyIsBounded()
	{
		var source = Enumerable.Range(0, 16).ToArray();
		var entered = 0;
		var active = 0;
		var exceeded = 0;
		var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		var operation = source.FastProcessorAsync(async (value, token) =>
		{
			if (Interlocked.Increment(ref active) > 2)
			{
				_ = Interlocked.Exchange(ref exceeded, 1);
			}
			if (Interlocked.Increment(ref entered) == 2)
			{
				_ = ready.TrySetResult();
			}
			try
			{
				await release.Task.WaitAsync(token).ConfigureAwait(false);
			}
			finally
			{
				_ = Interlocked.Decrement(ref active);
			}
		}, 2);
		try
		{
			await ready.Task.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
			Assert.AreEqual(2, Volatile.Read(ref active));
		}
		finally
		{
			_ = release.TrySetResult();
			await operation.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		}
		Assert.AreEqual(0, exceeded);
		Assert.AreEqual(source.Length, entered);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastProcessorAsync_CancellationDuringProcessing()
	{
		using var cancellation = new CancellationTokenSource();
		var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		var operation = new[] { 1, 2, 3 }.FastProcessorAsync(async (value, token) =>
		{
			_ = started.TrySetResult();
			await Task.Delay(System.Threading.Timeout.InfiniteTimeSpan, token).ConfigureAwait(false);
		}, 2, cancellation.Token);
		try
		{
			await started.Task.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		}
		finally
		{
			await cancellation.CancelAsync().ConfigureAwait(false);
		}
		try
		{
			await operation.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
			Assert.Fail("Expected cancellation.");
		}
		catch (OperationCanceledException)
		{
			Assert.IsTrue(operation.IsCanceled);
		}
	}

	[TestMethod]
	[DataRow(0, 2)]
	[DataRow(1, 2)]
	[DataRow(64, 1)]
	[DataRow(64, 4)]
	public void FastDistribute_DeliversEveryItemInOrder(int count, int degree)
	{
		var source = Enumerable.Range(0, count).ToArray();
		var first = new List<int>();
		var second = new List<int>();
		source.FastDistribute([first.Add, second.Add], degree);
		CollectionAssert.AreEqual(source, first.ToArray());
		CollectionAssert.AreEqual(source, second.ToArray());
	}

	[TestMethod]
	public void FastDistribute_NullArray_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentNullException>(() => ((int[])null!).FastDistribute([]));
	}

	[TestMethod]
	public void FastDistribute_NullConsumers_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentNullException>(() => new[] { 1 }.FastDistribute(null!));
	}

	[TestMethod]
	public void FastDistribute_NullConsumer_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentNullException>(() => new[] { 1 }.FastDistribute([null!]));
	}

	[TestMethod]
	public void FastDistribute_InvalidDegree_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new[] { 1 }.FastDistribute([], 0));
	}

	[TestMethod]
	public void FastDistribute_PreCanceled_Throws()
	{
		_ = Assert.ThrowsExactly<OperationCanceledException>(() => new[] { 1 }.FastDistribute([], cancellationToken: new CancellationToken(true)));
	}

	[TestMethod]
	public void FastDistribute_ConsumerFailure_Throws()
	{
		_ = Assert.ThrowsExactly<AggregateException>(() => new[] { 1 }.FastDistribute([static _ => throw new InvalidOperationException()], 1));
	}

	[TestMethod]
	public void FastDistribute_NoConsumers_Completes()
	{
		new[] { 1, 2 }.FastDistribute([]);
	}

}
