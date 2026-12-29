using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000032")]
public struct ChatWithFriendData(ProductUserId FriendId)
{
	[Token(Token = "0x40000E8")]
	[FieldOffset(Offset = "0x0")]
	public Queue<ChatEntry> ChatLines = null;

	[Token(Token = "0x40000E9")]
	[FieldOffset(Offset = "0x8")]
	public ProductUserId FriendId = null;
}
