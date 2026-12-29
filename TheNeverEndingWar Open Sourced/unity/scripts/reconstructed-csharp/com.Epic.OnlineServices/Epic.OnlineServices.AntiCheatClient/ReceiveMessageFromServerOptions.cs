using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200078A")]
public struct ReceiveMessageFromServerOptions
{
	[Token(Token = "0x170007A6")]
	[field: Token(Token = "0x40014A0")]
	[field: FieldOffset(Offset = "0x0")]
	public ArraySegment<byte> Data
	{
		[Token(Token = "0x6001F31")]
		[Address(RVA = "0x1BBF328", Offset = "0x1BBB328", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001F32")]
		[Address(RVA = "0x1BBF334", Offset = "0x1BBB334", Length = "0x10")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
