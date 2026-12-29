using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000100")]
public struct ActiveSessionInfo
{
	[Token(Token = "0x170000EF")]
	[field: Token(Token = "0x400040A")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x6000692")]
		[Address(RVA = "0x1B548E4", Offset = "0x1B508E4", Length = "0x8")]
		get;
		[Token(Token = "0x6000693")]
		[Address(RVA = "0x1B548EC", Offset = "0x1B508EC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000F0")]
	[field: Token(Token = "0x400040B")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000694")]
		[Address(RVA = "0x1B548F4", Offset = "0x1B508F4", Length = "0x8")]
		get;
		[Token(Token = "0x6000695")]
		[Address(RVA = "0x1B548FC", Offset = "0x1B508FC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000F1")]
	[field: Token(Token = "0x400040C")]
	[field: FieldOffset(Offset = "0x10")]
	public OnlineSessionState State
	{
		[Token(Token = "0x6000696")]
		[Address(RVA = "0x1B54904", Offset = "0x1B50904", Length = "0x8")]
		get;
		[Token(Token = "0x6000697")]
		[Address(RVA = "0x1B5490C", Offset = "0x1B5090C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000F2")]
	[field: Token(Token = "0x400040D")]
	[field: FieldOffset(Offset = "0x18")]
	public SessionDetailsInfo? SessionDetails
	{
		[Token(Token = "0x6000698")]
		[Address(RVA = "0x1B54914", Offset = "0x1B50914", Length = "0x10")]
		get;
		[Token(Token = "0x6000699")]
		[Address(RVA = "0x1B54924", Offset = "0x1B50924", Length = "0x24")]
		set;
	}
}
