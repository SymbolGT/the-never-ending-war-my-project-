using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000571")]
public enum FriendsStatus
{
	[Token(Token = "0x4000ED5")]
	NotFriends,
	[Token(Token = "0x4000ED6")]
	InviteSent,
	[Token(Token = "0x4000ED7")]
	InviteReceived,
	[Token(Token = "0x4000ED8")]
	Friends
}
