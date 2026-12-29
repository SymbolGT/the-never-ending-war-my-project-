using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000790")]
public struct SetPersistentSettingOptions
{
	[Token(Token = "0x170007B2")]
	[field: Token(Token = "0x40014BC")]
	[field: FieldOffset(Offset = "0x0")]
	public AntiCheatClientPersistentSetting Setting
	{
		[Token(Token = "0x6001F4F")]
		[Address(RVA = "0x1BBF514", Offset = "0x1BBB514", Length = "0x8")]
		get;
		[Token(Token = "0x6001F50")]
		[Address(RVA = "0x1BBF51C", Offset = "0x1BBB51C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007B3")]
	[field: Token(Token = "0x40014BD")]
	[field: FieldOffset(Offset = "0x8")]
	public SetPersistentSettingOptionsValue Value
	{
		[Token(Token = "0x6001F51")]
		[Address(RVA = "0x1BBF524", Offset = "0x1BBB524", Length = "0x18")]
		get;
		[Token(Token = "0x6001F52")]
		[Address(RVA = "0x1BBF53C", Offset = "0x1BBB53C", Length = "0x28")]
		set;
	}
}
