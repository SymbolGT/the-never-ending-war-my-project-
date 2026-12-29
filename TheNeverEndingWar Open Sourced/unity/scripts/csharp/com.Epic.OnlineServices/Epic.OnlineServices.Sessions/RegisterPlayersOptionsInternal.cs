using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200016F")]
internal struct RegisterPlayersOptionsInternal : ISettable<RegisterPlayersOptions>, IDisposable
{
	[Token(Token = "0x40004B2")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40004B3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x40004B4")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_PlayersToRegister;

	[Token(Token = "0x40004B5")]
	[FieldOffset(Offset = "0x18")]
	private uint m_PlayersToRegisterCount;

	[Token(Token = "0x60007F5")]
	[Address(RVA = "0x1B5AEEC", Offset = "0x1B56EEC", Length = "0xA8")]
	public void Set(ref RegisterPlayersOptions other)
	{
	}

	[Token(Token = "0x60007F6")]
	[Address(RVA = "0x1B5AF94", Offset = "0x1B56F94", Length = "0x64")]
	public void Dispose()
	{
	}
}
