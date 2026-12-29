using System.Collections.Generic;
using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000016")]
public static class Callback
{
	[Token(Token = "0x2000017")]
	private class RequestCallback
	{
		[Token(Token = "0x4000019")]
		[FieldOffset(Offset = "0x10")]
		private Message.Callback messageCallback;

		[Token(Token = "0x6000060")]
		[Address(RVA = "0x2F633B8", Offset = "0x2F5F3B8", Length = "0x8")]
		public RequestCallback()
		{
		}

		[Token(Token = "0x6000061")]
		[Address(RVA = "0x2F63214", Offset = "0x2F5F214", Length = "0x30")]
		public RequestCallback(Message.Callback callback)
		{
		}

		[Token(Token = "0x6000062")]
		[Address(RVA = "0x2F633C0", Offset = "0x2F5F3C0", Length = "0x1C")]
		public virtual void HandleMessage(Message msg)
		{
		}
	}

	[Token(Token = "0x2000018")]
	private sealed class RequestCallback<T> : RequestCallback
	{
		[Token(Token = "0x400001A")]
		[FieldOffset(Offset = "0x0")]
		private Message<T>.Callback callback;

		[Token(Token = "0x6000063")]
		[Address(RVA = "0x22F65F0", Offset = "0x22F25F0", Length = "0x30")]
		public RequestCallback(Message<T>.Callback callback)
		{
		}

		[Token(Token = "0x6000064")]
		[Address(RVA = "0x22F654C", Offset = "0x22F254C", Length = "0xA4")]
		public override void HandleMessage(Message msg)
		{
		}
	}

	[Token(Token = "0x4000017")]
	private static Dictionary<ulong, Request> requestIDsToRequests;

	[Token(Token = "0x4000018")]
	private static Dictionary<ulong, RequestCallback> notificationCallbacks;

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x2F62C44", Offset = "0x2F5EC44", Length = "0x88")]
	internal static void AddRequest(Request request)
	{
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x2F62CCC", Offset = "0x2F5ECCC", Length = "0x280")]
	public static void RunCallbacks()
	{
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0x2F62F4C", Offset = "0x2F5EF4C", Length = "0x1B0")]
	internal static void HandleMessage(Message msg)
	{
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0x2F630FC", Offset = "0x2F5F0FC", Length = "0x118")]
	internal static void SetNotificationCallback(ulong sessionId, Message.Callback callback)
	{
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x1E3E3CC", Offset = "0x1E3A3CC", Length = "0xF8")]
	internal static void SetNotificationCallback<T>(ulong sessionId, Message<T>.Callback callback)
	{
	}

	[Token(Token = "0x600005E")]
	[Address(RVA = "0x2F63244", Offset = "0x2F5F244", Length = "0x7C")]
	internal static void OnApplicationQuit()
	{
	}
}
