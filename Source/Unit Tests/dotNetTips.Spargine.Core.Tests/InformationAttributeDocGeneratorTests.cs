// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Core.Tests
// Author           : David McCarter
// Created          : 05-01-2025
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-03-2026
// ***********************************************************************
// <copyright file="InformationAttributeDocGeneratorTests.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Diagnostics.CodeAnalysis;
using System.Reflection;

using DotNetTips.Spargine.Core.DataAnnotations;
using DotNetTips.Spargine.Extensions;
using DotNetTips.Spargine.Tester;


//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Core.Tests;

[ExcludeFromCodeCoverage]
[TestClass]
public class InformationAttributeDocGeneratorTests
{

	[TestMethod]
	public void GenerateMarkdownDocumentForAssembly_ExtensionBlocks_UsesSourceTypeNames()
	{
		var document = InformationAttributeDocGenerator.GenerateMarkdownDocumentForAssembly(Assembly.GetAssembly(typeof(ListExtensions)));

		Assert.IsTrue(document.Contains("## DotNetTips.Spargine.Extensions.EnumerableExtensions", StringComparison.Ordinal));
		Assert.IsTrue(document.Contains(" PageAsync(System.Int32 pageSize", StringComparison.Ordinal));
		Assert.IsFalse(document.Contains("<G>$", StringComparison.Ordinal));
		Assert.IsFalse(document.Contains("$T0", StringComparison.Ordinal));
	}

	[TestMethod]
	[Information(nameof(GenerateMarkdownDocumentForAssembly_MetadataPresent_IncludesMetadata), CodeCredit = "Example contributor", Tags = ["ExampleTag"], Version = "1.0")]
	public void GenerateMarkdownDocumentForAssembly_MetadataPresent_IncludesMetadata()
	{
		var document = InformationAttributeDocGenerator.GenerateMarkdownDocumentForAssembly(Assembly.GetExecutingAssembly());
		var memberStart = document.IndexOf(nameof(this.GenerateMarkdownDocumentForAssembly_MetadataPresent_IncludesMetadata), StringComparison.Ordinal);

		Assert.IsTrue(memberStart >= 0);

		var nextMemberStart = document.IndexOf("\n### ", memberStart, StringComparison.Ordinal);
		var memberDocumentation = nextMemberStart >= 0 ? document[memberStart..nextMemberStart] : document[memberStart..];

		Assert.IsTrue(memberDocumentation.Contains("**Code Credit:** Example contributor", StringComparison.Ordinal));
		Assert.IsTrue(memberDocumentation.Contains("**Tags:** ExampleTag", StringComparison.Ordinal));
		Assert.IsTrue(memberDocumentation.Contains("**Version:** 1.0", StringComparison.Ordinal));
	}

	[TestMethod]
	[Information(nameof(GenerateMarkdownDocumentForAssembly_ModifiedOnMissing_OmitsModifiedOn))]
	public void GenerateMarkdownDocumentForAssembly_ModifiedOnMissing_OmitsModifiedOn()
	{
		var document = InformationAttributeDocGenerator.GenerateMarkdownDocumentForAssembly(Assembly.GetExecutingAssembly());
		var memberStart = document.IndexOf(nameof(this.GenerateMarkdownDocumentForAssembly_ModifiedOnMissing_OmitsModifiedOn), StringComparison.Ordinal);

		Assert.IsTrue(memberStart >= 0);

		var nextMemberStart = document.IndexOf("\n### ", memberStart, StringComparison.Ordinal);
		var memberDocumentation = nextMemberStart >= 0 ? document[memberStart..nextMemberStart] : document[memberStart..];

		Assert.IsFalse(memberDocumentation.Contains("**Modified On:**", StringComparison.Ordinal));
		Assert.IsFalse(memberDocumentation.Contains("**Code Credit:**", StringComparison.Ordinal));
		Assert.IsFalse(memberDocumentation.Contains("**Tags:**", StringComparison.Ordinal));
		Assert.IsFalse(memberDocumentation.Contains("**Version:**", StringComparison.Ordinal));
	}

