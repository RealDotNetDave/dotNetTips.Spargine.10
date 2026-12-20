// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : Copilot Agent
// Created          : 05-08-2026
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-19-2026
// ***********************************************************************
// <copyright file="ArrayExtensionsMutatingCollectionBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary>
// Measures operations that return new arrays and in-place phone updates.
// Each phone benchmark restores the original phone number on its second pass.
// </summary>
// ***********************************************************************

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnostics.Windows.Configs;
using BenchmarkDotNet.Filters;

using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Tester.Models.RefTypes;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Measures array additions, removals, upsert misses and phone updates.
/// Set SPARGINE_MUTATING_QUICK=1 to run six selected cases per job.
/// </summary>
[Config(typeof(QuickRunConfig))]
[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
[TailCallDiagnoser]
public class ArrayExtensionsMutatingCollectionBenchmark : LargeCollectionBenchmark
{
	private const string OriginalPhone = "5555555555";
	private const string UpdatedPhone = "5555555556";
	private Person[] _peopleForProcessing = default!;
	private PersonRecord[] _personRecordArray = default!;
	private Person[] _personRefArray = default!;
	private Spargine.Tester.Models.ValueTypes.Person[] _personValArray = default!;

	[Benchmark(Description = nameof(ArrayExtensions.AddFirst) + ": Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void AddFirstRef()
	{
		var result = this._personRefArray.AddFirst(this.PersonRef01);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.AddFirst) + ": Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void AddFirstVal()
	{
		var result = this._personValArray.AddFirst(this.PersonVal01);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.AddLast) + ": Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void AddLastRef()
	{
		var result = this._personRefArray.AddLast(this.PersonRef02);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.AddLast) + ": Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void AddLastVal()
	{
		var result = this._personValArray.AddLast(this.PersonVal02);

		this.Consume(result);
	}

	// Count one complete traversal as an operation. Both traversals change every
	// phone number so repeated invocations cannot take the setter's equality shortcut.
	[Benchmark(OperationsPerInvoke = 2, Description = "Process Collection: FastProcessor()")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void ProcessCollectionFastProcessor()
	{
		var people = this._peopleForProcessing;

		people.FastProcessor(static person => person.Phone = UpdatedPhone);
		people.FastProcessor(static person => person.Phone = OriginalPhone);

		this.Consume(people);
	}

	[Benchmark(OperationsPerInvoke = 2, Description = "Process Collection: indexed for-loop")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType, Categories.ForComparison)]
	public void ProcessCollectionForLoop()
	{
		var people = this._peopleForProcessing;

		for (var index = 0; index < people.Length; index++)
		{
			people[index].Phone = UpdatedPhone;
		}

		for (var index = 0; index < people.Length; index++)
		{
			people[index].Phone = OriginalPhone;
		}

		this.Consume(people);
	}

	[Benchmark(Description = nameof(ArrayExtensions.RemoveFirst) + ": Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void RemoveFirstRef()
	{
		var result = this._personRefArray.RemoveFirst();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.RemoveFirst) + ": Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void RemoveFirstVal()
	{
		var result = this._personValArray.RemoveFirst();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.RemoveLast) + ": Reference")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void RemoveLastRef()
	{
		var result = this._personRefArray.RemoveLast();

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.RemoveLast) + ": Value")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void RemoveLastVal()
	{
		var result = this._personValArray.RemoveLast();

		this.Consume(result);
	}

	/// <summary>
	/// Prepares stable inputs once per case. The structural operations return new arrays.
	/// </summary>
	public override void Setup()
	{
		base.Setup();

		this._personRecordArray = this.GetPersonRecordArray();
		this._personRefArray = this.GetPersonRefArray();
		this._personValArray = this.GetPersonValArray();

		// Preserve the original upsert workload, which searches for an absent item.
		ValidateMissingItem(this._personRecordArray, this.PersonRecord01);
		ValidateMissingItem(this._personRefArray, this.PersonRef01);
		ValidateMissingItem(this._personValArray, this.PersonVal01);

		this._peopleForProcessing = this.GetPersonRefArray();
		foreach (var person in this._peopleForProcessing)
		{
			person.Phone = OriginalPhone;
		}
	}

	[Benchmark(Description = nameof(ArrayExtensions.Upsert) + ": Record (append)")]
	[BenchmarkCategory(Categories.Array, Categories.RecordType)]
	public void UpsertRecord()
	{
		var result = this._personRecordArray.Upsert(this.PersonRecord01);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.Upsert) + ": Reference (append)")]
	[BenchmarkCategory(Categories.Array, Categories.ReferenceType)]
	public void UpsertRef()
	{
		var result = this._personRefArray.Upsert(this.PersonRef01);

		this.Consume(result);
	}

	[Benchmark(Description = nameof(ArrayExtensions.Upsert) + ": Value (append)")]
	[BenchmarkCategory(Categories.Array, Categories.ValueType)]
	public void UpsertVal()
	{
		var result = this._personValArray.Upsert(this.PersonVal01);

		this.Consume(result);
	}

	private static void ValidateMissingItem<T>(T[] source, T item)
	{
		if (System.MemoryExtensions.IndexOf(source.AsSpan(), item) >= 0)
		{
			throw new InvalidOperationException($"The {typeof(T).FullName} upsert benchmark requires an absent item.");
		}
	}

	private sealed class QuickRunConfig : ManualConfig
	{
		public QuickRunConfig()
		{
			if (Environment.GetEnvironmentVariable("SPARGINE_MUTATING_QUICK") == "1")
			{
				_ = this.AddFilter(new SimpleFilter(static benchmark =>
				{
					var method = benchmark.Descriptor.WorkloadMethod.Name;
					var count = (int)benchmark.Parameters[nameof(Count)];

					return (method, count) switch
					{
						(nameof(AddFirstRef), 64) => true,
						(nameof(AddLastVal), 8192) => true,
						(nameof(RemoveFirstRef), 1024) => true,
						(nameof(UpsertRecord), 1024) => true,
						(nameof(ProcessCollectionFastProcessor) or nameof(ProcessCollectionForLoop), 2048) => true,
						_ => false
					};
				}));
			}
		}
	}
}
