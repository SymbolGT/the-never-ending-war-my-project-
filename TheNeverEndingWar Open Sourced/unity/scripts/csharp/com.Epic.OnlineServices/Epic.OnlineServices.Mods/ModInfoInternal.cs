using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003AD")]
internal struct ModInfoInternal : IGettable<ModInfo>
{
	[Token(Token = "0x4000A8F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000A90")]
	[FieldOffset(Offset = "0x4")]
	private int m_ModsCount;

	[Token(Token = "0x4000A91")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Mods;

	[Token(Token = "0x4000A92")]
	[FieldOffset(Offset = "0x10")]
	private ModEnumerationType m_Type;

	[Token(Token = "0x60010BE")]
	[Address(RVA = "0x1B80D80", Offset = "0x1B7CD80", Length = "0xB8")]
	public void Get(out ModInfo other)
	{
		other = default;
	}
}
