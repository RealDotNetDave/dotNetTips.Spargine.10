// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Core
// Author           : David McCarter
// Created          : 03-16-2023
//
// Last Modified By : David McCarter
// Last Modified On : 12-20-2026
// ***********************************************************************
// <copyright file="RegexProcessor.Methods.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Utility methods for common string regular expressions. Included
// methods: ContainsWord, hash formats, HasPhoneNumberFormat,
// IsCreditCardNumber, IsEmailAddress, IsUrl, IsISBN, and more.
// </summary>
// ***********************************************************************

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

using DotNetTips.Spargine.Core.Cache;

using Microsoft.Extensions.Caching.Memory;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Core.RegularExpressions;

[Information("RegexProcessor.Methods", Status = Status.Available, Documentation = "https://bit.ly/SpargineRegexProcessor")]
public static partial class RegexProcessor
{
	private const string CustomRegexCacheKeyPrefix = "RegexProcessor.CustomRegex|";
	private static readonly Lock _customRegexCacheLock = new();
	private static readonly TimeSpan _defaultCustomRegexCacheTimeout = TimeSpan.FromMinutes(5);
	private static readonly TimeSpan _defaultCustomRegexMatchTimeout = TimeSpan.FromSeconds(2);

	/// <summary>
	/// Determines whether the input begins with a recognizable first and last name pattern.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input begins with a recognizable first and last name pattern; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// The expression supports certain names containing apostrophes, hyphens, and additional name components. This method provides basic name-pattern matching rather than comprehensive validation of personal names across all cultures and languages.
	/// </remarks>
	[Information(nameof(ContainsFirstLastName), "David McCarter", "3/16/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool ContainsFirstLastName(string? input)
	{
		return input is null ? false : FirstLastNameRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input contains at least one word composed of English alphabetic characters.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input contains at least one word composed of English alphabetic characters; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// Word boundaries are used to identify individual words. This method is useful for determining whether text contains alphabetic words rather than exclusively numeric or special characters.
	/// </remarks>
	[Information(nameof(ContainsWord), "David McCarter", "3/16/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool ContainsWord(string? input)
	{
		return input is null ? false : ContainsWordRegex().IsMatch(input);
	}

	/// <summary>
	/// Extracts the first matching version number from the input string.
	/// </summary>
	/// <param name="input">The input string to search for a version number.</param>
	/// <returns>The first matching version number, or an empty string if no version number is found.</returns>
	/// <remarks>
	/// Version numbers may contain two to four numeric components in the format <c>major.minor[.build[.revision]]</c>, such as <c>1.0</c>, <c>2.1.3</c>, or <c>4.5.6.7</c>. This method is useful when processing assembly versions, application metadata, software release information, and diagnostic messages.
	/// </remarks>
	/// <exception cref="ArgumentNullException">Thrown if <paramref name="input"/> is <see langword="null"/>.</exception>
	[Information(nameof(ExtractVersion), "David McCarter", "4/9/2025", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.NotRequired, Status = Status.Available)]
	public static string ExtractVersion(string? input)
	{
		return input is null ? string.Empty : ExtractVersionRegex().Match(input).Value;
	}

	/// <summary>
	/// Gets a cached regular expression for a caller-supplied pattern, creating it when no unexpired entry exists.
	/// </summary>
	/// <param name="pattern">A trusted regular expression pattern.</param>
	/// <param name="options">Options that control how the regular expression is interpreted.</param>
	/// <param name="cacheTimeout">How long the regular expression remains in the cache. Defaults to five minutes.</param>
	/// <param name="matchTimeout">The maximum time allowed for a match operation. Defaults to two seconds.</param>
	/// <returns>The cached or newly created regular expression.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="pattern"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException">Thrown when <paramref name="pattern"/> is not a valid regular expression.</exception>
	/// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="cacheTimeout"/> is not positive, or <paramref name="matchTimeout"/> is invalid.</exception>
	/// <remarks>
	/// Patterns are part of the cache key along with options, current culture, and both timeouts. Do not pass untrusted patterns; the match timeout limits execution time but does not make hostile patterns safe.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(GetCustomRegex), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.Available)]
	public static Regex GetCustomRegex(string pattern, RegexOptions options = RegexOptions.None, TimeSpan? cacheTimeout = null, TimeSpan? matchTimeout = null)
	{
		pattern = pattern.ArgumentNotNull();

		var effectiveCacheTimeout = cacheTimeout ?? _defaultCustomRegexCacheTimeout;

		if (effectiveCacheTimeout <= TimeSpan.Zero)
		{
			ExceptionThrower.ThrowArgumentOutOfRangeException(nameof(cacheTimeout));
		}

		var effectiveMatchTimeout = matchTimeout ?? _defaultCustomRegexMatchTimeout;

		var cacheKey = string.Concat(
			CustomRegexCacheKeyPrefix,
			CultureInfo.CurrentCulture.Name,
			"|",
			((int)options).ToString(CultureInfo.InvariantCulture),
			"|",
			effectiveMatchTimeout.Ticks.ToString(CultureInfo.InvariantCulture),
			"|",
			effectiveCacheTimeout.Ticks.ToString(CultureInfo.InvariantCulture),
			"|",
			pattern);

		var cache = InMemoryCache.Instance.Cache;

		if (cache.TryGetValue<Regex>(cacheKey, out var cachedRegex) && cachedRegex is not null)
		{
			return cachedRegex;
		}

		lock (_customRegexCacheLock)
		{
			if (cache.TryGetValue<Regex>(cacheKey, out var cachedRegexAfterLock) && cachedRegexAfterLock is not null)
			{
				return cachedRegexAfterLock;
			}

			var regex = new Regex(pattern, options, effectiveMatchTimeout);

			_ = cache.Set(cacheKey, regex, new MemoryCacheEntryOptions().SetAbsoluteExpiration(effectiveCacheTimeout));

			return regex;
		}
	}

	/// <summary>
	/// Extracts and combines all decimal digit characters found in the input string, preserving their original order.
	/// </summary>
	/// <param name="input">The input string to extract digits from.</param>
	/// <returns>A string containing all decimal digit characters from the input in their original order.</returns>
	/// <remarks>
	/// A pooled <see cref="System.Text.StringBuilder"/> is used to reduce temporary object allocations and is returned to the pool after processing.
	/// </remarks>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="input"/> is <see langword="null"/>.</exception>
	[Information(nameof(GetNumbers), UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static string GetNumbers(string input)
	{
		ArgumentNullException.ThrowIfNull(input);

		var sb = _stringBuilderPool.Value.Get();

		try
		{
			foreach (Match match in ExtractNumbersRegexSingleLine().Matches(input))
			{
				_ = sb.Append(match.Value);
			}

			return sb.ToString();
		}
		finally
		{
			_stringBuilderPool.Value.Return(sb.Clear());
		}
	}

	/// <summary>
	/// Determines whether the supplied input matches a supported telephone number format.
	/// </summary>
	/// <param name="input">The telephone number input to check.</param>
	/// <returns><c>true</c> if <paramref name="input"/> matches a supported telephone number format; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// Supported formats can include international dialing prefixes, decimal digits, parentheses, common separators, and optional telephone extensions. Leading and trailing whitespace is ignored using span-based trimming without creating a separate trimmed string. Null and empty values return <see langword="false"/>. This method validates formatting rather than confirming that a telephone number is assigned or operational.
	/// </remarks>
	[Information(nameof(HasPhoneNumberFormat), UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool HasPhoneNumberFormat(string? input)
	{
		return input is not null && PhoneNumberFormatRegex().IsMatch(input.AsSpan().Trim());
	}

	/// <summary>
	/// Determines whether the input matches a supported credit card number pattern.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input matches a supported credit card number pattern; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// Supported patterns include common formats associated with Visa, Mastercard, Discover, and American Express. This method performs pattern-based validation; it does not verify the number using the Luhn algorithm, confirm account validity, or determine whether the card is active.
	/// </remarks>
	[Information(nameof(IsCreditCardNumber), "David McCarter", "3/16/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsCreditCardNumber(string? input)
	{
		return input is null ? false : CreditCardRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input consists of exactly three English alphabetic characters, matching the general structure of an ISO 4217 currency code.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input consists of exactly three English alphabetic characters; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// Examples include <c>USD</c>, <c>EUR</c>, and <c>GBP</c>. This method validates the format rather than verifying the code against the official list of assigned currencies.
	/// </remarks>
	[Information(nameof(IsCurrencyCode), "David McCarter", "3/16/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsCurrencyCode(string? input)
	{
		return input is null ? false : CurrencyCodeRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input contains text matching the supported email address pattern.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input contains text matching the supported email address pattern; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// The expression accommodates common email address structures, including several permitted special characters and IP-address-based domains. Pattern matching does not confirm that an email address exists or can receive messages.
	/// </remarks>
	[Information(nameof(IsEmailAddress), "David McCarter", "3/16/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsEmailAddress(string? input)
	{
		return input is null ? false : EmailAddressRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input matches a supported Globally Unique Identifier (GUID) format.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input matches a supported GUID format; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// Supported formats include the standard hyphen-separated representation and its optional curly-brace form. This method is useful when processing identifiers stored in configuration files, external data sources, or user-provided text.
	/// </remarks>
	[Information(nameof(IsGuid), "David McCarter", "3/16/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsGuid(string? input)
	{
		return input is null ? false : GuidRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input matches a supported IPv4 address format.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input matches a supported IPv4 address format; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// The expression checks four dot-separated numeric components, each in the range from 0 through 255. This method is useful when processing network configuration values, application settings, and diagnostic information.
	/// </remarks>
	[Information(nameof(IsIPv4Address), "David McCarter", "10/10/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsIPv4Address(string? input)
	{
		return input is null ? false : IPv4AddressRegex().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input matches the supported IPv6 address pattern.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input matches the supported IPv6 address pattern; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// The current implementation primarily recognizes expanded IPv6 representations consisting of colon-separated hexadecimal groups. It does not support every valid compressed or alternative IPv6 representation.
	/// </remarks>
	[Information(nameof(IsIPv6Address), "David McCarter", "10/10/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsIPv6Address(string? input)
	{
		return input is null ? false : IPv6AddressRegex().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input matches a supported International Standard Book Number (ISBN) format.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input matches a supported ISBN format; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// The expression recognizes ISBN-10 and ISBN-13 patterns containing numeric characters and optional hyphens. It performs structural rather than checksum validation and does not support every ISBN-10 representation.
	/// </remarks>
	[Information(nameof(IsISBN), "David McCarter", "3/16/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsISBN(string? input)
	{
		return input is null ? false : ISBNRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input matches a supported Media Access Control (MAC) address format.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input matches a supported MAC address format; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// The supported format consists of six hexadecimal character pairs separated by colons or hyphens. This method is useful for processing network device identifiers, hardware information, and network diagnostics.
	/// </remarks>
	[Information(nameof(IsMACAddress), "David McCarter", "9/28/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsMACAddress(string? input)
	{
		return input is null ? false : MACAddressSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input contains a sequence of 32 hexadecimal characters consistent with the textual representation of an MD5 hash.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input contains a sequence matching the MD5 hash format; otherwise, <c>false</c>.</returns>
	/// <remarks>This method checks the hash format only; it does not verify integrity or cryptographic authenticity. MD5 is considered cryptographically insecure and should not be used for security-sensitive hashing.</remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(IsMD5Hash), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.Available)]
	public static bool IsMD5Hash(string? input)
	{
		return input is not null && MD5HashRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input contains between one and seven English alphabetic characters.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input contains between one and seven English alphabetic characters; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// Numeric characters, whitespace, and special characters are not permitted. This method is useful for validating short alphabetic identifiers, abbreviations, and codes.
	/// </remarks>
	[Information(nameof(IsOneToSevenAlpha), UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsOneToSevenAlpha(string? input)
	{
		return input is null ? false : OneTo7AlphaRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input contains a number matching the supported scientific notation pattern.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input contains a number matching the supported scientific notation pattern; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// The expression recognizes supported numeric representations with either an uppercase or lowercase exponent indicator, including positive and negative exponents. Examples include <c>1.25E+10</c> and <c>-3.5e-4</c>.
	/// </remarks>
	[Information(nameof(IsScientific), UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsScientific(string? input)
	{
		return input is null ? false : ScientificRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input contains a sequence of 40 hexadecimal characters consistent with the textual representation of a SHA-1 hash.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input contains a sequence matching the SHA-1 hash format; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// This method checks the hash format rather than verifying integrity or cryptographic authenticity. Because SHA-1 is considered cryptographically insecure for many modern security applications, this method is primarily useful when processing legacy hashes and identifiers.
	/// </remarks>
	[Information(nameof(IsSHA1Hash), "David McCarter", "9/28/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsSHA1Hash(string? input)
	{
		return input is null ? false : SHA1HashRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input contains a sequence of 64 hexadecimal characters consistent with the textual representation of a SHA-256 hash.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input contains a sequence matching the SHA-256 hash format; otherwise, <c>false</c>.</returns>
	/// <remarks>This method checks the hash format rather than verifying integrity or cryptographic authenticity.</remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(IsSHA256Hash), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.Available)]
	public static bool IsSHA256Hash(string? input)
	{
		return input is not null && SHA256HashRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input contains a sequence of 96 hexadecimal characters consistent with the textual representation of a SHA-384 hash.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input contains a sequence matching the SHA-384 hash format; otherwise, <c>false</c>.</returns>
	/// <remarks>This method checks the hash format rather than verifying integrity or cryptographic authenticity.</remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(IsSHA384Hash), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.Available)]
	public static bool IsSHA384Hash(string? input)
	{
		return input is not null && SHA384HashRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input contains a sequence of 128 hexadecimal characters consistent with the textual representation of a SHA-512 hash.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input contains a sequence matching the SHA-512 hash format; otherwise, <c>false</c>.</returns>
	/// <remarks>This method checks the hash format rather than verifying integrity or cryptographic authenticity.</remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Information(nameof(IsSHA512Hash), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.Benchmark, Status = Status.Available)]
	public static bool IsSHA512Hash(string? input)
	{
		return input is not null && SHA512HashRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input contains a URL matching a supported HTTP, HTTPS, or FTP pattern.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input contains a URL matching a supported pattern; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// This method can assist with identifying URLs in text, processing configuration values, and performing preliminary input checks. It does not verify whether the destination exists or is accessible.
	/// </remarks>
	[Information(nameof(IsUrl), "David McCarter", "3/16/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsUrl(string? input)
	{
		return input is null ? false : UrlRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input matches a supported domain name pattern.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input matches a supported domain name pattern; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// The current implementation recognizes a predefined set of top-level domains, including <c>.com</c>, <c>.org</c>, <c>.net</c>, <c>.mil</c>, and <c>.edu</c>. This method performs pattern-based validation rather than DNS resolution and does not recognize every available top-level domain.
	/// </remarks>
	[Information(nameof(IsUrlDomainAddress), "David McCarter", "9/28/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsUrlDomainAddress(string? input)
	{
		return input is null ? false : UrlDomainAddressRegexSingleLine().IsMatch(input);
	}

	/// <summary>
	/// Determines whether the input contains at least one character.
	/// </summary>
	/// <param name="input">The input string to check.</param>
	/// <returns><c>true</c> if the input contains at least one character; otherwise, <c>false</c>.</returns>
	/// <remarks>
	/// The underlying expression accepts both word and non-word characters, including whitespace and special characters. Consequently, this method should not be considered a security-oriented input validation mechanism.
	/// </remarks>
	[Information(nameof(IsValidString), "David McCarter", "9/28/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static bool IsValidString(string? input)
	{
		return input is null ? false : StringRegex().IsMatch(input);
	}

	/// <summary>
	/// Removes text matching HTML tag patterns from the input string or replaces matched tags with the specified replacement string.
	/// </summary>
	/// <param name="input">The input string to process.</param>
	/// <param name="replacement">The replacement string for matched tags. Defaults to an empty string.</param>
	/// <returns>The input string with matched HTML tag patterns replaced by <paramref name="replacement"/>.</returns>
	/// <remarks>
	/// This method is useful for basic text cleanup and formatting. It is not intended to replace a dedicated HTML parser or a security-focused HTML sanitization library.
	/// </remarks>
	[Information(nameof(RemoveHtml), "David McCarter", "8/1/2024", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static string? RemoveHtml(string? input, in string replacement = ControlChars.EmptyString)
	{
		return input is null ? input : RemoveHtmlRegex().Replace(input, replacement);
	}

	/// <summary>
	/// Removes or replaces characters that are not English alphabetic characters or ASCII digits.
	/// </summary>
	/// <param name="input">The input string to process.</param>
	/// <param name="replacement">The replacement text for characters outside the supported character set. Defaults to an empty string.</param>
	/// <returns>The input string with unsupported characters replaced by <paramref name="replacement"/>.</returns>
	/// <remarks>
	/// This method is useful for normalizing identifiers, generating simplified strings, and preparing text for operations that require alphanumeric content.
	/// </remarks>
	[Information(nameof(RemoveSpecialChar), "David McCarter", "8/1/2024", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static string? RemoveSpecialChar(string? input, in string replacement = ControlChars.EmptyString)
	{
		return input is null ? input : RemoveSpecialCharRegex().Replace(input, replacement);
	}

	/// <summary>
	/// Replaces consecutive occurrences of carriage return (CR) and line feed (LF) characters with the specified replacement string.
	/// </summary>
	/// <param name="input">The input string to process.</param>
	/// <param name="replacement">The replacement string for matched CR and LF sequences. Defaults to an empty string.</param>
	/// <returns>The input string with matched CR and LF sequences replaced by <paramref name="replacement"/>.</returns>
	/// <remarks>
	/// CR and LF characters are removed by default. An alternative such as a space can be supplied to preserve separation between lines. This method is useful when normalizing multiline text, preparing log messages, or converting text into a single-line representation.
	/// </remarks>
	[Information(nameof(ReplaceCrLf), "David McCarter", "9/28/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static string? ReplaceCrLf(string? input, in string replacement = ControlChars.EmptyString)
	{
		return input is null || replacement is null ? input : RemoveCrLfRegex().Replace(input, replacement);
	}

	/// <summary>
	/// Replaces consecutive whitespace characters with the specified replacement string.
	/// </summary>
	/// <param name="input">The input string to process.</param>
	/// <param name="replacement">The replacement string for whitespace sequences. Defaults to an underscore (<c>_</c>).</param>
	/// <returns>The input string with matched whitespace sequences replaced by <paramref name="replacement"/>.</returns>
	/// <remarks>
	/// The expression processes whitespace beyond ordinary spaces, including tabs and newline characters. This method is useful for generating identifiers, normalizing text, and preparing strings for naming conventions that do not permit whitespace.
	/// </remarks>
	[Information(nameof(ReplaceSpaces), "David McCarter", "3/16/2023", UnitTestStatus = UnitTestStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static string? ReplaceSpaces(string? input, in string replacement = "_")
	{
		return input is null || replacement is null ? input : SpacesRegex().Replace(input, replacement);
	}
}
