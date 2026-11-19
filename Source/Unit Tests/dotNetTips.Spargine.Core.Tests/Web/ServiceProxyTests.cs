// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Core.Tests
// Author           : Copilot Agent
// Created          : 11-19-2026
//
// Last Modified By : Copilot Agent
// Last Modified On : 11-19-2026
// ***********************************************************************
// <copyright file="ServiceProxyTests.cs" company="dotNetTips.com - McCarter Consulting">
//     McCarter Consulting (David McCarter)
// </copyright>
// <summary>Tests for the ServiceProxy channel lifecycle.</summary>
// ***********************************************************************
using System.Diagnostics.CodeAnalysis;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;

using DotNetTips.Spargine.Core.Web;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Core.Tests.Web;

[ExcludeFromCodeCoverage]
[TestClass]
public sealed class ServiceProxyTests
{

	[ServiceContract]
	private interface ITestService : ICommunicationObject
	{
		[OperationContract]
		string Echo(string value);
	}

	[TestMethod]
	public void Channel_FirstAccess_CreatesAndCachesChannel()
	{
		using var proxy = new TestServiceProxy(CreateEndpoint());

		var channel = proxy.GetChannel();
		var cachedChannel = proxy.GetChannel();

		Assert.IsNotNull(channel);
		Assert.AreSame(channel, cachedChannel);
	}

	[TestMethod]
	public void CloseChannel_WhenInitialized_ClosesChannel()
	{
		using var proxy = new TestServiceProxy(CreateEndpoint());
		var channel = proxy.GetChannel();

		proxy.CloseServiceChannel();

		Assert.AreEqual(CommunicationState.Closed, channel.State);
	}

	[TestMethod]
	public void Dispose_BeforeChannelInitialization_MarksProxyDisposed()
	{
		using var proxy = new TestServiceProxy(CreateEndpoint());

		proxy.Dispose();

		Assert.IsTrue(proxy.IsDisposed);
	}

	[TestMethod]
	public void Dispose_WhenCalledMultipleTimes_MarksProxyDisposed()
	{
		var proxy = new TestServiceProxy(CreateEndpoint());
		var channel = proxy.GetChannel();

		proxy.Dispose();
		proxy.Dispose();
		proxy.CloseServiceChannel();

		Assert.IsTrue(proxy.IsDisposed);
		Assert.AreEqual(CommunicationState.Closed, channel.State);
	}

	[TestMethod]
	public void Dispose_WhenNotDisposing_MarksProxyDisposedWithoutCreatingChannel()
	{
		using var proxy = new TestServiceProxy(CreateEndpoint());

		proxy.DisposeWithoutReleasing();

		Assert.IsTrue(proxy.IsDisposed);
	}

	private static ServiceEndpoint CreateEndpoint()
	{
		var binding = new CustomBinding(
			new TextMessageEncodingBindingElement(),
			new HttpTransportBindingElement());
		var contract = ContractDescription.GetContract(typeof(ITestService));
		var address = new EndpointAddress("http://localhost:54321/TestService");

		return new ServiceEndpoint(contract, binding, address);
	}

	private sealed class TestServiceProxy(ServiceEndpoint endpoint) : ServiceProxy<ITestService>(endpoint)
	{
		public bool IsDisposed => this.Disposed;

		public void CloseServiceChannel() => this.CloseChannel();

		public void DisposeWithoutReleasing() => this.Dispose(false);

		public ITestService GetChannel() => this.Channel;
	}
}
