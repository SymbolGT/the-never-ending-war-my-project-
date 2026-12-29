using Epic.OnlineServices;
using Epic.OnlineServices.Friends;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000019")]
public class FriendData
{
	[Token(Token = "0x4000053")]
	[FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId;

	[Token(Token = "0x4000054")]
	[FieldOffset(Offset = "0x18")]
	public EpicAccountId UserId;

	[Token(Token = "0x4000055")]
	[FieldOffset(Offset = "0x20")]
	public ProductUserId UserProductUserId;

	[Token(Token = "0x4000056")]
	[FieldOffset(Offset = "0x28")]
	public string Name;

	[Token(Token = "0x4000057")]
	[FieldOffset(Offset = "0x30")]
	public FriendsStatus Status;

	[Token(Token = "0x4000058")]
	[FieldOffset(Offset = "0x38")]
	public PresenceInfo Presence;

	[Token(Token = "0x6000089")]
	[Address(RVA = "0x1BF6C80", Offset = "0x1BF2C80", Length = "0x10")]
	public bool IsFriend()
	{
		object obj = Status - 3;
		return obj == null;
	}

	[Token(Token = "0x600008A")]
	[Address(RVA = "0x1BF6C90", Offset = "0x1BF2C90", Length = "0x20")]
	public bool IsOnline()
	{
		PresenceInfo presence = Presence;
		if (Presence != null)
		{
			object obj = presence.Status - 1;
			return obj == null;
		}
		return false;
	}

	[Token(Token = "0x600008B")]
	[Address(RVA = "0x1BF6CB0", Offset = "0x1BF2CB0", Length = "0x8")]
	public FriendData()
	{
	}
}
