using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Flags]
[Token(Token = "0x20007BE")]
public enum AuthScopeFlags
{
	[Token(Token = "0x400159E")]
	NoFlags = 0,
	[Token(Token = "0x400159F")]
	BasicProfile = 1,
	[Token(Token = "0x40015A0")]
	FriendsList = 2,
	[Token(Token = "0x40015A1")]
	Presence = 4,
	[Token(Token = "0x40015A2")]
	FriendsManagement = 8,
	[Token(Token = "0x40015A3")]
	Email = 0x10,
	[Token(Token = "0x40015A4")]
	Country = 0x20
}
