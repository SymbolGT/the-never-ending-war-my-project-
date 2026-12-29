using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001E7")]
public struct AddNotifyDataReceivedOptions
{
	[Token(Token = "0x170001BC")]
	[field: Token(Token = "0x4000617")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60009B8")]
		[Address(RVA = "0x1B62ADC", Offset = "0x1B5EADC", Length = "0x8")]
		get;
		[Token(Token = "0x60009B9")]
		[Address(RVA = "0x1B62AE4", Offset = "0x1B5EAE4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001BD")]
	[field: Token(Token = "0x4000618")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String RoomName
	{
		[Token(Token = "0x60009BA")]
		[Address(RVA = "0x1B62AEC", Offset = "0x1B5EAEC", Length = "0x8")]
		get;
		[Token(Token = "0x60009BB")]
		[Address(RVA = "0x1B62AF4", Offset = "0x1B5EAF4", Length = "0x8")]
		set;
	}
}
