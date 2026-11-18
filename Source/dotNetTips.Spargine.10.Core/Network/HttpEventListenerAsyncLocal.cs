// ***********************************************************************
// Assembly         : DotNetTips.Spargine.10.Core
// Author           : David McCarter
// Created          : 07-11-2022
//
// Last Modified By : David McCarter
// Last Modified On : 11-18-2026
// ***********************************************************************
// <copyright file="HttpEventListenerAsyncLocal.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>
// Listens asynchronously and logs messages from HTTP events, including request start and stop. This functionality enables comprehensive monitoring and logging of asynchronous HTTP-related activities.
// Original code by:
// https:www.meziantou.net/observing-all-http-requests-in-a-dotnet-application.htm
// </summary>
// ***********************************************************************
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;

using DotNetTips.Spargine.Core.Logging;
using DotNetTips.Spargine.Core.Properties;

using Microsoft.Extensions.Logging;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Core.Network;

/// <summary>
/// Provides an event listener for HTTP events that operates with <see cref="AsyncLocal{T}"/> to track and log HTTP request start and stop events asynchronously.
/// This class is designed to capture and log detailed information about HTTP requests, including their execution time, which aids in monitoring and debugging HTTP traffic in .NET applications.
/// </summary>
/// <remarks>
/// This class leverages <see cref="EventListener"/> to subscribe to HTTP-related events emitted by the System.Net.Http event source.
/// It uses an <see cref="AsyncLocal{T}"/> field to maintain the context of the current HTTP request across asynchronous control flows, enabling accurate logging of request execution times.
/// </remarks>
/// <example>
/// Usage example:
/// <code>
/// using (var logger = new LoggerFactory().CreateLogger("HttpLogger"))
/// {
///     using var listener = new HttpEventListenerAsyncLocal(logger);
///     // Perform HTTP operations...
/// }
/// </code>
/// </example>
/// <seealso cref="EventListener"/>
/// <param name="logger">The logger used for logging HTTP events. This logger is utilized to log information about each HTTP request's start and stop events, including the URL and execution time.</param>
[Information(nameof(HttpEventListenerAsyncLocal), UnitTestStatus = UnitTestStatus.Completed, Status = Status.Available, Documentation = "https://bit.ly/SpargineLogHttpTraffic")]
public sealed class HttpEventListenerAsyncLocal(ILogger logger) : EventListener
{

	/// <summary>
	/// Holds the context of the current HTTP request across asynchronous control flows.
	/// This enables tracking of request start and stop events to accurately log request execution times.
	/// </summary>
	private readonly AsyncLocal<Request> _currentRequest = new();

	/// <summary>
	/// Called for all existing event sources when the event listener is created and when a new event source is attached to the listener.
	/// This method subscribes to the HTTP event source to enable logging of HTTP request start and stop events.
	/// </summary>
	/// <param name="eventSource">The event source to be processed.</param>
	protected override void OnEventSourceCreated([DisallowNull] EventSource eventSource)
	{
		eventSource = eventSource.ArgumentNotNull();

		if (string.Equals(eventSource.Name, "System.Net.Http", StringComparison.Ordinal))
		{
			this.EnableEvents(eventSource, EventLevel.Informational, EventKeywords.All);
		}

		base.OnEventSourceCreated(eventSource);
	}

	/// <summary>
	/// Called whenever an event has been written by an event source for which the event listener has enabled events.
	/// This method processes HTTP events by event name, logs request timing for start and stop events,
	/// and logs additional handled and unhandled HTTP events for diagnostics.
	/// </summary>
	/// <param name="eventData">The event arguments that describe the event. This includes details such as the event ID and payload.</param>
	protected override void OnEventWritten([DisallowNull] EventWrittenEventArgs eventData)
	{
		eventData = eventData.ArgumentNotNull();

		if (eventData.EventSource.Name != "System.Net.Http")
		{
			return;
		}

		switch (eventData.EventName)
		{
			case "RequestStart":
				this.LogRequestStart(eventData);
				break;

			case "RequestStop":
				var currentRequest = this._currentRequest.Value;

				if (currentRequest != null)
				{
					this.LogMessage($"HTTP Request: {currentRequest.Url} executed in {currentRequest.ExecutionTime.ElapsedMilliseconds:F1}ms");
				}

				break;

			case "RequestFailed":
			case "RequestLeftQueue":
			case "ConnectionEstablished":
			case "ConnectionClosed":
			case "RequestHeadersStart":
			case "RequestHeadersStop":
			case "ResponseHeadersStart":
			case "ResponseHeadersStop":
			case "RequestContentStart":
			case "RequestContentStop":
			case "ResponseContentStart":
			case "ResponseContentStop":
				this.LogMessage($"HTTP {eventData.EventName}: {eventData.ActivityId}");
				break;

			default:
				this.LogMessage($"HTTP Unhandled Event: ID={eventData.EventId}, Name={eventData.EventName ?? "(null)"}, Source={eventData.EventSource.Name}, PayloadCount={eventData.Payload?.Count ?? 0}");
				break;
		}
	}

	/// <summary>
	/// Logs a message to the configured logger and writes the message to the system diagnostic trace.
	/// This method is intended for internal use within the <see cref="HttpEventListenerAsyncLocal"/> class to log HTTP event information.
	/// </summary>
	/// <param name="message">The message to be logged. It should contain information about the HTTP event being processed.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void LogMessage(string message)
	{
		logger?.LogInformationMessage(message);

		Trace.WriteLine(message);
	}

	private void LogRequestStart(EventWrittenEventArgs eventData)
	{
		if (eventData.Payload is null || eventData.Payload.Count < 4)
		{
			this.LogMessage(Resources.EventDataPayloadIsNullOrDoesNotContainTheExpectedNumberOfElements);

			return;
		}

		if (eventData.Payload[0] is string scheme &&
			eventData.Payload[1] is string host &&
			eventData.Payload[2] is int port &&
			eventData.Payload[3] is string pathAndQuery)
		{
			this._currentRequest.Value = new Request($"{scheme}://{host}:{port}{pathAndQuery}", Stopwatch.StartNew());
		}
	}

	/// <summary>
	/// Represents an HTTP request with its URL and a stopwatch to measure execution time.
	/// This record is used to track the start and stop times of HTTP requests for logging purposes.
	/// </summary>
	/// <param name="Url">The URL of the HTTP request.</param>
	/// <param name="ExecutionTime">The stopwatch used to measure the execution time of the HTTP request.</param>
	private sealed record Request(string Url, Stopwatch ExecutionTime);

}
