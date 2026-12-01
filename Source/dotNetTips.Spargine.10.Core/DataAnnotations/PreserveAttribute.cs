// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Core
// Author           : David McCarter
// Created          : 09-28-2020
//
// Last Modified By : David McCarter
// Last Modified On : 11-26-2026
// ***********************************************************************
// <copyright file="PreserveAttribute.cs" company="dotNetTips.com - McCarter Consulting">
//     Copyright (c) McCarter Consulting. All rights reserved.
// </copyright>
// <summary>
// Attribute to make it easier to look at code and know that the code
// needs to be preserved due to one of the reasons in PreserveReason.
// </summary>
// ***********************************************************************

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

using System.Diagnostics.CodeAnalysis;

namespace DotNetTips.Spargine.Core.DataAnnotations;

/// <summary>
/// Attribute used to indicate that the associated code should be preserved during compilation or linking processes, typically for reasons specified in <see cref="PreserveReason"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Delegate, Inherited = false)]
[Information(nameof(PreserveAttribute), "David McCarter", "2/7/2023", Version = "1", Status = Status.UpdateDocumentation, Documentation = "")]
public sealed class PreserveAttribute : Attribute
{
	private readonly DateTimeOffset _createdOn;

	/// <summary>
	/// Initializes a new instance of the <see cref="PreserveAttribute"/> class with a specified reason for preservation.
	/// </summary>
	/// <param name="reason">The reason why the associated code needs to be preserved.</param>
	public PreserveAttribute(string reason)
	: this(PreserveReason.None, reason, string.Empty, string.Empty)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PreserveAttribute"/> class with a specified reason for preservation, the date the reason was created, and the developer who created the reason.
	/// </summary>
	/// <param name="reason">The reason why the associated code needs to be preserved.</param>
	/// <param name="createdOn">The date when the reason was created, in a format that can be parsed by <see cref="DateTimeOffset.TryParse(string, out DateTimeOffset)"/>.</param>
	/// <param name="createdBy">The name of the developer who created the reason.</param>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="createdBy"/> or <paramref name="reason"/> is null.</exception>
	public PreserveAttribute(string reason, string createdOn, string createdBy)
		: this(PreserveReason.None, reason, createdOn, createdBy)
	{

		if (string.IsNullOrEmpty(createdOn) is false && DateTimeOffset.TryParse(createdOn, out var createdDate))
		{
			this._createdOn = createdDate;
		}
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PreserveAttribute"/> class with specified preservation details.
	/// </summary>
	/// <param name="preserveReason">The reason for preservation, as defined in <see cref="PreserveReason"/>.</param>
	/// <param name="createdOn">The date when the reason was created, in a format that can be parsed by <see cref="DateTimeOffset.TryParse(string, out DateTimeOffset)"/>.</param>
	/// <param name="createdBy">The name of the developer who created the reason.</param>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="createdBy"/> is null.</exception>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
	public PreserveAttribute(PreserveReason preserveReason, string createdOn, string createdBy)
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
	{
		this.CreatedBy = createdBy ?? throw new ArgumentNullException(nameof(createdBy));
		this.PreserveReason = preserveReason;
		this.Reason = string.Empty;

		if (string.IsNullOrEmpty(createdOn) is false && DateTimeOffset.TryParse(createdOn, out var createdDate))
		{
			this._createdOn = createdDate;
		}
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PreserveAttribute"/> class with specified preservation details.
	/// </summary>
	/// <param name="preserveReason">The reason for preservation, as defined in <see cref="PreserveReason"/>.</param>
	/// <param name="reason">A detailed description of the reason for preservation.</param>
	/// <param name="createdOn">The date when the reason was created, in a format that can be parsed by <see cref="DateTimeOffset.TryParse(string, out DateTimeOffset)"/>.</param>
	/// <param name="createdBy">The name of the developer who created the reason.</param>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="createdBy"/> or <paramref name="reason"/> is null.</exception>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
	public PreserveAttribute(PreserveReason preserveReason, string reason, string createdOn, string createdBy)
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
	{
		this.CreatedBy = createdBy ?? throw new ArgumentNullException(nameof(createdBy));
		this.PreserveReason = preserveReason;
		this.Reason = reason ?? throw new ArgumentNullException(nameof(reason));

		if (string.IsNullOrEmpty(createdOn) is false && DateTimeOffset.TryParse(createdOn, out var createdDate))
		{
			this._createdOn = createdDate;
		}
	}

	/// <summary>
	/// Gets the name of the developer who created the reason for preservation.
	/// </summary>
	/// <value>The name of the developer.</value>
	public string CreatedBy { [return: NotNull] get; }

	/// <summary>
	/// Gets the date when the reason for preservation was created.
	/// </summary>
	/// <value>The date when the reason was added.</value>
	public DateTimeOffset CreatedOn
	{
		get
		{
			return this._createdOn;
		}
	}

	/// <summary>
	/// Gets the preservation reason as defined in <see cref="PreserveReason"/>.
	/// </summary>
	/// <value>The preservation reason.</value>
	public PreserveReason PreserveReason { get; }

	/// <summary>
	/// Gets the detailed description of the reason for preservation.
	/// </summary>
	/// <value>The detailed reason why the associated code needs to be preserved.</value>
	public string Reason { [return: NotNull] get; }

}
