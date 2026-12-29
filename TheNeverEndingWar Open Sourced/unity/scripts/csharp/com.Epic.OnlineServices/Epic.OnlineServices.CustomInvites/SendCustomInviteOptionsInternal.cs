using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000673")]
internal struct SendCustomInviteOptionsInternal : ISettable<SendCustomInviteOptions>, IDisposable
{
	[Token(Token = "0x4001177")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001178")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001179")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserIds;

	[Token(Token = "0x400117A")]
	[FieldOffset(Offset = "0x18")]
	private uint m_TargetUserIdsCount;

	[Token(Token = "0x6001B2A")]
	[Address(RVA = "0x1BAAAD8", Offset = "0x1BA6AD8", Length = "0xA8")]
	public void Set(ref SendCustomInviteOptions other)
	{
	}

	[Token(Token = "0x6001B2B")]
	[Address(RVA = "0x1BAEA4C", Offset = "0x1BAAA4C", Length = "0x64")]
	public void Dispose()
	{
	}
}
