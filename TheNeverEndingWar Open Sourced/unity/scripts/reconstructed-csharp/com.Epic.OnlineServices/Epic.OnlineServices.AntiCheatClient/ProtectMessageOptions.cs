using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000786")]
public struct ProtectMessageOptions
{
	[Token(Token = "0x170007A2")]
	[field: Token(Token = "0x4001494")]
	[field: FieldOffset(Offset = "0x0")]
	public ArraySegment<byte> Data
	{
		[Token(Token = "0x6001F25")]
		[Address(RVA = "0x1BBF224", Offset = "0x1BBB224", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001F26")]
		[Address(RVA = "0x1BBF230", Offset = "0x1BBB230", Length = "0x10")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007A3")]
	[field: Token(Token = "0x4001495")]
	[field: FieldOffset(Offset = "0x10")]
	public uint OutBufferSizeBytes
	{
		[Token(Token = "0x6001F27")]
		[Address(RVA = "0x1BBF240", Offset = "0x1BBB240", Length = "0x8")]
		get;
		[Token(Token = "0x6001F28")]
		[Address(RVA = "0x1BBF248", Offset = "0x1BBB248", Length = "0x8")]
		set;
	}
}
