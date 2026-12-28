// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.Tests
// Author           : David McCarter
// Created          : 12-25-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-25-2026
// ***********************************************************************
// <copyright file="DataflowExtensionsTests.cs" company="dotNetTips.com - McCarter Consulting">
//     Copyright (c) David McCarter - dotNetTips.com. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Threading.Tasks.Dataflow;

using DotNetTips.Spargine.Extensions;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.Tests;

[ExcludeFromCodeCoverage]
[TestClass]
public class DataflowExtensionsTests
{

	[TestMethod]
	[Timeout(30000)]
	public async Task CompleteAllAsync_CompletesIndependentBlocks()
	{
		var first = new ActionBlock<int>(static _ => { });
		var second = new ActionBlock<int>(static _ => { });
		IDataflowBlock[] blocks = [first, second];
		await blocks.CompleteAllAsync().WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		Assert.IsTrue(first.Completion.IsCompletedSuccessfully);
		Assert.IsTrue(second.Completion.IsCompletedSuccessfully);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task CompleteAllAsync_EmptyBlocks_Completes()
	{
		await Array.Empty<IDataflowBlock>().CompleteAllAsync().WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task CompleteAllAsync_FaultedBlock_PropagatesFailure()
	{
		var target = new ActionBlock<int>(static _ => { });
		((IDataflowBlock)target).Fault(new InvalidOperationException());
		IDataflowBlock[] blocks = [target];
		_ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => blocks.CompleteAllAsync().WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task CompleteAllAsync_NullBlock_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => (new IDataflowBlock[] { null! }.CompleteAllAsync()).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task CompleteAllAsync_NullBlocks_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => (((IEnumerable<IDataflowBlock>)null!).CompleteAllAsync()).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[DataRow(0, 1)]
	[DataRow(-1, 1)]
	[DataRow(1, 0)]
	[DataRow(1, -2)]
	public void CreateBoundedOptions_InvalidArguments_Throws(int capacity, int degree)
	{
		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => DataflowExtensions.CreateBoundedOptions(capacity, degree));
	}
	[TestMethod]
	public void CreateBoundedOptions_SetsProperties()
	{
		using var cancellation = new CancellationTokenSource();
		var options = DataflowExtensions.CreateBoundedOptions(7, -1, false, cancellation.Token);
		Assert.AreEqual(7, options.BoundedCapacity);
		Assert.AreEqual(-1, options.MaxDegreeOfParallelism);
		Assert.IsFalse(options.EnsureOrdered);
		Assert.AreEqual(cancellation.Token, options.CancellationToken);
		var defaults = DataflowExtensions.CreateBoundedOptions();
		Assert.AreEqual(32, defaults.BoundedCapacity);
		Assert.AreEqual(1, defaults.MaxDegreeOfParallelism);
		Assert.IsTrue(defaults.EnsureOrdered);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastDistributeAsync_CompletedTarget_Throws()
	{
		var target = new BufferBlock<ReadOnlyMemory<int>>();
		target.Complete();
		await target.Completion.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		_ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => new[] { 1 }.FastDistributeAsync([target], 1).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastDistributeAsync_DeliversEveryBatchToEveryBoundedConsumer()
	{
		var source = Enumerable.Range(0, 17).ToArray();
		var first = new List<int>();
		var second = new List<int>();
		var options = DataflowExtensions.CreateBoundedOptions(1);
		var firstTarget = new ActionBlock<ReadOnlyMemory<int>>(batch => first.AddRange(batch.ToArray()), options);
		var secondTarget = new ActionBlock<ReadOnlyMemory<int>>(batch => second.AddRange(batch.ToArray()), options);
		using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(10));
		await source.FastDistributeAsync([firstTarget, secondTarget], 4, cancellation.Token).WaitAsync(cancellation.Token).ConfigureAwait(false);
		Assert.IsFalse(firstTarget.Completion.IsCompleted);
		Assert.IsFalse(secondTarget.Completion.IsCompleted);
		IDataflowBlock[] targets = [firstTarget, secondTarget];
		await targets.CompleteAllAsync(cancellation.Token).ConfigureAwait(false);
		CollectionAssert.AreEqual(source, first.ToArray());
		CollectionAssert.AreEqual(source, second.ToArray());
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastDistributeAsync_DuplicateTarget_ReceivesDuplicateBatches()
	{
		var target = new BufferBlock<ReadOnlyMemory<int>>();
		await new[] { 1, 2 }.FastDistributeAsync([target, target], 2).WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		Assert.AreEqual(2, target.Count);
		Assert.IsTrue(target.TryReceive(out var first));
		Assert.IsTrue(target.TryReceive(out var second));
		CollectionAssert.AreEqual(first.ToArray(), second.ToArray());
		target.Complete();
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastDistributeAsync_InvalidSize_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => (new[] { 1 }.FastDistributeAsync([], 0)).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastDistributeAsync_NoConsumers_Completes()
	{
		await new[] { 1 }.FastDistributeAsync([]).WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastDistributeAsync_NullConsumer_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => (new[] { 1 }.FastDistributeAsync([null!])).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastDistributeAsync_NullConsumers_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => (new[] { 1 }.FastDistributeAsync(null!)).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task FastDistributeAsync_NullSource_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => (((int[])null!).FastDistributeAsync([])).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task LinkWithCompletion_ForwardsMessagesAndCompletion()
	{
		var source = new BufferBlock<int>();
		var received = new List<int>();
		var target = new ActionBlock<int>(received.Add);
		using var link = source.LinkWithCompletion(target);
		await source.SendAllAsync(new[] { 1, 2, 3 }).WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		source.Complete();
		await target.Completion.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		CollectionAssert.AreEqual(new[] { 1, 2, 3 }, received.ToArray());
	}

	[TestMethod]
	public void LinkWithCompletion_NullSource_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentNullException>(() => ((ISourceBlock<int>)null!).LinkWithCompletion(new BufferBlock<int>()));
	}

	[TestMethod]
	public void LinkWithCompletion_NullTarget_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentNullException>(() => new BufferBlock<int>().LinkWithCompletion(null!));
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task LinkWithCompletion_PropagatesFault()
	{
		var source = new BufferBlock<int>();
		var target = new ActionBlock<int>(static _ => { });
		using var link = source.LinkWithCompletion(target);
		((IDataflowBlock)source).Fault(new InvalidOperationException());
		try
		{
			await target.Completion.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
			Assert.Fail("Expected a fault.");
		}
		catch (AggregateException exception)
		{
			Assert.IsTrue(exception.Flatten().InnerExceptions.Any(static error => error is InvalidOperationException));
		}
		catch (InvalidOperationException)
		{
			Assert.IsTrue(target.Completion.IsFaulted);
		}
		_ = source.Completion.Exception;
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task SendAllAsync_CancellationWhileBlocked()
	{
		var target = new BufferBlock<int>(new DataflowBlockOptions { BoundedCapacity = 1 });
		Assert.IsTrue(target.Post(1));
		using var cancellation = new CancellationTokenSource();
		var operation = target.SendAllAsync(new[] { 2 }, cancellation.Token);
		try
		{
			Assert.IsFalse(operation.IsCompleted);
			await cancellation.CancelAsync().ConfigureAwait(false);
			try
			{
				await operation.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
				Assert.Fail("Expected cancellation.");
			}
			catch (OperationCanceledException)
			{
				Assert.IsTrue(operation.IsCanceled);
			}
			Assert.IsTrue(target.TryReceive(out var value));
			Assert.AreEqual(1, value);
			Assert.AreEqual(0, target.Count);
		}
		finally
		{
			target.Complete();
		}
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task SendAllAsync_CompletedTarget_Throws()
	{
		var target = new BufferBlock<int>();
		target.Complete();
		await target.Completion.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		_ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => target.SendAllAsync(new[] { 1 }).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task SendAllAsync_EmptySource_DoesNotCompleteTarget()
	{
		var target = new BufferBlock<int>();
		await target.SendAllAsync(Array.Empty<int>()).WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		Assert.AreEqual(0, target.Count);
		Assert.IsFalse(target.Completion.IsCompleted);
		target.Complete();
		await target.Completion.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task SendAllAsync_NullSource_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => (new BufferBlock<int>().SendAllAsync(null!)).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task SendAllAsync_NullTarget_Throws()
	{
		_ = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => (((ITargetBlock<int>)null!).SendAllAsync(new[] { 1 })).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task SendAllAsync_RespectsBackpressure()
	{
		var target = new BufferBlock<int>(new DataflowBlockOptions { BoundedCapacity = 1 });
		using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(10));
		var operation = target.SendAllAsync(new[] { 1, 2, 3 }, cancellation.Token);
		try
		{
			Assert.IsFalse(operation.IsCompleted);
			for (var expected = 1; expected <= 3; expected++)
			{
				Assert.AreEqual(expected, await target.ReceiveAsync(cancellation.Token).ConfigureAwait(false));
			}
			await operation.WaitAsync(cancellation.Token).ConfigureAwait(false);
			Assert.IsFalse(target.Completion.IsCompleted);
		}
		finally
		{
			target.Complete();
		}
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task SendBatchesAsync_CompletedTarget_Throws()
	{
		var target = new BufferBlock<ReadOnlyMemory<int>>();
		target.Complete();
		await target.Completion.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		_ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => target.SendBatchesAsync(new[] { 1 }, 1).WaitAsync(TimeSpan.FromSeconds(10))).ConfigureAwait(false);
	}

	[TestMethod]
	[Timeout(30000)]
	public async Task SendBatchesAsync_DeliversZeroCopyPartialBatches()
	{
		var source = new[] { 1, 2, 3, 4, 5 };
		var target = new BufferBlock<ReadOnlyMemory<int>>();
		await target.SendBatchesAsync(source, 2).WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
		Assert.AreEqual(3, target.Count);
		for (var index = 0; index < 3; index++)
		{
			Assert.IsTrue(target.TryReceive(out var batch));
			Assert.AreEqual(Math.Min(2, source.Length - index * 2), batch.Length);
			Assert.IsTrue(MemoryMarshal.TryGetArray(batch, out var segment));
			Assert.AreSame(source, segment.Array);
			Assert.AreEqual(index * 2, segment.Offset);
		}
		Assert.IsFalse(target.Completion.IsCompleted);
		target.Complete();
		await target.Completion.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
	}

	[TestMethod]
	public void SendBatchesAsync_InvalidSize_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BufferBlock<ReadOnlyMemory<int>>().SendBatchesAsync(new[] { 1 }, 0));
	}

	[TestMethod]
	public void SendBatchesAsync_NullSource_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentNullException>(() => new BufferBlock<ReadOnlyMemory<int>>().SendBatchesAsync(null!));
	}

	[TestMethod]
	public void SendBatchesAsync_NullTarget_Throws()
	{
		_ = Assert.ThrowsExactly<ArgumentNullException>(() => ((ITargetBlock<ReadOnlyMemory<int>>)null!).SendBatchesAsync(new[] { 1 }));
	}
}
