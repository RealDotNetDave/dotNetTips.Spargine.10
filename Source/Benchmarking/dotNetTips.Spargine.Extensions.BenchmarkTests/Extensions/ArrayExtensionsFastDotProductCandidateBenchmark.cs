// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-18-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-18-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsFastDotProductCandidateBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Optional benchmark-only SIMD candidates. Run separately from the original
/// dot-product benchmark to isolate alternative accumulator and load strategies.
/// Inputs are always equal-length, non-null arrays; comparison kernels omit
/// exceptional-path validation to focus on SIMD throughput.
/// </summary>
[BenchmarkCategory(Categories.Collections, Categories.Array, Categories.ValueType, "FastDotProductCandidates")]
[MemoryDiagnoser]
public class ArrayExtensionsFastDotProductCandidateBenchmark : Benchmark
{
	private byte[] _byteLeft = default!;
	private byte[] _byteRight = default!;
	private double[] _doubleLeft = default!;
	private double[] _doubleRight = default!;
	private int[] _int32Left = default!;
	private int[] _int32Right = default!;
	private float[] _singleLeft = default!;
	private float[] _singleRight = default!;

	[Params(1, 63, 64, 65, 127, 128, 129, 255, 256, 257, 4096, 8191, 8192, 8193, 32767, 32768, 32769, 65536)]
	public int Count { get; set; }

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void ByteOriginal() => this.Consume(ByteOriginalCore(this._byteLeft, this._byteRight));

	[Benchmark]
	public void ByteSpargine() => this.Consume(this._byteLeft.FastDotProduct(this._byteRight));

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void ByteTwoAccumulators() => this.Consume(ByteTwoCore(this._byteLeft, this._byteRight));

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void DoubleFma2() => this.Consume(FloatingCandidate(this._doubleLeft, this._doubleRight, 2));

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void DoubleFma4() => this.Consume(FloatingCandidate(this._doubleLeft, this._doubleRight, 4));

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void DoubleFma8() => this.Consume(FloatingCandidate(this._doubleLeft, this._doubleRight, 8));

	[Benchmark]
	public void DoubleSpargine() => this.Consume(this._doubleLeft.FastDotProduct(this._doubleRight));

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void Int32EightAccumulators() => this.Consume(Int32EightCore(this._int32Left, this._int32Right));

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void Int32Original() => this.Consume(Int32OriginalCore(this._int32Left, this._int32Right));

	[Benchmark]
	public void Int32Spargine() => this.Consume(this._int32Left.FastDotProduct(this._int32Right));

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void Int32TwoAccumulators() => this.Consume(Int32TwoCore(this._int32Left, this._int32Right));

