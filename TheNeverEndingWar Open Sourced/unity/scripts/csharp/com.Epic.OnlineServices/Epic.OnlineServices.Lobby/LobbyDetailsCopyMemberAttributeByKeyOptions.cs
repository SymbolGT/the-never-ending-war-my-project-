using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000434")]
public struct LobbyDetailsCopyMemberAttributeByKeyOptions
{
	[Token(Token = "0x1700044E")]
	[field: Token(Token = "0x4000C08")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x60012A7")]
		[Address(RVA = "0x1B877E8", Offset = "0x1B837E8", Length = "0x8")]
		get;
		[Token(Token = "0x60012A8")]
		[Address(RVA = "0x1B877F0", Offset = "0x1B837F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700044F")]
	[field: Token(Token = "0x4000C09")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String AttrKey
	{
		[Token(Token = "0x60012A9")]
		[Address(RVA = "0x1B877F8", Offset = "0x1B837F8", Length = "0x8")]
		get;
		[Token(Token = "0x60012AA")]
		[Address(RVA = "0x1B87800", Offset = "0x1B83800", Length = "0x8")]
		set;
	}
}
