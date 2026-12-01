// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10
// Author           : David McCarter
// Created          : 01-11-2021
//
// Last Modified By : David McCarter
// Last Modified On : 12-01-2026
// ***********************************************************************
// <copyright file="HttpClientHelper.cs" company="dotNetTips.com - McCarter Consulting">
//     Copyright (c) David McCarter - dotNetTips.com. All rights reserved.
// </copyright>
// <summary>Utility methods for HttpClient.</summary>
// ***********************************************************************
using System.Net.Http.Headers;

using DotNetTips.Spargine.Core;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Net.Http;

/// <summary>
/// Provides utility methods for working with HttpClient, including getting HTTP responses and streams with a default timeout.
/// </summary>
/// <remarks>
/// This class encapsulates functionality for making HTTP requests and handling responses. It simplifies the process of using <see cref="HttpClient"/>
/// by providing methods that abstract away some of the complexities involved in setting up requests and processing responses. The class is designed
/// to be used statically, with a shared instance of <see cref="HttpClient"/> that is configured with a default timeout value. This approach helps to
/// avoid the common pitfalls associated with managing the lifecycle of <see cref="HttpClient"/> instances.
/// </remarks>
[Information(Status = Status.NeedsDocumentation, Documentation = "")]
public static class HttpClientHelper
{

	/// <summary>
	/// The cached default options used when <see cref="CreateOptimizedHttpClient(HttpClientOptions?)"/> is invoked without explicit configuration.
	/// </summary>
	private static readonly HttpClientOptions _defaultHttpClientOptions = new();

	/// <summary>
	/// The cached accept-encoding header value for deflate.
	/// </summary>
	private static readonly StringWithQualityHeaderValue _deflateEncoding = new("deflate");

	/// <summary>
	/// The cached accept-encoding header value for gzip.
	/// </summary>
	private static readonly StringWithQualityHeaderValue _gzipEncoding = new("gzip");

	/// <summary>
	/// Creates a new, performance-optimized <see cref="HttpClient"/> instance configured with the specified options.
	/// </summary>
	/// <param name="options">
	/// The configuration options. When <c>null</c>, a default <see cref="HttpClientOptions"/> instance is used.
	/// </param>
	/// <returns>A fully configured <see cref="HttpClient"/> instance backed by a <see cref="SocketsHttpHandler"/>.</returns>
	[Information(nameof(CreateOptimizedHttpClient), UnitTestStatus = UnitTestStatus.Completed, OptimizationStatus = OptimizationStatus.Completed, BenchmarkStatus = BenchmarkStatus.Completed, Status = Status.Available)]
	public static HttpClient CreateOptimizedHttpClient(HttpClientOptions? options = null)
	{
		options ??= _defaultHttpClientOptions;

		// CA2000: HttpClient(handler, disposeHandler: true) takes ownership and will dispose the handler on disposal.
#pragma warning disable CA2000
		var handler = new SocketsHttpHandler()
		{
			MaxConnectionsPerServer = options.MaxConnectionsPerServer,
			KeepAlivePingPolicy = options.KeepAlivePingPolicy,
			KeepAlivePingTimeout = options.KeepAlivePingTimeout,
			PooledConnectionLifetime = options.PooledConnectionLifetime,
			PooledConnectionIdleTimeout = options.PooledConnectionIdleTimeout,
			UseCookies = options.UseCookies,
			UseProxy = options.UseProxy,
			AllowAutoRedirect = options.AllowAutoRedirect,
			MaxAutomaticRedirections = options.MaxAutomaticRedirections,
		};
#pragma warning restore CA2000

		// IDISP014: This is a factory method; the caller is responsible for disposing the returned HttpClient.
#pragma warning disable IDISP014
		var client = new HttpClient(handler, disposeHandler: true)
		{
			Timeout = options.Timeout,
		};
#pragma warning restore IDISP014

		_ = client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", options.UserAgent);
		client.DefaultRequestHeaders.AcceptEncoding.Add(_gzipEncoding);
		client.DefaultRequestHeaders.AcceptEncoding.Add(_deflateEncoding);

		return client;
	}
}
