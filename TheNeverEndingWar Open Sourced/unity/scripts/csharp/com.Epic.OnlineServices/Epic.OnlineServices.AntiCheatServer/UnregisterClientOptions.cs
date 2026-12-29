using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x2000710")]
public struct UnregisterClientOptions
{
	[Token(Token = "0x17000728")]
	[field: Token(Token = "0x40012E4")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr ClientHandle
	{
		[Token(Token = "0x6001D8E")]
		[Address(RVA = "0x1BBA078", Offset = "0x1BB6078", Length = "0x8")]
		get;
		[Token(Token = "0x6001D8F")]
		[Address(RVA = "0x1BBA080", Offset = "0x1BB6080", Length = "0x8")]
		set;
	}
}
