// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Last Modified On : 12-18-2026
// ***********************************************************************

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Extensions;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Supplemental boundary and SIMD-candidate benchmarks for FastAverage.
/// Does not replace the existing ArrayExtensionsFastAverageBenchmark.
/// </summary>
[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
public class ArrayExtensionsFastAverageBoundaryBenchmark : Benchmark
{
	private byte[] _bytes = default!;
	private double[] _doubles = default!;
	private int[] _integers = default!;
	private float[] _singles = default!;

	[Params(1, 7, 8, 9, 15, 16, 17, 31, 32, 33, 63, 64, 65, 127, 128, 129, 255, 256, 257, 4095, 4096, 4097, 65536, 1048576)]
	public int Count { get; set; }

	[Benchmark]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void ByteEnumerable()
	{
		this.Consume(this._bytes.Average(static value => (long)value));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage")]
	public void ByteSpargine()
	{
		this.Consume(this._bytes.FastAverage());
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void DoubleEnumerable()
	{
		this.Consume(this._doubles.Average());
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage")]
	public void DoubleSpargine()
	{
		this.Consume(this._doubles.FastAverage());
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void Int32Avx2Widen128()
	{
		this.Consume(AverageInt32Avx2Widen128(this._integers));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void Int32Enumerable()
	{
		this.Consume(this._integers.Average());
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage")]
	public void Int32Spargine()
	{
		this.Consume(this._integers.FastAverage());
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void Int32TwoAccumulators()
	{
		this.Consume(AverageInt32TwoAccumulators(this._integers));
	}

	public override void Setup()
	{
		base.Setup();

		var random = new Random(20261218);
		this._bytes = new byte[this.Count];
		this._integers = new int[this.Count];
		this._singles = new float[this.Count];
		this._doubles = new double[this.Count];

		random.NextBytes(this._bytes);

		for (var index = 0; index < this.Count; index++)
		{
			this._integers[index] = (int)random.NextInt64(int.MinValue, int.MaxValue + 1L);

			// Binary-exact values keep this fixture independent of summation order.
			var value = random.Next(-4096, 4097);
			this._singles[index] = value * 0.25f;
			this._doubles[index] = value * 0.25d;
		}

		// Run correctness checks outside the measured methods.
		var expectedByte = this._bytes.Average(static value => (long)value);
		var expectedInt32 = this._integers.Average();
		var expectedSingle = this._singles.Average();
		var expectedDouble = this._doubles.Average();

		AssertEqual(expectedByte, this._bytes.FastAverage(), nameof(this.ByteSpargine));
		AssertEqual(expectedInt32, this._integers.FastAverage(), nameof(this.Int32Spargine));
		AssertEqual(expectedInt32, AverageInt32TwoAccumulators(this._integers), nameof(this.Int32TwoAccumulators));
		AssertEqual(expectedInt32, AverageInt32Avx2Widen128(this._integers), nameof(this.Int32Avx2Widen128));
		AssertEqual(expectedSingle, this._singles.FastAverage(), nameof(this.SingleSpargine));
		AssertEqual(expectedDouble, this._doubles.FastAverage(), nameof(this.DoubleSpargine));
		ValidateEdgeCases(this.Count);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage", Categories.ForComparison)]
	public void SingleEnumerable()
	{
		this.Consume(this._singles.Average());
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastAverage")]
	public void SingleSpargine()
	{
		this.Consume(this._singles.FastAverage());
	}

	private static void AssertArgumentNull(Action action, string scenario)
	{
		try
		{
			action();
		}
		catch (ArgumentNullException)
		{
			return;
		}

		throw new InvalidOperationException($"FastAverage correctness failure ({scenario}): ArgumentNullException was expected.");
	}

	private static void AssertEqual(double expected, double actual, string scenario)
	{
		// Double.Equals treats NaN as equal to NaN and both signed zeros as equal.
		if (!expected.Equals(actual))
		{
			throw new InvalidOperationException($"FastAverage correctness failure ({scenario}): expected {expected:R}, actual {actual:R}.");
		}
	}

	/// <summary>
	/// AVX2-only candidate using four independent 128-bit loads widened to Int64.
	/// Falls back to LINQ when AVX2 is unavailable or the array is small.
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static double AverageInt32Avx2Widen128(int[] array)
	{
		if (array is null || array.Length == 0)
		{
			return array!.FastAverage();
		}

		if (!Avx2.IsSupported || array.Length < 64)
		{
			return array.Average();
		}

		unchecked
		{
			const int width = 4;
			const int unrollWidth = 4 * width;
			var length = array.Length;
			var index = 0;
			ref var first = ref MemoryMarshal.GetArrayDataReference(array);
			var sum0 = Vector256<long>.Zero;
			var sum1 = Vector256<long>.Zero;
			var sum2 = Vector256<long>.Zero;
			var sum3 = Vector256<long>.Zero;

			for (; index <= length - unrollWidth; index += unrollWidth)
			{
				var values0 = Vector128.LoadUnsafe(ref first, (nuint)index);
				var values1 = Vector128.LoadUnsafe(ref first, (nuint)(index + width));
				var values2 = Vector128.LoadUnsafe(ref first, (nuint)(index + (2 * width)));
				var values3 = Vector128.LoadUnsafe(ref first, (nuint)(index + (3 * width)));

				sum0 += Avx2.ConvertToVector256Int64(values0);
				sum1 += Avx2.ConvertToVector256Int64(values1);
				sum2 += Avx2.ConvertToVector256Int64(values2);
				sum3 += Avx2.ConvertToVector256Int64(values3);
			}

			sum0 = sum0 + sum1 + (sum2 + sum3);
			for (; index <= length - width; index += width)
			{
				var values = Vector128.LoadUnsafe(ref first, (nuint)index);
				sum0 += Avx2.ConvertToVector256Int64(values);
			}

			var sum = Vector256.Sum(sum0);
			for (; index < length; index++)
			{
				sum += array[index];
			}

			return (double)sum / length;
		}
	}

	/// <summary>
	/// Replicates the two-accumulator vector approach, with bounded unchecked
	/// indexing to isolate accumulator organization from overflow-check removal.
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static double AverageInt32TwoAccumulators(int[] array)
	{
		if (array is null || array.Length == 0)
		{
			return array!.FastAverage();
		}

		if (!Vector256.IsHardwareAccelerated || array.Length < 64)
		{
			return array.Average();
		}

		unchecked
		{
			const int width = 8;
			var index = 0;
			var length = array.Length;
			ref var first = ref MemoryMarshal.GetArrayDataReference(array);
			var sum0 = Vector256<long>.Zero;
			var sum1 = Vector256<long>.Zero;

			for (; index <= length - (2 * width); index += 2 * width)
			{
				var offset = (nuint)index;
				var nextOffset = (nuint)(index + width);
				var values0 = Vector256.LoadUnsafe(ref first, offset);
				var values1 = Vector256.LoadUnsafe(ref first, nextOffset);
				var (lower0, upper0) = Vector256.Widen(values0);
				var (lower1, upper1) = Vector256.Widen(values1);
				sum0 += lower0 + upper0;
				sum1 += lower1 + upper1;
			}

			sum0 += sum1;
			for (; index <= length - width; index += width)
			{
				var values = Vector256.LoadUnsafe(ref first, (nuint)index);
				var (lower, upper) = Vector256.Widen(values);
				sum0 += lower + upper;
			}

			var sum = Vector256.Sum(sum0);
			for (; index < length; index++)
			{
				sum += array[index];
			}

			return (double)sum / length;
		}
	}

	private static void ValidateEdgeCases(int length)
	{
		var bytes = new byte[length];
		Array.Fill(bytes, byte.MaxValue);
		AssertEqual(byte.MaxValue, bytes.FastAverage(), "Byte.MaxValue");
		AssertEqual((long)byte.MaxValue * length, bytes.FastSum(), "Byte.FastSum");
		AssertEqual(0, Array.Empty<byte>().FastSum(), "Empty Byte.FastSum");

		var integers = new int[length];
		Array.Fill(integers, int.MaxValue);
		AssertEqual(int.MaxValue, integers.FastAverage(), "Int32.MaxValue");
		AssertEqual(int.MaxValue, AverageInt32TwoAccumulators(integers), "Int32.MaxValue two accumulators");
		AssertEqual(int.MaxValue, AverageInt32Avx2Widen128(integers), "Int32.MaxValue AVX2");
		Array.Fill(integers, int.MinValue);
		AssertEqual(int.MinValue, integers.FastAverage(), "Int32.MinValue");
		AssertEqual(int.MinValue, AverageInt32TwoAccumulators(integers), "Int32.MinValue two accumulators");
		AssertEqual(int.MinValue, AverageInt32Avx2Widen128(integers), "Int32.MinValue AVX2");
		for (var index = 0; index < length; index++)
		{
			integers[index] = index % 2 == 0 ? int.MinValue : int.MaxValue;
		}

		var expected = integers.Average();
		AssertEqual(expected, integers.FastAverage(), "Mixed Int32 extremes");
		AssertEqual(expected, AverageInt32TwoAccumulators(integers), "Mixed Int32 extremes two accumulators");
		AssertEqual(expected, AverageInt32Avx2Widen128(integers), "Mixed Int32 extremes AVX2");

		var singles = new float[length];
		Array.Fill(singles, float.MaxValue);
		AssertEqual(float.MaxValue, singles.FastAverage(), "Single.MaxValue");
		Array.Fill(singles, float.MinValue);
		AssertEqual(float.MinValue, singles.FastAverage(), "Single.MinValue");
		Array.Fill(singles, float.Epsilon);
		AssertEqual(float.Epsilon, singles.FastAverage(), "Single subnormal");
		AssertEqual(float.NaN, new[] { float.NaN, 1f }.FastAverage(), "Single NaN");
		AssertEqual(float.PositiveInfinity, new[] { float.PositiveInfinity, 1f }.FastAverage(), "Single positive infinity");
		AssertEqual(float.NegativeInfinity, new[] { float.NegativeInfinity, 1f }.FastAverage(), "Single negative infinity");
		AssertEqual(float.NaN, new[] { float.PositiveInfinity, float.NegativeInfinity }.FastAverage(), "Single mixed infinities");

		var doubles = new double[length];
		Array.Fill(doubles, double.MaxValue);
		AssertEqual(double.MaxValue, doubles.FastAverage(), "Double.MaxValue");
		Array.Fill(doubles, double.MinValue);
		AssertEqual(double.MinValue, doubles.FastAverage(), "Double.MinValue");
		Array.Fill(doubles, double.Epsilon);
		AssertEqual(double.Epsilon, doubles.FastAverage(), "Double subnormal");
		AssertEqual(double.NaN, new[] { double.NaN, 1d }.FastAverage(), "Double NaN");
		AssertEqual(double.PositiveInfinity, new[] { double.PositiveInfinity, 1d }.FastAverage(), "Double positive infinity");
		AssertEqual(double.NegativeInfinity, new[] { double.NegativeInfinity, 1d }.FastAverage(), "Double negative infinity");
		AssertEqual(double.NaN, new[] { double.PositiveInfinity, double.NegativeInfinity }.FastAverage(), "Double mixed infinities");

		// Check contract for both empty and null input without affecting timings.
		AssertArgumentNull(() => { _ = Array.Empty<byte>().FastAverage(); }, "Empty Byte");
		AssertArgumentNull(() => { _ = Array.Empty<int>().FastAverage(); }, "Empty Int32");
		AssertArgumentNull(() => { _ = Array.Empty<float>().FastAverage(); }, "Empty Single");
		AssertArgumentNull(() => { _ = Array.Empty<double>().FastAverage(); }, "Empty Double");
		AssertArgumentNull(() => { _ = ((byte[])null!).FastAverage(); }, "Null Byte");
		AssertArgumentNull(() => { _ = ((int[])null!).FastAverage(); }, "Null Int32");
		AssertArgumentNull(() => { _ = ((float[])null!).FastAverage(); }, "Null Single");
		AssertArgumentNull(() => { _ = ((double[])null!).FastAverage(); }, "Null Double");
		AssertArgumentNull(() => { _ = ((byte[])null!).FastSum(); }, "Null Byte.FastSum");
	}
}
