// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.Tests
// Author           : Copilot Agent
// Created          : 07-08-2026
//
// Last Modified By : Copilot Agent
// Last Modified On : 12-01-2026
// ***********************************************************************
// <copyright file="FileInfoExtensionsTests.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Unit tests for FileInfoExtensions methods.</summary>
// ***********************************************************************

using System;
using System.Diagnostics.CodeAnalysis;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.Tests;

[ExcludeFromCodeCoverage]
[TestClass]
public sealed class FileInfoExtensionsTests
{
	[TestMethod]
	public void CreateTempFileThenMove_WithNullFile_ThrowsArgumentNullException()
	{
		FileInfo file = null;

		_ = Assert.ThrowsExactly<ArgumentNullException>(() => file.WriteAllTextAtomic("content"));
	}

	[TestMethod]
	public void ReadAllTextSafe_WhenFileMissing_ReturnsFallback()
	{
		var file = new FileInfo(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName(), "missing.txt"));

		var result = file.ReadAllTextSafe("fallback");

		Assert.AreEqual("fallback", result);
	}

	[TestMethod]
	public void ReadAllTextSafe_WithExistingFile_ReturnsContents()
	{
		// Arrange
		var tempDirectory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
		var file = new FileInfo(Path.Combine(tempDirectory.FullName, "read.txt"));

		try
		{
			File.WriteAllLines(file.FullName, ["first", "second"]);

			// Act
			var result = file.ReadAllTextSafe();

			// Assert
			Assert.AreEqual($"first{Environment.NewLine}second{Environment.NewLine}", result);
		}
		finally
		{
			tempDirectory.Delete(true);
		}
	}

	[TestMethod]
	public void ReadAllTextSafe_WithNullFile_ThrowsArgumentNullException()
	{
		FileInfo file = null;

		_ = Assert.ThrowsExactly<ArgumentNullException>(() => file.ReadAllTextSafe());
	}

	[TestMethod]
	public async Task ReadAllTextSafeAsync_WhenFileMissing_ReturnsFallback()
	{
		// Arrange
		var file = new FileInfo(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName(), "missing.txt"));

		// Act
		var result = await file.ReadAllTextSafeAsync("fallback");

		// Assert
		Assert.AreEqual("fallback", result);
	}

	[TestMethod]
	public async Task ReadAllTextSafeAsync_WithCanceledToken_ThrowsOperationCanceledException()
	{
		// Arrange
		var file = new FileInfo(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
		using var cancellation = new CancellationTokenSource();
		await cancellation.CancelAsync();

		// Act
		var exception = await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => file.ReadAllTextSafeAsync(cancellationToken: cancellation.Token));

		// Assert
		Assert.IsNotNull(exception);
	}

	[TestMethod]
	public async Task ReadAllTextSafeAsync_WithExistingFile_ReturnsContents()
	{
		// Arrange
		var tempDirectory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
		var file = new FileInfo(Path.Combine(tempDirectory.FullName, "read.txt"));

		try
		{
			await File.WriteAllLinesAsync(file.FullName, ["first", "second"]);

			// Act
			var result = await file.ReadAllTextSafeAsync();

			// Assert
			Assert.AreEqual($"first{Environment.NewLine}second{Environment.NewLine}", result);
		}
		finally
		{
			tempDirectory.Delete(true);
		}
	}

	[TestMethod]
	public async Task ReadAllTextSafeAsync_WithNullFile_ThrowsArgumentNullException()
	{
		// Arrange
		FileInfo file = null;

		// Act
		var exception = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => file.ReadAllTextSafeAsync());

		// Assert
		Assert.IsNotNull(exception);
	}

	[TestMethod]
	public void WriteAllTextAtomic_CreatesAndWritesFile()
	{
		var tempDirectory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
		var file = new FileInfo(Path.Combine(tempDirectory.FullName, "atomic.txt"));
		const string Expected = "atomic-content";

		try
		{
			file.WriteAllTextAtomic(Expected);

			Assert.IsTrue(file.Exists);
			Assert.AreEqual(Expected, File.ReadAllText(file.FullName));
		}
		finally
		{
			tempDirectory.Delete(true);
		}
	}

	[TestMethod]
	public void WriteAllTextAtomic_OverwritesExistingFileAtomically()
	{
		var tempDirectory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
		var file = new FileInfo(Path.Combine(tempDirectory.FullName, "atomic.txt"));

		try
		{
			File.WriteAllText(file.FullName, "old");

			file.WriteAllTextAtomic("new");

			Assert.AreEqual("new", File.ReadAllText(file.FullName));
		}
		finally
		{
			tempDirectory.Delete(true);
		}
	}

	[TestMethod]
	public void WriteAllTextAtomic_WithNullContent_ThrowsArgumentNullException()
	{
		// Arrange
		var file = new FileInfo(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
		string content = null;

		// Act
		var exception = Assert.ThrowsExactly<ArgumentNullException>(() => file.WriteAllTextAtomic(content));

		// Assert
		Assert.IsNotNull(exception);
	}

	[TestMethod]
	public async Task WriteAllTextAtomicAsync_CreatesAndWritesFile()
	{
		// Arrange
		var tempDirectory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
		var file = new FileInfo(Path.Combine(tempDirectory.FullName, "atomic.txt"));
		const string Expected = "atomic-content";

		try
		{
			// Act
			await file.WriteAllTextAtomicAsync(Expected);

			// Assert
			Assert.IsTrue(file.Exists);
			Assert.AreEqual(Expected, await File.ReadAllTextAsync(file.FullName));
		}
		finally
		{
			tempDirectory.Delete(true);
		}
	}

	[TestMethod]
	public async Task WriteAllTextAtomicAsync_OverwritesExistingFileAtomically()
	{
		// Arrange
		var tempDirectory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
		var file = new FileInfo(Path.Combine(tempDirectory.FullName, "atomic.txt"));

		try
		{
			await File.WriteAllTextAsync(file.FullName, "old");

			// Act
			await file.WriteAllTextAtomicAsync("new");

			// Assert
			Assert.AreEqual("new", await File.ReadAllTextAsync(file.FullName));
		}
		finally
		{
			tempDirectory.Delete(true);
		}
	}

	[TestMethod]
	public async Task WriteAllTextAtomicAsync_WithCanceledToken_ThrowsOperationCanceledException()
	{
		// Arrange
		var file = new FileInfo(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
		using var cancellation = new CancellationTokenSource();
		await cancellation.CancelAsync();

		// Act
		var exception = await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => file.WriteAllTextAtomicAsync("content", cancellationToken: cancellation.Token));

		// Assert
		Assert.IsNotNull(exception);
	}

	[TestMethod]
	public async Task WriteAllTextAtomicAsync_WithNullContent_ThrowsArgumentNullException()
	{
		// Arrange
		var file = new FileInfo(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
		string content = null;

		// Act
		var exception = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => file.WriteAllTextAtomicAsync(content));

		// Assert
		Assert.IsNotNull(exception);
	}

	[TestMethod]
	public async Task WriteAllTextAtomicAsync_WithNullFile_ThrowsArgumentNullException()
	{
		// Arrange
		FileInfo file = null;

		// Act
		var exception = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => file.WriteAllTextAtomicAsync("content"));

		// Assert
		Assert.IsNotNull(exception);
	}
}
