using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000623")]
internal struct AcceptRequestToJoinOptionsInternal : ISettable<AcceptRequestToJoinOptions>, IDisposable
{
	[Token(Token = "0x40010F3")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40010F4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40010F5")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6001A05")]
	[Address(RVA = "0x1BA89E0", Offset = "0x1BA49E0", Length = "0x8C")]
	public void Set(ref AcceptRequestToJoinOptions other)
	{
	}

	[Token(Token = "0x6001A06")]
	[Address(RVA = "0x1BA8A6C", Offset = "0x1BA4A6C", Length = "0x64")]
	public void Dispose()
	{
	}
}
