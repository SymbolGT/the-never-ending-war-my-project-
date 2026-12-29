using Cpp2ILInjected;
using Epic.OnlineServices.Lobby;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000026")]
public class LobbyJoinRequest
{
	[Token(Token = "0x40000BB")]
	[FieldOffset(Offset = "0x10")]
	private string Id;

	[Token(Token = "0x40000BC")]
	[FieldOffset(Offset = "0x18")]
	private LobbyDetails LobbyInfo;

	[Token(Token = "0x60000F1")]
	[Address(RVA = "0x1C00BDC", Offset = "0x1BFCBDC", Length = "0x20")]
	public bool IsValid()
	{
		return false;
	}

	[Token(Token = "0x60000F2")]
	[Address(RVA = "0x1C00BFC", Offset = "0x1BFCBFC", Length = "0x80")]
	public void Clear()
	{
	}

	[Token(Token = "0x60000F3")]
	[Address(RVA = "0x1C00C7C", Offset = "0x1BFCC7C", Length = "0x8C")]
	public LobbyJoinRequest()
	{
	}
}
