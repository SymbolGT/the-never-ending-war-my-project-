using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001BD")]
internal struct StartSessionOptionsInternal : ISettable<StartSessionOptions>, IDisposable
{
	[Token(Token = "0x40005A6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40005A7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x6000920")]
	[Address(RVA = "0x1B600B8", Offset = "0x1B5C0B8", Length = "0x7C")]
	public void Set(ref StartSessionOptions other)
	{
	}

	[Token(Token = "0x6000921")]
	[Address(RVA = "0x1B608E8", Offset = "0x1B5C8E8", Length = "0x58")]
	public void Dispose()
	{
	}
}
