// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : David McCarter
// Created          : 12-25-2026
// ***********************************************************************
using System.Threading.Tasks.Dataflow;

using BenchmarkDotNet.Attributes;

using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Tester.Models.RefTypes;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

[MemoryDiagnoser]
[BenchmarkCategory(Categories.Collections)]
public class DataflowExtensionsBenchmark : LargeCollectionBenchmark
{
	private const int BatchSize = 128;
	private Person[] _people = default!;

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public async Task DistributeChunk()
	{
		await this.RunAsync(2, 4).ConfigureAwait(false);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public async Task DistributeConcurrentSlices()
	{
		await this.RunAsync(4, 4).ConfigureAwait(false);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public async Task DistributeIndividualSlices()
	{
		await this.RunAsync(5, 4).ConfigureAwait(false);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public async Task DistributeManualSlices()
	{
		await this.RunAsync(3, 4).ConfigureAwait(false);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading)]
	public async Task FastDistributeAsync()
	{
		await this.RunAsync(0, 4).ConfigureAwait(false);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading)]
	public async Task SendAllAsync()
	{
		await this.RunIndividualAsync(true).ConfigureAwait(false);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public async Task SendAllManual()
	{
		await this.RunIndividualAsync(false).ConfigureAwait(false);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading)]
	public async Task SendBatchesAsync()
	{
		await this.RunAsync(1, 1).ConfigureAwait(false);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public async Task SendBatchesChunk()
	{
		await this.RunAsync(2, 1).ConfigureAwait(false);
	}

	[Benchmark]
	[BenchmarkCategory(Categories.Threading, Categories.ForComparison)]
	public async Task SendBatchesManualSlices()
	{
		await this.RunAsync(3, 1).ConfigureAwait(false);
	}
	public override void Setup()
	{
		base.Setup();
		this._people = this.GetPersonRefArray();
	}
	private static ExecutionDataflowBlockOptions Options() => new() { BoundedCapacity = 32, MaxDegreeOfParallelism = 1 };
	private static async Task SendAsync<T>(ITargetBlock<T> target, T item)
	{
		if (!await target.SendAsync(item).ConfigureAwait(false))
		{
			throw new InvalidOperationException("Target declined message.");
		}
	}
	private static string Transform(Person person) => string.Concat(person.FirstName, " ", person.LastName).ToUpperInvariant();
	private async Task RunAsync(int strategy, int branches)
	{
		var results = new string[branches][];
		var counts = new int[branches];
		var targets = new ActionBlock<ReadOnlyMemory<Person>>[branches];

		for (var branch = 0; branch < branches; branch++)
		{
			var index = branch;
			results[index] = new string[this._people.Length];
			targets[index] = new ActionBlock<ReadOnlyMemory<Person>>(batch =>
			{
				foreach (var person in batch.Span)
				{
					results[index][counts[index]++] = Transform(person);
				}
			}, Options());
		}

		if (strategy == 0)
		{
			await this._people.FastDistributeAsync(targets, BatchSize).ConfigureAwait(false);
		}
		else if (strategy == 1)
		{
			await targets[0].SendBatchesAsync(this._people, BatchSize).ConfigureAwait(false);
		}
		else if (strategy == 2)
		{
			foreach (var batch in this._people.Chunk(BatchSize))
			{
				foreach (var target in targets)
				{
					await SendAsync(target, (ReadOnlyMemory<Person>)batch).ConfigureAwait(false);
				}
			}
		}
		else
		{
			var size = strategy == 5 ? 1 : BatchSize;
			for (var offset = 0; offset < this._people.Length; offset += size)
			{
				ReadOnlyMemory<Person> batch = this._people.AsMemory(offset, Math.Min(size, this._people.Length - offset));
				if (strategy == 4)
				{
					await Task.WhenAll(targets.Select(target => SendAsync(target, batch))).ConfigureAwait(false);
				}
				else
				{
					foreach (var target in targets)
					{
						await SendAsync(target, batch).ConfigureAwait(false);
					}
				}
			}
		}

		foreach (var target in targets)
		{
			target.Complete();
		}

		await Task.WhenAll(targets.Select(static target => target.Completion)).ConfigureAwait(false);
		if (counts.Any(count => count != this._people.Length))
		{
			throw new InvalidOperationException("Incomplete delivery.");
		}

		this.Consume(results);
	}
	private async Task RunIndividualAsync(bool useExtension)
	{
		var result = new string[this._people.Length];
		var index = 0;
		var target = new ActionBlock<Person>(person => { result[index++] = Transform(person); }, Options());
		if (useExtension)
		{
			await target.SendAllAsync(this._people).ConfigureAwait(false);
		}
		else
		{
			foreach (var person in this._people)
			{
				await SendAsync(target, person).ConfigureAwait(false);
			}
		}

		target.Complete();
		await target.Completion.ConfigureAwait(false);
		if (index != result.Length)
		{
			throw new InvalidOperationException("Incomplete delivery.");
		}

		this.Consume(result);
	}
}
