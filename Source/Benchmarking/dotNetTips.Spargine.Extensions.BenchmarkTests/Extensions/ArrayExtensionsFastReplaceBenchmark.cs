// ***********************************************************************
// Assembly         : dotNetTips.CodePerf.Example.App
// Author           : David McCarter
// Created          : 12-16-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-18-2026
// ***********************************************************************
// <copyright file="ArrayReplaceLargeCountBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     2025 David McCarter - McCarter Consulting
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Filters;

using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

[Config(typeof(ArrayReplaceProductionConfig))]
[MemoryDiagnoser]
[GenericTypeArguments(typeof(byte))]
[GenericTypeArguments(typeof(int))]
[GenericTypeArguments(typeof(float))]
[GenericTypeArguments(typeof(double))]
public class ArrayExtensionsFastReplaceBenchmark<T> : Benchmark
	where T : unmanaged, INumber<T>
{
	private const string NaNGroup = "ReplaceNaN";
	private const string ReplaceGroup = "Replace";
	private T[] _data = default!;
	private T[] _nanData = default!;
	private T _nanValue;
	private T _newValue;
	private T _oldValue;

	[Params(64, 128, 1024, 1025, 8192)]
	public int Count { get; set; }

	[Params(0, 50, 100)]
	public int MatchPercent { get; set; }

	[Benchmark(OperationsPerInvoke = 2, Description = "NaN replace: Spargine FastReplace")]
	[BenchmarkCategory(NaNGroup, Categories.ForComparison)]
	public void FastReplaceNaNRoundTrip()
	{
		ArrayExtensions.FastReplace(this._nanData, this._nanValue, this._newValue);
		ArrayExtensions.FastReplace(this._nanData, this._newValue, this._nanValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: Spargine FastReplace")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void FastReplaceRoundTrip()
	{
		ArrayExtensions.FastReplace(this._data, this._oldValue, this._newValue);
		ArrayExtensions.FastReplace(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: Span IndexOf search and replace")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void ReplaceIndexOfRoundTrip()
	{
		ReplaceIndexOf(this._data, this._oldValue, this._newValue);
		ReplaceIndexOf(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: Managed conditional assignment")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void ReplaceManagedConditionalRoundTrip()
	{
		ReplaceManagedConditional(this._data, this._oldValue, this._newValue);
		ReplaceManagedConditional(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(Baseline = true, OperationsPerInvoke = 2, Description = "Replace: Managed for-loop")]
	[BenchmarkCategory(ReplaceGroup)]
	public void ReplaceManagedForRoundTrip()
	{
		ReplaceManagedFor(this._data, this._oldValue, this._newValue);
		ReplaceManagedFor(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "NaN replace: Original SIMD with scalar NaN fallback")]
	[BenchmarkCategory(NaNGroup, Categories.ForComparison)]
	public void ReplaceNaNScalarRoundTrip()
	{
		ReplaceVector256Unrolled4(this._nanData, this._nanValue, this._newValue);
		ReplaceVector256Unrolled4(this._nanData, this._newValue, this._nanValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "NaN replace: SIMD NaN matching")]
	[BenchmarkCategory(NaNGroup, Categories.ForComparison)]
	public void ReplaceNaNSimdRoundTrip()
	{
		ReplaceVector256NaN(this._nanData, this._nanValue, this._newValue);
		ReplaceVector256NaN(this._nanData, this._newValue, this._nanValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "NaN replace: Span.Replace")]
	[BenchmarkCategory(NaNGroup, Categories.ForComparison)]
	public void ReplaceNaNSpanRoundTrip()
	{
		ReplaceSpan(this._nanData, this._nanValue, this._newValue);
		ReplaceSpan(this._nanData, this._newValue, this._nanValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: System.MemoryExtensions.Replace")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void ReplaceSpanRoundTrip()
	{
		ReplaceSpan(this._data, this._oldValue, this._newValue);
		ReplaceSpan(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: Vector128 conditional selection")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void ReplaceVector128RoundTrip()
	{
		ReplaceVector128(this._data, this._oldValue, this._newValue);
		ReplaceVector128(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: Vector256 four-vector block skip")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void ReplaceVector256BlockSkipRoundTrip()
	{
		ReplaceVector256BlockSkip(this._data, this._oldValue, this._newValue);
		ReplaceVector256BlockSkip(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: Explicit AVX/AVX2 blend")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void ReplaceVector256ExplicitBlendRoundTrip()
	{
		ReplaceVector256ExplicitBlend(this._data, this._oldValue, this._newValue);
		ReplaceVector256ExplicitBlend(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: Vector256 overlapping tail")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void ReplaceVector256OverlapRoundTrip()
	{
		ReplaceVector256Overlap(this._data, this._oldValue, this._newValue);
		ReplaceVector256Overlap(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: Vector256 conditional selection")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void ReplaceVector256RoundTrip()
	{
		ReplaceVector256(this._data, this._oldValue, this._newValue);
		ReplaceVector256(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: Vector256 skip unchanged blocks")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void ReplaceVector256SkipRoundTrip()
	{
		ReplaceVector256Skip(this._data, this._oldValue, this._newValue);
		ReplaceVector256Skip(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: Vector256 two-way unrolling")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void ReplaceVector256Unrolled2RoundTrip()
	{
		ReplaceVector256Unrolled2(this._data, this._oldValue, this._newValue);
		ReplaceVector256Unrolled2(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: Vector256 four-way unrolling")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void ReplaceVector256Unrolled4RoundTrip()
	{
		ReplaceVector256Unrolled4(this._data, this._oldValue, this._newValue);
		ReplaceVector256Unrolled4(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: Vector256 eight-way unrolling")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void ReplaceVector256Unrolled8RoundTrip()
	{
		ReplaceVector256Unrolled8(this._data, this._oldValue, this._newValue);
		ReplaceVector256Unrolled8(this._data, this._newValue, this._oldValue);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Replace: Vector256 XOR mask (integer only)")]
	[BenchmarkCategory(ReplaceGroup, Categories.ForComparison)]
	public void ReplaceVector256XorRoundTrip()
	{
		ReplaceVector256Xor(this._data, this._oldValue, this._newValue);
		ReplaceVector256Xor(this._data, this._newValue, this._oldValue);
	}

	public override void Setup()
	{
		base.Setup();
		ValidateAlgorithms();
		this._oldValue = T.One;
		this._newValue = T.CreateChecked(2);
		this._data = CreateData(this.Count, this.MatchPercent);

		if (typeof(T) == typeof(float) || typeof(T) == typeof(double))
		{
			this._nanValue = T.CreateChecked(double.NaN);
			this._nanData = CreateData(this.Count, this.MatchPercent);
			ReplaceScalar(this._nanData, T.One, this._nanValue, 0);
			ValidateNaNRoundTrip(this._nanData, this._nanValue, this._newValue);
		}
	}

	private static T[] CreateData(int count, int matchPercent)
	{
		var random = new Random(12345);
		var data = new T[count];
		var matches = count * matchPercent / 100;

		for (var index = 0; index < count; index++)
		{
			data[index] = index < matches ? T.One : T.CreateChecked(random.Next(3, 256));
		}

		// Shuffle to distribute exactly the requested number of matches.
		random.Shuffle(data.AsSpan());
		return data;
	}

	private static void ReplaceIndexOf(T[] data, T oldValue, T newValue)
	{
		var remaining = data.AsSpan();

		while (!remaining.IsEmpty)
		{
			var index = System.MemoryExtensions.IndexOf(remaining, oldValue);

			if (index < 0)
			{
				return;
			}

			remaining[index] = newValue;
			remaining = remaining[(index + 1)..];
		}
	}

	private static void ReplaceManagedConditional(T[] data, T oldValue, T newValue)
	{
		for (var index = 0; index < data.Length; index++)
		{
			var value = data[index];
			data[index] = value.Equals(oldValue) ? newValue : value;
		}
	}

	private static void ReplaceManagedFor(T[] data, T oldValue, T newValue)
	{
		ReplaceScalar(data, oldValue, newValue, 0);
	}

	private static void ReplaceScalar(T[] data, T oldValue, T newValue, int index)
	{
		for (; index < data.Length; index++)
		{
			if (data[index].Equals(oldValue))
			{
				data[index] = newValue;
			}
		}
	}

	private static void ReplaceSpan(T[] data, T oldValue, T newValue)
	{
		System.MemoryExtensions.Replace(data.AsSpan(), oldValue, newValue);
	}

	private static void ReplaceVector128(T[] data, T oldValue, T newValue)
	{
		var index = 0;

		if (Vector128.IsHardwareAccelerated && Vector128<T>.IsSupported && !T.IsNaN(oldValue))
		{
			ref var first = ref MemoryMarshal.GetArrayDataReference(data);
			var oldVector = Vector128.Create(oldValue);
			var newVector = Vector128.Create(newValue);
			var width = Vector128<T>.Count;

			for (; index <= data.Length - width; index += width)
			{
				ref var current = ref Unsafe.Add(ref first, index);
				var value = Vector128.LoadUnsafe(ref current);
				var mask = Vector128.Equals(value, oldVector);
				Vector128.ConditionalSelect(mask, newVector, value).StoreUnsafe(ref current);
			}
		}

		ReplaceScalar(data, oldValue, newValue, index);
	}

	private static void ReplaceVector256(T[] data, T oldValue, T newValue)
	{
		var index = 0;

		if (Vector256.IsHardwareAccelerated && Vector256<T>.IsSupported && !T.IsNaN(oldValue))
		{
			ref var first = ref MemoryMarshal.GetArrayDataReference(data);
			var oldVector = Vector256.Create(oldValue);
			var newVector = Vector256.Create(newValue);
			var width = Vector256<T>.Count;

			for (; index <= data.Length - width; index += width)
			{
				ReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
			}
		}

		ReplaceScalar(data, oldValue, newValue, index);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void ReplaceVector256Block(ref T first, Vector256<T> oldVector, Vector256<T> newVector)
	{
		var value = Vector256.LoadUnsafe(ref first);
		var mask = Vector256.Equals(value, oldVector);
		Vector256.ConditionalSelect(mask, newVector, value).StoreUnsafe(ref first);
	}

	private static void ReplaceVector256BlockSkip(T[] data, T oldValue, T newValue)
	{
		var index = 0;

		if (Vector256.IsHardwareAccelerated && Vector256<T>.IsSupported && !T.IsNaN(oldValue))
		{
			ref var first = ref MemoryMarshal.GetArrayDataReference(data);
			var oldVector = Vector256.Create(oldValue);
			var newVector = Vector256.Create(newValue);
			var width = Vector256<T>.Count;
			var blockSize = width * 4;

			for (; index <= data.Length - blockSize; index += blockSize)
			{
				ref var current0 = ref Unsafe.Add(ref first, index);
				var value0 = Vector256.LoadUnsafe(ref current0);
				var mask0 = Vector256.Equals(value0, oldVector);
				ref var current1 = ref Unsafe.Add(ref first, index + width);
				var value1 = Vector256.LoadUnsafe(ref current1);
				var mask1 = Vector256.Equals(value1, oldVector);
				ref var current2 = ref Unsafe.Add(ref first, index + (width * 2));
				var value2 = Vector256.LoadUnsafe(ref current2);
				var mask2 = Vector256.Equals(value2, oldVector);
				ref var current3 = ref Unsafe.Add(ref first, index + (width * 3));
				var value3 = Vector256.LoadUnsafe(ref current3);
				var mask3 = Vector256.Equals(value3, oldVector);

				var combined = (mask0 | mask1) | (mask2 | mask3);
				if (!Vector256.EqualsAll(combined.AsByte(), Vector256<byte>.Zero))
				{
					Vector256.ConditionalSelect(mask0, newVector, value0).StoreUnsafe(ref current0);
					Vector256.ConditionalSelect(mask1, newVector, value1).StoreUnsafe(ref current1);
					Vector256.ConditionalSelect(mask2, newVector, value2).StoreUnsafe(ref current2);
					Vector256.ConditionalSelect(mask3, newVector, value3).StoreUnsafe(ref current3);
				}
			}

			for (; index <= data.Length - width; index += width)
			{
				ReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
			}
		}

		ReplaceScalar(data, oldValue, newValue, index);
	}

	private static void ReplaceVector256ExplicitBlend(T[] data, T oldValue, T newValue)
	{
		var index = 0;

		if (Avx2.IsSupported && Vector256<T>.IsSupported && !T.IsNaN(oldValue))
		{
			ref var first = ref MemoryMarshal.GetArrayDataReference(data);
			var oldVector = Vector256.Create(oldValue);
			var newVector = Vector256.Create(newValue);
			var width = Vector256<T>.Count;
			var blockSize = width * 4;

			for (; index <= data.Length - blockSize; index += blockSize)
			{
				ReplaceVector256ExplicitBlendBlock(ref Unsafe.Add(ref first, index), oldVector, newVector);
				ReplaceVector256ExplicitBlendBlock(ref Unsafe.Add(ref first, index + width), oldVector, newVector);
				ReplaceVector256ExplicitBlendBlock(ref Unsafe.Add(ref first, index + (width * 2)), oldVector, newVector);
				ReplaceVector256ExplicitBlendBlock(ref Unsafe.Add(ref first, index + (width * 3)), oldVector, newVector);
			}

			for (; index <= data.Length - width; index += width)
			{
				ReplaceVector256ExplicitBlendBlock(ref Unsafe.Add(ref first, index), oldVector, newVector);
			}
		}

		ReplaceScalar(data, oldValue, newValue, index);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void ReplaceVector256ExplicitBlendBlock(ref T first, Vector256<T> oldVector, Vector256<T> newVector)
	{
		var value = Vector256.LoadUnsafe(ref first);
		var mask = Vector256.Equals(value, oldVector);

		if (typeof(T) == typeof(float))
		{
			Avx.BlendVariable(value.AsSingle(), newVector.AsSingle(), mask.AsSingle()).As<float, T>().StoreUnsafe(ref first);
		}
		else if (typeof(T) == typeof(double))
		{
			Avx.BlendVariable(value.AsDouble(), newVector.AsDouble(), mask.AsDouble()).As<double, T>().StoreUnsafe(ref first);
		}
		else
		{
			Avx2.BlendVariable(value.AsByte(), newVector.AsByte(), mask.AsByte()).As<byte, T>().StoreUnsafe(ref first);
		}
	}

	private static void ReplaceVector256NaN(T[] data, T oldValue, T newValue)
	{
		if (!T.IsNaN(oldValue))
		{
			ReplaceVector256Unrolled4(data, oldValue, newValue);
			return;
		}

		var index = 0;

		if (Vector256.IsHardwareAccelerated && Vector256<T>.IsSupported)
		{
			ref var first = ref MemoryMarshal.GetArrayDataReference(data);
			var newVector = Vector256.Create(newValue);
			var width = Vector256<T>.Count;
			var blockSize = width * 4;

			for (; index <= data.Length - blockSize; index += blockSize)
			{
				ReplaceVector256NaNBlock(ref Unsafe.Add(ref first, index), newVector);
				ReplaceVector256NaNBlock(ref Unsafe.Add(ref first, index + width), newVector);
				ReplaceVector256NaNBlock(ref Unsafe.Add(ref first, index + (width * 2)), newVector);
				ReplaceVector256NaNBlock(ref Unsafe.Add(ref first, index + (width * 3)), newVector);
			}

			for (; index <= data.Length - width; index += width)
			{
				ReplaceVector256NaNBlock(ref Unsafe.Add(ref first, index), newVector);
			}
		}

		ReplaceScalar(data, oldValue, newValue, index);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void ReplaceVector256NaNBlock(ref T first, Vector256<T> newVector)
	{
		var value = Vector256.LoadUnsafe(ref first);
		var mask = ~Vector256.Equals(value, value);
		Vector256.ConditionalSelect(mask, newVector, value).StoreUnsafe(ref first);
	}

	private static void ReplaceVector256Overlap(T[] data, T oldValue, T newValue)
	{
		var index = 0;

		if (Vector256.IsHardwareAccelerated && Vector256<T>.IsSupported && !T.IsNaN(oldValue) && data.Length >= Vector256<T>.Count)
		{
			ref var first = ref MemoryMarshal.GetArrayDataReference(data);
			var oldVector = Vector256.Create(oldValue);
			var newVector = Vector256.Create(newValue);
			var width = Vector256<T>.Count;
			var blockSize = width * 4;

			for (; index <= data.Length - blockSize; index += blockSize)
			{
				ReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + width), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 2)), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 3)), oldVector, newVector);
			}

			for (; index <= data.Length - width; index += width)
			{
				ReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
			}

			if (index < data.Length)
			{
				ReplaceVector256Block(ref Unsafe.Add(ref first, data.Length - width), oldVector, newVector);
			}

			return;
		}

		ReplaceScalar(data, oldValue, newValue, index);
	}

	private static void ReplaceVector256Skip(T[] data, T oldValue, T newValue)
	{
		var index = 0;

		if (Vector256.IsHardwareAccelerated && Vector256<T>.IsSupported && !T.IsNaN(oldValue))
		{
			ref var first = ref MemoryMarshal.GetArrayDataReference(data);
			var oldVector = Vector256.Create(oldValue);
			var newVector = Vector256.Create(newValue);
			var width = Vector256<T>.Count;

			for (; index <= data.Length - width; index += width)
			{
				ref var current = ref Unsafe.Add(ref first, index);
				var value = Vector256.LoadUnsafe(ref current);
				var mask = Vector256.Equals(value, oldVector);

				if (!Vector256.EqualsAll(mask.AsByte(), Vector256<byte>.Zero))
				{
					Vector256.ConditionalSelect(mask, newVector, value).StoreUnsafe(ref current);
				}
			}
		}

		ReplaceScalar(data, oldValue, newValue, index);
	}

	private static void ReplaceVector256Unrolled2(T[] data, T oldValue, T newValue)
	{
		var index = 0;

		if (Vector256.IsHardwareAccelerated && Vector256<T>.IsSupported && !T.IsNaN(oldValue))
		{
			ref var first = ref MemoryMarshal.GetArrayDataReference(data);
			var oldVector = Vector256.Create(oldValue);
			var newVector = Vector256.Create(newValue);
			var width = Vector256<T>.Count;
			var blockSize = width * 2;

			for (; index <= data.Length - blockSize; index += blockSize)
			{
				ReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + width), oldVector, newVector);
			}

			for (; index <= data.Length - width; index += width)
			{
				ReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
			}
		}

		ReplaceScalar(data, oldValue, newValue, index);
	}

	private static void ReplaceVector256Unrolled4(T[] data, T oldValue, T newValue)
	{
		var index = 0;

		if (Vector256.IsHardwareAccelerated && Vector256<T>.IsSupported && !T.IsNaN(oldValue))
		{
			ref var first = ref MemoryMarshal.GetArrayDataReference(data);
			var oldVector = Vector256.Create(oldValue);
			var newVector = Vector256.Create(newValue);
			var width = Vector256<T>.Count;
			var blockSize = width * 4;

			for (; index <= data.Length - blockSize; index += blockSize)
			{
				ReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + width), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 2)), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 3)), oldVector, newVector);
			}

			for (; index <= data.Length - width; index += width)
			{
				ReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
			}
		}

		ReplaceScalar(data, oldValue, newValue, index);
	}

	private static void ReplaceVector256Unrolled8(T[] data, T oldValue, T newValue)
	{
		var index = 0;

		if (Vector256.IsHardwareAccelerated && Vector256<T>.IsSupported && !T.IsNaN(oldValue))
		{
			ref var first = ref MemoryMarshal.GetArrayDataReference(data);
			var oldVector = Vector256.Create(oldValue);
			var newVector = Vector256.Create(newValue);
			var width = Vector256<T>.Count;
			var blockSize = width * 8;

			for (; index <= data.Length - blockSize; index += blockSize)
			{
				ReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + width), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 2)), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 3)), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 4)), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 5)), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 6)), oldVector, newVector);
				ReplaceVector256Block(ref Unsafe.Add(ref first, index + (width * 7)), oldVector, newVector);
			}

			for (; index <= data.Length - width; index += width)
			{
				ReplaceVector256Block(ref Unsafe.Add(ref first, index), oldVector, newVector);
			}
		}

		ReplaceScalar(data, oldValue, newValue, index);
	}

	private static void ReplaceVector256Xor(T[] data, T oldValue, T newValue)
	{
		var index = 0;

		if (Vector256.IsHardwareAccelerated && Vector256<T>.IsSupported && (typeof(T) == typeof(byte) || typeof(T) == typeof(int)))
		{
			ref var first = ref MemoryMarshal.GetArrayDataReference(data);
			var oldVector = Vector256.Create(oldValue);
			var difference = oldVector ^ Vector256.Create(newValue);
			var width = Vector256<T>.Count;
			var blockSize = width * 4;

			for (; index <= data.Length - blockSize; index += blockSize)
			{
				ReplaceVector256XorBlock(ref Unsafe.Add(ref first, index), oldVector, difference);
				ReplaceVector256XorBlock(ref Unsafe.Add(ref first, index + width), oldVector, difference);
				ReplaceVector256XorBlock(ref Unsafe.Add(ref first, index + (width * 2)), oldVector, difference);
				ReplaceVector256XorBlock(ref Unsafe.Add(ref first, index + (width * 3)), oldVector, difference);
			}

			for (; index <= data.Length - width; index += width)
			{
				ReplaceVector256XorBlock(ref Unsafe.Add(ref first, index), oldVector, difference);
			}
		}

		ReplaceScalar(data, oldValue, newValue, index);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void ReplaceVector256XorBlock(ref T first, Vector256<T> oldVector, Vector256<T> difference)
	{
		var value = Vector256.LoadUnsafe(ref first);
		var mask = Vector256.Equals(value, oldVector);
		(value ^ (mask & difference)).StoreUnsafe(ref first);
	}

	private static void ValidateAlgorithms()
	{
		Action<T[], T, T>[] algorithms =
		[
			ReplaceIndexOf,
			ReplaceManagedConditional,
			ReplaceManagedFor,
			ReplaceSpan,
			ReplaceVector128,
			ReplaceVector256,
			ReplaceVector256Skip,
			ReplaceVector256Unrolled4,
			ReplaceVector256Unrolled2,
			ReplaceVector256Unrolled8,
			ReplaceVector256Xor,
			ReplaceVector256Overlap,
			ReplaceVector256BlockSkip,
			ReplaceVector256ExplicitBlend,
			ReplaceVector256NaN,
			ArrayExtensions.FastReplace
		];
		int[] lengths = [0, 1, 2, 3, 4, 7, 8, 9, 15, 16, 17, 31, 32, 33, 63, 64, 65, 127, 128, 129, 255, 256, 257, 511, 512, 513, 1023, 1024, 1025, 8191, 8192, 8193];
		int[] densities = [0, 10, 50, 100];
		var oldValue = T.One;
		var newValue = T.CreateChecked(2);

		foreach (var length in lengths)
		{
			foreach (var density in densities)
			{
				var original = CreateData(length, density);
				var expected = new T[length];

				for (var index = 0; index < length; index++)
				{
					expected[index] = original[index].Equals(oldValue) ? newValue : original[index];
				}

				foreach (var algorithm in algorithms)
				{
					var actual = (T[])original.Clone();
					algorithm(actual, oldValue, newValue);
					ValidateResult(expected, actual, algorithm.Method.Name);
					algorithm(actual, newValue, oldValue);
					ValidateResult(original, actual, algorithm.Method.Name);
					algorithm(actual, oldValue, oldValue);
					ValidateResult(original, actual, algorithm.Method.Name);
				}
			}
		}

		if (typeof(T) == typeof(float) || typeof(T) == typeof(double))
		{
			ValidateFloatingPoint(algorithms);
		}

	}

	private static void ValidateFloatingPoint(Action<T[], T, T>[] algorithms)
	{
		T[] values;

		if (typeof(T) == typeof(float))
		{
			float[] singles = [0f, -0f, float.NaN, BitConverter.Int32BitsToSingle(0x7FC00001), BitConverter.Int32BitsToSingle(unchecked((int)0xFFC00002)), float.PositiveInfinity, float.NegativeInfinity, float.Epsilon, 1f, -1f];
			values = Unsafe.As<float[], T[]>(ref singles);
		}
		else
		{
			double[] doubles = [0d, -0d, double.NaN, BitConverter.Int64BitsToDouble(0x7FF8000000000001L), BitConverter.Int64BitsToDouble(unchecked((long)0xFFF8000000000002UL)), double.PositiveInfinity, double.NegativeInfinity, double.Epsilon, 1d, -1d];
			values = Unsafe.As<double[], T[]>(ref doubles);
		}

		int[] lengths = [1, 7, 8, 9, 15, 16, 17, 31, 32, 33, 63, 64, 65, 127, 128, 129, 1025];

		foreach (var length in lengths)
		{
			var original = new T[length];

			for (var index = 0; index < length; index++)
			{
				original[index] = values[index % values.Length];
			}

			foreach (var oldValue in values)
			{
				foreach (var newValue in values)
				{
					var expected = (T[])original.Clone();
					ReplaceScalar(expected, oldValue, newValue, 0);

					foreach (var algorithm in algorithms)
					{
						var actual = (T[])original.Clone();
						algorithm(actual, oldValue, newValue);
						ValidateResult(expected, actual, algorithm.Method.Name);
					}
				}
			}
		}
	}

	private static void ValidateNaNRoundTrip(T[] original, T oldValue, T newValue)
	{
		Action<T[], T, T>[] algorithms = [ReplaceSpan, ReplaceVector256Unrolled4, ReplaceVector256NaN, ArrayExtensions.FastReplace];
		var expected = (T[])original.Clone();
		ReplaceScalar(expected, oldValue, newValue, 0);

		foreach (var algorithm in algorithms)
		{
			var actual = (T[])original.Clone();
			algorithm(actual, oldValue, newValue);
			ValidateResult(expected, actual, algorithm.Method.Name);
			algorithm(actual, newValue, oldValue);
			ValidateResult(original, actual, algorithm.Method.Name);
		}
	}

	private static void ValidateResult(T[] expected, T[] actual, string algorithm)
	{
		if (!System.MemoryExtensions.SequenceEqual(MemoryMarshal.AsBytes(expected.AsSpan()), MemoryMarshal.AsBytes(actual.AsSpan())))
		{
			throw new InvalidOperationException($"{algorithm} failed replacement validation for {typeof(T).Name}, length {expected.Length}.");
		}
	}
}

public class ArrayReplaceProductionConfig : ManualConfig
{
	public ArrayReplaceProductionConfig()
	{
		_ = this.AddFilter(new SimpleFilter(static benchmark =>
		{
			var name = benchmark.Descriptor.WorkloadMethod.Name;
			var inputType = benchmark.Descriptor.Type.GetGenericArguments()[0];
			var isFloatingPoint = inputType == typeof(float) || inputType == typeof(double);

			if (name is nameof(ArrayExtensionsFastReplaceBenchmark<byte>.FastReplaceNaNRoundTrip)
				or nameof(ArrayExtensionsFastReplaceBenchmark<byte>.ReplaceNaNSpanRoundTrip))
			{
				return isFloatingPoint;
			}

			return name is nameof(ArrayExtensionsFastReplaceBenchmark<byte>.FastReplaceRoundTrip)
				or nameof(ArrayExtensionsFastReplaceBenchmark<byte>.ReplaceManagedForRoundTrip)
				or nameof(ArrayExtensionsFastReplaceBenchmark<byte>.ReplaceSpanRoundTrip);
		}));
	}
}

public class ArrayReplaceRound2Config : ManualConfig
{
	public ArrayReplaceRound2Config()
	{
		_ = this.AddFilter(new SimpleFilter(static benchmark =>
		{
			var name = benchmark.Descriptor.WorkloadMethod.Name;
			var inputType = benchmark.Descriptor.Type.GetGenericArguments()[0];
			var isFloatingPoint = inputType == typeof(float) || inputType == typeof(double);

			if (name.StartsWith("ReplaceNaN", StringComparison.Ordinal))
			{
				return isFloatingPoint;
			}

			if (name == nameof(ArrayExtensionsFastReplaceBenchmark<byte>.ReplaceVector256XorRoundTrip))
			{
				return !isFloatingPoint;
			}

			return name is nameof(ArrayExtensionsFastReplaceBenchmark<byte>.ReplaceManagedForRoundTrip)
				or nameof(ArrayExtensionsFastReplaceBenchmark<byte>.ReplaceSpanRoundTrip)
				or nameof(ArrayExtensionsFastReplaceBenchmark<byte>.ReplaceVector256RoundTrip)
				or nameof(ArrayExtensionsFastReplaceBenchmark<byte>.ReplaceVector256Unrolled4RoundTrip)
				or nameof(ArrayExtensionsFastReplaceBenchmark<byte>.ReplaceVector256Unrolled2RoundTrip)
				or nameof(ArrayExtensionsFastReplaceBenchmark<byte>.ReplaceVector256Unrolled8RoundTrip)
				or nameof(ArrayExtensionsFastReplaceBenchmark<byte>.ReplaceVector256OverlapRoundTrip)
				or nameof(ArrayExtensionsFastReplaceBenchmark<byte>.ReplaceVector256BlockSkipRoundTrip)
				or nameof(ArrayExtensionsFastReplaceBenchmark<byte>.ReplaceVector256ExplicitBlendRoundTrip);
		}));
	}
}
