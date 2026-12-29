using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002CC")]
public struct BlockParticipantOptions
{
	[Token(Token = "0x170002BB")]
	[field: Token(Token = "0x4000845")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000D3E")]
		[Address(RVA = "0x1B71A20", Offset = "0x1B6DA20", Length = "0x8")]
		get;
		[Token(Token = "0x6000D3F")]
		[Address(RVA = "0x1B71A28", Offset = "0x1B6DA28", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002BC")]
	[field: Token(Token = "0x4000846")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000D40")]
		[Address(RVA = "0x1B71A30", Offset = "0x1B6DA30", Length = "0x8")]
		get;
		[Token(Token = "0x6000D41")]
		[Address(RVA = "0x1B71A38", Offset = "0x1B6DA38", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002BD")]
	[field: Token(Token = "0x4000847")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId ParticipantId
	{
		[Token(Token = "0x6000D42")]
		[Address(RVA = "0x1B71A40", Offset = "0x1B6DA40", Length = "0x8")]
		get;
		[Token(Token = "0x6000D43")]
		[Address(RVA = "0x1B71A48", Offset = "0x1B6DA48", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002BE")]
	[field: Token(Token = "0x4000848")]
	[field: FieldOffset(Offset = "0x18")]
	public bool Blocked
	{
		[Token(Token = "0x6000D44")]
		[Address(RVA = "0x1B71A50", Offset = "0x1B6DA50", Length = "0x8")]
		get;
		[Token(Token = "0x6000D45")]
		[Address(RVA = "0x1B71A58", Offset = "0x1B6DA58", Length = "0x8")]
		set;
	}
}
