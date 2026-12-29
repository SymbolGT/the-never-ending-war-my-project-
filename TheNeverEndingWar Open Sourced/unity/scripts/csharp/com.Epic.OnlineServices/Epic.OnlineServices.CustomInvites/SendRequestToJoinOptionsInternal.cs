using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000679")]
internal struct SendRequestToJoinOptionsInternal : ISettable<SendRequestToJoinOptions>, IDisposable
{
	[Token(Token = "0x4001191")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001192")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001193")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6001B4C")]
	[Address(RVA = "0x1BAADB8", Offset = "0x1BA6DB8", Length = "0x8C")]
	public void Set(ref SendRequestToJoinOptions other)
	{
	}

	[Token(Token = "0x6001B4D")]
	[Address(RVA = "0x1BAEDE8", Offset = "0x1BAADE8", Length = "0x64")]
	public void Dispose()
	{
	}
}
