using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000780")]
public struct PersistentSettingValue
{
	[Token(Token = "0x1700079B")]
	[field: Token(Token = "0x4001485")]
	[field: FieldOffset(Offset = "0x0")]
	public bool IsDefaultValue
	{
		[Token(Token = "0x6001F10")]
		[Address(RVA = "0x1BBEE04", Offset = "0x1BBAE04", Length = "0x8")]
		get;
		[Token(Token = "0x6001F11")]
		[Address(RVA = "0x1BBEE0C", Offset = "0x1BBAE0C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700079C")]
	[field: Token(Token = "0x4001486")]
	[field: FieldOffset(Offset = "0x8")]
	public PersistentSettingValueValue Value
	{
		[Token(Token = "0x6001F12")]
		[Address(RVA = "0x1BBEE14", Offset = "0x1BBAE14", Length = "0x18")]
		get;
		[Token(Token = "0x6001F13")]
		[Address(RVA = "0x1BBEE2C", Offset = "0x1BBAE2C", Length = "0x28")]
		set;
	}
}
