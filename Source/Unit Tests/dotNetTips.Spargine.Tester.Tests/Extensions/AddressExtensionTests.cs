// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Tester.Tests
// Author           : Copilot Agent
// Created          : 12-01-2026
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-01-2026
// ***********************************************************************
// <copyright file="AddressExtensionTests.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Unit tests for address validation extension methods.</summary>
// ***********************************************************************

using System.Diagnostics.CodeAnalysis;

using DotNetTips.Spargine.Tester.Extensions;

using RefAddress = DotNetTips.Spargine.Tester.Models.RefTypes.Address;
using RefAddressRecord = DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord;
using ValueAddress = DotNetTips.Spargine.Tester.Models.ValueTypes.Address;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.Tests.Extensions;

[ExcludeFromCodeCoverage]
[TestClass]
public sealed class AddressExtensionTests
{

	[TestMethod]
	public void Validate_AddressRecordInvalid_ReturnsFailed()
	{
		// Arrange
		var address = new RefAddressRecord();

		// Act
		var result = address.Validate();

		// Assert
		Assert.IsFalse(result.Succeeded);
	}

	[TestMethod]
	public void Validate_AddressRecordNull_ThrowsArgumentNullException()
	{
		// Arrange
		RefAddressRecord address = null;

		// Act
		var exception = Assert.ThrowsExactly<ArgumentNullException>(() => address.Validate());

		// Assert
		Assert.IsNotNull(exception);
	}

	[TestMethod]
	public void Validate_AddressRecordValid_ReturnsSucceeded()
	{
		// Arrange
		var address = RandomData.GenerateAddress<RefAddressRecord>();

		// Act
		var result = address.Validate();

		// Assert
		Assert.IsTrue(result.Succeeded);
	}

	[TestMethod]
	public void Validate_RefAddressInvalid_ReturnsFailed()
	{
		// Arrange
		var address = new RefAddress();

		// Act
		var result = address.Validate();

		// Assert
		Assert.IsFalse(result.Succeeded);
	}

	[TestMethod]
	public void Validate_RefAddressNull_ThrowsArgumentNullException()
	{
		// Arrange
		RefAddress address = null;

		// Act
		var exception = Assert.ThrowsExactly<ArgumentNullException>(() => address.Validate());

		// Assert
		Assert.IsNotNull(exception);
	}
	[TestMethod]
	public void Validate_RefAddressValid_ReturnsSucceeded()
	{
		// Arrange
		var address = RandomData.GenerateAddress<RefAddress>();

		// Act
		var result = address.Validate();

		// Assert
		Assert.IsTrue(result.Succeeded);
	}

	[TestMethod]
	public void Validate_ValueAddressInvalid_ReturnsFailed()
	{
		// Arrange
		var address = new ValueAddress();

		// Act
		var result = address.Validate();

		// Assert
		Assert.IsFalse(result.Succeeded);
	}

	[TestMethod]
	public void Validate_ValueAddressValid_ReturnsSucceeded()
	{
		// Arrange
		var address = RandomData.GenerateAddress<ValueAddress>();

		// Act
		var result = address.Validate();

		// Assert
		Assert.IsTrue(result.Succeeded);
	}
}
