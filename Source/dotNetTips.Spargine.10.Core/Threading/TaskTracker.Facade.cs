// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Core
// Author           : Copilot Agent
// Created          : 09-24-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-01-2026
// ***********************************************************************
// <copyright file="TaskTracker.Facade.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Static façade around a default singleton <see cref="TaskTracker"/> instance to simplify usage.</summary>
// ***********************************************************************
using System.Diagnostics.CodeAnalysis;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Core.Threading;

/// <summary>
/// Static façade providing quick access to a default <see cref="ITaskTracker"/> instance.
/// Use <see cref="Instance"/> for dependency injection scenarios.
/// </summary>
[Information(nameof(TaskTrackerFacade), UnitTestStatus = UnitTestStatus.Completed, Status = Status.Available, Documentation = "https://bit.ly/SpargineTaskTracker")]
public static class TaskTrackerFacade
{
	/// <inheritdoc cref="ITaskTracker.HasPendingTasks"/>
	[Information(nameof(HasPendingTasks), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.Available)]
	public static bool HasPendingTasks => Instance.HasPendingTasks;

	/// <summary>
	/// Gets the default shared <see cref="ITaskTracker"/> instance.
	/// </summary>
	[Information(nameof(Instance), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.Available)]
	public static ITaskTracker Instance => Singleton<TaskTracker>.Instance;

	/// <inheritdoc cref="ITaskTracker.GetPendingCount"/>
	[Information(nameof(GetPendingCount), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.Available)]
	public static int GetPendingCount() => Instance.GetPendingCount();

	/// <inheritdoc cref="ITaskTracker.Register(Task, Action{Exception}?)"/>
	[Information(nameof(Register), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.Available)]
	public static Ulid Register([DisallowNull] Task task, Action<Exception>? onException = null) => Instance.Register(task, onException);

	/// <inheritdoc cref="ITaskTracker.Unregister(Task)"/>
	[Information(nameof(Unregister), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.Available)]
	public static void Unregister([DisallowNull] Task task) => Instance.Unregister(task);

	/// <inheritdoc cref="ITaskTracker.Unregister(Ulid)"/>
	[Information(nameof(Unregister), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.Available)]
	public static bool Unregister(Ulid key) => Instance.Unregister(key);

	/// <inheritdoc cref="ITaskTracker.WaitForCompletionAsync(TimeSpan?, CancellationToken)"/>
	[Information(nameof(WaitForCompletionAsync), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.NotRequired, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.Available)]
	public static Task<bool> WaitForCompletionAsync(TimeSpan? timeout = null, CancellationToken cancellationToken = default) => Instance.WaitForCompletionAsync(timeout, cancellationToken);
}
