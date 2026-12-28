// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Tester
// Author           : David McCarter
// Created          : 07-10-2019
//
// Last Modified By : David McCarter
// Last Modified On : 12-28-2026
// ***********************************************************************
// <copyright file="AddressValidator.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Provides options validation for address models.</summary>
// ***********************************************************************

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Tester.Models.RefTypes;

using Microsoft.Extensions.Options;

using ValueAddress = DotNetTips.Spargine.Tester.Models.ValueTypes.Address;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.Models.Common;

/// <summary>
/// Provides generated options validation for reference-type addresses, address records, and wrapped value-type addresses.
/// </summary>
[Information(Status = Status.New, Documentation = "https://bit.ly/SpargineTester")]
[OptionsValidator]
public sealed partial class AddressValidator :
		IValidateOptions<Address>,
		IValidateOptions<AddressRecord>,
		IValidateOptions<ValueAddressOptions>
{
	/// <summary>
	/// Validates the annotated members of the specified value-type address by wrapping it as an options instance.
	/// </summary>
	/// <param name="name">The name associated with the options instance, or <see langword="null"/> if no specific name is required.</param>
	/// <param name="address">The value-type address whose annotated members are validated.</param>
	/// <returns>A <see cref="ValidateOptionsResult"/> indicating whether validation succeeded or failed, including any validation error messages.</returns>
	[Information(nameof(Validate), UnitTestStatus = UnitTestStatus.Completed, Status = Status.New)]
	public ValidateOptionsResult Validate(string? name, ValueAddress address)
	{
		return this.Validate(name, new ValueAddressOptions(address));
	}
}


