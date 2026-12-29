using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002C2")]
public struct AddNotifyDisconnectedOptions
{
	[Token(Token = "0x170002AD")]
	[field: Token(Token = "0x4000827")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000D18")]
		[Address(RVA = "0x1B71444", Offset = "0x1B6D444", Length = "0x8")]
		get;
		[Token(Token = "0x6000D19")]
		[Address(RVA = "0x1B7144C", Offset = "0x1B6D44C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002AE")]
	[field: Token(Token = "0x4000828")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000D1A")]
		[Address(RVA = "0x1B71454", Offset = "0x1B6D454", Length = "0x8")]
		get;
		[Token(Token = "0x6000D1B")]
		[Address(RVA = "0x1B7145C", Offset = "0x1B6D45C", Length = "0x8")]
		set;
	}
}
