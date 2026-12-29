using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200071B")]
public enum AntiCheatCommonEventParamType
{
	[Token(Token = "0x4001320")]
	Invalid,
	[Token(Token = "0x4001321")]
	ClientHandle,
	[Token(Token = "0x4001322")]
	String,
	[Token(Token = "0x4001323")]
	UInt32,
	[Token(Token = "0x4001324")]
	Int32,
	[Token(Token = "0x4001325")]
	UInt64,
	[Token(Token = "0x4001326")]
	Int64,
	[Token(Token = "0x4001327")]
	Vector3f,
	[Token(Token = "0x4001328")]
	Quat,
	[Token(Token = "0x4001329")]
	Float
}
