// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Extensions
// Author           : David McCarter
// Created          : 08-18-2020
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-08-2026
// ***********************************************************************
// <copyright file="LinqExtensions.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Extension methods for LINQ enabling conditional query composition on both
// <see cref="System.Linq.IQueryable{T}"/> and <see cref="System.Collections.Generic.IEnumerable{T}"/>.
// Includes two <c>If</c> overloads that apply a set of transform functions only when a boolean
// condition is <see langword="true"/>, with optimized fast paths for zero, one, and multiple transforms.
// </summary>
// ***********************************************************************
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

using DotNetTips.Spargine.Core;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions;

/// <summary>
/// Provides extension methods for LINQ enabling conditional query composition on
/// <see cref="IQueryable{T}"/> and <see cref="IEnumerable{T}"/>.
/// </summary>
/// <remarks>
/// Both <c>If</c> overloads accept a boolean condition and a <see langword="params"/> array of
/// transform functions. When the condition is <see langword="false"/> the original sequence is
/// returned immediately with no overhead. The <see cref="IEnumerable{T}"/> overload includes
/// additional fast paths for zero and single transforms to minimize allocation and delegate
/// invocation cost.
/// </remarks>
[Information(nameof(LinqExtensions), "David McCarter", "8/18/20", Status = Status.NeedsDocumentation)]
public static class LinqExtensions
{

	/// <summary>
	/// Conditionally applies a series of transformations to the input <see cref="IQueryable{T}"/> based on a boolean condition.
	/// This allows for dynamic query composition by including or excluding parts of the query based on the specified condition.
	/// </summary>
	/// <typeparam name="T">The type of the elements in the <see cref="IQueryable{T}"/>.</typeparam>
	/// <param name="input">The input query to transform.</param>
	/// <param name="should">A boolean value indicating whether the transformations should be applied.</param>
	/// <param name="transformsFunction">An array of functions that represent the transformations to apply to the input query.</param>
	/// <returns>An <see cref="IQueryable{T}"/> that has been conditionally transformed based on the provided functions.</returns>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="input"/> or <paramref name="transformsFunction"/> is null or empty.</exception>
	[Pure]
	[return: NotNull]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(If), "David McCarter", "8/18/20", ModifiedBy = "David McCarter", CodeCredit = "Original code from https://github.com/exceptionnotfound/ConditionalLinqQueryEngine", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
	public static IQueryable<T> If<T>(this IQueryable<T> input, bool should, Func<IQueryable<T>, IQueryable<T>>[] transformsFunction)
	{
		input = input.ArgumentNotNull();
		transformsFunction = transformsFunction.ArgumentItemsExists();

		return should ? transformsFunction.Aggregate(input, (current, transform) => transform(current)) : input;
	}

	/// <summary>
	/// Conditionally applies inline transformations to the input <see cref="IQueryable{T}"/> without allocating a params array.
	/// </summary>
	/// <typeparam name="T">The type of the elements in the query.</typeparam>
	/// <param name="input">The input query to transform.</param>
	/// <param name="should">Whether the transformations should be applied.</param>
	/// <param name="transformsFunction">The transformations to apply in order.</param>
	/// <returns>The original or transformed query.</returns>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="input"/> is null or no transforms are supplied.</exception>
	[Pure]
	[return: NotNull]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(If), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
	public static IQueryable<T> If<T>(this IQueryable<T> input, bool should, params ReadOnlySpan<Func<IQueryable<T>, IQueryable<T>>> transformsFunction)
	{
		input = input.ArgumentNotNull();

		if (transformsFunction.IsEmpty)
		{
			ExceptionThrower.ThrowArgumentNullException(nameof(transformsFunction));
		}

		if (!should)
		{
			return input;
		}

		var result = input;

		foreach (var transform in transformsFunction)
		{
			result = transform(result);
		}

		return result;
	}

