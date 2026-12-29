using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200073B")]
public struct LogPlayerUseWeaponOptions
{
	[Token(Token = "0x17000767")]
	[field: Token(Token = "0x40013E4")]
	[field: FieldOffset(Offset = "0x0")]
	public LogPlayerUseWeaponData? UseWeaponData
	{
		[Token(Token = "0x6001E30")]
		[Address(RVA = "0x1BBB11C", Offset = "0x1BB711C", Length = "0x14")]
		get;
		[Token(Token = "0x6001E31")]
		[Address(RVA = "0x1BBB130", Offset = "0x1BB7130", Length = "0x24")]
		set;
	}
}
