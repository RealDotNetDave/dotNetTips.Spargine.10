// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.BenchmarkTests
// Author           : Copilot Agent
// Created          : 05-08-2026
//
// Last Modified By : OpenAI Codex
// Last Modified On : 12-19-2026
// ***********************************************************************
// <copyright file="CollectionExtensionsMutatingCollectionBenchmark.cs" company="dotNetTips.com - McCarter Consulting">
//     David McCarter
// </copyright>
// <summary>Benchmarks for CollectionExtensions methods that mutate collections.</summary>
// ***********************************************************************

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnostics.Windows.Configs;
using BenchmarkDotNet.Filters;

using DotNetTips.Spargine.Benchmarking;
using DotNetTips.Spargine.Tester.Models.RefTypes;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.BenchmarkTests;

/// <summary>
/// Measures repeatable operations on pre-sized collections. A cycle includes
/// the indicated undo or refill. Existing items use the last source element.
/// Set SPARGINE_COLLECTION_MUTATING_QUICK=1 to run eight representative cases.
/// </summary>
[BenchmarkCategory(Categories.Collections)]
[MemoryDiagnoser]
[TailCallDiagnoser]
[Config(typeof(QuickRunConfig))]
public class CollectionExtensionsMutatingCollectionBenchmark : LargeCollectionBenchmark
{
	private const int ConditionBatch = 32;
	private readonly bool[] _falseConditions = new bool[ConditionBatch];
	private readonly bool[] _trueConditions = new bool[ConditionBatch];
	private Person[] _source = default!;
	private Person[] _halfRange = default!;
	private Person[] _fullRange = default!;
	private HashSet<Person> _halfRangeSet = default!;
	private Person _existing = default!;
	private Person _newItem = default!;
	private List<Person> _list = default!;
	private List<Person> _backing = default!;
	private Collection<Person> _collection = default!;
	private HashSet<Person> _set = default!;

	[Benchmark(OperationsPerInvoke = ConditionBatch, Description = "AddIf: List, false")]
	[BenchmarkCategory(Categories.Collections)]
	public int AddIfConditionFalse()
	{
		return this.RunConditions(this._falseConditions);
	}

