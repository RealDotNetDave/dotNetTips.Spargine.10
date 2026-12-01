// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Tester
// Author           : David McCarter
// Created          : 07-10-2019
//
// Last Modified By : David McCarter
// Last Modified On : 11-25-2026
// ***********************************************************************
// <copyright file="AddressValidator.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary></summary>
// ***********************************************************************

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Tester.Models.RefTypes;

using Microsoft.Extensions.Options;

using ValueAddress = DotNetTips.Spargine.Tester.Models.ValueTypes.Address;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.Models.Common;

/// <summary>
/// Validates the annotations on reference-type, value-type, and record addresses.
/// </summary>
[Information(Status = Status.New, Documentation = "https://bit.ly/SpargineTester")]
[OptionsValidator]
public sealed partial class AddressValidator :
		IValidateOptions<Address>,
		IValidateOptions<AddressRecord>,
		IValidateOptions<ValueAddressOptions>
{
	/// <summary>
	/// Validates a value-type address and returns its validation result.
	/// </summary>
	/// <param name="name">The name associated with the address, or <see langword="null"/>.</param>
	/// <param name="address">The address to validate.</param>
	/// <returns>The result of validating the annotated properties.</returns>
	[Information(nameof(Validate), UnitTestStatus = UnitTestStatus.None, Status = Status.New)]
	public ValidateOptionsResult Validate(string? name, ValueAddress address) =>
		this.Validate(name, new ValueAddressOptions(address));
}


