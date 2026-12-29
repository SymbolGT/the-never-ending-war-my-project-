using System;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[StructLayout((LayoutKind)0, Pack = 8, Size = 16)]
[Token(Token = "0x200007C")]
internal struct SteamInternal : IDisposable
{
	[Token(Token = "0x4000150")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	public int ApiVersion;

	[Token(Token = "0x4000151")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
	public IntPtr m_OverrideLibraryPath;

	[Token(Token = "0x17000037")]
	public string OverrideLibraryPath
	{
		[Token(Token = "0x600025F")]
		[Address(RVA = "0x1BE8C3C", Offset = "0x1BE4C3C", Length = "0xE4")]
		set
		{
		}
	}

	[Token(Token = "0x6000260")]
	[Address(RVA = "0x1BE8D20", Offset = "0x1BE4D20", Length = "0x3C")]
	public void Dispose()
	{
	}
}