	[Benchmark(OperationsPerInvoke = ConditionBatch, Description = "AddIf: List, true + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public int AddIfConditionTrue()
	{
		return this.RunConditions(this._trueConditions);
	}

	[Benchmark(Description = "AddIfNotExists: List, existing last item")]
	[BenchmarkCategory(Categories.Collections)]
	public bool AddIfNotExistsExistingItem()
	{
		return CollectionExtensions.AddIfNotExists(this._list, this._existing);
	}

	[Benchmark(Description = "AddIfNotExists: Collection, existing last item")]
	[BenchmarkCategory(Categories.Collections)]
	public bool AddIfNotExistsExistingItemCollection()
	{
		return CollectionExtensions.AddIfNotExists(this._collection, this._existing);
	}

	[Benchmark(Description = "AddIfNotExists: HashSet, existing last item")]
	[BenchmarkCategory(Categories.Collections)]
	public bool AddIfNotExistsExistingItemHashSet()
	{
		return CollectionExtensions.AddIfNotExists(this._set, this._existing);
	}

	[Benchmark(Description = "AddIfNotExists: List, new + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public bool AddIfNotExistsNewItem()
	{
		var added = CollectionExtensions.AddIfNotExists(this._list, this._newItem);
		this._list.RemoveAt(this._source.Length);

		return added;
	}

	[Benchmark(Description = "AddIfNotExists: Collection, new + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public bool AddIfNotExistsNewItemCollection()
	{
		var added = CollectionExtensions.AddIfNotExists(this._collection, this._newItem);
		this._backing.RemoveAt(this._source.Length);

		return added;
	}

	[Benchmark(Description = "AddIfNotExists: HashSet, new + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public bool AddIfNotExistsNewItemHashSet()
	{
		var added = CollectionExtensions.AddIfNotExists(this._set, this._newItem);
		_ = this._set.Remove(this._newItem);

		return added;
	}

	[Benchmark(Description = "AddRange: List, ensureUnique=true, half + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public bool AddRangeList()
	{
		var added = CollectionExtensions.AddRange(this._list, this._halfRange, true);
		this._list.RemoveRange(this._source.Length, this._halfRange.Length);

		return added;
	}

	[Benchmark(Description = "AddRange: List, ensureUnique=false, half + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public bool AddRangeListNonUnique()
	{
		var added = CollectionExtensions.AddRange(this._list, this._halfRange, false);
		this._list.RemoveRange(this._source.Length, this._halfRange.Length);

		return added;
	}

	[Benchmark(Description = "AddRange: Collection, ensureUnique=true, half + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public bool AddRangeCollection()
	{
		var added = CollectionExtensions.AddRange(this._collection, this._halfRange, true);
		this._backing.RemoveRange(this._source.Length, this._halfRange.Length);

		return added;
	}

	[Benchmark(Description = "AddRange: Collection, ensureUnique=false, half + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public bool AddRangeCollectionNonUnique()
	{
		var added = CollectionExtensions.AddRange(this._collection, this._halfRange, false);
		this._backing.RemoveRange(this._source.Length, this._halfRange.Length);

		return added;
	}

	[Benchmark(Description = "AddRange: HashSet, ensureUnique=true, half + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public bool AddRangeHashSet()
	{
		var added = CollectionExtensions.AddRange(this._set, this._halfRange, true);
		foreach (var person in this._halfRange)
		{
			_ = this._set.Remove(person);
		}

		return added;
	}

	[Benchmark(Description = "AddRange: HashSet, ensureUnique=false, half + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public bool AddRangeHashSetNonUnique()
	{
		var added = CollectionExtensions.AddRange(this._set, this._halfRange, false);
		foreach (var person in this._halfRange)
		{
			_ = this._set.Remove(person);
		}

		return added;
	}

	[Benchmark(Description = "AddRangeIfNotExists: full array to Collection + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public int AddRangeIfNotExistsNewItems()
	{
		var added = this._collection.AddRangeIfNotExists(this._fullRange);
		this._backing.RemoveRange(this._source.Length, added);

		return added;
	}

	[Benchmark(Description = "AddRangeIfNotExists: half array to Collection + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public int AddRangeIfNotExistsNewItemsFromCache()
	{
		var added = this._collection.AddRangeIfNotExists(this._halfRange);
		this._backing.RemoveRange(this._source.Length, added);

		return added;
	}

	[Benchmark(Description = "AddRangeIfNotExists: half HashSet to Collection + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public int AddRangeIfNotExistsNewItemsHashSet()
	{
		var added = this._collection.AddRangeIfNotExists(this._halfRangeSet);
		this._backing.RemoveRange(this._source.Length, added);

		return added;
	}

	[Benchmark(Description = "RemoveWhere: all + refill")]
	[BenchmarkCategory(Categories.Collections)]
	public int RemoveWhere()
	{
		var removed = this._collection.RemoveWhere(static person => person is not null);
		this._backing.AddRange(this._source);

		return removed;
	}

	[Benchmark(Description = "Upsert: List, existing last item")]
	[BenchmarkCategory(Categories.Collections)]
	public int UpsertExistingItem()
	{
		CollectionExtensions.Upsert(this._list, this._existing);
		var count = this._list.Count;

		return count;
	}

	[Benchmark(Description = "Upsert: Collection, existing last item")]
	[BenchmarkCategory(Categories.Collections)]
	public int UpsertExistingItemCollection()
	{
		CollectionExtensions.Upsert(this._collection, this._existing);
		var count = this._collection.Count;

		return count;
	}

	[Benchmark(Description = "Upsert: HashSet, existing last item")]
	[BenchmarkCategory(Categories.Collections)]
	public int UpsertExistingItemHashSet()
	{
		CollectionExtensions.Upsert(this._set, this._existing);
		var count = this._set.Count;

		return count;
	}

	[Benchmark(Description = "Upsert: List, new + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public int UpsertNewItem()
	{
		CollectionExtensions.Upsert(this._list, this._newItem);
		var count = this._list.Count;
		this._list.RemoveAt(this._source.Length);

		return count;
	}

	[Benchmark(Description = "Upsert: Collection, new + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public int UpsertNewItemCollection()
	{
		CollectionExtensions.Upsert(this._collection, this._newItem);
		var count = this._collection.Count;
		this._backing.RemoveAt(this._source.Length);

		return count;
	}

	[Benchmark(Description = "Upsert: HashSet, new + undo")]
	[BenchmarkCategory(Categories.Collections)]
	public int UpsertNewItemHashSet()
	{
		CollectionExtensions.Upsert(this._set, this._newItem);
		var count = this._set.Count;
		_ = this._set.Remove(this._newItem);

		return count;
	}

	public override void Setup()
	{
		base.Setup();

		this._source = this.GetPersonRefArray();
		this._halfRange = this.GetPersonRefCollectionToInsert();
		this._fullRange = this.GetPersonRefCollectionToInsert(this.Count);
		this._halfRangeSet = new HashSet<Person>(this._halfRange);
		this._set = new HashSet<Person>(this._source);

		if (this._source.Length != this.Count || this._set.Count != this.Count ||
			this._halfRange.Length != this.Count / 2 || this._halfRangeSet.Count != this._halfRange.Length ||
			this._fullRange.Length != this.Count || new HashSet<Person>(this._fullRange).Count != this.Count ||
			this._set.Contains(null!) || this._halfRangeSet.Contains(null!) || Array.IndexOf(this._fullRange, null) >= 0 ||
			this._set.Overlaps(this._halfRange) || this._set.Overlaps(this._fullRange))
		{
			throw new InvalidOperationException("Expected distinct, non-null inputs with no overlap between source and insert ranges.");
		}

		// Collection<T> upsert removes and appends. Selecting the last item preserves order.
		this._existing = this._source[^1];
		this._newItem = this._halfRange[0];
		Array.Fill(this._trueConditions, true);

		// Reserve room for all inserts. Hold the wrapper's backing list for efficient undo.
		var capacity = this._source.Length + this._fullRange.Length;
		this._list = new List<Person>(capacity);
		this._list.AddRange(this._source);
		this._backing = new List<Person>(capacity);
		this._backing.AddRange(this._source);
		this._collection = new Collection<Person>(this._backing);
		_ = this._set.EnsureCapacity(capacity);
	}

	private int RunConditions(bool[] conditions)
	{
		var added = 0;
		var count = this._source.Length;

		foreach (var condition in conditions)
		{
			this._list.AddIf(this._newItem, condition);

			if (this._list.Count != count)
			{
				added++;
				this._list.RemoveAt(count);
			}
		}

		return added;
	}

	private sealed class QuickRunConfig : ManualConfig
	{
		public QuickRunConfig()
		{
			if (Environment.GetEnvironmentVariable("SPARGINE_COLLECTION_MUTATING_QUICK") == "1")
			{
				_ = this.AddFilter(new SimpleFilter(static benchmark =>
					(int)benchmark.Parameters[nameof(Count)] == 256 &&
					benchmark.Descriptor.WorkloadMethod.Name is
						nameof(AddIfConditionFalse) or nameof(AddIfConditionTrue) or
						nameof(AddIfNotExistsExistingItem) or nameof(AddIfNotExistsNewItem) or
						nameof(AddRangeHashSet) or nameof(AddRangeIfNotExistsNewItems) or
						nameof(RemoveWhere) or nameof(UpsertExistingItemCollection)));
			}
		}
	}
}
