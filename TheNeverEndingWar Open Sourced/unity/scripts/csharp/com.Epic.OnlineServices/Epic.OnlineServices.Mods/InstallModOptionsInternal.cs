using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003A8")]
internal struct InstallModOptionsInternal : ISettable<InstallModOptions>, IDisposable
{
	[Token(Token = "0x4000A7B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000A7C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A7D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Mod;

	[Token(Token = "0x4000A7E")]
	[FieldOffset(Offset = "0x18")]
	private int m_RemoveAfterExit;

	[Token(Token = "0x60010AB")]
	[Address(RVA = "0x1B80978", Offset = "0x1B7C978", Length = "0xD0")]
	public void Set(ref InstallModOptions other)
	{
	}

	[Token(Token = "0x60010AC")]
	[Address(RVA = "0x1B80A48", Offset = "0x1B7CA48", Length = "0x64")]
	public void Dispose()
	{
	}
}
