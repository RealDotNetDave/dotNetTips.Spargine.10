// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Last Modified On : 12-19-2026
// ***********************************************************************

using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Compares the public FastCount path, MemoryExtensions.Count, and experimental
/// vector counters. The same shuffled half-match pattern is used by all types.
/// </summary>
/// <remarks>
/// Run separately from the original match-percentage suite. The AVX2 candidates
/// fall back to the span implementation without AVX2 or below one complete vector.
/// The float and double candidates lower the SIMD entry point to one vector.
/// The original public threshold stays at 64. Only setup validates the candidates.
/// </remarks>
[BenchmarkCategory(Categories.Collections, Categories.Array, Categories.ValueType, "FastCountCandidates")]
[MemoryDiagnoser]
public class ArrayExtensionsFastCountCandidateBenchmark : Benchmark
{
	private readonly byte _byteTarget = 42;
	private readonly int _intTarget = 42;
	private readonly float _singleTarget = 42f;
	private readonly double _doubleTarget = 42d;
	private byte[] _bytes = default!;
	private int[] _integers = default!;
	private float[] _singles = default!;
	private double[] _doubles = default!;

	[Params(1, 7, 8, 9, 15, 16, 17, 31, 32, 33, 63, 64, 65, 95, 96, 97,
		128, 512, 1023, 1024, 1025, 8192, 32768, 65536, 1048576)]
	public int Count { get; set; }

	public override void Setup()
	{
		base.Setup();

		var random = new Random(12345);
		var expected = this.Count / 2;
		this._bytes = new byte[this.Count];
		this._integers = new int[this.Count];
		this._singles = new float[this.Count];
		this._doubles = new double[this.Count];

		for (var index = 0; index < this.Count; index++)
		{
			var value = random.Next(1, 255);
			if (value == this._byteTarget)
			{
				value = 43;
			}

			this._bytes[index] = index < expected ? this._byteTarget : (byte)value;
		}

		for (var index = this.Count - 1; index > 0; index--)
		{
			var other = random.Next(index + 1);
			(this._bytes[index], this._bytes[other]) = (this._bytes[other], this._bytes[index]);
		}

		for (var index = 0; index < this.Count; index++)
		{
			this._integers[index] = this._bytes[index];
			this._singles[index] = this._bytes[index];
			this._doubles[index] = this._bytes[index];
		}

		ValidateFixture(this._bytes, this._byteTarget, expected, CountBytePeriodic(this._bytes, this._byteTarget));
		ValidateFixture(this._integers, this._intTarget, expected, CountMasks<int, int>(this._integers, this._intTarget));
		ValidateFixture(this._singles, this._singleTarget, expected, CountMasks<float, int>(this._singles, this._singleTarget));
		ValidateFixture(this._doubles, this._doubleTarget, expected, CountMasks<double, long>(this._doubles, this._doubleTarget));
		ValidateCandidateBoundaries();
	}

