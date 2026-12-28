// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Tester
// Author           : David McCarter
// Created          : 07-10-2019
//
// Last Modified By : David McCarter
// Last Modified On : 12-28-2026
// ***********************************************************************
// <copyright file="PersonValidator.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Provides options validation for person models.</summary>
// ***********************************************************************
using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Tester.Models.RefTypes;

using Microsoft.Extensions.Options;

using ValuePerson = DotNetTips.Spargine.Tester.Models.ValueTypes.Person;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.Models.Common;

/// <summary>
/// Provides generated options validation for reference-type persons, person records, and wrapped value-type persons.
/// </summary>
[OptionsValidator]
[Information(Status = Status.New, Documentation = "https://bit.ly/SpargineTester")]
public sealed partial class PersonValidator :
	IValidateOptions<Person>,
	IValidateOptions<PersonRecord>,
	IValidateOptions<ValuePersonOptions>
{
	/// <summary>
	/// Validates the annotated members of the specified value-type person by wrapping it as an options instance.
	/// </summary>
	/// <param name="name">The name of the options instance being validated, or <see langword="null"/> if no specific name is required.</param>
	/// <param name="person">The value-type person whose annotated members are validated.</param>
	/// <returns>A <see cref="ValidateOptionsResult"/> indicating whether validation succeeded or failed, including any validation error messages.</returns>
	[Information(nameof(Validate), UnitTestStatus = UnitTestStatus.Completed, Status = Status.New)]
	public ValidateOptionsResult Validate(string? name, ValuePerson person)
	{
		return this.Validate(name, new ValuePersonOptions(person));
	}
}


