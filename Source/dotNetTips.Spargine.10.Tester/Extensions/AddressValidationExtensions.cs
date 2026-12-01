// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Tester
// Author           : David McCarter
// Created          : 05-16-2025
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-01-2026
// ***********************************************************************
// <copyright file="AddressValidationExtensions.cs" company="dotNetTips.com - McCarter Consulting">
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

using RefAddress = DotNetTips.Spargine.Tester.Models.RefTypes.Address;
using ValueAddress = DotNetTips.Spargine.Tester.Models.ValueTypes.Address;

namespace DotNetTips.Spargine.Tester.Extensions;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

/// <summary>
/// Class AddressValidationExtensions.
/// </summary>
[Information(Status = Status.New, Documentation = "https://bit.ly/SpargineTester")]
public static class AddressValidationExtensions
{
	private static readonly AddressValidator _validator = new();

	/// <summary>
	/// Validates the specified address.
	/// </summary>
	/// <param name="address">The address.</param>
	/// <returns>ValidateOptionsResult.</returns>
	[Information(nameof(Validate), UnitTestStatus = UnitTestStatus.Completed, Status = Status.New)]
	public static ValidateOptionsResult Validate(this RefAddress address) => _validator.Validate(null, address);

	/// <summary>
	/// Validates the specified address.
	/// </summary>
	/// <param name="address">The address.</param>
	/// <returns>ValidateOptionsResult.</returns>
	[Information(nameof(Validate), UnitTestStatus = UnitTestStatus.Completed, Status = Status.New)]
	public static ValidateOptionsResult Validate(this ValueAddress address) => _validator.Validate(null, address);

	/// <summary>
	/// Validates the specified address.
	/// </summary>
	/// <param name="address">The address.</param>
	/// <returns>ValidateOptionsResult.</returns>
	[Information(nameof(Validate), UnitTestStatus = UnitTestStatus.Completed, Status = Status.New)]
	public static ValidateOptionsResult Validate(this AddressRecord address) => _validator.Validate(null, address);
}