	[Benchmark]
	public void ByteSpargine()
	{
		this.Consume(this._bytes.FastCount(this._byteTarget));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void ByteMemoryExtensions()
	{
		this.Consume(System.MemoryExtensions.Count((ReadOnlySpan<byte>)this._bytes, this._byteTarget));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void BytePeriodicAvx2()
	{
		this.Consume(CountBytePeriodic(this._bytes, this._byteTarget));
	}

	[Benchmark]
	public void Int32Spargine()
	{
		this.Consume(this._integers.FastCount(this._intTarget));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void Int32MemoryExtensions()
	{
		this.Consume(System.MemoryExtensions.Count((ReadOnlySpan<int>)this._integers, this._intTarget));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void Int32VectorMasks()
	{
		this.Consume(CountMasks<int, int>(this._integers, this._intTarget));
	}

	[Benchmark]
	public void SingleSpargine()
	{
		this.Consume(this._singles.FastCount(this._singleTarget));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void SingleMemoryExtensions()
	{
		this.Consume(System.MemoryExtensions.Count((ReadOnlySpan<float>)this._singles, this._singleTarget));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void SingleVectorMasks()
	{
		this.Consume(CountMasks<float, int>(this._singles, this._singleTarget));
	}

	[Benchmark]
	public void DoubleSpargine()
	{
		this.Consume(this._doubles.FastCount(this._doubleTarget));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void DoubleMemoryExtensions()
	{
		this.Consume(System.MemoryExtensions.Count((ReadOnlySpan<double>)this._doubles, this._doubleTarget));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void DoubleVectorMasks()
	{
		this.Consume(CountMasks<double, long>(this._doubles, this._doubleTarget));
	}

	private static void ValidateFixture<T>(T[] array, T target, int expected, int candidate)
		where T : unmanaged, INumber<T>
	{
		var actual = array.FastCount(target);
		var span = System.MemoryExtensions.Count((ReadOnlySpan<T>)array, target);
		if (actual != expected || span != expected || candidate != expected)
		{
			throw new InvalidOperationException(
				$"FastCount<{typeof(T).Name}> length {array.Length}, target {target}. Expected {expected}, FastCount {actual}, span {span}, candidate {candidate}.");
		}
	}

	private static void ValidateCandidateBoundaries()
	{
		// Four byte vectors per group, 255 groups per reduction. Include cases
		// immediately before and after one and two complete reductions.
		int[] lengths = [0, 1, 4, 7, 8, 15, 16, 31, 32, 33, 63, 64, 65, 127, 128, 129,
			32639, 32640, 32641, 32767, 32768, 32769, 65279, 65280, 65281, 65537];

		foreach (var length in lengths)
		{
			var bytes = new byte[length];
			Array.Fill(bytes, byte.MaxValue);
			ValidateFixture(bytes, byte.MaxValue, length, CountBytePeriodic(bytes, byte.MaxValue));
			ValidateFixture(bytes, byte.MinValue, 0, CountBytePeriodic(bytes, byte.MinValue));

			var integers = new int[length];
			for (var index = 0; index < length; index++)
			{
				integers[index] = (index % 2) == 0 ? int.MinValue : int.MaxValue;
				bytes[index] = index < (length / 2) ? byte.MinValue : byte.MaxValue;
			}

			ValidateFixture(bytes, byte.MaxValue, length - (length / 2), CountBytePeriodic(bytes, byte.MaxValue));
			ValidateFixture(integers, int.MaxValue, length / 2, CountMasks<int, int>(integers, int.MaxValue));
			ValidateFixture(integers, int.MinValue, length - (length / 2), CountMasks<int, int>(integers, int.MinValue));
		}

		float[] singles = [float.NaN, -0f, 0f, float.NaN, 1f, -1f, float.PositiveInfinity, 42f, -0f];
		double[] doubles = [double.NaN, -0d, 0d, double.NaN, 1d, -1d, double.PositiveInfinity, 42d, -0d];
		ValidateFixture(singles, float.NaN, 2, CountMasks<float, int>(singles, float.NaN));
		ValidateFixture(singles, 0f, 3, CountMasks<float, int>(singles, 0f));
		ValidateFixture(doubles, double.NaN, 2, CountMasks<double, long>(doubles, double.NaN));
		ValidateFixture(doubles, 0d, 3, CountMasks<double, long>(doubles, 0d));
	}

	/// <summary>
	/// Uses four independent byte counters and reduces them before any lane can wrap.
	/// </summary>
	private static int CountBytePeriodic(byte[] array, byte value)
	{
		ArgumentNullException.ThrowIfNull(array);
		const int width = 32;
		const int groupWidth = 4 * width;
		const int maxGroups = 255;
		var length = array.Length;
		if (!Avx2.IsSupported || length < width)
		{
			return System.MemoryExtensions.Count((ReadOnlySpan<byte>)array, value);
		}

		unchecked
		{
			ref var first = ref MemoryMarshal.GetArrayDataReference(array);
			var target = Vector256.Create(value);
			var zero = Vector256<byte>.Zero;
			var total = Vector256<ulong>.Zero;
			var index = 0;
			while (index <= length - groupWidth)
			{
				var groups = Math.Min(maxGroups, (length - index) / groupWidth);
				var end = index + (groups * groupWidth);
				var count0 = zero;
				var count1 = zero;
				var count2 = zero;
				var count3 = zero;

				for (; index < end; index += groupWidth)
				{
					var a = Vector256.LoadUnsafe(ref first, (nuint)index);
					var b = Vector256.LoadUnsafe(ref first, (nuint)(index + width));
					var c = Vector256.LoadUnsafe(ref first, (nuint)(index + (2 * width)));
					var d = Vector256.LoadUnsafe(ref first, (nuint)(index + (3 * width)));
					count0 = Avx2.Subtract(count0, Avx2.CompareEqual(a, target));
					count1 = Avx2.Subtract(count1, Avx2.CompareEqual(b, target));
					count2 = Avx2.Subtract(count2, Avx2.CompareEqual(c, target));
					count3 = Avx2.Subtract(count3, Avx2.CompareEqual(d, target));
				}

				// Reduce separately. Combining byte vectors first could wrap the lanes.
				total += Avx2.SumAbsoluteDifferences(count0, zero).AsUInt64();
				total += Avx2.SumAbsoluteDifferences(count1, zero).AsUInt64();
				total += Avx2.SumAbsoluteDifferences(count2, zero).AsUInt64();
				total += Avx2.SumAbsoluteDifferences(count3, zero).AsUInt64();
			}

			var count = checked((int)Vector256.Sum(total));
			for (; index <= length - width; index += width)
			{
				var values = Vector256.LoadUnsafe(ref first, (nuint)index);
				var mask = Avx2.CompareEqual(values, target).ExtractMostSignificantBits();
				count += BitOperations.PopCount(mask);
			}

			for (; index < length; index++)
			{
				count += (array[index] == value) ? 1 : 0;
			}

			return count;
		}
	}

	/// <summary>
	/// Uses four independent compare-mask counters for Int32, Single and Double.
	/// Counter lanes match the input width. NaN searches preserve Equals semantics.
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private static int CountMasks<T, TCounter>(T[] array, T value)
		where T : unmanaged, INumber<T>
		where TCounter : unmanaged, IBinaryInteger<TCounter>
	{
		ArgumentNullException.ThrowIfNull(array);
		if (!Avx2.IsSupported || array.Length < Vector256<T>.Count || T.IsNaN(value))
		{
			return System.MemoryExtensions.Count((ReadOnlySpan<T>)array, value);
		}

		// Every load is guarded by length minus the full block width. Offsets and
		// increments stay in [0, length]. The final narrowing conversion stays checked.
		unchecked
		{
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

			count0 = (count0 + count1) + (count2 + count3);

			// Process remaining complete vectors without reading beyond the array.
			for (; index <= length - width; index += width)
			{
				var values = Vector256.LoadUnsafe(ref first, (nuint)index);
				count0 -= Vector256.Equals(values, target).As<T, TCounter>();
			}

			// Every lane, partial sum, and final count is bounded by array.Length.
			var count = int.CreateChecked(Vector256.Sum(count0));

			// The guard routes NaN targets to MemoryExtensions.Count. For every other
			// Single or Double target, == and Equals agree, including signed zero.
			for (; index < length; index++)
			{
				count += (array[index] == value) ? 1 : 0;
			}

			return count;
		}
	}
}
