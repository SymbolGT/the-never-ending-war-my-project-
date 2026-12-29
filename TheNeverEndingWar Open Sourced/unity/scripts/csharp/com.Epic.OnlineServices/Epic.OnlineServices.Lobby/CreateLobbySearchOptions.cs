using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003FA")]
public struct CreateLobbySearchOptions
{
	[Token(Token = "0x170003FB")]
	[field: Token(Token = "0x4000B61")]
	[field: FieldOffset(Offset = "0x0")]
	public uint MaxResults
	{
		[Token(Token = "0x60011BB")]
		[Address(RVA = "0x1B84F9C", Offset = "0x1B80F9C", Length = "0x8")]
		get;
		[Token(Token = "0x60011BC")]
		[Address(RVA = "0x1B84FA4", Offset = "0x1B80FA4", Length = "0x8")]
		set;
	}
}
