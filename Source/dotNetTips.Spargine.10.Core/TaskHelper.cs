// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Core
// Author           : David McCarter
// Created          : 07-25-2021
//
// Last Modified By : David McCarter
// Last Modified On : 12-02-2026
// ***********************************************************************
// <copyright file="TaskHelper.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Synchronous execution methods for Tasks streamline the process of running asynchronous operations without requiring explicit asynchronous handling. This simplifies code readability and management.</summary>
// ***********************************************************************
using System.Diagnostics.CodeAnalysis;

using DotNetTips.Spargine.Core.Properties;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Core;

/// <summary>
/// Provides utility methods for synchronously running asynchronous tasks. This includes methods for running tasks without awaiting them (fire and forget) and for running tasks with return values synchronously.
/// </summary>
[Information(Status = Status.NeedsDocumentation, Documentation = "")]
public static class TaskHelper
{

	/// <summary>
	/// A TaskFactory configured with default settings for running tasks synchronously.
	/// </summary>
	private static readonly TaskFactory _taskFactory = new(CancellationToken.None, TaskCreationOptions.None, TaskContinuationOptions.None, TaskScheduler.Default);

	/// <summary>
	/// Executes the specified asynchronous taskFunction synchronously on a background thread.
	/// </summary>
	/// <param name="taskFunction">The asynchronous taskFunction to execute.</param>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="taskFunction"/> is null.</exception>
	/// <example>
	/// TaskHelper.RunSync(() =&gt; SomeType.FireAsync("Test Message"));
	/// </example>
	[return: NotNull]
	[Information(nameof(RunSync), "David McCarter", "7/13/2021", CodeCredit = "Original code from: https://weblog.west-wind.com/posts/2021/Jul/07/Thoughts-on-AsyncAwait-Conversion-in-a-Desktop-App", UnitTestStatus = UnitTestStatus.Completed, Status = Status.Available, Documentation = "https://bit.ly/SpargineSep2022")]
	public static void RunSync([DisallowNull] Func<Task> taskFunction)
	{
		_taskFactory.StartNew(taskFunction.ArgumentNotNull(), CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default).Unwrap().GetAwaiter().GetResult();
	}