	public override void Setup()
	{
		base.Setup();
		var random = new Random(12345);
		this._byteLeft = new byte[this.Count];
		this._byteRight = new byte[this.Count];
		this._int32Left = new int[this.Count];
		this._int32Right = new int[this.Count];
		this._singleLeft = new float[this.Count];
		this._singleRight = new float[this.Count];
		this._doubleLeft = new double[this.Count];
		this._doubleRight = new double[this.Count];

		for (var index = 0; index < this.Count; index++)
		{
			// Match the main benchmark's deterministic input stream.
			this._byteLeft[index] = (byte)random.Next(0, 256);
			this._byteRight[index] = (byte)random.Next(0, 256);
			this._doubleLeft[index] = random.Next(-16, 17) / 8d;
			this._doubleRight[index] = random.Next(-16, 17) / 8d;
			this._int32Left[index] = random.Next(-100000, 100001);
			this._int32Right[index] = random.Next(-100000, 100001);
			this._singleLeft[index] = random.Next(-16, 17) / 8f;
			this._singleRight[index] = random.Next(-16, 17) / 8f;
		}

		// This fixture is exact even for Single at Count <= 65,536: the
		// absolute sum of product numerators is at most 256 * Count <= 2^24.
		var expectedByte = FastDotProductScalarInteger(this._byteLeft, this._byteRight, 0, 0);
		var expectedInt = FastDotProductScalarInteger(this._int32Left, this._int32Right, 0, 0);
		var expectedSingle = FastDotProductScalarFloating(this._singleLeft, this._singleRight, 0, 0f);
		var expectedDouble = FastDotProductScalarFloating(this._doubleLeft, this._doubleRight, 0, 0d);
		AssertEqual(expectedByte, this._byteLeft.FastDotProduct(this._byteRight), "ByteSpargine");
		AssertEqual(expectedByte, ByteOriginalCore(this._byteLeft, this._byteRight), "ByteOriginal");
		AssertEqual(expectedByte, ByteTwoCore(this._byteLeft, this._byteRight), "ByteTwoAccumulators");
		AssertEqual(expectedInt, this._int32Left.FastDotProduct(this._int32Right), "Int32Spargine");
		AssertEqual(expectedInt, Int32OriginalCore(this._int32Left, this._int32Right), "Int32Original");
		AssertEqual(expectedInt, Int32TwoCore(this._int32Left, this._int32Right), "Int32TwoAccumulators");
		AssertEqual(expectedInt, Int32EightCore(this._int32Left, this._int32Right), "Int32EightAccumulators");
		AssertEqual(expectedSingle, this._singleLeft.FastDotProduct(this._singleRight), "SingleSpargine");
		AssertEqual(expectedSingle, FloatingCandidate(this._singleLeft, this._singleRight, 2), "SingleFma2");
		AssertEqual(expectedSingle, FloatingCandidate(this._singleLeft, this._singleRight, 4), "SingleFma4");
		AssertEqual(expectedSingle, FloatingCandidate(this._singleLeft, this._singleRight, 8), "SingleFma8");
		AssertEqual(expectedDouble, this._doubleLeft.FastDotProduct(this._doubleRight), "DoubleSpargine");
		AssertEqual(expectedDouble, FloatingCandidate(this._doubleLeft, this._doubleRight, 2), "DoubleFma2");
		AssertEqual(expectedDouble, FloatingCandidate(this._doubleLeft, this._doubleRight, 4), "DoubleFma4");
		AssertEqual(expectedDouble, FloatingCandidate(this._doubleLeft, this._doubleRight, 8), "DoubleFma8");
	}

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void SingleFma2() => this.Consume(FloatingCandidate(this._singleLeft, this._singleRight, 2));

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void SingleFma4() => this.Consume(FloatingCandidate(this._singleLeft, this._singleRight, 4));

	[Benchmark]
	[BenchmarkCategory(Categories.ForComparison)]
	public void SingleFma8() => this.Consume(FloatingCandidate(this._singleLeft, this._singleRight, 8));

	[Benchmark]
	public void SingleSpargine() => this.Consume(this._singleLeft.FastDotProduct(this._singleRight));

