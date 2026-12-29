using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000796")]
public struct UnregisterPeerOptions
{
	[Token(Token = "0x170007BA")]
	[field: Token(Token = "0x40014CF")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr PeerHandle
	{
		[Token(Token = "0x6001F68")]
		[Address(RVA = "0x1BBF980", Offset = "0x1BBB980", Length = "0x8")]
		get;
		[Token(Token = "0x6001F69")]
		[Address(RVA = "0x1BBF988", Offset = "0x1BBB988", Length = "0x8")]
		set;
	}
}
