using System;
using System.Runtime.Remoting.Messaging;

namespace AuthorizeR;

public sealed class AuthorizeRHandler : IMessageSink
{
	private IMessageSink nextSink;

	public IMessageSink NextSink => nextSink;

	public AuthorizeRHandler(IMessageSink nextSink)
	{
		this.nextSink = nextSink;
	}

	public IMessage SyncProcessMessage(IMessage msg)
	{
		IMessage message = null;
		if (msg is IMethodCallMessage methodCallMessage && Attribute.GetCustomAttribute(methodCallMessage.MethodBase, typeof(AuthRMethodAttribute)) != null)
		{
			return nextSink.SyncProcessMessage(msg);
		}
		return nextSink.SyncProcessMessage(msg);
	}

	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
	{
		return null;
	}
}
