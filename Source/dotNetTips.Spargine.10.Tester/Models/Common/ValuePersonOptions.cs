// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Tester
// Author           : David McCarter
// Created          : 07-10-2019
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-01-2026
// ***********************************************************************
// <copyright file="ValuePersonOptions.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Wraps a value-type person for options validation.</summary>
// ***********************************************************************
using DotNetTips.Spargine.Core;

using Microsoft.Extensions.Options;

using ValuePerson = DotNetTips.Spargine.Tester.Models.ValueTypes.Person;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.Models.Common;


/// <summary>
/// Wraps a value-type person so the options validation source generator can validate its annotated members.
/// </summary>
/// <param name="person">The value-type person to validate.</param>
[Information(Status = Status.New, Documentation = "https://bit.ly/SpargineTester")]
public sealed class ValuePersonOptions(ValuePerson person)
{
	/// <summary>
	/// Gets the value-type person whose annotated members are validated.
	/// </summary>
	/// <value>The value-type person supplied when this options wrapper was created.</value>
	[ValidateObjectMembers]
	public ValuePerson Person { get; } = person;
}
