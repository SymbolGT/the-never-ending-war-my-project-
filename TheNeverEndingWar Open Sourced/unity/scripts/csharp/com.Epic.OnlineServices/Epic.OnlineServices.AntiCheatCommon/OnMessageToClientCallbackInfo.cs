using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000741")]
public struct OnMessageToClientCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000772")]
	[field: Token(Token = "0x40013F7")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6001E4C")]
		[Address(RVA = "0x1BBB3C8", Offset = "0x1BB73C8", Length = "0x8")]
		get;
		[Token(Token = "0x6001E4D")]
		[Address(RVA = "0x1BBB3D0", Offset = "0x1BB73D0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000773")]
	[field: Token(Token = "0x40013F8")]
	[field: FieldOffset(Offset = "0x8")]
	public IntPtr ClientHandle
	{
		[Token(Token = "0x6001E4E")]
		[Address(RVA = "0x1BBB3D8", Offset = "0x1BB73D8", Length = "0x8")]
		get;
		[Token(Token = "0x6001E4F")]
		[Address(RVA = "0x1BBB3E0", Offset = "0x1BB73E0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000774")]
	[field: Token(Token = "0x40013F9")]
	[field: FieldOffset(Offset = "0x10")]
	public ArraySegment<byte> MessageData
	{
		[Token(Token = "0x6001E50")]
		[Address(RVA = "0x1BBB3E8", Offset = "0x1BB73E8", Length = "0xC")]
		get;
		[Token(Token = "0x6001E51")]
		[Address(RVA = "0x1BBB3F4", Offset = "0x1BB73F4", Length = "0xC")]
		set;
	}

	[Token(Token = "0x6001E52")]
	[Address(RVA = "0x1BBB400", Offset = "0x1BB7400", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001E53")]
	[Address(RVA = "0x1BBB408", Offset = "0x1BB7408", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
