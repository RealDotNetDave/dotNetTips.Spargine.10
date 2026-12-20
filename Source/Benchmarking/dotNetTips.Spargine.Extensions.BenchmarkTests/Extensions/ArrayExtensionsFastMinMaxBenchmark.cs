// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-14-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-19-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsFastMinMaxBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Numerics;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Filters;

using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Measures FastMinMax performance across large numeric arrays.
/// </summary>
[BenchmarkCategory(Categories.Collections)]
[Config(typeof(MinMaxConfig))]
[MemoryDiagnoser]
public class ArrayExtensionsFastMinMaxBenchmark : Benchmark
{
	private const int DiagnosticSize = 8192;
	private double[] _doubleNaN = default!;
	private double[] _doubleZero = default!;
	private byte[] _minMaxByteArray = default!;
	private double[] _minMaxDoubleArray = default!;
	private int[] _minMaxInt32Array = default!;
	private float[] _minMaxSingleArray = default!;
	private float[] _singleNaN = default!;
	private float[] _singleZero = default!;

	/// <summary>
	/// Gets or sets the number of elements in the benchmark arrays.
	/// </summary>
	[Params(64, 128, 256, 512, 1024, 2048, 4096, 8192)]
	public int Count { get; set; }

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": byte[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastMinMax")]
	public void FastMinMaxByte()
	{
		this.Consume(this._minMaxByteArray.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": byte[] - Enumerable.Min/Max")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMaxByteEnumerable()
	{
		var result = (Minimum: Enumerable.Min(this._minMaxByteArray), Maximum: Enumerable.Max(this._minMaxByteArray));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": byte[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMaxByteForLoop()
	{
		var array = this._minMaxByteArray;
		var minimum = array[0];
		var maximum = minimum;

		for (var index = 1; index < array.Length; index++)
		{
			var value = array[index];
			minimum = Math.Min(minimum, value);
			maximum = Math.Max(maximum, value);
		}

		this.Consume((Minimum: minimum, Maximum: maximum));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": double[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastMinMax")]
	public void FastMinMaxDouble()
	{
		this.Consume(this._minMaxDoubleArray.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": double[] - Enumerable.Min/Max")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMaxDoubleEnumerable()
	{
		var result = (Minimum: Enumerable.Min(this._minMaxDoubleArray), Maximum: Enumerable.Max(this._minMaxDoubleArray));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": double[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMaxDoubleForLoop()
	{
		var array = this._minMaxDoubleArray;
		var minimum = array[0];
		var maximum = minimum;

		for (var index = 1; index < array.Length; index++)
		{
			var value = array[index];
			minimum = Math.Min(minimum, value);
			maximum = Math.Max(maximum, value);
		}

		this.Consume((Minimum: minimum, Maximum: maximum));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": double[] - Spargine, one NaN")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastMinMax", "FastMinMaxDiagnostics")]
	public void FastMinMaxDoubleNaN()
	{
		this.Consume(this._doubleNaN.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": double[] - Spargine, signed zero minimum")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastMinMax", "FastMinMaxDiagnostics")]
	public void FastMinMaxDoubleZeroMinimum()
	{
		this.Consume(this._doubleZero.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": int[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastMinMax")]
	public void FastMinMaxInt32()
	{
		this.Consume(this._minMaxInt32Array.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": int[] - Enumerable.Min/Max")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMaxInt32Enumerable()
	{
		var result = (Minimum: Enumerable.Min(this._minMaxInt32Array), Maximum: Enumerable.Max(this._minMaxInt32Array));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": int[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMaxInt32ForLoop()
	{
		var array = this._minMaxInt32Array;
		var minimum = array[0];
		var maximum = minimum;

		for (var index = 1; index < array.Length; index++)
		{
			var value = array[index];
			minimum = Math.Min(minimum, value);
			maximum = Math.Max(maximum, value);
		}

		this.Consume((Minimum: minimum, Maximum: maximum));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": float[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastMinMax")]
	public void FastMinMaxSingle()
	{
		this.Consume(this._minMaxSingleArray.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": float[] - Enumerable.Min/Max")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMaxSingleEnumerable()
	{
		var result = (Minimum: Enumerable.Min(this._minMaxSingleArray), Maximum: Enumerable.Max(this._minMaxSingleArray));
		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": float[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, Categories.ForComparison, "FastMinMax")]
	public void FastMinMaxSingleForLoop()
	{
		var array = this._minMaxSingleArray;
		var minimum = array[0];
		var maximum = minimum;

		for (var index = 1; index < array.Length; index++)
		{
			var value = array[index];
			minimum = MathF.Min(minimum, value);
			maximum = MathF.Max(maximum, value);
		}

		this.Consume((Minimum: minimum, Maximum: maximum));
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": float[] - Spargine, one NaN")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastMinMax", "FastMinMaxDiagnostics")]
	public void FastMinMaxSingleNaN()
	{
		this.Consume(this._singleNaN.FastMinMax());
	}

	[Benchmark(Description = nameof(ArrayExtensions.FastMinMax) + ": float[] - Spargine, signed zero minimum")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastMinMax", "FastMinMaxDiagnostics")]
	public void FastMinMaxSingleZeroMinimum()
	{
		this.Consume(this._singleZero.FastMinMax());
	}

	public override void Setup()
	{
		base.Setup();

		// Preserve the original random sequence for comparisons with earlier runs.
		ArgumentOutOfRangeException.ThrowIfLessThan(this.Count, 1);
		var random = new Random(12345);
		this._minMaxByteArray = new byte[this.Count];
		this._minMaxInt32Array = new int[this.Count];
		this._minMaxSingleArray = new float[this.Count];
		this._minMaxDoubleArray = new double[this.Count];

		random.NextBytes(this._minMaxByteArray);

		for (var index = 0; index < this.Count; index++)
		{
			this._minMaxInt32Array[index] = random.Next(int.MinValue, int.MaxValue);
			this._minMaxSingleArray[index] = (float)(random.NextDouble() * 20000.0 - 10000.0);
			this._minMaxDoubleArray[index] = random.NextDouble() * 20000.0 - 10000.0;
		}

		// Validate outside the measured methods; inputs are finite and contain no negative zero.
		if (this._minMaxByteArray.FastMinMax() != (Enumerable.Min(this._minMaxByteArray), Enumerable.Max(this._minMaxByteArray)))
		{
			throw new InvalidOperationException("FastMinMax validation failed for byte[].");
		}

		if (this._minMaxInt32Array.FastMinMax() != (Enumerable.Min(this._minMaxInt32Array), Enumerable.Max(this._minMaxInt32Array)))
		{
			throw new InvalidOperationException("FastMinMax validation failed for int[].");
		}

		if (this._minMaxSingleArray.FastMinMax() != (Enumerable.Min(this._minMaxSingleArray), Enumerable.Max(this._minMaxSingleArray)))
		{
			throw new InvalidOperationException("FastMinMax validation failed for float[].");
		}

		if (this._minMaxDoubleArray.FastMinMax() != (Enumerable.Min(this._minMaxDoubleArray), Enumerable.Max(this._minMaxDoubleArray)))
		{
			throw new InvalidOperationException("FastMinMax validation failed for double[].");
		}

		if (this.Count == DiagnosticSize)
		{
			(this._singleZero, this._singleNaN) = CreateDiagnosticArrays(this._minMaxSingleArray);
			(this._doubleZero, this._doubleNaN) = CreateDiagnosticArrays(this._minMaxDoubleArray);
		}
	}

	private static (T[] Zero, T[] NaN) CreateDiagnosticArrays<T>(T[] source)
		where T : unmanaged, IFloatingPointIeee754<T>
	{
		var zeros = new T[source.Length];
		var nan = (T[])source.Clone();

		for (var index = 0; index < source.Length; index++)
		{
			zeros[index] = T.Abs(source[index]) + T.One;
		}

		zeros[0] = T.Zero;
		zeros[^1] = T.NegativeZero;
		nan[source.Length / 2] = T.NaN;

		// Check the sign of a zero extremum and NaN propagation outside timing.
		// LINQ can produce different results on these inputs.
		ValidateFloatingPoint(zeros);
		ValidateFloatingPoint(nan);

		// Exercise a scalar tail without adding any timed parameter combinations.
		var tail = new T[65];
		Array.Fill(tail, T.One);
		tail[^1] = T.NegativeZero;
		ValidateFloatingPoint(tail);
		tail[^1] = T.NaN;
		ValidateFloatingPoint(tail);

		return (zeros, nan);
	}

	private static void ValidateFloatingPoint<T>(T[] array)
		where T : unmanaged, IFloatingPointIeee754<T>
	{
		var minimum = array[0];
		var maximum = minimum;

		for (var index = 1; index < array.Length; index++)
		{
			minimum = T.Min(minimum, array[index]);
			maximum = T.Max(maximum, array[index]);
		}

		var actual = array.FastMinMax();

		if (!SameValue(minimum, actual.Minimum) || !SameValue(maximum, actual.Maximum))
		{
			throw new InvalidOperationException($"FastMinMax failed for {typeof(T).Name}[{array.Length}]. Expected ({minimum}, {maximum}), received {actual}.");
		}

		static bool SameValue(T expected, T observed)
		{
			return expected.Equals(observed) && (!T.IsZero(expected) || T.IsNegative(expected) == T.IsNegative(observed));
		}
	}

	/// <summary>
	/// Set SPARGINE_FASTMINMAX_QUICK=1 before discovery to run only six floating-point
	/// cases per job. The regular run keeps its original 96 cases.
	/// </summary>
	private sealed class MinMaxConfig : ManualConfig
	{
		public MinMaxConfig()
		{
			var quick = Environment.GetEnvironmentVariable("SPARGINE_FASTMINMAX_QUICK") == "1";

			_ = this.AddFilter(new SimpleFilter(benchmark =>
			{
				var method = benchmark.Descriptor.WorkloadMethod.Name;
				var diagnostic = method is nameof(FastMinMaxDoubleNaN) or nameof(FastMinMaxDoubleZeroMinimum)
					or nameof(FastMinMaxSingleNaN) or nameof(FastMinMaxSingleZeroMinimum);

				if (!quick)
				{
					return !diagnostic;
				}

				return (int)benchmark.Parameters[nameof(Count)] == DiagnosticSize &&
					(diagnostic || method is nameof(FastMinMaxDouble) or nameof(FastMinMaxSingle));
			}));
		}
	}
}
