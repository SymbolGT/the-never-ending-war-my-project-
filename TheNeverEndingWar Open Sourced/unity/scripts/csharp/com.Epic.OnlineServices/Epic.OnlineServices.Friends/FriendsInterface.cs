using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000570")]
public sealed class FriendsInterface : Handle
{
	[Token(Token = "0x4000EC9")]
	public const int ACCEPTINVITE_API_LATEST = 1;

	[Token(Token = "0x4000ECA")]
	public const int ADDNOTIFYBLOCKEDUSERSUPDATE_API_LATEST = 1;

	[Token(Token = "0x4000ECB")]
	public const int ADDNOTIFYFRIENDSUPDATE_API_LATEST = 1;

	[Token(Token = "0x4000ECC")]
	public const int GETBLOCKEDUSERATINDEX_API_LATEST = 1;

	[Token(Token = "0x4000ECD")]
	public const int GETBLOCKEDUSERSCOUNT_API_LATEST = 1;

	[Token(Token = "0x4000ECE")]
	public const int GETFRIENDATINDEX_API_LATEST = 1;

	[Token(Token = "0x4000ECF")]
	public const int GETFRIENDSCOUNT_API_LATEST = 1;

	[Token(Token = "0x4000ED0")]
	public const int GETSTATUS_API_LATEST = 1;

	[Token(Token = "0x4000ED1")]
	public const int QUERYFRIENDS_API_LATEST = 1;

	[Token(Token = "0x4000ED2")]
	public const int REJECTINVITE_API_LATEST = 1;

	[Token(Token = "0x4000ED3")]
	public const int SENDINVITE_API_LATEST = 1;

	[Token(Token = "0x6001725")]
	[Address(RVA = "0x1B9D1A4", Offset = "0x1B991A4", Length = "0x8")]
	public FriendsInterface()
	{
	}

	[Token(Token = "0x6001726")]
	[Address(RVA = "0x1B9D1AC", Offset = "0x1B991AC", Length = "0x8")]
	public FriendsInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6001727")]
	[Address(RVA = "0x1B9D1B4", Offset = "0x1B991B4", Length = "0x184")]
	public void AcceptInvite(ref AcceptInviteOptions options, object clientData, OnAcceptInviteCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001728")]
	[Address(RVA = "0x1B9D3EC", Offset = "0x1B993EC", Length = "0x188")]
	public ulong AddNotifyBlockedUsersUpdate(ref AddNotifyBlockedUsersUpdateOptions options, object clientData, OnBlockedUsersUpdateCallback blockedUsersUpdateHandler)
	{
		return 0uL;
	}

	[Token(Token = "0x6001729")]
	[Address(RVA = "0x1B9D628", Offset = "0x1B99628", Length = "0x188")]
	public ulong AddNotifyFriendsUpdate(ref AddNotifyFriendsUpdateOptions options, object clientData, OnFriendsUpdateCallback friendsUpdateHandler)
	{
		return 0uL;
	}

	[Token(Token = "0x600172A")]
	[Address(RVA = "0x1B9D864", Offset = "0x1B99864", Length = "0xC4")]
	public EpicAccountId GetBlockedUserAtIndex(ref GetBlockedUserAtIndexOptions options)
	{
		return null;
	}

	[Token(Token = "0x600172B")]
	[Address(RVA = "0x1B9D9B0", Offset = "0x1B999B0", Length = "0x9C")]
	public int GetBlockedUsersCount(ref GetBlockedUsersCountOptions options)
	{
		return 0;
	}

	[Token(Token = "0x600172C")]
	[Address(RVA = "0x1B9DAC8", Offset = "0x1B99AC8", Length = "0xC4")]
	public EpicAccountId GetFriendAtIndex(ref GetFriendAtIndexOptions options)
	{
		return null;
	}

	[Token(Token = "0x600172D")]
	[Address(RVA = "0x1B9DC14", Offset = "0x1B99C14", Length = "0x9C")]
	public int GetFriendsCount(ref GetFriendsCountOptions options)
	{
		return 0;
	}

	[Token(Token = "0x600172E")]
	[Address(RVA = "0x1B9DD2C", Offset = "0x1B99D2C", Length = "0xA0")]
	public FriendsStatus GetStatus(ref GetStatusOptions options)
	{
		return FriendsStatus.NotFriends;
	}

	[Token(Token = "0x600172F")]
	[Address(RVA = "0x1B9DE58", Offset = "0x1B99E58", Length = "0x17C")]
	public void QueryFriends(ref QueryFriendsOptions options, object clientData, OnQueryFriendsCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001730")]
	[Address(RVA = "0x1B9E104", Offset = "0x1B9A104", Length = "0x184")]
	public void RejectInvite(ref RejectInviteOptions options, object clientData, OnRejectInviteCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001731")]
	[Address(RVA = "0x1B9E3C8", Offset = "0x1B9A3C8", Length = "0x74")]
	public void RemoveNotifyBlockedUsersUpdate(ulong notificationId)
	{
	}

	[Token(Token = "0x6001732")]
	[Address(RVA = "0x1B9E43C", Offset = "0x1B9A43C", Length = "0x74")]
	public void RemoveNotifyFriendsUpdate(ulong notificationId)
	{
	}

	[Token(Token = "0x6001733")]
	[Address(RVA = "0x1B9E4B0", Offset = "0x1B9A4B0", Length = "0x184")]
	public void SendInvite(ref SendInviteOptions options, object clientData, OnSendInviteCallback completionDelegate)
	{
	}
}
