using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000024")]
public class LobbyMember
{
	[Token(Token = "0x40000B0")]
	[FieldOffset(Offset = "0x10")]
	public ProductUserId ProductId;

	[Token(Token = "0x40000B1")]
	public const string DisplayNameKey = "DISPLAYNAME";

	[Token(Token = "0x40000B2")]
	[FieldOffset(Offset = "0x18")]
	public Dictionary<string, LobbyAttribute> MemberAttributes;

	[Token(Token = "0x40000B3")]
	[FieldOffset(Offset = "0x20")]
	public LobbyRTCState RTCState;

	[Token(Token = "0x17000004")]
	public string DisplayName
	{
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x1C00B3C", Offset = "0x1BFCB3C", Length = "0x98")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60000EF")]
	[Address(RVA = "0x1C00448", Offset = "0x1BFC448", Length = "0xC0")]
	public LobbyMember()
	{
	}
}
