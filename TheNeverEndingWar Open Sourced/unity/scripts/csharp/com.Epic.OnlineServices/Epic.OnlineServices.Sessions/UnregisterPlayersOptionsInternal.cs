using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001C1")]
internal struct UnregisterPlayersOptionsInternal : ISettable<UnregisterPlayersOptions>, IDisposable
{
	[Token(Token = "0x40005B1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40005B2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x40005B3")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_PlayersToUnregister;

	[Token(Token = "0x40005B4")]
	[FieldOffset(Offset = "0x18")]
	private uint m_PlayersToUnregisterCount;

	[Token(Token = "0x6000930")]
	[Address(RVA = "0x1B602B4", Offset = "0x1B5C2B4", Length = "0xA8")]
	public void Set(ref UnregisterPlayersOptions other)
	{
	}

	[Token(Token = "0x6000931")]
	[Address(RVA = "0x1B60A98", Offset = "0x1B5CA98", Length = "0x64")]
	public void Dispose()
	{
	}
}
