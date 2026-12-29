using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x200070C")]
public struct SetClientNetworkStateOptions
{
	[Token(Token = "0x17000723")]
	[field: Token(Token = "0x40012D7")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr ClientHandle
	{
		[Token(Token = "0x6001D80")]
		[Address(RVA = "0x1BB9FC4", Offset = "0x1BB5FC4", Length = "0x8")]
		get;
		[Token(Token = "0x6001D81")]
		[Address(RVA = "0x1BB9FCC", Offset = "0x1BB5FCC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000724")]
	[field: Token(Token = "0x40012D8")]
	[field: FieldOffset(Offset = "0x8")]
	public bool IsNetworkActive
	{
		[Token(Token = "0x6001D82")]
		[Address(RVA = "0x1BB9FD4", Offset = "0x1BB5FD4", Length = "0x8")]
		get;
		[Token(Token = "0x6001D83")]
		[Address(RVA = "0x1BB9FDC", Offset = "0x1BB5FDC", Length = "0x8")]
		set;
	}
}
