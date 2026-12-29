using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200066A")]
internal struct RejectRequestToJoinOptionsInternal : ISettable<RejectRequestToJoinOptions>, IDisposable
{
	[Token(Token = "0x4001158")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001159")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400115A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6001B02")]
	[Address(RVA = "0x1BAA478", Offset = "0x1BA6478", Length = "0x8C")]
	public void Set(ref RejectRequestToJoinOptions other)
	{
	}

	[Token(Token = "0x6001B03")]
	[Address(RVA = "0x1BAE5CC", Offset = "0x1BAA5CC", Length = "0x64")]
	public void Dispose()
	{
	}
}
