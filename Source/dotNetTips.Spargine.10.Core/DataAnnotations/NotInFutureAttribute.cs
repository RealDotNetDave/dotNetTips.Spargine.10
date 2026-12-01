// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Tester
// Author           : David McCarter
// Created          : 07-10-2019
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-01-2026
// ***********************************************************************
// <copyright file="NotInFutureAttribute.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Provides validation for property values that must not be in the future.</summary>
// ***********************************************************************

using System.ComponentModel.DataAnnotations;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Core.DataAnnotations;

/// <summary>
/// Validates that a property value is null or a <see cref="DateTimeOffset"/> that is not later than the current UTC time.
/// </summary>
/// <seealso cref="ValidationAttribute" />
[AttributeUsage(AttributeTargets.Property)]
[Information(Status = Status.New, Documentation = "")]
public sealed class NotInFutureAttribute : ValidationAttribute
{
	/// <summary>
	/// Determines whether the specified value is null or a <see cref="DateTimeOffset"/> no later than the current UTC time.
	/// </summary>
	/// <param name="value">The value to validate. Null is considered valid; non-null values must be a <see cref="DateTimeOffset"/>.</param>
	/// <returns><see langword="true"/> if the value is null or is a <see cref="DateTimeOffset"/> no later than the current UTC time; otherwise, <see langword="false"/>.</returns>
	[Information(nameof(IsValid), UnitTestStatus = UnitTestStatus.Completed, Status = Status.Available)]
	public override bool IsValid(object? value) => value is null || (value is DateTimeOffset date && date <= DateTimeOffset.UtcNow);
}
