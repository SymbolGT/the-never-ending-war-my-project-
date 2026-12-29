using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000778")]
public struct OnMessageToServerCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000796")]
	[field: Token(Token = "0x400147E")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6001EF4")]
		[Address(RVA = "0x1BBE560", Offset = "0x1BBA560", Length = "0x8")]
		get;
		[Token(Token = "0x6001EF5")]
		[Address(RVA = "0x1BBE568", Offset = "0x1BBA568", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000797")]
	[field: Token(Token = "0x400147F")]
	[field: FieldOffset(Offset = "0x8")]
	public ArraySegment<byte> MessageData
	{
		[Token(Token = "0x6001EF6")]
		[Address(RVA = "0x1BBE570", Offset = "0x1BBA570", Length = "0xC")]
		get;
		[Token(Token = "0x6001EF7")]
		[Address(RVA = "0x1BBE57C", Offset = "0x1BBA57C", Length = "0xC")]
		set;
	}

	[Token(Token = "0x6001EF8")]
	[Address(RVA = "0x1BBE588", Offset = "0x1BBA588", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001EF9")]
	[Address(RVA = "0x1BBE590", Offset = "0x1BBA590", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
