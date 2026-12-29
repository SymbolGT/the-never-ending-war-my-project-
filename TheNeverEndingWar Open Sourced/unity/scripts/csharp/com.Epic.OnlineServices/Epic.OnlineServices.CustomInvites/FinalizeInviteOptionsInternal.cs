using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200063A")]
internal struct FinalizeInviteOptionsInternal : ISettable<FinalizeInviteOptions>, IDisposable
{
	[Token(Token = "0x400111D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400111E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x400111F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001120")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_CustomInviteId;

	[Token(Token = "0x4001121")]
	[FieldOffset(Offset = "0x20")]
	private Result m_ProcessingResult;

	[Token(Token = "0x6001A48")]
	[Address(RVA = "0x1BAA24C", Offset = "0x1BA624C", Length = "0xA8")]
	public void Set(ref FinalizeInviteOptions other)
	{
	}

	[Token(Token = "0x6001A49")]
	[Address(RVA = "0x1BAB068", Offset = "0x1BA7068", Length = "0x70")]
	public void Dispose()
	{
	}
}
