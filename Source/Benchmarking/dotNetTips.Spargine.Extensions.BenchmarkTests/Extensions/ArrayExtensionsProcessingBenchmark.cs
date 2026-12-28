// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-25-2026
// ***********************************************************************
using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Tester.Models.RefTypes;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

[MemoryDiagnoser]
[BenchmarkCategory(Categories.Collections)]
public class ArrayExtensionsProcessingBenchmark : LargeCollectionBenchmark
{
	private const int BatchSize = 128;
	private Person[] _people = default!;

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public void BatchChunk()
	{
		var batches = this._people.Chunk(BatchSize).Select(static batch => (ReadOnlyMemory<Person>)batch);
		var count = 0;

		foreach (var batch in batches)
		{
			count += batch.Length;
		}

		if (count != this._people.Length)
		{
			throw new InvalidOperationException();
		}

		this.Consume(count);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public void BatchManualSlice()
	{
		var batches = this.Slices();
		var count = 0;

		foreach (var batch in batches)
		{
			count += batch.Length;
		}

		if (count != this._people.Length)
		{
			throw new InvalidOperationException();
		}

		this.Consume(count);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public void DistributeParallel()
	{
		var results = new int[4];
		var consumers = new Action<Person>[results.Length];

		for (var branch = 0; branch < consumers.Length; branch++)
		{
			var index = branch;
			consumers[index] = person => results[index] += Transform(person).Length;
		}

		_ = Parallel.ForEach(consumers, Options(), consumer =>
		{
			foreach (var person in this._people)
			{
				consumer(person);
			}
		});
		this.Consume(results);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public void DistributeSequential()
	{
		var results = new int[4];
		var consumers = new Action<Person>[results.Length];

		for (var branch = 0; branch < consumers.Length; branch++)
		{
			var index = branch;
			consumers[index] = person => results[index] += Transform(person).Length;
		}

		foreach (var consumer in consumers)
		{
			foreach (var person in this._people)
			{
				consumer(person);
			}
		}

		this.Consume(results);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading)]
	public void FastBatch()
	{
		var batches = this._people.FastBatch(BatchSize);
		var count = 0;

		foreach (var batch in batches)
		{
			count += batch.Length;
		}

		if (count != this._people.Length)
		{
			throw new InvalidOperationException();
		}

		this.Consume(count);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading)]
	public void FastDistribute()
	{
		var results = new int[4];
		var consumers = new Action<Person>[results.Length];

		for (var branch = 0; branch < consumers.Length; branch++)
		{
			var index = branch;
			consumers[index] = person => results[index] += Transform(person).Length;
		}

		this._people.FastDistribute(consumers);

		this.Consume(results);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading)]
	public async Task FastProcessorAsync()
	{
		var checksum = 0;

		Func<Person, CancellationToken, ValueTask> action = async (person, token) =>
		{
			var value = await TransformAsync(person, token).ConfigureAwait(false);
			_ = Interlocked.Add(ref checksum, value.Length);
		};

		await this._people.FastProcessorAsync(action).ConfigureAwait(false);

		this.Consume(checksum);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading)]
	public void FastTransform()
	{
		this.Consume(this._people.FastTransform(Transform));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading)]
	public async Task FastTransformAsync()
	{
		this.Consume(await this._people.FastTransformAsync(TransformAsync).ConfigureAwait(false));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading)]
	public void FastTransformParallel()
	{
		this.Consume(this._people.FastTransform(Transform, parallelThreshold: 1));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading)]
	public void FastTransformSequential()
	{
		this.Consume(this._people.FastTransform(Transform, maxDegreeOfParallelism: 1));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public async Task ProcessorParallelForEachAsync()
	{
		var checksum = 0;
		Func<Person, CancellationToken, ValueTask> action = async (person, token) =>
		{
			var value = await TransformAsync(person, token).ConfigureAwait(false);
			_ = Interlocked.Add(ref checksum, value.Length);
		};

		await Parallel.ForEachAsync(this._people, Options(), action).ConfigureAwait(false);

		this.Consume(checksum);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public async Task ProcessorSequentialAsync()
	{
		var checksum = 0;

		Func<Person, CancellationToken, ValueTask> action = async (person, token) =>
		{
			var value = await TransformAsync(person, token).ConfigureAwait(false);
			_ = Interlocked.Add(ref checksum, value.Length);
		};

		foreach (var person in this._people)
		{
			await action(person, default).ConfigureAwait(false);
		}

		this.Consume(checksum);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public async Task ProcessorWhenAll()
	{
		var checksum = 0;

		Func<Person, CancellationToken, ValueTask> action = async (person, token) =>
		{
			var value = await TransformAsync(person, token).ConfigureAwait(false);
			_ = Interlocked.Add(ref checksum, value.Length);
		};

		await Task.WhenAll(this._people.Select(person => action(person, default).AsTask())).ConfigureAwait(false);

		this.Consume(checksum);
	}
	public override void Setup()
	{
		base.Setup();
		this._people = this.GetPersonRefArray();
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public void TransformConvertAll()
	{
		this.Consume(Array.ConvertAll(this._people, Transform));
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public void TransformLinq()
	{
		this.Consume(this._people.Select(Transform).ToArray());
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public void TransformParallelFor()
	{
		var result = new string[this._people.Length];

		_ = Parallel.For(0, result.Length, Options(), index => result[index] = Transform(this._people[index]));

		this.Consume(result);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public async Task TransformParallelForEachAsync()
	{
		var result = new string[this._people.Length];

		await Parallel.ForEachAsync(Enumerable.Range(0, result.Length), Options(), async (index, token) =>
		{
			result[index] = await TransformAsync(this._people[index], token).ConfigureAwait(false);
		}).ConfigureAwait(false);

		this.Consume(result);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public void TransformPlinq()
	{
		this.Consume(this._people.AsParallel().AsOrdered().Select(Transform).ToArray());
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public async Task TransformSequentialAsync()
	{
		var result = new string[this._people.Length];

		for (var index = 0; index < result.Length; index++)
		{
			result[index] = await TransformAsync(this._people[index], default).ConfigureAwait(false);
		}

		this.Consume(result);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public async Task TransformWhenAll()
	{
		this.Consume(await Task.WhenAll(this._people.Select(static person => TransformAsync(person, default).AsTask())).ConfigureAwait(false));
	}
	private static ParallelOptions Options() => new() { MaxDegreeOfParallelism = Environment.ProcessorCount };
	private static string Transform(Person person) => string.Concat(person.FirstName, " ", person.LastName).ToUpperInvariant();
	private static async ValueTask<string> TransformAsync(Person person, CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		await Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
		return Transform(person);
	}

	private IEnumerable<ReadOnlyMemory<Person>> Slices()
	{
		for (var offset = 0; offset < this._people.Length; offset += BatchSize)
		{
			yield return this._people.AsMemory(offset, Math.Min(BatchSize, this._people.Length - offset));
		}
	}
}
