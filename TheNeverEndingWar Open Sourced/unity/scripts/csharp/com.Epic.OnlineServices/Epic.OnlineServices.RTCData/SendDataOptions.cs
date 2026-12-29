using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001FD")]
public struct SendDataOptions
{
	[Token(Token = "0x170001D0")]
	[field: Token(Token = "0x4000644")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A11")]
		[Address(RVA = "0x1B64C08", Offset = "0x1B60C08", Length = "0x8")]
		get;
		[Token(Token = "0x6000A12")]
		[Address(RVA = "0x1B64C10", Offset = "0x1B60C10", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001D1")]
	[field: Token(Token = "0x4000645")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000A13")]
		[Address(RVA = "0x1B64C18", Offset = "0x1B60C18", Length = "0x8")]
		get;
		[Token(Token = "0x6000A14")]
		[Address(RVA = "0x1B64C20", Offset = "0x1B60C20", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001D2")]
	[field: Token(Token = "0x4000646")]
	[field: FieldOffset(Offset = "0x10")]
	public ArraySegment<byte> Data
	{
		[Token(Token = "0x6000A15")]
		[Address(RVA = "0x1B64C28", Offset = "0x1B60C28", Length = "0xC")]
		get;
		[Token(Token = "0x6000A16")]
		[Address(RVA = "0x1B64C34", Offset = "0x1B60C34", Length = "0xC")]
		set;
	}
}
