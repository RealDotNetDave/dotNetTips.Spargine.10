// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Extensions
// Author           : David McCarter
// Created          : 12-25-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-25-2026
// ***********************************************************************
// <copyright file="DataflowExtensions.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks.Dataflow;

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Extensions.Properties;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions;

/// <summary>Provides batching, message submission, and lifecycle utilities for TPL Dataflow.</summary>
[Information(Status = Status.New)]
public static class DataflowExtensions
{

	/// <summary>Signals completion of independent blocks and awaits their completion.</summary>
	/// <param name="blocks">Independent blocks to complete.</param>
	/// <param name="cancellationToken">Cancels waiting, not the blocks themselves.</param>
	/// <returns>A task representing block completion.</returns>
	/// <remarks>Use only for independent blocks with drained outputs, not all stages of a linked pipeline. For linked pipelines complete the head and await the tail.</remarks>
	/// <exception cref="ArgumentNullException">A required argument is null.</exception>
	[Information(nameof(CompleteAllAsync), author: "David McCarter", createdOn: "12/25/2026", UnitTestStatus = UnitTestStatus.None, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.New)]
	public static async Task CompleteAllAsync([DisallowNull] this IEnumerable<IDataflowBlock> blocks, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(blocks);

		var targets = blocks.ToArray();

		foreach (var target in targets)
		{
			ArgumentNullException.ThrowIfNull(target);
		}

		cancellationToken.ThrowIfCancellationRequested();

		var completions = new Task[targets.Length];

		for (var index = 0; index < targets.Length; index++)
		{
			targets[index].Complete();
			completions[index] = targets[index].Completion;
		}

		await Task.WhenAll(completions).WaitAsync(cancellationToken).ConfigureAwait(false);
	}
	/// <summary>Creates execution options with bounded capacity.</summary>
	/// <param name="boundedCapacity">Positive message capacity.</param>
	/// <param name="maxDegreeOfParallelism">Positive concurrency or -1 for unbounded concurrency.</param>
	/// <param name="ensureOrdered">Whether to preserve output ordering.</param>
	/// <param name="cancellationToken">Block cancellation token.</param>
	/// <returns>New execution options.</returns>
	/// <remarks>Capacity counts messages, not bytes or elements within batches.</remarks>
	/// <exception cref="ArgumentNullException">A required argument is null.</exception>
	[Information(nameof(CreateBoundedOptions), author: "David McCarter", createdOn: "12/25/2026", UnitTestStatus = UnitTestStatus.None, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.New)]
	public static ExecutionDataflowBlockOptions CreateBoundedOptions(int boundedCapacity = 32, int maxDegreeOfParallelism = 1, bool ensureOrdered = true, CancellationToken cancellationToken = default)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(boundedCapacity);

