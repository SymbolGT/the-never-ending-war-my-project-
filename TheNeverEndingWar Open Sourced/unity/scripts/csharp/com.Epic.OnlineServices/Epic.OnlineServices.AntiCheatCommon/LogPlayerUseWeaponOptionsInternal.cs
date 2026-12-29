using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200073C")]
internal struct LogPlayerUseWeaponOptionsInternal : ISettable<LogPlayerUseWeaponOptions>, IDisposable
{
	[Token(Token = "0x40013E5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40013E6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UseWeaponData;

	[Token(Token = "0x6001E32")]
	[Address(RVA = "0x1BB84E4", Offset = "0x1BB44E4", Length = "0xB8")]
	public void Set(ref LogPlayerUseWeaponOptions other)
	{
	}

	[Token(Token = "0x6001E33")]
	[Address(RVA = "0x1BBB154", Offset = "0x1BB7154", Length = "0x58")]
	public void Dispose()
	{
	}
}
