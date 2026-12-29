using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001E9")]
public struct AddNotifyParticipantUpdatedOptions
{
	[Token(Token = "0x170001BE")]
	[field: Token(Token = "0x400061C")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60009BE")]
		[Address(RVA = "0x1B62BEC", Offset = "0x1B5EBEC", Length = "0x8")]
		get;
		[Token(Token = "0x60009BF")]
		[Address(RVA = "0x1B62BF4", Offset = "0x1B5EBF4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001BF")]
	[field: Token(Token = "0x400061D")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String RoomName
	{
		[Token(Token = "0x60009C0")]
		[Address(RVA = "0x1B62BFC", Offset = "0x1B5EBFC", Length = "0x8")]
		get;
		[Token(Token = "0x60009C1")]
		[Address(RVA = "0x1B62C04", Offset = "0x1B5EC04", Length = "0x8")]
		set;
	}
}
