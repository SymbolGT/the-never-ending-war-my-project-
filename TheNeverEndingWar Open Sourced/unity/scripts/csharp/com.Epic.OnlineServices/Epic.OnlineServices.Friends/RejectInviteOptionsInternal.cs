using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000599")]
internal struct RejectInviteOptionsInternal : ISettable<RejectInviteOptions>, IDisposable
{
	[Token(Token = "0x4000F19")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000F1A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000F1B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x60017C2")]
	[Address(RVA = "0x1B9E288", Offset = "0x1B9A288", Length = "0x8C")]
	public void Set(ref RejectInviteOptions other)
	{
	}

	[Token(Token = "0x60017C3")]
	[Address(RVA = "0x1BA0680", Offset = "0x1B9C680", Length = "0x64")]
	public void Dispose()
	{
	}
}