	private static void AssertEqual<T>(T expected, T actual, string scenario)
		where T : IEquatable<T>
	{
		if (!expected.Equals(actual))
		{
			throw new InvalidOperationException($"Dot product candidate {scenario}: expected {expected}, actual {actual}.");
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static long ByteOriginalCore(byte[] left, byte[] right) =>
		Avx2.IsSupported && left.Length >= 64
			? ByteOriginalVector(left, right)
			: FastDotProductScalarInteger(left, right, 0, 0);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static Vector256<int> ByteOriginalProducts(ref byte left, ref byte right)
	{
		var a = Vector256.LoadUnsafe(ref left);
		var b = Vector256.LoadUnsafe(ref right);
		var lo = Avx2.MultiplyAddAdjacent(Avx2.ConvertToVector256Int16(a.GetLower()), Avx2.ConvertToVector256Int16(b.GetLower()));
		var hi = Avx2.MultiplyAddAdjacent(Avx2.ConvertToVector256Int16(a.GetUpper()), Avx2.ConvertToVector256Int16(b.GetUpper()));
		return lo + hi;
	}

	// Original byte kernel, with only checked-index removal to isolate the load
	// and accumulator strategy from the already identified overflow checks.
	private static long ByteOriginalVector(byte[] left, byte[] right)
	{
		unchecked
		{
			ref var a = ref MemoryMarshal.GetArrayDataReference(left);
			ref var b = ref MemoryMarshal.GetArrayDataReference(right);
			var index = 0;
			long sum = 0;
			// Each lane receives four byte products per vector pair (260,100 maximum).
			// Limit each block to 1024 vectors, keeping each individual Int32 lane safe.
			const int blockVectors = 1024;

			while (index <= left.Length - 32)
			{
				var vectors = Math.Min(blockVectors, (left.Length - index) / 32);
				var end = index + (vectors * 32);
				var accumulator = Vector256<int>.Zero;

				for (; index < end; index += 32)
				{
					accumulator += ByteOriginalProducts(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index));
				}

				// Retain the original widened reduction for the comparison.
				var (low, high) = Vector256.Widen(accumulator);
				sum += Vector256.Sum(low + high);
			}

			return FastDotProductScalarInteger<byte>(left, right, index, sum);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static long ByteTwoCore(byte[] left, byte[] right) =>
		Avx2.IsSupported && left.Length >= 64
			? ByteTwoVector(left, right)
			: FastDotProductScalarInteger(left, right, 0, 0);

	private static long ByteTwoVector(byte[] left, byte[] right)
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

					for (; index <= end - (2 * width); index += 2 * width)
					{
						sum0 += FastDotProductByteProducts(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index));
						sum1 += FastDotProductByteProducts(ref Unsafe.Add(ref a, index + width), ref Unsafe.Add(ref b, index + width));
					}

					sum0 += sum1;
				}

				for (; index < end; index += width)
				{
					sum0 += FastDotProductByteProducts(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index));
				}

