using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200041A")]
public struct JoinRTCRoomOptions
{
	[Token(Token = "0x17000430")]
	[field: Token(Token = "0x4000BC9")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x6001245")]
		[Address(RVA = "0x1B861FC", Offset = "0x1B821FC", Length = "0x8")]
		get;
		[Token(Token = "0x6001246")]
		[Address(RVA = "0x1B86204", Offset = "0x1B82204", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000431")]
	[field: Token(Token = "0x4000BCA")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001247")]
		[Address(RVA = "0x1B8620C", Offset = "0x1B8220C", Length = "0x8")]
		get;
		[Token(Token = "0x6001248")]
		[Address(RVA = "0x1B86214", Offset = "0x1B82214", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000432")]
	[field: Token(Token = "0x4000BCB")]
	[field: FieldOffset(Offset = "0x10")]
	public LocalRTCOptions? LocalRTCOptions
	{
		[Token(Token = "0x6001249")]
		[Address(RVA = "0x1B8621C", Offset = "0x1B8221C", Length = "0x14")]
		get;
		[Token(Token = "0x600124A")]
		[Address(RVA = "0x1B86230", Offset = "0x1B82230", Length = "0x14")]
		set;
	}
}
