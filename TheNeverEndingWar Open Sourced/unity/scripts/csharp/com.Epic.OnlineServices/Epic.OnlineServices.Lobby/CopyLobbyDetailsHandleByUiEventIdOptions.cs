using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003F2")]
public struct CopyLobbyDetailsHandleByUiEventIdOptions
{
	[Token(Token = "0x170003E5")]
	[field: Token(Token = "0x4000B33")]
	[field: FieldOffset(Offset = "0x0")]
	public ulong UiEventId
	{
		[Token(Token = "0x6001187")]
		[Address(RVA = "0x1B84A24", Offset = "0x1B80A24", Length = "0x8")]
		get;
		[Token(Token = "0x6001188")]
		[Address(RVA = "0x1B84A2C", Offset = "0x1B80A2C", Length = "0x8")]
		set;
	}
}
