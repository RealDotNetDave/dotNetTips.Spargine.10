// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Tester
// Author           : David McCarter
// Created          : 11-25-2026
//
// Last Modified By : David McCarter
// Last Modified On : 11-25-2026
// ***********************************************************************
// <copyright file="ValueAddressOptions.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary></summary>
// ***********************************************************************
using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Tester.Models.ValueTypes;

using Microsoft.Extensions.Options;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.Models.Common;

/// <summary>
/// Wraps an address value for the options validation source generator.
/// </summary>
/// <param name="address">The address to validate.</param>
[Information(Status = Status.New, Documentation = "https://bit.ly/SpargineTester")]
public sealed class ValueAddressOptions(Address address)
{
	/// <summary>
	/// Gets the address whose annotated properties are validated.
	/// </summary>
	[Information(nameof(Address), Status = Status.New)]
	[ValidateObjectMembers]
	public Address Address { get; } = address;
}
