// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Tester
// Author           : David McCarter
// Created          : 05-16-2025
//
// Last Modified By : David McCarter
// Last Modified On : 11-25-2026
// ***********************************************************************
// <copyright file="PersonExtensions.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Provides extension methods for IPerson implementations, including
// a FullName property that concatenates first and last names.
// </summary>
// ***********************************************************************
using System.Diagnostics.CodeAnalysis;

using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Tester.Models.Common;
using DotNetTips.Spargine.Tester.Models.RefTypes;


//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Tester.Extensions;

/// <summary>
/// Provides extension methods for the <see cref="Person"/> type.
/// </summary>
[Information(nameof(PersonExtensions), Status = Status.Available, Documentation = "https://bit.ly/SpargineTester")]
public static class PersonExtensions
{
	/// <summary>
	/// Extension methods for the <see cref="Person"/> class.
	/// </summary>
	extension<TPerson, TAddress>([NotNull] IPerson<TPerson, TAddress> person)
		where TPerson : IPerson<TPerson, TAddress>
		where TAddress : IAddress<TAddress>
	{
		/// <summary>
		/// Gets the full name of the person by concatenating the first and last names.
		/// </summary>
		/// <value>
		/// A string containing the person's first name followed by their last name, separated by a space.
		/// </value>
		[Information(nameof(get_FullName), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
		public string FullName
		{
			get
			{
				return $"{person.FirstName}{ControlChars.Space}{person.LastName}";
			}
		}

		/// <summary>
		/// Gets the age of the person as a <see cref="TimeSpan"/> since their birth date.
		/// </summary>
		/// <value>
		/// A <see cref="TimeSpan"/> representing the duration from the person's birth date to the current UTC date and time.
		/// </value>
		[Information(nameof(get_Age), OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, UnitTestStatus = UnitTestStatus.Completed, Status = Status.Available)]
		public TimeSpan Age
		{
			get
			{
				return person.BornOn is { } bornOn ? DateTimeOffset.UtcNow - bornOn : TimeSpan.Zero;
			}
		}
	}
}
