// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Core.Tests
// Author           : Copilot Agent
// Created          : 12-01-2026
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-01-2026
// ***********************************************************************
// <copyright file="DataAnnotationsAttributeTests.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Tests validation attributes in the DotNetTips.Spargine.Core.DataAnnotations namespace.</summary>
// ***********************************************************************

using System.Diagnostics.CodeAnalysis;

using DotNetTips.Spargine.Core.DataAnnotations;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Core.Tests.DataAnnotations;

[ExcludeFromCodeCoverage]
[TestClass]
public sealed class DataAnnotationsAttributeTests
{
	[TestMethod]
	public void NotInFutureAttributeIsValid_NullValue_ReturnsTrue()
	{
		// Arrange
		var attribute = new NotInFutureAttribute();

		// Act
		var result = attribute.IsValid(null);

		// Assert
		Assert.IsTrue(result);
	}

	[TestMethod]
	public void NotInFutureAttributeIsValid_PastDate_ReturnsTrue()
	{
		// Arrange
		var attribute = new NotInFutureAttribute();
		var value = DateTimeOffset.UtcNow.AddDays(-1);

		// Act
		var result = attribute.IsValid(value);

		// Assert
		Assert.IsTrue(result);
	}

	[TestMethod]
	public void NotInFutureAttributeIsValid_FutureDate_ReturnsFalse()
	{
		// Arrange
		var attribute = new NotInFutureAttribute();
		var value = DateTimeOffset.UtcNow.AddDays(1);

		// Act
		var result = attribute.IsValid(value);

		// Assert
		Assert.IsFalse(result);
	}

	[TestMethod]
	public void NotInFutureAttributeIsValid_WrongType_ReturnsFalse()
	{
		// Arrange
		var attribute = new NotInFutureAttribute();

		// Act
		var result = attribute.IsValid(DateTime.UtcNow);

		// Assert
		Assert.IsFalse(result);
	}

	[TestMethod]
	public void OptionalPhoneAttributeIsValid_NullValue_ReturnsTrue()
	{
		// Arrange
		var attribute = new OptionalPhoneAttribute();

		// Act
		var result = attribute.IsValid(null);

		// Assert
		Assert.IsTrue(result);
	}

	[TestMethod]
	public void OptionalPhoneAttributeIsValid_EmptyValue_ReturnsTrue()
	{
		// Arrange
		var attribute = new OptionalPhoneAttribute();

		// Act
		var result = attribute.IsValid(string.Empty);

		// Assert
		Assert.IsTrue(result);
	}

	[TestMethod]
	public void OptionalPhoneAttributeIsValid_ValidPhoneNumber_ReturnsTrue()
	{
		// Arrange
		var attribute = new OptionalPhoneAttribute();

		// Act
		var result = attribute.IsValid("+1 (555) 123-4567");

		// Assert
		Assert.IsTrue(result);
	}

	[TestMethod]
	public void OptionalPhoneAttributeIsValid_InvalidPhoneNumber_ReturnsFalse()
	{
		// Arrange
		var attribute = new OptionalPhoneAttribute();

		// Act
		var result = attribute.IsValid("not-a-phone-number");

		// Assert
		Assert.IsFalse(result);
	}

	[TestMethod]
	public void OptionalPhoneAttributeIsValid_WrongType_ReturnsFalse()
	{
		// Arrange
		var attribute = new OptionalPhoneAttribute();

		// Act
		var result = attribute.IsValid(5551234567L);

		// Assert
		Assert.IsFalse(result);
	}
}
