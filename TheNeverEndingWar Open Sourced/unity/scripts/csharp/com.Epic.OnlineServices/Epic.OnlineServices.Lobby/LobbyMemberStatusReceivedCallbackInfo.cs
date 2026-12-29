using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200044E")]
public struct LobbyMemberStatusReceivedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000474")]
	[field: Token(Token = "0x4000CB0")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6001339")]
		[Address(RVA = "0x1B8C9B4", Offset = "0x1B889B4", Length = "0x8")]
		get;
		[Token(Token = "0x600133A")]
		[Address(RVA = "0x1B8C9BC", Offset = "0x1B889BC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000475")]
	[field: Token(Token = "0x4000CB1")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x600133B")]
		[Address(RVA = "0x1B8C9C4", Offset = "0x1B889C4", Length = "0x8")]
		get;
		[Token(Token = "0x600133C")]
		[Address(RVA = "0x1B8C9CC", Offset = "0x1B889CC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000476")]
	[field: Token(Token = "0x4000CB2")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x600133D")]
		[Address(RVA = "0x1B8C9D4", Offset = "0x1B889D4", Length = "0x8")]
		get;
		[Token(Token = "0x600133E")]
		[Address(RVA = "0x1B8C9DC", Offset = "0x1B889DC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000477")]
	[field: Token(Token = "0x4000CB3")]
	[field: FieldOffset(Offset = "0x18")]
	public LobbyMemberStatus CurrentStatus
	{
		[Token(Token = "0x600133F")]
		[Address(RVA = "0x1B8C9E4", Offset = "0x1B889E4", Length = "0x8")]
		get;
		[Token(Token = "0x6001340")]
		[Address(RVA = "0x1B8C9EC", Offset = "0x1B889EC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001341")]
	[Address(RVA = "0x1B8C9F4", Offset = "0x1B889F4", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001342")]
	[Address(RVA = "0x1B8C9FC", Offset = "0x1B889FC", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