				// Each lane of the combined vector includes at most 1024 groups of four products.
				var (low, high) = Vector256.Widen(sum0);
				sum += Vector256.Sum(low + high);
			}

			return FastDotProductScalarInteger<byte>(left, right, index, sum);
		}
	}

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

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void FastDotProductInt32Accumulate(ref int left, ref int right, ref Vector256<long> even, ref Vector256<long> odd)
	{
		var a = Vector256.LoadUnsafe(ref left);
		var b = Vector256.LoadUnsafe(ref right);
		even += Avx2.Multiply(a, b);
		odd += Avx2.Multiply((a.AsUInt64() >>> 32).AsInt32(), (b.AsUInt64() >>> 32).AsInt32());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static Vector256<long> FastDotProductInt32Products(ref int left, ref int right)
	{
		var a = Vector256.LoadUnsafe(ref left);
		var b = Vector256.LoadUnsafe(ref right);
		var even = Avx2.Multiply(a, b);
		var odd = Avx2.Multiply(((a.AsUInt64()) >>> 32).AsInt32(), ((b.AsUInt64()) >>> 32).AsInt32());
		return even + odd;
	}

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

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static T FloatingCandidate<T>(T[] left, T[] right, int accumulators)
		where T : unmanaged, IFloatingPointIeee754<T>
	{
		if (!Fma.IsSupported || left.Length < 64)
		{
			return FastDotProductScalarFloating(left, right, 0, T.Zero);
		}

		return accumulators switch
		{
			2 => FastDotProductFma2(left, right),
			4 => FastDotProductFma4(left, right),
			_ => FastDotProductFma8(left, right)
		};
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static long Int32EightCore(int[] left, int[] right) =>
		Avx2.IsSupported && left.Length >= 64
			? Int32EightVector(left, right, left.Length >= 128)
			: FastDotProductScalarInteger(left, right, 0, 0);

	private static long Int32EightVector(int[] left, int[] right, bool unroll)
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
			var even1 = Vector256<long>.Zero;
			var odd1 = Vector256<long>.Zero;
			var even2 = Vector256<long>.Zero;
			var odd2 = Vector256<long>.Zero;
			var even3 = Vector256<long>.Zero;
			var odd3 = Vector256<long>.Zero;

			if (unroll)
			{
				for (; index <= length - (4 * width); index += 4 * width)
				{
					FastDotProductInt32Accumulate(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index), ref even0, ref odd0);
					FastDotProductInt32Accumulate(ref Unsafe.Add(ref a, index + width), ref Unsafe.Add(ref b, index + width), ref even1, ref odd1);
					FastDotProductInt32Accumulate(ref Unsafe.Add(ref a, index + 2 * width), ref Unsafe.Add(ref b, index + 2 * width), ref even2, ref odd2);
					FastDotProductInt32Accumulate(ref Unsafe.Add(ref a, index + 3 * width), ref Unsafe.Add(ref b, index + 3 * width), ref even3, ref odd3);
				}
			}

			for (; index <= length - width; index += width)
			{
				FastDotProductInt32Accumulate(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index), ref even0, ref odd0);
			}

			return FastDotProductScalarInteger(left, right, index, Vector256.Sum(even0 + odd0 + (even1 + odd1) + (even2 + odd2 + (even3 + odd3))));
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static long Int32OriginalCore(int[] left, int[] right) =>
		Avx2.IsSupported && left.Length >= 64
			? Int32OriginalVector(left, right, left.Length >= 128)
			: FastDotProductScalarInteger(left, right, 0, 0);

	private static long Int32OriginalVector(int[] left, int[] right, bool unroll)
	{
		unchecked
		{
			ref var a = ref MemoryMarshal.GetArrayDataReference(left);
			ref var b = ref MemoryMarshal.GetArrayDataReference(right);
			var index = 0;
			var sum0 = Vector256<long>.Zero;
			var sum1 = Vector256<long>.Zero;
			var sum2 = Vector256<long>.Zero;
			var sum3 = Vector256<long>.Zero;

			if (unroll)
			{
				for (; index <= left.Length - 32; index += 32)
				{
					sum0 += FastDotProductInt32Products(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index));
					sum1 += FastDotProductInt32Products(ref Unsafe.Add(ref a, index + 8), ref Unsafe.Add(ref b, index + 8));
					sum2 += FastDotProductInt32Products(ref Unsafe.Add(ref a, index + 16), ref Unsafe.Add(ref b, index + 16));
					sum3 += FastDotProductInt32Products(ref Unsafe.Add(ref a, index + 24), ref Unsafe.Add(ref b, index + 24));
				}
			}

			for (; index <= left.Length - 8; index += 8)
			{
				sum0 += FastDotProductInt32Products(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index));
			}

			return FastDotProductScalarInteger(left, right, index, Vector256.Sum(sum0 + sum1 + sum2 + sum3));
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static long Int32TwoCore(int[] left, int[] right) =>
		Avx2.IsSupported && left.Length >= 64
			? Int32TwoVector(left, right)
			: FastDotProductScalarInteger(left, right, 0, 0);

	private static long Int32TwoVector(int[] left, int[] right)
	{
		unchecked
		{
			const int width = 8;
			ref var a = ref MemoryMarshal.GetArrayDataReference(left);
			ref var b = ref MemoryMarshal.GetArrayDataReference(right);
			var index = 0;
			var even = Vector256<long>.Zero;
			var odd = Vector256<long>.Zero;
			for (; index <= left.Length - width; index += width)
			{
				FastDotProductInt32Accumulate(ref Unsafe.Add(ref a, index), ref Unsafe.Add(ref b, index), ref even, ref odd);
			}

			return FastDotProductScalarInteger(left, right, index, Vector256.Sum(even + odd));
		}
	}
}
