using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000784")]
public struct PollStatusOptions
{
	[Token(Token = "0x170007A1")]
	[field: Token(Token = "0x4001491")]
	[field: FieldOffset(Offset = "0x0")]
	public uint OutMessageLength
	{
		[Token(Token = "0x6001F21")]
		[Address(RVA = "0x1BBF210", Offset = "0x1BBB210", Length = "0x8")]
		get;
		[Token(Token = "0x6001F22")]
		[Address(RVA = "0x1BBF218", Offset = "0x1BBB218", Length = "0x8")]
		set;
	}
}
