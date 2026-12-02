// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Extensions
// Author           : David McCarter
// Created          : 11-25-2019
//
// Last Modified By : David McCarter
// Last Modified On : 12-02-2026
// ***********************************************************************
// <copyright file="TaskExtensions.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Extension methods for Task and Exception that support fire-and-forget execution with optional
// exception handling, cancellation suppression, AggregateException unwrapping, and timeout-bound awaiting.
// </summary>
// ***********************************************************************
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

using DotNetTips.Spargine.Core;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions;

/// <summary>
/// Provides extension methods for <see cref="Task"/> and <see cref="Exception"/> that support
/// fire-and-forget execution, cancellation suppression, exception unwrapping, and timeout-bound awaiting.
/// </summary>
/// <remarks>
/// The <see cref="TaskExtensions"/> class includes methods for:
/// <list type="bullet">
/// <item><description>Running tasks in the background without awaiting completion, observing faults via a callback or silently capturing them to prevent unobserved task exceptions (<see cref="FireAndForget(Task)"/>).</description></item>
/// <item><description>Awaiting a task while suppressing <see cref="OperationCanceledException"/> (<see cref="IgnoreCancellation(Task)"/>).</description></item>
/// <item><description>Unwrapping a single inner exception from an <see cref="AggregateException"/> (<see cref="UnwrapAggregate(Exception)"/>).</description></item>
/// <item><description>Awaiting a task within a specified timeout (<see cref="WithTimeoutAsync(Task, TimeSpan, CancellationToken)"/>).</description></item>
/// </list>
/// </remarks>
[Information(Status = Status.Available, Documentation = "https://bit.ly/SpargineTaskExtensions")]
public static class TaskExtensions
{

	/// <summary>
	/// Executes the specified <see cref="Task"/> as a fire-and-forget operation without awaiting completion.
	/// If the task throws an exception, it is captured to prevent unobserved task exceptions.
	/// Validates that <paramref name="task"/> is not null.
	/// </summary>
	/// <param name="task">The <see cref="Task"/> to execute. Cannot be null.</param>
	/// <example>
	/// // Example of calling a fire-and-forget task
	/// PerformLongRunningWorkAsync().FireAndForget();
	/// </example>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(FireAndForget), "David McCarter", "7/13/2021", CodeCredit = "Original code from: https://weblog.west-wind.com/posts/2021/Jul/07/Thoughts-on-AsyncAwait-Conversion-in-a-Desktop-App", UnitTestStatus = UnitTestStatus.Completed, Status = Status.Available)]
	public static void FireAndForget([DisallowNull] this Task task)
	{
		_ = task.ArgumentNotNull().ContinueWith(tsk => tsk.Exception, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
	}

	/// <summary>
	/// Executes the specified <see cref="Task"/> as a fire-and-forget operation, invoking
	/// <paramref name="action"/> with the exception if the task faults.
	/// Validates that <paramref name="task"/> and <paramref name="action"/> are not null.
	/// </summary>
	/// <param name="task">The <see cref="Task"/> to execute. Cannot be null.</param>
	/// <param name="action">The <see cref="Action{T}"/> to invoke if an exception occurs. Cannot be null.</param>
	/// <example>
	/// Action&lt;Exception&gt; exAction = (Exception ex) =&gt; Debug.WriteLine(ex.Message);
	/// SomeType.FireAsync("Test Message").FireAndForget(exAction);
	/// </example>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(FireAndForget), "David McCarter", "7/13/2021", CodeCredit = "Original code from: https://weblog.west-wind.com/posts/2021/Jul/07/Thoughts-on-AsyncAwait-Conversion-in-a-Desktop-App", UnitTestStatus = UnitTestStatus.Completed, Status = Status.Available)]
	public static void FireAndForget([DisallowNull] this Task task, [DisallowNull] Action<Exception> action)
	{
		task = task.ArgumentNotNull();
		action = action.ArgumentNotNull();

		_ = task.ContinueWith(
			tsk => action(tsk.Exception!),
			CancellationToken.None,
			TaskContinuationOptions.OnlyOnFaulted,
			TaskScheduler.Default);
	}

	/// <summary>
	/// Observes the task and suppresses cancellation exceptions while allowing other exceptions to propagate.
	/// </summary>
	/// <param name="task">The task to observe.</param>
	/// <returns>A task that completes when the source task completes or is canceled.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="task"/> is null.</exception>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(IgnoreCancellation), "Copilot Agent", "07-08-2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static async Task IgnoreCancellation([DisallowNull] this Task task)
	{
		task = task.ArgumentNotNull();

		try
		{
			await task.ConfigureAwait(false);
		}
		catch (OperationCanceledException)
		{
		}
	}

	/// <summary>
	/// Returns the innermost single exception when the source is an <see cref="AggregateException"/>; otherwise returns the original exception.
	/// </summary>
	/// <param name="exception">The exception to unwrap.</param>
	/// <returns>The unwrapped exception when possible; otherwise the original exception.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="exception"/> is null.</exception>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(UnwrapAggregate), "Copilot Agent", "07-08-2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static Exception UnwrapAggregate([DisallowNull] this Exception exception)
	{
		exception = exception.ArgumentNotNull();

		if (exception is not AggregateException aggregateException)
		{
			return exception;
		}

		if (aggregateException.InnerExceptions.Count == 1 && aggregateException.InnerException is Exception singleInnerException && singleInnerException is not AggregateException)
		{
			return singleInnerException;
		}

		var flattenedException = aggregateException.Flatten();

		return flattenedException.InnerExceptions.Count == 1 && flattenedException.InnerException is not null
			? flattenedException.InnerException
			: flattenedException;
	}

	/// <summary>
	/// Awaits completion of the task within the specified timeout.
	/// </summary>
	/// <param name="task">The task to wait for.</param>
	/// <param name="timeout">The timeout interval.</param>
	/// <param name="cancellationToken">A cancellation token used to cancel the wait.</param>
	/// <returns>A task that completes when the source task completes within the timeout.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="task"/> is null.</exception>
	/// <exception cref="TimeoutException">Thrown when the task does not complete within <paramref name="timeout"/>.</exception>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(WithTimeoutAsync), "Copilot Agent", "07-08-2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static Task WithTimeoutAsync([DisallowNull] this Task task, TimeSpan timeout, CancellationToken cancellationToken = default)
	{
		task = task.ArgumentNotNull();

		return task.WaitAsync(timeout, cancellationToken);
	}

	/// <summary>
	/// Awaits completion of the task result within the specified timeout.
	/// </summary>
	/// <typeparam name="T">The result type.</typeparam>
	/// <param name="task">The task to wait for.</param>
	/// <param name="timeout">The timeout interval.</param>
	/// <param name="cancellationToken">A cancellation token used to cancel the wait.</param>
	/// <returns>A task that returns the source result when completed within the timeout.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="task"/> is null.</exception>
	/// <exception cref="TimeoutException">Thrown when the task does not complete within <paramref name="timeout"/>.</exception>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(WithTimeoutAsync), "Copilot Agent", "07-08-2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static Task<T> WithTimeoutAsync<T>([DisallowNull] this Task<T> task, TimeSpan timeout, CancellationToken cancellationToken = default)
	{
		task = task.ArgumentNotNull();

		return task.WaitAsync(timeout, cancellationToken);
	}

}

