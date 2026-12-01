// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Tester.Tests
// Author           : Copilot Agent
// Created          : 12-01-2026
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-01-2026
// ***********************************************************************
// <copyright file="ValidatorTests.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Unit tests for address and person options validators.</summary>
// ***********************************************************************

using System.Diagnostics.CodeAnalysis;

using DotNetTips.Spargine.Tester.Models.Common;

using RefAddress = DotNetTips.Spargine.Tester.Models.RefTypes.Address;
using RefAddressRecord = DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord;
using RefPerson = DotNetTips.Spargine.Tester.Models.RefTypes.Person;
using RefPersonRecord = DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord;
using ValueAddress = DotNetTips.Spargine.Tester.Models.ValueTypes.Address;
using ValuePerson = DotNetTips.Spargine.Tester.Models.ValueTypes.Person;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.Tests.Models.Common;

[ExcludeFromCodeCoverage]
[TestClass]
public sealed class ValidatorTests
{

	[TestMethod]
	public void AddressValidator_AddressRecordInvalid_ReturnsFailed()
	{
		// Arrange
		var validator = new AddressValidator();
		var address = new RefAddressRecord();

		// Act
		var result = validator.Validate(null, address);

		// Assert
		Assert.IsFalse(result.Succeeded);
	}

	[TestMethod]
	public void AddressValidator_AddressRecordNull_ThrowsArgumentNullException()
	{
		// Arrange
		var validator = new AddressValidator();
		RefAddressRecord address = null;

		// Act
		var exception = Assert.ThrowsExactly<ArgumentNullException>(() => validator.Validate(null, address));

		// Assert
		Assert.IsNotNull(exception);
	}

	[TestMethod]
	public void AddressValidator_AddressRecordValid_ReturnsSucceeded()
	{
		// Arrange
		var validator = new AddressValidator();
		var address = RandomData.GenerateAddress<RefAddressRecord>();

		// Act
		var result = validator.Validate(null, address);

		// Assert
		Assert.IsTrue(result.Succeeded);
	}

	[TestMethod]
	public void AddressValidator_RefAddressInvalid_ReturnsFailed()
	{
		// Arrange
		var validator = new AddressValidator();
		var address = new RefAddress();

		// Act
		var result = validator.Validate(null, address);

		// Assert
		Assert.IsFalse(result.Succeeded);
	}

	[TestMethod]
	public void AddressValidator_RefAddressNull_ThrowsArgumentNullException()
	{
		// Arrange
		var validator = new AddressValidator();
		RefAddress address = null;

		// Act
		var exception = Assert.ThrowsExactly<ArgumentNullException>(() => validator.Validate(null, address));

		// Assert
		Assert.IsNotNull(exception);
	}
	[TestMethod]
	public void AddressValidator_RefAddressValid_ReturnsSucceeded()
	{
		// Arrange
		var validator = new AddressValidator();
		var address = RandomData.GenerateAddress<RefAddress>();

		// Act
		var result = validator.Validate(null, address);

		// Assert
		Assert.IsTrue(result.Succeeded);
	}

	[TestMethod]
	public void AddressValidator_ValueAddressInvalid_ReturnsFailed()
	{
		// Arrange
		var validator = new AddressValidator();
		var address = new ValueAddress();

		// Act
		var result = validator.Validate(null, address);

		// Assert
		Assert.IsFalse(result.Succeeded);
	}

	[TestMethod]
	public void AddressValidator_ValueAddressValid_ReturnsSucceeded()
	{
		// Arrange
		var validator = new AddressValidator();
		var address = RandomData.GenerateAddress<ValueAddress>();

		// Act
		var result = validator.Validate(null, address);

		// Assert
		Assert.IsTrue(result.Succeeded);
	}

	[TestMethod]
	public void PersonValidator_PersonRecordInvalid_ReturnsFailed()
	{
		// Arrange
		var validator = new PersonValidator();
		var person = new RefPersonRecord();

		// Act
		var result = validator.Validate(null, person);

		// Assert
		Assert.IsFalse(result.Succeeded);
	}

	[TestMethod]
	public void PersonValidator_PersonRecordNull_ThrowsArgumentNullException()
	{
		// Arrange
		var validator = new PersonValidator();
		RefPersonRecord person = null;

		// Act
		var exception = Assert.ThrowsExactly<ArgumentNullException>(() => validator.Validate(null, person));

		// Assert
		Assert.IsNotNull(exception);
	}

	[TestMethod]
	public void PersonValidator_PersonRecordValid_ReturnsSucceeded()
	{
		// Arrange
		var validator = new PersonValidator();
		var person = RandomData.GeneratePerson<RefPersonRecord>();

		// Act
		var result = validator.Validate(null, person);

		// Assert
		Assert.IsTrue(result.Succeeded);
	}

	[TestMethod]
	public void PersonValidator_RefPersonInvalid_ReturnsFailed()
	{
		// Arrange
		var validator = new PersonValidator();
		var person = new RefPerson();

		// Act
		var result = validator.Validate(null, person);

		// Assert
		Assert.IsFalse(result.Succeeded);
	}

	[TestMethod]
	public void PersonValidator_RefPersonNull_ThrowsArgumentNullException()
	{
		// Arrange
		var validator = new PersonValidator();
		RefPerson person = null;

		// Act
		var exception = Assert.ThrowsExactly<ArgumentNullException>(() => validator.Validate(null, person));

		// Assert
		Assert.IsNotNull(exception);
	}

	[TestMethod]
	public void PersonValidator_RefPersonValid_ReturnsSucceeded()
	{
		// Arrange
		var validator = new PersonValidator();
		var person = RandomData.GeneratePerson<RefPerson>();

		// Act
		var result = validator.Validate(null, person);

		// Assert
		Assert.IsTrue(result.Succeeded);
	}

	[TestMethod]
	public void PersonValidator_ValuePersonInvalid_ReturnsFailed()
	{
		// Arrange
		var validator = new PersonValidator();
		var person = new ValuePerson();

		// Act
		var result = validator.Validate(null, person);

		// Assert
		Assert.IsFalse(result.Succeeded);
	}

	[TestMethod]
	public void PersonValidator_ValuePersonValid_ReturnsSucceeded()
	{
		// Arrange
		var validator = new PersonValidator();
		var person = RandomData.GeneratePerson<ValuePerson>();

		// Act
		var result = validator.Validate(null, person);

		// Assert
		Assert.IsTrue(result.Succeeded);
	}
}
