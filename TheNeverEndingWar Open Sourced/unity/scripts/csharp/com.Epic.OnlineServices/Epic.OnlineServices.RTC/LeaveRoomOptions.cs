using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002D7")]
public struct LeaveRoomOptions
{
	[Token(Token = "0x170002D7")]
	[field: Token(Token = "0x4000880")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000D80")]
		[Address(RVA = "0x1B721E4", Offset = "0x1B6E1E4", Length = "0x8")]
		get;
		[Token(Token = "0x6000D81")]
		[Address(RVA = "0x1B721EC", Offset = "0x1B6E1EC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002D8")]
	[field: Token(Token = "0x4000881")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000D82")]
		[Address(RVA = "0x1B721F4", Offset = "0x1B6E1F4", Length = "0x8")]
		get;
		[Token(Token = "0x6000D83")]
		[Address(RVA = "0x1B721FC", Offset = "0x1B6E1FC", Length = "0x8")]
		set;
	}
}
