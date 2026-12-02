// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Core
// Author           : David McCarter
// Created          : 09-28-2020
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-02-2026
// ***********************************************************************
// <copyright file="InformationAttribute.cs" company="dotNetTips.com - McCarter Consulting">
//     Copyright (c) McCarter Consulting. All rights reserved.
// </copyright>
// <summary>
// Defines metadata for assemblies, types, and other program members. The
// metadata includes authorship, dates, documentation, development status,
// optimization status, benchmark status, unit test status, tags, and version.
// </summary>
// ***********************************************************************
using DotNetTips.Spargine.Core.Properties;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Core.DataAnnotations;

/// <summary>
/// Provides descriptive and lifecycle metadata for assemblies, types, members, and parameters.
/// </summary>
/// <remarks>
/// Use the named properties to record authorship, dates, documentation, status, tags, and version information.
/// </remarks>
[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Delegate, Inherited = false)]
[Information(Status = Status.UpdateDocumentation, Documentation = "https://bit.ly/SpargineInformationAttribute")]
public sealed class InformationAttribute : Attribute
{
	private readonly DateTimeOffset _createdOn;
	private readonly DateTimeOffset _modifiedOn;

	/// <summary>
	/// Initializes a new instance of the <see cref="InformationAttribute"/> class.
	/// </summary>
	public InformationAttribute()
		: this(description: string.Empty, author: Resources.UserUnknown, createdOn: string.Empty, modifiedOn: string.Empty)
	{
		this.Documentation = string.Empty;

	}

	/// <summary>
	/// Initializes a new instance of the <see cref="InformationAttribute"/> class with a description.
	/// </summary>
	/// <param name="description">The description of the member this attribute is applied to.</param>
	public InformationAttribute(string description)
		: this(description, string.Empty, string.Empty, string.Empty)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="InformationAttribute"/> class with a description, author, and creation date.
	/// </summary>
	/// <param name="description">The description of the member this attribute is applied to.</param>
	/// <param name="author">The author of the member.</param>
	/// <param name="createdOn">The creation date of the member.</param>
	public InformationAttribute(string description, string author, string createdOn)
		: this(description, author, createdOn, createdOn)
	{
		if (string.IsNullOrEmpty(createdOn) is false && DateTimeOffset.TryParse(createdOn, out var createdDate))
		{
			this._createdOn = createdDate;
		}
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="InformationAttribute"/> class with a description, author, creation date, and modification date.
	/// </summary>
	/// <param name="description">The description of the member this attribute is applied to.</param>
	/// <param name="author">The author of the member.</param>
	/// <param name="createdOn">The creation date of the member.</param>
	/// <param name="modifiedOn">The modification date of the member.</param>
	public InformationAttribute(string description, string author, string createdOn, string modifiedOn)
	{
		this.Description = description;
		this.Author = string.IsNullOrEmpty(author) ? Resources.UserUnknown : author;

		if (string.IsNullOrEmpty(createdOn) is false && DateTimeOffset.TryParse(createdOn, out var createdDate))
		{
			this._createdOn = createdDate;

			if (string.IsNullOrEmpty(modifiedOn) == DateTimeOffset.TryParse(modifiedOn, out var modifiedDate))
			{
				this._modifiedOn = modifiedDate;
			}
		}

		if (string.IsNullOrEmpty(this.ModifiedBy))
		{
			this.ModifiedBy = author;
		}

		this.Documentation = string.Empty;
	}

	/// <summary>
	/// Gets the author of the member.
	/// </summary>
	/// <value>The member author, or the unknown-user resource value when no author is supplied.</value>
	public string Author { get; }

	/// <summary>
	/// Gets or sets the benchmark status of the member.
	/// </summary>
	/// <value>The current benchmark status.</value>
	public BenchmarkStatus BenchmarkStatus { get; init; } = BenchmarkStatus.None;

	/// <summary>
	/// Gets or sets credit for the person who originally wrote the code.
	/// </summary>
	/// <value>The original code author's credit.</value>
	public string CodeCredit { get; init; } = string.Empty;

	/// <summary>
	/// Gets or sets the creation date of the member.
	/// </summary>
	/// <value>The creation date, or <see langword="null"/> when no date is supplied.</value>
	public DateTimeOffset? CreatedOn { get; init; }

	/// <summary>
	/// Gets the description of the member.
	/// </summary>
	/// <value>The descriptive text supplied for the member.</value>
	public string Description { get; }

	/// <summary>
	/// Gets or sets the URI for external documentation related to the member.
	/// </summary>
	/// <value>The documentation URI, or an empty string when none is supplied.</value>
	public string Documentation { get; init; }

	/// <summary>
	/// Gets or sets the name of the person who last modified the member.
	/// </summary>
	/// <value>The name of the person who last modified the member.</value>
	public string ModifiedBy { get; init; }

	/// <summary>
	/// Gets the last modification date of the member.
	/// </summary>
	/// <value>The modification date, or <see langword="null"/> when no date is supplied.</value>
	public DateTimeOffset? ModifiedOn
	{
		get
		{
			return this._modifiedOn;
		}
	}

	/// <summary>
	/// Gets or sets the optimization status of the member.
	/// </summary>
	/// <value>The current optimization status.</value>
	public OptimizationStatus OptimizationStatus { get; init; } = OptimizationStatus.None;

	/// <summary>
	/// Gets or sets the development status of the member.
	/// </summary>
	/// <value>The current development status.</value>
	public Status Status { get; init; } = Status.NotSet;

	/// <summary>
	/// Gets or sets tags that provide additional categorization or context for the member.
	/// </summary>
	/// <value>An array of tags associated with the member.</value>
	public string[] Tags { get; init; } = [];

	/// <summary>
	/// Gets or sets the unit test status of the member.
	/// </summary>
	/// <value>The current unit test status.</value>
	public UnitTestStatus UnitTestStatus { get; init; } = UnitTestStatus.None;

	/// <summary>
	/// Gets or sets the version of the member.
	/// </summary>
	/// <value>The member version, or an empty string when no version is supplied.</value>
	public string Version { get; init; } = string.Empty;

}
