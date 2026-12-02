// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Extensions
// Author           : Copilot Agent
// Created          : 07-08-2026
//
// Last Modified By : David McCarter
// Last Modified On : 12-02-2026
// ***********************************************************************
// <copyright file="FileInfoExtensions.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Extension methods for <see cref="System.IO.FileInfo"/> that provide atomic write and safe read helpers.</summary>
// ***********************************************************************
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Text;

using DotNetTips.Spargine.Core;

using Microsoft.Extensions.ObjectPool;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions;

/// <summary>
/// Provides extension methods for <see cref="FileInfo"/> that support atomic writes and resilient reads.
/// </summary>
[Information(Status = Status.Available, Documentation = "https://bit.ly/SpargineFileInfoExtensions")]
public static class FileInfoExtensions
{
	/// <summary>
	/// A pool of <see cref="StringBuilder"/> objects to minimize memory allocations.
	/// </summary>
	private static readonly Lazy<ObjectPool<StringBuilder>> _stringBuilderPool =
		new(() => new DefaultObjectPoolProvider().CreateStringBuilderPool());

	/// <summary>
	/// Reads the entire file and returns the supplied fallback if the
	/// file is missing or if the read throws an IOException or
	/// UnauthorizedAccessException. The fallback defaults to an empty string. 
	/// </summary>
	/// <param name="file">The source file.</param>
	/// <param name="fallback">Fallback text returned when the read fails.</param>
	/// <param name="encoding">The text encoding to use. Defaults to UTF-8.</param>
	/// <returns>The file contents, or <paramref name="fallback"/> when unavailable.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="file"/> is null.</exception>
	[Pure]
	[Information(nameof(ReadAllTextSafe), "Copilot Agent", "07-08-2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
	public static string ReadAllTextSafe([DisallowNull] this FileInfo file, string fallback = ControlChars.EmptyString, [AllowNull] Encoding? encoding = null)
	{
		file = file.ArgumentNotNull();
		encoding ??= Encoding.UTF8;

		if (file.Exists is false)
		{
			return fallback;
		}

		var sb = _stringBuilderPool.Value.Get();

		try
		{
			foreach (var line in File.ReadLines(file.FullName, encoding))
			{
				_ = sb.AppendLine(line);
			}

			return sb.ToString();

		}
		catch (IOException)
		{
			return fallback;
		}
		catch (UnauthorizedAccessException)
		{
			return fallback;
		}
		finally
		{
			_stringBuilderPool.Value.Return(sb.Clear());
		}
	}

	/// <summary>
	/// Reads a file asynchronously, appending the platform's line ending
	/// after each line.
	/// </summary>
	/// <param name="file">The source file.</param>
	/// <param name="fallback">
	/// The value returned if the file is missing or the read fails with an
	/// <see cref="IOException"/> or <see cref="UnauthorizedAccessException"/>.
	/// Defaults to an empty string.
	/// </param>
	/// <param name="encoding">
	/// The text encoding to use. If <see langword="null"/>, UTF-8 is used.
	/// </param>
	/// <param name="cancellationToken">The token used to cancel the read.</param>
	/// <returns>A task whose result is the file contents or the fallback value.</returns>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="file"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	/// The cancellation token is observed before or during the read.
	/// </exception>
	[Information(nameof(ReadAllTextSafeAsync), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Optimize, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
	public static async Task<string> ReadAllTextSafeAsync([DisallowNull] this FileInfo file, string fallback = ControlChars.EmptyString, Encoding? encoding = null, CancellationToken cancellationToken = default)
	{
		file = file.ArgumentNotNull();
		encoding ??= Encoding.UTF8;

		cancellationToken.ThrowIfCancellationRequested();

		if (file.Exists is false)
		{
			return fallback;
		}

		var sb = _stringBuilderPool.Value.Get();

		try
		{
			await foreach (var line in File.ReadLinesAsync(file.FullName, encoding, cancellationToken)
				.ConfigureAwait(false))
			{
				_ = sb.AppendLine(line);
			}

			return sb.ToString();
		}
		catch (IOException)
		{
			return fallback;
		}
		catch (UnauthorizedAccessException)
		{
			return fallback;
		}
		finally
		{
			_stringBuilderPool.Value.Return(sb.Clear());
		}
	}

	/// <summary>
	/// Writes text atomically by writing to a temp file then moving/replacing the target file.
	/// </summary>
	/// <param name="file">The destination file.</param>
	/// <param name="content">The content to write.</param>
	/// <param name="encoding">The text encoding to use. Defaults to UTF-8.</param>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="file"/> or <paramref name="content"/> is null.</exception>
	[Information(nameof(WriteAllTextAtomic), "Copilot Agent", "07-08-2026", UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static void WriteAllTextAtomic([DisallowNull] this FileInfo file, [DisallowNull] string content, Encoding? encoding = null)
	{
		file = file.ArgumentNotNull();
		content = content.ArgumentNotNull();
		encoding ??= Encoding.UTF8;

		var directory = file.Directory ?? throw new InvalidOperationException();

		directory.Create();

		var tempPath = Path.Combine(directory.FullName, $".{file.Name}.{Guid.NewGuid():N}.tmp");

		File.WriteAllText(tempPath, content, encoding);

		try
		{
			if (file.Exists)
			{
				File.Replace(tempPath, file.FullName, destinationBackupFileName: null, ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(tempPath, file.FullName);
			}

			file.Refresh();
		}
		finally
		{
			if (File.Exists(tempPath))
			{
				File.Delete(tempPath);
			}
		}
	}

	/// <summary>
	/// Writes text asynchronously to a temporary file in the destination
	/// directory, then moves or replaces the destination file.
	/// </summary>
	/// <param name="file">The destination file.</param>
	/// <param name="content">The text to write.</param>
	/// <param name="encoding">
	/// The text encoding to use. If <see langword="null"/>, UTF-8 is used.
	/// </param>
	/// <param name="cancellationToken">
	/// The token used to cancel the operation before the final move or replacement.
	/// </param>
	/// <returns>A task that completes after the destination file is updated.</returns>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="file"/> or <paramref name="content"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	/// Cancellation is observed before the final move or replacement.
	/// </exception>
	/// <exception cref="IOException">An I/O error occurs during the operation.</exception>
	/// <exception cref="UnauthorizedAccessException">
	/// Access to a required file or directory is denied.
	/// </exception>
	[Information(nameof(WriteAllTextAtomicAsync), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.CheckPerformance, Status = Status.Available)]
	public static async Task WriteAllTextAtomicAsync([DisallowNull] this FileInfo file, [DisallowNull] string content, Encoding? encoding = null, CancellationToken cancellationToken = default)
	{
		file = file.ArgumentNotNull();
		content = content.ArgumentNotNull();
		encoding ??= Encoding.UTF8;

		cancellationToken.ThrowIfCancellationRequested();

		var directory = file.Directory ?? throw new InvalidOperationException();
		directory.Create();

		var tempPath = Path.Combine(directory.FullName, $".{file.Name}.{Guid.NewGuid():N}.tmp");

		try
		{
			await File.WriteAllTextAsync(tempPath, content, encoding, cancellationToken)
				.ConfigureAwait(false);

			cancellationToken.ThrowIfCancellationRequested();

			if (File.Exists(file.FullName))
			{
				File.Replace(tempPath, file.FullName,
					destinationBackupFileName: null, ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(tempPath, file.FullName);
			}

			file.Refresh();
		}
		finally
		{
			File.Delete(tempPath);
		}
	}
}
