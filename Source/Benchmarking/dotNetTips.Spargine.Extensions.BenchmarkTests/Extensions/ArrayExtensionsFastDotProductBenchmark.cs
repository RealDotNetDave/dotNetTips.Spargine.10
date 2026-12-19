// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-15-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-18-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsFastDotProductBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary></summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
public class ArrayExtensionsFastDotProductBenchmark : Benchmark
{
	private byte[] _byteLeft = default!;
	private byte[] _byteRight = default!;
	private double[] _doubleLeft = default!;
	private double[] _doubleRight = default!;
	private int[] _int32Left = default!;
	private int[] _int32Right = default!;
	private float[] _singleLeft = default!;
	private float[] _singleRight = default!;

	[Params(64, 128, 256, 512, 1024, 1025, 2048, 4096, 8192)]
	public int Count { get; set; }

	[Benchmark(Description = "FastDotProduct: byte[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct")]
	public void FastDotProduct_Byte()
	{
		this.Consume(this._byteLeft.FastDotProduct(this._byteRight));
	}

	[Benchmark(Description = "FastDotProduct: byte[] - Enumerable.Zip and Aggregate")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Byte_Enumerable()
	{
		var result = this._byteLeft.Zip(this._byteRight, static (first, second) => (long)first * second)
			.Aggregate(0L, static (sum, product) => unchecked(sum + product));

		this.Consume(result);
	}

	[Benchmark(Description = "FastDotProduct: byte[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Byte_ForLoop()
	{
		var left = this._byteLeft;
		var right = this._byteRight;
		var sum = 0L;

		for (var index = 0; index < left.Length; index++)
		{
			sum = unchecked(sum + ((long)left[index] * right[index]));
		}

		this.Consume(sum);
	}

	[Benchmark(Description = "FastDotProduct: double[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct")]
	public void FastDotProduct_Double()
	{
		this.Consume(this._doubleLeft.FastDotProduct(this._doubleRight));
	}

	[Benchmark(Description = "FastDotProduct: double[] - Enumerable.Zip and Aggregate")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Double_Enumerable()
	{
		var result = this._doubleLeft.Zip(this._doubleRight, static (first, second) => first * second)
			.Aggregate(0d, static (sum, product) => sum + product);

		this.Consume(result);
	}

	[Benchmark(Description = "FastDotProduct: double[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Double_ForLoop()
	{
		var left = this._doubleLeft;
		var right = this._doubleRight;
		var sum = 0d;

		for (var index = 0; index < left.Length; index++)
		{
			sum += left[index] * right[index];
		}

		this.Consume(sum);
	}

	[Benchmark(Description = "FastDotProduct: int[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct")]
	public void FastDotProduct_Int32()
	{
		this.Consume(this._int32Left.FastDotProduct(this._int32Right));
	}

	[Benchmark(Description = "FastDotProduct: int[] - Enumerable.Zip and Aggregate")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Int32_Enumerable()
	{
		var result = this._int32Left.Zip(this._int32Right, static (first, second) => (long)first * second)
			.Aggregate(0L, static (sum, product) => unchecked(sum + product));

		this.Consume(result);
	}

	[Benchmark(Description = "FastDotProduct: int[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Int32_ForLoop()
	{
		var left = this._int32Left;
		var right = this._int32Right;
		var sum = 0L;

		for (var index = 0; index < left.Length; index++)
		{
			sum = unchecked(sum + ((long)left[index] * right[index]));
		}

		this.Consume(sum);
	}

	[Benchmark(Description = "FastDotProduct: float[] - Spargine")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct")]
	public void FastDotProduct_Single()
	{
		this.Consume(this._singleLeft.FastDotProduct(this._singleRight));
	}

	[Benchmark(Description = "FastDotProduct: float[] - Enumerable.Zip and Aggregate")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Single_Enumerable()
	{
		var result = this._singleLeft.Zip(this._singleRight, static (first, second) => first * second)
			.Aggregate(0f, static (sum, product) => sum + product);

		this.Consume(result);
	}

	[Benchmark(Description = "FastDotProduct: float[] - Managed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Single_ForLoop()
	{
		var left = this._singleLeft;
		var right = this._singleRight;
		var sum = 0f;

		for (var index = 0; index < left.Length; index++)
		{
			sum += left[index] * right[index];
		}

		this.Consume(sum);
	}

#if SPARGINE_TENSOR_BENCHMARKS
	// Enable only after referencing a compatible System.Numerics.Tensors package.
	[Benchmark(Description = "FastDotProduct: double[] - TensorPrimitives.Dot")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Double_TensorPrimitives()
	{
		this.Consume(System.Numerics.Tensors.TensorPrimitives.Dot<double>(this._doubleLeft, this._doubleRight));
	}

	[Benchmark(Description = "FastDotProduct: float[] - TensorPrimitives.Dot")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType, "FastDotProduct", Categories.ForComparison)]
	public void FastDotProduct_Single_TensorPrimitives()
	{
		this.Consume(System.Numerics.Tensors.TensorPrimitives.Dot<float>(this._singleLeft, this._singleRight));
	}
#endif

	public override void Setup()
	{
		base.Setup();

		var random = new Random(12345);
		this._byteLeft = new byte[this.Count];
		this._byteRight = new byte[this.Count];
		this._doubleLeft = new double[this.Count];
		this._doubleRight = new double[this.Count];
		this._int32Left = new int[this.Count];
		this._int32Right = new int[this.Count];
		this._singleLeft = new float[this.Count];
		this._singleRight = new float[this.Count];

		// Use binary fractions so all floating-point products and sums are exact at the tested sizes.
		for (var index = 0; index < this.Count; index++)
		{
			this._byteLeft[index] = (byte)random.Next(0, 256);
			this._byteRight[index] =(byte)random.Next(0, 256);
			this._doubleLeft[index] = random.Next(-16, 17) / 8d;
			this._doubleRight[index] = random.Next(-16, 17) / 8d;
			this._int32Left[index] = random.Next(-100000, 100001);
			this._int32Right[index] = random.Next(-100000, 100001);
			this._singleLeft[index] = random.Next(-16, 17) / 8f;
			this._singleRight[index] = random.Next(-16, 17) / 8f;
		}

		var expectedByte = this._byteLeft.Zip(this._byteRight, static (first, second) => (long)first * second)
			.Aggregate(0L, static (sum, product) => unchecked(sum + product));

		if (this._byteLeft.FastDotProduct(this._byteRight) != expectedByte)
		{
			throw new InvalidOperationException("FastDotProduct validation failed for byte arrays.");
		}

		var expectedDouble = this._doubleLeft.Zip(this._doubleRight, static (first, second) => first * second)
			.Aggregate(0d, static (sum, product) => sum + product);

		if (this._doubleLeft.FastDotProduct(this._doubleRight) != expectedDouble)
		{
			throw new InvalidOperationException("FastDotProduct validation failed for double arrays.");
		}

		var expectedInt32 = this._int32Left.Zip(this._int32Right, static (first, second) => (long)first * second)
			.Aggregate(0L, static (sum, product) => unchecked(sum + product));

		if (this._int32Left.FastDotProduct(this._int32Right) != expectedInt32)
		{
			throw new InvalidOperationException("FastDotProduct validation failed for int arrays.");
		}

		var expectedSingle = this._singleLeft.Zip(this._singleRight, static (first, second) => first * second)
			.Aggregate(0f, static (sum, product) => sum + product);

		if (this._singleLeft.FastDotProduct(this._singleRight) != expectedSingle)
		{
			throw new InvalidOperationException("FastDotProduct validation failed for float arrays.");
		}

		ValidateDotProductBoundaries();

#if SPARGINE_TENSOR_BENCHMARKS
		AssertEqual(expectedDouble, System.Numerics.Tensors.TensorPrimitives.Dot<double>(this._doubleLeft, this._doubleRight), "Double TensorPrimitives");
		AssertEqual(expectedSingle, System.Numerics.Tensors.TensorPrimitives.Dot<float>(this._singleLeft, this._singleRight), "Single TensorPrimitives");
#endif
	}

	private static void AssertEqual<T>(T expected, T actual, string scenario)
		where T : IEquatable<T>
	{
		if (!expected.Equals(actual))
		{
			throw new InvalidOperationException($"FastDotProduct validation failed ({scenario}): expected {expected}, actual {actual}.");
		}
	}

	private static void AssertThrows<TException>(Action action, string scenario)
		where TException : Exception
	{
		try
		{
			action();
		}
		catch (Exception ex) when (ex.GetType() == typeof(TException))
		{
			return;
		}

		throw new InvalidOperationException($"FastDotProduct validation failed ({scenario}): expected {typeof(TException).Name}.");
	}

	/// <summary>
	/// Runs untimed checks at scalar, vector, unroll, tail, and byte-reduction boundaries.
	/// Signed integer accumulation is explicitly modulo 2^64. Floating-point checks
	/// use exact binary fractions or controlled IEEE special values, not bitwise
	/// equality against arbitrary sequential sums.
	/// </summary>
	private static void ValidateDotProductBoundaries()
	{
		int[] lengths = [0, 1, 3, 4, 5, 7, 8, 9, 15, 16, 17, 31, 32, 33, 63, 64, 65,
			127, 128, 129, 255, 256, 257, 1023, 1024, 1025, 8191, 8192, 8193,
			32767, 32768, 32769, 65536, 65537];
		foreach (var length in lengths)
		{
			var bytes = new byte[length];
			var bytesRight = new byte[length];
			Array.Fill(bytes, byte.MaxValue);
			Array.Fill(bytesRight, byte.MaxValue);
			AssertEqual(65025L * length, bytes.FastDotProduct(bytesRight), $"Byte.MaxValue, {length}");

			var ints = new int[length];
			var intsRight = new int[length];
			Array.Fill(ints, int.MinValue);
			Array.Fill(intsRight, int.MinValue);
			AssertEqual(unchecked((long)int.MinValue * int.MinValue * length),
				ints.FastDotProduct(intsRight), $"Int32 wraparound, {length}");

			// Distinct patterns force signed products in both even and odd lanes.
			// Include asymmetric signs, a zero, and arbitrary scalar tail elements.
			long expected = 0;
			for (var index = 0; index < length; index++)
			{
				ints[index] = (index % 4) switch { 0 => int.MinValue, 1 => int.MaxValue, 2 => -123456789, _ => 0 };
				intsRight[index] = (index % 5) switch { 0 => int.MaxValue, 1 => -1, 2 => int.MinValue, 3 => 12345, _ => 0 };
				expected = unchecked(expected + ((long)ints[index] * intsRight[index]));
			}

			AssertEqual(expected, ints.FastDotProduct(intsRight), $"Signed Int32 mixed extremes, {length}");

			var singles = new float[length];
			var singlesRight = new float[length];
			var doubles = new double[length];
			var doublesRight = new double[length];
			double exact = 0;
			for (var index = 0; index < length; index++)
			{
				var x = ((index % 9) - 4) / 8d;
				var y = ((index % 7) - 3) / 8d;
				singles[index] = (float)x;
				singlesRight[index] = (float)y;
				doubles[index] = x;
				doublesRight[index] = y;
				exact += x * y;
			}

			AssertEqual((float)exact, singles.FastDotProduct(singlesRight), $"Single exact fractions, {length}");
			AssertEqual(exact, doubles.FastDotProduct(doublesRight), $"Double exact fractions, {length}");

			// Subnormals multiplied by one are exactly representable in these sums.
			Array.Fill(singles, float.Epsilon);
			Array.Fill(singlesRight, 1f);
			Array.Fill(doubles, double.Epsilon);
			Array.Fill(doublesRight, 1d);
			AssertEqual(float.Epsilon * length, singles.FastDotProduct(singlesRight), $"Single subnormals, {length}");
			AssertEqual(double.Epsilon * length, doubles.FastDotProduct(doublesRight), $"Double subnormals, {length}");
		}

		// Exercise special values through both scalar and SIMD paths.
		foreach (var length in new[] { 1, 64, 65, 256, 8192 })
		{
			var x = new float[length];
			var y = new float[length];
			var a = new double[length];
			var b = new double[length];
			Array.Fill(y, 1f);
			Array.Fill(b, 1d);

			x[length - 1] = float.NaN;
			a[length - 1] = double.NaN;
			AssertEqual(float.NaN, x.FastDotProduct(y), $"Single NaN, {length}");
			AssertEqual(double.NaN, a.FastDotProduct(b), $"Double NaN, {length}");
			x[length - 1] = float.PositiveInfinity;
			a[length - 1] = double.PositiveInfinity;
			AssertEqual(float.PositiveInfinity, x.FastDotProduct(y), $"Single positive infinity, {length}");
			AssertEqual(double.PositiveInfinity, a.FastDotProduct(b), $"Double positive infinity, {length}");
			x[length - 1] = float.NegativeInfinity;
			a[length - 1] = double.NegativeInfinity;
			AssertEqual(float.NegativeInfinity, x.FastDotProduct(y), $"Single negative infinity, {length}");
			AssertEqual(double.NegativeInfinity, a.FastDotProduct(b), $"Double negative infinity, {length}");

			if (length > 1)
			{
				x[0] = float.PositiveInfinity;
				a[0] = double.PositiveInfinity;
				AssertEqual(float.NaN, x.FastDotProduct(y), $"Single mixed infinities, {length}");
				AssertEqual(double.NaN, a.FastDotProduct(b), $"Double mixed infinities, {length}");
			}

			Array.Fill(x, float.MaxValue);
			Array.Fill(y, 2f);
			Array.Fill(a, double.MaxValue);
			Array.Fill(b, 2d);
			AssertEqual(float.PositiveInfinity, x.FastDotProduct(y), $"Single overflow, {length}");
			AssertEqual(double.PositiveInfinity, a.FastDotProduct(b), $"Double overflow, {length}");
		}

		AssertThrows<ArgumentNullException>(() => ((byte[])null!).FastDotProduct([]), "Null Byte left");
		AssertThrows<ArgumentNullException>(() => ((int[])null!).FastDotProduct([]), "Null Int32 left");
		AssertThrows<ArgumentNullException>(() => ((float[])null!).FastDotProduct([]), "Null Single left");
		AssertThrows<ArgumentNullException>(() => ((double[])null!).FastDotProduct([]), "Null Double left");
		AssertThrows<ArgumentNullException>(() => Array.Empty<byte>().FastDotProduct(null!), "Null Byte right");
		AssertThrows<ArgumentNullException>(() => Array.Empty<int>().FastDotProduct(null!), "Null Int32 right");
		AssertThrows<ArgumentNullException>(() => Array.Empty<float>().FastDotProduct(null!), "Null Single right");
		AssertThrows<ArgumentNullException>(() => Array.Empty<double>().FastDotProduct(null!), "Null Double right");
		AssertThrows<ArgumentException>(() => Array.Empty<byte>().FastDotProduct([1]), "Unequal Byte lengths");
		AssertThrows<ArgumentException>(() => Array.Empty<int>().FastDotProduct([1]), "Unequal Int32 lengths");
		AssertThrows<ArgumentException>(() => Array.Empty<float>().FastDotProduct([1]), "Unequal Single lengths");
		AssertThrows<ArgumentException>(() => Array.Empty<double>().FastDotProduct([1]), "Unequal Double lengths");
	}
}
