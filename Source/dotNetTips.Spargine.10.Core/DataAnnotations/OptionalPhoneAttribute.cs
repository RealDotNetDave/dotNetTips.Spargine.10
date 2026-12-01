// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Tester
// Author           : David McCarter
// Created          : 07-10-2019
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-01-2026
// ***********************************************************************
// <copyright file="OptionalPhoneAttribute.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Provides validation for optional phone numbers.</summary>
// ***********************************************************************

using System.ComponentModel.DataAnnotations;

using DotNetTips.Spargine.Core.Properties;
using DotNetTips.Spargine.Core.RegularExpressions;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)


namespace DotNetTips.Spargine.Core.DataAnnotations;

/// <summary>
/// Validates an optional phone number, allowing null or empty values and requiring non-empty values to match the supported phone number format.
/// </summary>
/// <seealso cref="ValidationAttribute" />
[AttributeUsage(AttributeTargets.Property)]
[Information(Status = Status.New, Documentation = "")]
public sealed class OptionalPhoneAttribute : ValidationAttribute
{

	/// <summary>
	/// The empty string
	/// </summary>
	private const string EmptyString = "";

	/// <summary>
	/// Initializes a new instance of the <see cref="OptionalPhoneAttribute"/> class with the standard invalid-phone-number message.
	/// </summary>
	public OptionalPhoneAttribute()
	: base(static () => Resources.ErrorPhoneNumberInvalid)
	{
	}

	/// <summary>
	/// Determines whether the specified value is null, empty, or a string in the supported phone number format.
	/// </summary>
	/// <param name="value">The value to validate. Null and empty strings are allowed; non-empty values must be strings in the supported phone number format.</param>
	/// <returns><see langword="true"/> if the value is null, empty, or a correctly formatted phone number; otherwise, <see langword="false"/>.</returns>
	[Information(nameof(IsValid), UnitTestStatus = UnitTestStatus.Completed, Status = Status.Available)]
	public override bool IsValid(object? value)
	{
		return value is null or EmptyString || (value is string phone && RegexProcessor.HasPhoneNumberFormat(phone));
	}
}
