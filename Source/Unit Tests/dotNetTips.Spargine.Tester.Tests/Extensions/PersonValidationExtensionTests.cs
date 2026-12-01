// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Tester.Tests
// Author           : Copilot Agent
// Created          : 12-01-2026
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-01-2026
// ***********************************************************************
// <copyright file="PersonValidationExtensionTests.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Unit tests for person validation extension methods.</summary>
// ***********************************************************************

using System.Diagnostics.CodeAnalysis;

using DotNetTips.Spargine.Tester.Extensions;

using RefPerson = DotNetTips.Spargine.Tester.Models.RefTypes.Person;
using RefPersonRecord = DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord;
using ValuePerson = DotNetTips.Spargine.Tester.Models.ValueTypes.Person;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.Tests.Extensions;

[ExcludeFromCodeCoverage]
[TestClass]
public sealed class PersonValidationExtensionTests
{

	[TestMethod]
	public void Validate_PersonRecordInvalid_ReturnsFailed()
	{
		// Arrange
		var person = new RefPersonRecord();

		// Act
		var result = person.Validate();

		// Assert
		Assert.IsFalse(result.Succeeded);
	}

	[TestMethod]
	public void Validate_PersonRecordNull_ThrowsArgumentNullException()
	{
		// Arrange
		RefPersonRecord person = null;

		// Act
		var exception = Assert.ThrowsExactly<ArgumentNullException>(() => person.Validate());

		// Assert
		Assert.IsNotNull(exception);
	}

	[TestMethod]
	public void Validate_PersonRecordValid_ReturnsSucceeded()
	{
		// Arrange
		var person = RandomData.GeneratePerson<RefPersonRecord>();

		// Act
		var result = person.Validate();

		// Assert
		Assert.IsTrue(result.Succeeded);
	}

	[TestMethod]
	public void Validate_RefPersonInvalid_ReturnsFailed()
	{
		// Arrange
		var person = new RefPerson();

		// Act
		var result = person.Validate();

		// Assert
		Assert.IsFalse(result.Succeeded);
	}

	[TestMethod]
	public void Validate_RefPersonNull_ThrowsArgumentNullException()
	{
		// Arrange
		RefPerson person = null;

		// Act
		var exception = Assert.ThrowsExactly<ArgumentNullException>(() => person.Validate());

		// Assert
		Assert.IsNotNull(exception);
	}
	[TestMethod]
	public void Validate_RefPersonValid_ReturnsSucceeded()
	{
		// Arrange
		var person = RandomData.GeneratePerson<RefPerson>();

		// Act
		var result = person.Validate();

		// Assert
		Assert.IsTrue(result.Succeeded);
	}

	[TestMethod]
	public void Validate_ValuePersonInvalid_ReturnsFailed()
	{
		// Arrange
		var person = new ValuePerson();

		// Act
		var result = person.Validate();

		// Assert
		Assert.IsFalse(result.Succeeded);
	}

	[TestMethod]
	public void Validate_ValuePersonValid_ReturnsSucceeded()
	{
		// Arrange
		var person = RandomData.GeneratePerson<ValuePerson>();

		// Act
		var result = person.Validate();

		// Assert
		Assert.IsTrue(result.Succeeded);
	}
}