	/// <summary>
	/// Executes the specified asynchronous ValueTask synchronously on a background thread.
	/// </summary>
	/// <param name="taskFunction">The asynchronous ValueTask function to execute.</param>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="taskFunction"/> is null.</exception>
	/// <example>
	/// TaskHelper.RunSync(() =&gt; SomeType.FireValueAsync());
	/// </example>
	[return: NotNull]
	[Information(nameof(RunSync), "Copilot Agent", "07-09-2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static void RunSync([DisallowNull] Func<ValueTask> taskFunction)
	{
		taskFunction = taskFunction.ArgumentNotNull();

		_taskFactory.StartNew(() => taskFunction().AsTask().GetAwaiter().GetResult(), CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default).GetAwaiter().GetResult();
	}

	/// <summary>
	/// Executes an async Task&lt;T&gt; method which has a TResult return type synchronously.
	/// </summary>
	/// <typeparam name="TResult">The return type of the taskFunction.</typeparam>
	/// <param name="taskFunction">The Task&lt;T&gt; method to execute.</param>
	/// <returns>The result of type TResult.</returns>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="taskFunction"/> is null.</exception>
	/// <example>
	/// var result = TaskHelper.RunSync(() => SomeType.CalculateAsync());
	/// </example>
	[return: NotNull]
	[Information(nameof(RunSync), "David McCarter", "7/13/2021", CodeCredit = "Original code from: https://weblog.west-wind.com/posts/2021/Jul/07/Thoughts-on-AsyncAwait-Conversion-in-a-Desktop-App", UnitTestStatus = UnitTestStatus.Completed, Status = Status.Available, Documentation = "https://bit.ly/SpargineSep2022")]
	public static TResult RunSync<TResult>([DisallowNull] this Func<Task<TResult>> taskFunction)
	{
		taskFunction = taskFunction.ArgumentNotNull();

		var result = _taskFactory.StartNew(taskFunction, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default)
			.Unwrap()
			.GetAwaiter()
			.GetResult();

		if (result is null)
		{
			ExceptionThrower.ThrowInvalidOperationException(Resources.TheTaskFunctionReturnedNullWhichIsNotAllow);
		}

		return result;
	}

	/// <summary>
	/// Executes the specified asynchronous ValueTask method synchronously with support for cancellation and custom taskFunction configuration.
	/// </summary>
	/// <typeparam name="TResult">The return type of the ValueTask function.</typeparam>
	/// <param name="taskFunction">The asynchronous ValueTask function to execute.</param>
	/// <returns>The result of type TResult.</returns>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="taskFunction"/> is null.</exception>
	/// <example>
	/// var cancelToken = new CancellationTokenSource().Token;
	/// var result = TaskHelper.RunSync(() =&gt; SomeType.CalculateValueAsync(), cancelToken);
	/// </example>
	[return: NotNull]
	[Information(nameof(RunSync), "Copilot Agent", "07-09-2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static TResult RunSync<TResult>([DisallowNull] this Func<ValueTask<TResult>> taskFunction)
	{
		taskFunction = taskFunction.ArgumentNotNull();

		var result = _taskFactory.StartNew(() => taskFunction().AsTask().GetAwaiter().GetResult(), CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default)
			.GetAwaiter()
			.GetResult();

		if (result is null)
		{
			ExceptionThrower.ThrowInvalidOperationException(Resources.TheTaskFunctionReturnedNullWhichIsNotAllow);
		}

		return result;
	}

	/// <summary>
	/// Executes an async Task&lt;T&gt; method which has a TResult return type synchronously, with support for cancellation and custom taskFunction configuration.
	/// </summary>
	/// <typeparam name="TResult">The return type of the taskFunction.</typeparam>
	/// <param name="taskFunction">The Task&lt;T&gt; method to execute.</param>
	/// <param name="cancellationToken">The cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
	/// <param name="taskCreation">The taskFunction creation options.</param>
	/// <param name="taskContinuation">The taskFunction continuation options.</param>
	/// <param name="taskScheduler">The taskFunction scheduler to use.</param>
	/// <returns>The result of type TResult.</returns>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="taskFunction"/> is null.</exception>
	/// <example>
	/// var cancelToken = new CancellationTokenSource().Token;
	/// var result = TaskHelper.RunSync(() => SomeType.CalculateAsync(), cancelToken);
	/// </example>
	[return: NotNull]
	[Information(nameof(RunSync), "David McCarter", "7/13/2021", CodeCredit = "Original code from: https://weblog.west-wind.com/posts/2021/Jul/07/Thoughts-on-AsyncAwait-Conversion-in-a-Desktop-App", UnitTestStatus = UnitTestStatus.Completed, Status = Status.Available, Documentation = "https://bit.ly/SpargineSep2022")]
	public static TResult RunSync<TResult>([DisallowNull] Func<Task<TResult>> taskFunction, CancellationToken cancellationToken, TaskCreationOptions taskCreation = TaskCreationOptions.None, TaskContinuationOptions taskContinuation = TaskContinuationOptions.None, TaskScheduler? taskScheduler = null)
	{
		taskFunction = taskFunction.ArgumentNotNull();

		taskScheduler ??= TaskScheduler.Default;

		var result = new TaskFactory(cancellationToken, taskCreation, taskContinuation, taskScheduler)
			.StartNew(taskFunction, cancellationToken)
			.Unwrap()
			.GetAwaiter()
			.GetResult();

		if (result is null)
		{
			ExceptionThrower.ThrowInvalidOperationException(Resources.TheTaskFunctionReturnedNullWhichIsNotAllow);
		}

		return result;
	}

	/// <summary>
	/// Executes the specified asynchronous taskFunction synchronously with support for cancellation and custom taskFunction configuration.
	/// </summary>
	/// <param name="taskFunction">The asynchronous taskFunction to execute.</param>
	/// <param name="cancellationToken">The cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
	/// <param name="taskCreation">The taskFunction creation options.</param>
	/// <param name="taskContinuation">The taskFunction continuation options.</param>
	/// <param name="taskScheduler">The taskFunction scheduler to use. If null, the default scheduler is used.</param>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="taskFunction"/> is null.</exception>
	/// <example>
	/// var cancelToken = new CancellationTokenSource().Token;
	/// TaskHelper.RunSync(() => SomeType.FireAsync("Test Message"), cancellationToken: cancelToken);
	/// </example>
	[return: NotNull]
	[Information(nameof(RunSync), "David McCarter", "7/13/2021", CodeCredit = "Original code from: https://weblog.west-wind.com/posts/2021/Jul/07/Thoughts-on-AsyncAwait-Conversion-in-a-Desktop-App", UnitTestStatus = UnitTestStatus.Completed, Status = Status.Available, Documentation = "https://bit.ly/SpargineSep2022")]
	public static void RunSync([DisallowNull] this Func<Task> taskFunction, CancellationToken cancellationToken, TaskCreationOptions taskCreation = TaskCreationOptions.None, TaskContinuationOptions taskContinuation = TaskContinuationOptions.None, TaskScheduler? taskScheduler = null)
	{
		taskFunction = taskFunction.ArgumentNotNull();

		taskScheduler ??= TaskScheduler.Default;

		new TaskFactory(cancellationToken, taskCreation, taskContinuation, taskScheduler)
			.StartNew(taskFunction)
			.Unwrap()
			.GetAwaiter()
			.GetResult();
	}

}
