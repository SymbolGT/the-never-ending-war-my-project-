using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000794")]
public struct UnprotectMessageOptions
{
	[Token(Token = "0x170007B8")]
	[field: Token(Token = "0x40014C9")]
	[field: FieldOffset(Offset = "0x0")]
	public ArraySegment<byte> Data
	{
		[Token(Token = "0x6001F62")]
		[Address(RVA = "0x1BBF8FC", Offset = "0x1BBB8FC", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001F63")]
		[Address(RVA = "0x1BBF908", Offset = "0x1BBB908", Length = "0x10")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007B9")]
	[field: Token(Token = "0x40014CA")]
	[field: FieldOffset(Offset = "0x10")]
	public uint OutBufferSizeBytes
	{
		[Token(Token = "0x6001F64")]
		[Address(RVA = "0x1BBF918", Offset = "0x1BBB918", Length = "0x8")]
		get;
		[Token(Token = "0x6001F65")]
		[Address(RVA = "0x1BBF920", Offset = "0x1BBB920", Length = "0x8")]
		set;
	}
}
