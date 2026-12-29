using System;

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
		other.Mods__BackingField = null;
		other.Type__BackingField = ModEnumerationType.Installed;
		// not recovered: Unmanaged memory load: [3CDDF38]
		object obj = 0;
		Helper.Get<ModIdentifierInternal, ModIdentifier>(m_Mods, out var to, m_ModsCount, isArrayItemAllocated: false);
		other.Mods__BackingField = to;
		// not recovered: Method not found @1833880
		other.Type__BackingField = m_Type;
	}
}