	[TestMethod]
	public void GenerateMarkdownDocumentForAssembly_RefParameters_FormatsReadableTypes()
	{
		var document = InformationAttributeDocGenerator.GenerateMarkdownDocumentForAssembly(Assembly.GetExecutingAssembly());

		Assert.IsTrue(document.Contains("SignatureFixture(in System.Collections.Generic.IEnumerable<System.String> items, in System.DateTimeOffset startDate)", StringComparison.Ordinal));
		Assert.IsFalse(document.Contains("IEnumerable`1&", StringComparison.Ordinal));
		Assert.IsFalse(document.Contains("DateTimeOffset&", StringComparison.Ordinal));
	}

	[TestMethod]
	public void GenerateMarkdownDocumentForAssembly_ValidAssembly_Benchmark_ToFile()
	{
		GetDocPath("DotNetTips.Spargine.Benchmark.10.dll", out var filePath, out var outputPath);

		if (filePath.IsNullOrEmpty())
		{
			return;
		}

		var assembly = Assembly.LoadFile(filePath);

		// Act
		var result = InformationAttributeDocGenerator.GenerateMarkdownDocumentForAssembly(assembly, outputPath);

		// Assert
		Assert.IsFalse(string.IsNullOrEmpty(result));
	}

	[TestMethod]
	public void GenerateMarkdownDocumentForAssembly_ValidAssembly_Core_ToFile()
	{

		GetDocPath("DotNetTips.Spargine.10.Core.dll", out var _, out var outputPath);

		var assembly = Assembly.GetAssembly(typeof(App));

		// Act
		var result = InformationAttributeDocGenerator.GenerateMarkdownDocumentForAssembly(assembly, outputPath);

		// Assert
		Assert.IsFalse(string.IsNullOrEmpty(result));
	}

	[TestMethod]
	public void GenerateMarkdownDocumentForAssembly_ValidAssembly_Extensions_ToFile()
	{
		GetDocPath("DotNetTips.Spargine.10.Extensions.dll", out var _, out var outputPath);

		var assembly = Assembly.GetAssembly(typeof(ListExtensions));


		// Act
		var result = InformationAttributeDocGenerator.GenerateMarkdownDocumentForAssembly(assembly, outputPath);

		// Assert
		Assert.IsFalse(string.IsNullOrEmpty(result));
	}

	[TestMethod]
	public void GenerateMarkdownDocumentForAssembly_ValidAssembly_Spargine_ToFile()
	{
		GetDocPath("DotNetTips.Spargine.10.dll", out var filePath, out var outputPath);

		var assembly = Assembly.LoadFile(filePath);

		// Act
		var result = InformationAttributeDocGenerator.GenerateMarkdownDocumentForAssembly(assembly, outputPath);

		// Assert
		Assert.IsFalse(string.IsNullOrEmpty(result));
	}


	[TestMethod]
	public void GenerateMarkdownDocumentForAssembly_ValidAssembly_Tester_ToFile()
	{
		GetDocPath("DotNetTips.Spargine.10.Tester.dll", out var _, out var outputPath);

		var assembly = Assembly.GetAssembly(typeof(RandomData));

		// Act
		var result = InformationAttributeDocGenerator.GenerateMarkdownDocumentForAssembly(assembly, outputPath);

		// Assert
		Assert.IsFalse(string.IsNullOrEmpty(result));
	}

	private static string GetBaseOutputPathFromAssembly()
	{
		// Get the directory where the current assembly is located
		var assemblyLocation = Assembly.GetExecutingAssembly().Location;
		var assemblyDirectory = Path.GetDirectoryName(assemblyLocation);

		// Navigate up to find the base output directory
		// For your case: AppBin\net10.0 -> AppBin
		var baseOutputPath = Directory.GetParent(assemblyDirectory)?.FullName;

		return baseOutputPath ?? assemblyDirectory;
	}

	private static void GetDocPath(string file, out string filePath, out string outputPath)
	{
		var path = GetBaseOutputPathFromAssembly();
		filePath = Directory.GetFiles(path, file, SearchOption.AllDirectories).FirstOrDefault();

		if (filePath.IsNullOrEmpty())
		{
			outputPath = string.Empty;
			return;
		}

		var baseOutputPath = new DirectoryInfo(filePath).Parent.Parent.Parent.ToString();

		outputPath = Path.Combine(baseOutputPath, "docs", "Library Information");
	}

	[Information(nameof(SignatureFixture))]
	private static void SignatureFixture(in IEnumerable<string> items, in DateTimeOffset startDate)
	{
	}
}
