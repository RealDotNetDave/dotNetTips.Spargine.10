// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Tester
// Author           : David McCarter
// Created          : 07-10-2019
//
// Last Modified By : David McCarter
// Last Modified On : 11-26-2026
// ***********************************************************************
// <copyright file="PersonValidator.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary></summary>
// ***********************************************************************
using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Tester.Models.RefTypes;

using Microsoft.Extensions.Options;

using ValuePerson = DotNetTips.Spargine.Tester.Models.ValueTypes.Person;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.Models.Common;
/// <summary>
/// Class PersonValidator. This class cannot be inherited.
/// </summary>
[OptionsValidator]
[Information(Status = Status.New, Documentation = "https://bit.ly/SpargineTester")]
public sealed partial class PersonValidator :
	IValidateOptions<Person>,
	IValidateOptions<PersonRecord>,
	IValidateOptions<ValuePersonOptions>
{
	/// <summary>
	/// Validates the specified person.
	/// </summary>
	/// <param name="name">The name of the options instance
	/// being validated, or <see langword="null"/> if no
	/// specific name is required.</param>
	/// <param name="person">The person to validate.</param>
	/// <returns>A <see cref="ValidateOptionsResult"/>
	/// indicating whether validation succeeded or failed,
	/// including any validation error messages.</returns>
	[Information(nameof(Validate), UnitTestStatus = UnitTestStatus.None, Status = Status.New)]
	public ValidateOptionsResult Validate(string? name, ValuePerson person) => this.Validate(name, new ValuePersonOptions(person));
}


