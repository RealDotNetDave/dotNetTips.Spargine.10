// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Tester
// Author           : David McCarter
// Created          : 07-10-2019
//
// Last Modified By : David McCarter
// Last Modified On : 11-26-2026
// ***********************************************************************
// <copyright file="OptionalPhoneAttribute.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.ComponentModel.DataAnnotations;

using DotNetTips.Spargine.Core.Properties;
using DotNetTips.Spargine.Core.RegularExpressions;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)


namespace DotNetTips.Spargine.Core.DataAnnotations;

/// <summary>
/// Class OptionalPhoneAttribute. This class cannot be inherited.
/// Implements the <see cref="ValidationAttribute" />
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
	/// Initializes a new instance of the <see cref="OptionalPhoneAttribute"/> class.
	/// </summary>
	public OptionalPhoneAttribute()
	: base(static () => Resources.ErrorPhoneNumberInvalid)
	{
	}

	/// <summary>
	/// Determines whether the specified value of the object is valid.
	/// </summary>
	/// <param name="value">The value of the object to validate.</param>
	/// <returns><see langword="true" /> if the specified value is valid; otherwise, <see langword="false" />.</returns>
	[Information(nameof(IsValid), UnitTestStatus = UnitTestStatus.None, Status = Status.New)]
	public override bool IsValid(object? value)
	{
		return value is null or EmptyString || (value is string phone && RegexProcessor.HasPhoneNumberFormat(phone));
	}
}
