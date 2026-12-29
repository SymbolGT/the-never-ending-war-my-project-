using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000405")]
internal struct GetInviteIdByIndexOptionsInternal : ISettable<GetInviteIdByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000B79")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B7A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000B7B")]
	[FieldOffset(Offset = "0x10")]
	private uint m_Index;

	[Token(Token = "0x60011DD")]
	[Address(RVA = "0x1B85408", Offset = "0x1B81408", Length = "0x88")]
	public void Set(ref GetInviteIdByIndexOptions other)
	{
	}

	[Token(Token = "0x60011DE")]
	[Address(RVA = "0x1B85490", Offset = "0x1B81490", Length = "0x58")]
	public void Dispose()
	{
	}
}
