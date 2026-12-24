// <copyright file="PersonValSortFixture.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
using System;
using System.Diagnostics.CodeAnalysis;

using DotNetTips.Spargine.Tester.Models.ValueTypes;

namespace DotNetTips.Spargine.Tester.BenchmarkTests.Comparers;

/// <summary>Reproduces sort keys across separate benchmark processes and checks materialized results.</summary>
internal static class PersonValSortFixture
{
	/// <summary>Only the compared fields are seeded. Repeated IDs exercise the secondary key.</summary>
	[SuppressMessage("Security", "CA5394:Do not use insecure randomness", Justification = "Reproducible benchmark sort keys only.")]
	internal static Person[] Create(int count, bool repeatIds)
	{
		var random = new Random(20261222);
		var people = new Person[count];
		var lastNames = new string[Math.Max(8, count / 4)];
		for (var index = 0; index < lastNames.Length; index++)
		{
			lastNames[index] = MakeName(random);
		}

		Span<byte> idBytes = stackalloc byte[16];
		for (var index = 0; index < count; index++)
		{
			random.NextBytes(idBytes);
			var id = repeatIds && index % 2 == 1
				? people[index - 1].Id
				: new Guid(idBytes).ToString("N");

			people[index] = RandomData.GeneratePerson<Person>() with
			{
				Id = id,
				LastName = lastNames[random.Next(lastNames.Length)],
				FirstName = MakeName(random),
			};
		}

		// Mix equal IDs into the rest of the input rather than leaving pairs adjacent.
		random.Shuffle(people.AsSpan());
		return people;
	}

	internal static void CheckOrder(Person[] actual, Person[] expected, int count)
	{
		if (actual.Length != count || expected.Length != count)
		{
			throw new InvalidOperationException("Sorting changed the number of people.");
		}

		for (var index = 0; index < count; index++)
		{
			ref readonly var left = ref actual[index];
			ref readonly var right = ref expected[index];
			if (!string.Equals(left.Id, right.Id, StringComparison.Ordinal) ||
				!string.Equals(left.LastName, right.LastName, StringComparison.Ordinal) ||
				!string.Equals(left.FirstName, right.FirstName, StringComparison.Ordinal))
			{
				throw new InvalidOperationException($"Comparer and ordinal key ordering differ at position {index} for Count={count}.");
			}
		}
	}

	private static string MakeName(Random random) =>
		string.Create(8, random, static (letters, source) =>
		{
			letters[0] = (char)source.Next('A', 'Z' + 1);
			for (var index = 1; index < letters.Length; index++)
			{
				letters[index] = (char)source.Next('a', 'z' + 1);
			}
		});
}