		if (maxDegreeOfParallelism != -1)
		{
			ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDegreeOfParallelism);
		}

		return new ExecutionDataflowBlockOptions { BoundedCapacity = boundedCapacity, MaxDegreeOfParallelism = maxDegreeOfParallelism, EnsureOrdered = ensureOrdered, CancellationToken = cancellationToken };
	}

	/// <summary>Distributes each zero-copy batch to every target block.</summary>
	/// <typeparam name="T">The message element type.</typeparam>
	/// <param name="source">Source array.</param>
	/// <param name="consumers">Target blocks.</param>
	/// <param name="batchSize">Positive maximum batch size.</param>
	/// <param name="cancellationToken">Cancellation token.</param>
	/// <returns>A task representing acceptance by all targets.</returns>
	/// <remarks>Targets are not completed. Source contents must remain unchanged until all targets finish processing. Failure or cancellation can leave partial delivery. Duplicate targets receive duplicate messages.</remarks>
	/// <exception cref="ArgumentNullException">A required argument is null.</exception>
	[Information(nameof(FastDistributeAsync), author: "David McCarter", createdOn: "12/25/2026", UnitTestStatus = UnitTestStatus.None, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.New)]
	public static async Task FastDistributeAsync<T>([DisallowNull] this T[] source, [DisallowNull] IReadOnlyList<ITargetBlock<ReadOnlyMemory<T>>> consumers, int batchSize = 128, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(source);
		ArgumentNullException.ThrowIfNull(consumers);
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(batchSize);

		var targets = consumers.ToArray();

		foreach (var target in targets)
		{
			ArgumentNullException.ThrowIfNull(target);
		}

		cancellationToken.ThrowIfCancellationRequested();

		if (targets.Length == 0)
		{
			return;
		}

		foreach (var batch in source.FastBatch(batchSize))
		{
			foreach (var target in targets)
			{
				cancellationToken.ThrowIfCancellationRequested();
				if (!await target.SendAsync(batch, cancellationToken).ConfigureAwait(false))
				{
					throw new InvalidOperationException(Resources.ErrorTargetDeclinedBatch);
				}
			}
		}
	}

	/// <summary>Links a source to a target with downstream completion propagation.</summary>
	/// <typeparam name="T">The message element type.</typeparam>
	/// <param name="source">Source block.</param>
	/// <param name="target">Target block.</param>
	/// <returns>A disposable link registration.</returns>
	/// <remarks>Dispose the registration to unlink the blocks. Multiple ordinary links do not implement broadcast semantics.</remarks>
	/// <exception cref="ArgumentNullException">A required argument is null.</exception>
	[Information(nameof(LinkWithCompletion), author: "David McCarter", createdOn: "12/25/2026", UnitTestStatus = UnitTestStatus.None, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.New)]
	public static IDisposable LinkWithCompletion<T>([DisallowNull] this ISourceBlock<T> source, [DisallowNull] ITargetBlock<T> target)
	{
		ArgumentNullException.ThrowIfNull(source);
		ArgumentNullException.ThrowIfNull(target);

		return source.LinkTo(target, new DataflowLinkOptions { PropagateCompletion = true });
	}

	/// <summary>Submits messages sequentially while respecting target capacity.</summary>
	/// <typeparam name="T">The message element type.</typeparam>
	/// <param name="target">Target block.</param>
	/// <param name="source">Source messages.</param>
	/// <param name="cancellationToken">Cancellation token.</param>
	/// <returns>A task representing message acceptance.</returns>
	/// <remarks>Does not complete the target or guarantee processing. A failure may leave partial delivery.</remarks>
	/// <exception cref="ArgumentNullException">A required argument is null.</exception>
	[Information(nameof(SendAllAsync), author: "David McCarter", createdOn: "12/25/2026", UnitTestStatus = UnitTestStatus.None, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.New)]
	public static async Task SendAllAsync<T>([DisallowNull] this ITargetBlock<T> target, [DisallowNull] IEnumerable<T> source, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(target);
		ArgumentNullException.ThrowIfNull(source);

		cancellationToken.ThrowIfCancellationRequested();

		foreach (var item in source)
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (!await target.SendAsync(item, cancellationToken).ConfigureAwait(false))
			{
				throw new InvalidOperationException(Resources.ErrorTargetDeclinedMessage);
			}
		}
	}

	/// <summary>Submits zero-copy array batches to a target.</summary>
	/// <typeparam name="T">The message element type.</typeparam>
	/// <param name="target">Batch target block.</param>
	/// <param name="source">Source array.</param>
	/// <param name="batchSize">Positive maximum batch size.</param>
	/// <param name="cancellationToken">Cancellation token.</param>
	/// <returns>A task representing batch acceptance.</returns>
	/// <remarks>The source must remain unchanged until all consumers finish. The target is not completed.</remarks>
	/// <exception cref="ArgumentNullException">A required argument is null.</exception>
	[Information(nameof(SendBatchesAsync), author: "David McCarter", createdOn: "12/25/2026", UnitTestStatus = UnitTestStatus.None, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.New)]
	public static Task SendBatchesAsync<T>([DisallowNull] this ITargetBlock<ReadOnlyMemory<T>> target, [DisallowNull] T[] source, int batchSize = 128, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(target);
		ArgumentNullException.ThrowIfNull(source);
		return target.SendAllAsync(source.FastBatch(batchSize), cancellationToken);
	}
}
