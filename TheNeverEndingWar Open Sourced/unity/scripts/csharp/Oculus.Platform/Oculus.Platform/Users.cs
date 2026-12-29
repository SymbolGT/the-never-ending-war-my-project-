using System;
using Cpp2ILInjected;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000E3")]
public static class Users
{
	[Token(Token = "0x6000325")]
	[Address(RVA = "0x2F8AC30", Offset = "0x2F86C30", Length = "0x270")]
	public static Request<User> Get(ulong userID)
	{
		return null;
	}

	[Token(Token = "0x6000326")]
	[Address(RVA = "0x2F8AEA0", Offset = "0x2F86EA0", Length = "0x218")]
	public static Request<string> GetAccessToken()
	{
		return null;
	}

	[Token(Token = "0x6000327")]
	[Address(RVA = "0x2F8B0B8", Offset = "0x2F870B8", Length = "0x218")]
	public static Request<BlockedUserList> GetBlockedUsers()
	{
		return null;
	}

	[Token(Token = "0x6000328")]
	[Address(RVA = "0x2F8B2D0", Offset = "0x2F872D0", Length = "0x25C")]
	public static Request<LinkedAccountList> GetLinkedAccounts(UserOptions userOptions)
	{
		return null;
	}

	[Token(Token = "0x6000329")]
	[Address(RVA = "0x2F8B52C", Offset = "0x2F8752C", Length = "0x218")]
	public static Request<User> GetLoggedInUser()
	{
		return null;
	}

	[Token(Token = "0x600032A")]
	[Address(RVA = "0x2F8B744", Offset = "0x2F87744", Length = "0x218")]
	public static Request<UserList> GetLoggedInUserFriends()
	{
		return null;
	}

	[Token(Token = "0x600032B")]
	[Address(RVA = "0x2F8B95C", Offset = "0x2F8795C", Length = "0x218")]
	public static Request<User> GetLoggedInUserManagedInfo()
	{
		return null;
	}

	[Token(Token = "0x600032C")]
	[Address(RVA = "0x2F8BB74", Offset = "0x2F87B74", Length = "0x270")]
	public static Request<OrgScopedID> GetOrgScopedID(ulong userID)
	{
		return null;
	}

	[Token(Token = "0x600032D")]
	[Address(RVA = "0x2F8BDE4", Offset = "0x2F87DE4", Length = "0x218")]
	public static Request<SdkAccountList> GetSdkAccounts()
	{
		return null;
	}

	[Token(Token = "0x600032E")]
	[Address(RVA = "0x2F8BFFC", Offset = "0x2F87FFC", Length = "0x218")]
	public static Request<UserCapabilityList> GetUserCapabilities()
	{
		return null;
	}

	[Token(Token = "0x600032F")]
	[Address(RVA = "0x2F8C214", Offset = "0x2F88214", Length = "0x218")]
	public static Request<UserProof> GetUserProof()
	{
		return null;
	}

	[Token(Token = "0x6000330")]
	[Address(RVA = "0x2F8C42C", Offset = "0x2F8842C", Length = "0x270")]
	public static Request<LaunchBlockFlowResult> LaunchBlockFlow(ulong userID)
	{
		return null;
	}

	[Token(Token = "0x6000331")]
	[Address(RVA = "0x2F8C69C", Offset = "0x2F8869C", Length = "0x270")]
	public static Request<LaunchFriendRequestFlowResult> LaunchFriendRequestFlow(ulong userID)
	{
		return null;
	}

	[Token(Token = "0x6000332")]
	[Address(RVA = "0x2F8C90C", Offset = "0x2F8890C", Length = "0x270")]
	public static Request<LaunchUnblockFlowResult> LaunchUnblockFlow(ulong userID)
	{
		return null;
	}

	[Token(Token = "0x6000333")]
	[Address(RVA = "0x2F8CB7C", Offset = "0x2F88B7C", Length = "0x25C")]
	public static Request<AndroidJavaObject> SendAuthUrl(string authUrl)
	{
		return null;
	}

	[Token(Token = "0x6000334")]
	[Address(RVA = "0x2F8CDD8", Offset = "0x2F88DD8", Length = "0x218")]
	public static Request<string> NewTestUser()
	{
		return null;
	}

	[Token(Token = "0x6000335")]
	[Address(RVA = "0x2F8CFF0", Offset = "0x2F88FF0", Length = "0x218")]
	public static Request<string> NewTestUserFriends()
	{
		return null;
	}

	[Token(Token = "0x6000336")]
	[Address(RVA = "0x2F8D208", Offset = "0x2F89208", Length = "0x220")]
	public static Request<BlockedUserList> GetNextBlockedUserListPage(BlockedUserList list)
	{
		return null;
	}

	[Token(Token = "0x6000337")]
	[Address(RVA = "0x2F8D428", Offset = "0x2F89428", Length = "0x220")]
	public static Request<LinkedAccountList> GetNextLinkedAccountListPage(LinkedAccountList list)
	{
		return null;
	}

	[Token(Token = "0x6000338")]
	[Address(RVA = "0x2F8D648", Offset = "0x2F89648", Length = "0x220")]
	public static Request<SdkAccountList> GetNextSdkAccountListPage(SdkAccountList list)
	{
		return null;
	}

	[Token(Token = "0x6000339")]
	[Address(RVA = "0x2F8D868", Offset = "0x2F89868", Length = "0x220")]
	public static Request<UserList> GetNextUserListPage(UserList list)
	{
		return null;
	}

	[Token(Token = "0x600033A")]
	[Address(RVA = "0x2F8DA88", Offset = "0x2F89A88", Length = "0x220")]
	public static Request<UserCapabilityList> GetNextUserCapabilityListPage(UserCapabilityList list)
	{
		return null;
	}

	[Token(Token = "0x600033B")]
	[Address(RVA = "0x2F8DCA8", Offset = "0x2F89CA8", Length = "0x220")]
	public static Request<BlockedUserList> GetPreviousBlockedUserListPage(BlockedUserList list)
	{
		return null;
	}

	[Token(Token = "0x600033C")]
	[Address(RVA = "0x2F8DEC8", Offset = "0x2F89EC8", Length = "0x220")]
	public static Request<LinkedAccountList> GetPreviousLinkedAccountListPage(LinkedAccountList list)
	{
		return null;
	}

	[Token(Token = "0x600033D")]
	[Address(RVA = "0x2F8E0E8", Offset = "0x2F8A0E8", Length = "0x220")]
	public static Request<SdkAccountList> GetPreviousSdkAccountListPage(SdkAccountList list)
	{
		return null;
	}

	[Token(Token = "0x600033E")]
	[Address(RVA = "0x2F8E308", Offset = "0x2F8A308", Length = "0x220")]
	public static Request<UserList> GetPreviousUserListPage(UserList list)
	{
		return null;
	}

	[Token(Token = "0x600033F")]
	[Address(RVA = "0x2F8E528", Offset = "0x2F8A528", Length = "0x220")]
	public static Request<UserCapabilityList> GetPreviousUserCapabilityListPage(UserCapabilityList list)
	{
		return null;
	}

	[Obsolete("Deprecated: This function is no longer supported")]
	[Token(Token = "0x6000340")]
	[Address(RVA = "0x2F8E748", Offset = "0x2F8A748", Length = "0x40")]
	public static string GetLoggedInUserLocale()
	{
		return null;
	}
}
