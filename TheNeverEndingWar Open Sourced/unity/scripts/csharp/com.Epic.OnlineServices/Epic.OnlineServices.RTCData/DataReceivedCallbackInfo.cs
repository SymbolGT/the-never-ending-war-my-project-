using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001EB")]
public struct DataReceivedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170001C0")]
	[field: Token(Token = "0x4000621")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x60009C4")]
		[Address(RVA = "0x1B62CFC", Offset = "0x1B5ECFC", Length = "0x8")]
		get;
		[Token(Token = "0x60009C5")]
		[Address(RVA = "0x1B62D04", Offset = "0x1B5ED04", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001C1")]
	[field: Token(Token = "0x4000622")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60009C6")]
		[Address(RVA = "0x1B62D0C", Offset = "0x1B5ED0C", Length = "0x8")]
		get;
		[Token(Token = "0x60009C7")]
		[Address(RVA = "0x1B62D14", Offset = "0x1B5ED14", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001C2")]
	[field: Token(Token = "0x4000623")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String RoomName
	{
		[Token(Token = "0x60009C8")]
		[Address(RVA = "0x1B62D1C", Offset = "0x1B5ED1C", Length = "0x8")]
		get;
		[Token(Token = "0x60009C9")]
		[Address(RVA = "0x1B62D24", Offset = "0x1B5ED24", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001C3")]
	[field: Token(Token = "0x4000624")]
	[field: FieldOffset(Offset = "0x18")]
	public ArraySegment<byte> Data
	{
		[Token(Token = "0x60009CA")]
		[Address(RVA = "0x1B62D2C", Offset = "0x1B5ED2C", Length = "0xC")]
		get;
		[Token(Token = "0x60009CB")]
		[Address(RVA = "0x1B62D38", Offset = "0x1B5ED38", Length = "0xC")]
		set;
	}

	[Token(Token = "0x170001C4")]
	[field: Token(Token = "0x4000625")]
	[field: FieldOffset(Offset = "0x28")]
	public ProductUserId ParticipantId
	{
		[Token(Token = "0x60009CC")]
		[Address(RVA = "0x1B62D44", Offset = "0x1B5ED44", Length = "0x8")]
		get;
		[Token(Token = "0x60009CD")]
		[Address(RVA = "0x1B62D4C", Offset = "0x1B5ED4C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60009CE")]
	[Address(RVA = "0x1B62D54", Offset = "0x1B5ED54", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60009CF")]
	[Address(RVA = "0x1B62D5C", Offset = "0x1B5ED5C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
