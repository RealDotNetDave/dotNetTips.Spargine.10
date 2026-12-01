// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Tester
// Author           : David McCarter
// Created          : 07-10-2019
//
// Last Modified By : David McCarter
// Last Modified On : 11-25-2026
// ***********************************************************************
// <copyright file="ValuePersonOptions.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary></summary>
// ***********************************************************************
using DotNetTips.Spargine.Core;

using Microsoft.Extensions.Options;

using ValuePerson = DotNetTips.Spargine.Tester.Models.ValueTypes.Person;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.Models.Common;


/// <summary>
/// Class ValuePersonOptions. This class cannot be inherited.
/// </summary>
/// <param name="person">The person.</param>
[Information(Status = Status.New, Documentation = "https://bit.ly/SpargineTester")]
public sealed class ValuePersonOptions(ValuePerson person)
{
	/// <summary>
	/// Gets the person.
	/// </summary>
	/// <value>The person.</value>
	[ValidateObjectMembers]
	public ValuePerson Person { get; } = person;
}
