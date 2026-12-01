// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Tester
// Author           : David McCarter
// Created          : 05-16-2025
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-01-2026
// ***********************************************************************
// <copyright file="PersonValidationExtensions.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Provides extension methods for IPerson implementations, including
// a FullName property that concatenates first and last names.
// </summary>
// ***********************************************************************
using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Tester.Models.Common;
using DotNetTips.Spargine.Tester.Models.RefTypes;

using Microsoft.Extensions.Options;

using ValuePerson = DotNetTips.Spargine.Tester.Models.ValueTypes.Person;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.Extensions;

/// <summary>
/// Provides whole-object validation for the Spargine Person models.
/// </summary>
[Information(Status = Status.New, Documentation = "https://bit.ly/SpargineTester")]
public static class PersonValidationExtensions
{
	private static readonly PersonValidator _validator = new();

	/// <summary>Validates a reference-type person.</summary>
	[Information(nameof(Validate), UnitTestStatus = UnitTestStatus.Completed, Status = Status.New)]
	public static ValidateOptionsResult Validate(this Person person) => _validator.Validate(null, person);

	/// <summary>Validates a value-type person.</summary>
	[Information(nameof(Validate), UnitTestStatus = UnitTestStatus.Completed, Status = Status.New)]
	public static ValidateOptionsResult Validate(this ValuePerson person) => _validator.Validate(null, person);

	/// <summary>Validates a person record.</summary>
	[Information(nameof(Validate), UnitTestStatus = UnitTestStatus.Completed, Status = Status.New)]
	public static ValidateOptionsResult Validate(this PersonRecord person) => _validator.Validate(null, person);
}