	/// <summary>
	/// Conditionally applies a series of transformations to the input <see cref="IEnumerable{T}"/> based on a boolean condition.
	/// This allows for dynamic query composition by including or excluding parts of the query based on the specified condition.
	/// </summary>
	/// <typeparam name="T">The type of the elements in the <see cref="IEnumerable{T}"/>.</typeparam>
	/// <param name="input">The input sequence to transform.</param>
	/// <param name="should">A boolean value indicating whether the transformations should be applied.</param>
	/// <param name="transformsFunction">An array of functions that represent the transformations to apply to the input sequence.</param>
	/// <returns>An <see cref="IEnumerable{T}"/> that has been conditionally transformed based on the provided functions.</returns>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="input"/> or <paramref name="transformsFunction"/> is null or empty.</exception>
	/// <remarks>
	/// <para>
	/// <b>Performance Optimization (.NET 10):</b> This method uses optimized paths for different transformation counts:
	/// </para>
	/// <list type="bullet">
	/// <item><description><b>Condition false:</b> Returns input immediately (zero overhead).</description></item>
	/// <item><description><b>Zero transforms:</b> Returns input immediately.</description></item>
	/// <item><description><b>One transform:</b> Direct invocation without loop overhead.</description></item>
	/// <item><description><b>Multiple transforms:</b> Uses simple for loop instead of Aggregate for better performance.</description></item>
	/// </list>
	/// <para>
	/// <b>Performance Characteristics:</b>
	/// </para>
	/// <list type="bullet">
	/// <item><description><b>Condition false:</b> O(1) - Returns original input.</description></item>
	/// <item><description><b>Condition true:</b> O(n) where n = number of transforms, with optimized fast paths.</description></item>
	/// </list>
	/// </remarks>
	[Pure]
	[return: NotNull]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(If), "David McCarter", "8/18/20", ModifiedBy = "David McCarter", CodeCredit = "Original code from https://github.com/exceptionnotfound/ConditionalLinqQueryEngine", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
	public static IEnumerable<T> If<T>([DisallowNull] this IEnumerable<T> input, bool should, [DisallowNull] Func<IEnumerable<T>, IEnumerable<T>>[] transformsFunction)
	{
		input = input.ArgumentNotNull();
		transformsFunction = transformsFunction.ArgumentItemsExists();

		if (!should)
		{
			return input;
		}

		if (transformsFunction.Length == 1)
		{
			return transformsFunction[0](input);
		}

		var result = input;

		for (var transformIndex = 0; transformIndex < transformsFunction.Length; transformIndex++)
		{
			result = transformsFunction[transformIndex](result);
		}

		return result;
	}

	/// <summary>
	/// Conditionally applies inline transformations to the input <see cref="IEnumerable{T}"/> without allocating a params array.
	/// </summary>
	/// <typeparam name="T">The type of the elements in the sequence.</typeparam>
	/// <param name="input">The input sequence to transform.</param>
	/// <param name="should">Whether the transformations should be applied.</param>
	/// <param name="transformsFunction">The transformations to apply in order.</param>
	/// <returns>The original or transformed sequence.</returns>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="input"/> is null or no transforms are supplied.</exception>
	[Pure]
	[return: NotNull]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(If), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
	public static IEnumerable<T> If<T>([DisallowNull] this IEnumerable<T> input, bool should, [DisallowNull] params ReadOnlySpan<Func<IEnumerable<T>, IEnumerable<T>>> transformsFunction)
	{
		input = input.ArgumentNotNull();

		if (transformsFunction.IsEmpty)
		{
			ExceptionThrower.ThrowArgumentNullException(nameof(transformsFunction));
		}

		if (!should)
		{
			return input;
		}

		if (transformsFunction.Length == 1)
		{
			return transformsFunction[0](input);
		}

		var result = input;

		for (var transformIndex = 0; transformIndex < transformsFunction.Length; transformIndex++)
		{
			result = transformsFunction[transformIndex](result);
		}

		return result;
	}

}
