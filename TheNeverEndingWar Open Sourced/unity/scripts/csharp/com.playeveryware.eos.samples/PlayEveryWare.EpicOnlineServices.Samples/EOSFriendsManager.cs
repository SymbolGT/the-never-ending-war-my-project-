using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Friends;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.UI;
using Epic.OnlineServices.UserInfo;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200001B")]
public class EOSFriendsManager : IEOSSubManager, IEOSOnAuthLogin, IEOSOnAuthLogout
{
	[Token(Token = "0x200001C")]
	public delegate void OnFriendsCallback(Result result);

	[Token(Token = "0x400005E")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<EpicAccountId, FriendData> CachedFriends;

	[Token(Token = "0x400005F")]
	[FieldOffset(Offset = "0x18")]
	private bool CachedFriendsDirty;

	[Token(Token = "0x4000060")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<EpicAccountId, FriendData> CachedSearchResults;

	[Token(Token = "0x4000061")]
	[FieldOffset(Offset = "0x28")]
	private bool CachedSearchResultsDirty;

	[Token(Token = "0x4000062")]
	[FieldOffset(Offset = "0x30")]
	private OnFriendsCallback AddFriendCallback;

	[Token(Token = "0x4000063")]
	[FieldOffset(Offset = "0x38")]
	private OnFriendsCallback QueryFriendCallback;

	[Token(Token = "0x4000064")]
	[FieldOffset(Offset = "0x40")]
	private OnFriendsCallback AcceptInviteCallback;

	[Token(Token = "0x4000065")]
	[FieldOffset(Offset = "0x48")]
	private OnFriendsCallback RejectInviteCallback;

	[Token(Token = "0x4000066")]
	[FieldOffset(Offset = "0x50")]
	private OnFriendsCallback ShowFriendsOverlayCallback;

	[Token(Token = "0x4000067")]
	[FieldOffset(Offset = "0x58")]
	private OnFriendsCallback HideFriendsOverlayCallback;

	[Token(Token = "0x4000068")]
	[FieldOffset(Offset = "0x60")]
	private OnFriendsCallback QueryUserInfoCallback;

	[Token(Token = "0x4000069")]
	[FieldOffset(Offset = "0x68")]
	private FriendsInterface FriendsHandle;

	[Token(Token = "0x400006A")]
	[FieldOffset(Offset = "0x70")]
	private UserInfoInterface UserInfoHandle;

	[Token(Token = "0x400006B")]
	[FieldOffset(Offset = "0x78")]
	private PresenceInterface PresenceHandle;

	[Token(Token = "0x400006C")]
	[FieldOffset(Offset = "0x80")]
	private ConnectInterface ConnectHandle;

	[Token(Token = "0x400006D")]
	[FieldOffset(Offset = "0x88")]
	private Dictionary<EpicAccountId, ulong> FriendNotifications;

	[Token(Token = "0x400006E")]
	[FieldOffset(Offset = "0x90")]
	private Dictionary<EpicAccountId, ulong> PresenceNotifications;

	[Token(Token = "0x600008D")]
	[Address(RVA = "0x1BF6CC0", Offset = "0x1BF2CC0", Length = "0x2E8")]
	public EOSFriendsManager()
	{
	}

	[Token(Token = "0x600008E")]
	[Address(RVA = "0x1BF6FA8", Offset = "0x1BF2FA8", Length = "0x2C")]
	public bool GetCachedFriends(out Dictionary<EpicAccountId, FriendData> Friends)
	{
		Friends = null;
		return false;
	}

	[Token(Token = "0x600008F")]
	[Address(RVA = "0x1BF6FD4", Offset = "0x1BF2FD4", Length = "0x1A0")]
	public EpicAccountId GetAccountMapping(ProductUserId targetUserId)
	{
		return null;
	}

	[Token(Token = "0x6000090")]
	[Address(RVA = "0x1BF7174", Offset = "0x1BF3174", Length = "0x94")]
	public string GetDisplayName(EpicAccountId targetAccountId)
	{
		return null;
	}

	[Token(Token = "0x6000091")]
	[Address(RVA = "0x1BF7208", Offset = "0x1BF3208", Length = "0x2C")]
	public bool GetCachedSearchResults(out Dictionary<EpicAccountId, FriendData> SearchResults)
	{
		SearchResults = null;
		return false;
	}

	[Token(Token = "0x6000092")]
	[Address(RVA = "0x1BF7234", Offset = "0x1BF3234", Length = "0x2C")]
	public void ClearCachedSearchResults()
	{
	}

	[Obsolete("SendInvite is obsolete.  ErrorCode=NotImplemented")]
	[Token(Token = "0x6000093")]
	[Address(RVA = "0x1BF7260", Offset = "0x1BF3260", Length = "0x1DC")]
	public void SendInvite(EpicAccountId friendUserId, OnFriendsCallback AddFriendCompleted)
	{
	}

	[Obsolete("OnSendInviteCompleted is obsolete.  ErrorCode=NotImplemented")]
	[Token(Token = "0x6000094")]
	[Address(RVA = "0x1BF743C", Offset = "0x1BF343C", Length = "0x210")]
	private void OnSendInviteCompleted(ref SendInviteCallbackInfo data)
	{
	}

	[Token(Token = "0x6000095")]
	[Address(RVA = "0x1BF764C", Offset = "0x1BF364C", Length = "0x1DC")]
	public void AcceptInvite(EpicAccountId friendUserId, OnFriendsCallback AcceptInviteCompleted)
	{
	}

	[Token(Token = "0x6000096")]
	[Address(RVA = "0x1BF7828", Offset = "0x1BF3828", Length = "0x210")]
	private void OnAcceptInviteCompleted(ref AcceptInviteCallbackInfo data)
	{
	}

	[Token(Token = "0x6000097")]
	[Address(RVA = "0x1BF7A38", Offset = "0x1BF3A38", Length = "0x1DC")]
	public void RejectInvite(EpicAccountId friendUserId, OnFriendsCallback RejectInviteCompleted)
	{
	}

	[Token(Token = "0x6000098")]
	[Address(RVA = "0x1BF7C14", Offset = "0x1BF3C14", Length = "0x210")]
	private void OnRejectInviteCompleted(ref RejectInviteCallbackInfo data)
	{
	}

	[Token(Token = "0x6000099")]
	[Address(RVA = "0x1BF7E24", Offset = "0x1BF3E24", Length = "0xB8")]
	public void QueryFriends(OnFriendsCallback QueryFriendsCompleted)
	{
	}

	[Token(Token = "0x600009A")]
	[Address(RVA = "0x1BF7EDC", Offset = "0x1BF3EDC", Length = "0xDC")]
	public void QueryFriends(EpicAccountId userId, OnFriendsCallback QueryFriendsCompleted)
	{
	}

	[Token(Token = "0x600009B")]
	[Address(RVA = "0x1BF7FB8", Offset = "0x1BF3FB8", Length = "0x83C")]
	private void QueryFriendsCallback(ref QueryFriendsCallbackInfo data)
	{
	}

	[Token(Token = "0x600009C")]
	[Address(RVA = "0x1BF87F4", Offset = "0x1BF47F4", Length = "0xE0")]
	private void QueryPresenceInfo(EpicAccountId localUserId, EpicAccountId targetUserId)
	{
	}

	[Token(Token = "0x600009D")]
	[Address(RVA = "0x1BF8FBC", Offset = "0x1BF4FBC", Length = "0x5A0")]
	private void OnQueryPresenceCompleted(ref QueryPresenceCallbackInfo data)
	{
	}

	[Token(Token = "0x600009E")]
	[Address(RVA = "0x1BF8AB4", Offset = "0x1BF4AB4", Length = "0x508")]
	private void QueryFriendsConnectMappings()
	{
	}

	[Token(Token = "0x600009F")]
	[Address(RVA = "0x1BF955C", Offset = "0x1BF555C", Length = "0x794")]
	private void OnQueryExternalAccountMappingsCompleted(ref QueryExternalAccountMappingsCallbackInfo data)
	{
	}

	[Token(Token = "0x60000A0")]
	[Address(RVA = "0x1BF9CF0", Offset = "0x1BF5CF0", Length = "0x1BC")]
	public void SearchFriendList(string displayName)
	{
	}

	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x1BF9EAC", Offset = "0x1BF5EAC", Length = "0xC8")]
	public void QueryUserInfo(string displayName, OnFriendsCallback QueryUserInfoCompleted)
	{
	}

	[Token(Token = "0x60000A2")]
	[Address(RVA = "0x1BF9F74", Offset = "0x1BF5F74", Length = "0x110")]
	public void QueryUserInfo(EpicAccountId localUserId, string displayName, OnFriendsCallback QueryUserInfoCompleted)
	{
	}

	[Token(Token = "0x60000A3")]
	[Address(RVA = "0x1BFA084", Offset = "0x1BF6084", Length = "0x294")]
	private void QueryUserInfoByDisplaynameCompleted(ref QueryUserInfoByDisplayNameCallbackInfo data)
	{
	}

	[Token(Token = "0x60000A4")]
	[Address(RVA = "0x1BFA318", Offset = "0x1BF6318", Length = "0x1A4")]
	public void AddFriend(EpicAccountId friendUserId)
	{
	}

	[Token(Token = "0x60000A5")]
	[Address(RVA = "0x1BFA4BC", Offset = "0x1BF64BC", Length = "0x184")]
	private void SendInviteCompleted(ref SendInviteCallbackInfo data)
	{
	}

	[Token(Token = "0x60000A6")]
	[Address(RVA = "0x1BF88D4", Offset = "0x1BF48D4", Length = "0x1E0")]
	public void QueryUserInfo(EpicAccountId targetUserId, OnFriendsCallback QueryUserInfoCompleted)
	{
	}

	[Token(Token = "0x60000A7")]
	[Address(RVA = "0x1BFA640", Offset = "0x1BF6640", Length = "0x454")]
	private void OnQueryUserInfoCompleted(ref QueryUserInfoCallbackInfo data)
	{
	}

	[Token(Token = "0x60000A8")]
	[Address(RVA = "0x1BFAA94", Offset = "0x1BF6A94", Length = "0x248")]
	public void ShowFriendsOverlay(OnFriendsCallback ShowFriendsOverlayCompleted)
	{
	}

	[Token(Token = "0x60000A9")]
	[Address(RVA = "0x1BFACDC", Offset = "0x1BF6CDC", Length = "0x1BC")]
	private void OnShowFriendsCallback(ref ShowFriendsCallbackInfo data)
	{
	}

	[Token(Token = "0x60000AA")]
	[Address(RVA = "0x1BFAE98", Offset = "0x1BF6E98", Length = "0x198")]
	public void HideFriendsOverlay(OnFriendsCallback HideFriendsOverlayCompleted)
	{
	}

	[Token(Token = "0x60000AB")]
	[Address(RVA = "0x1BFB030", Offset = "0x1BF7030", Length = "0x1BC")]
	private void OnHideFriendsCallback(ref HideFriendsCallbackInfo data)
	{
	}

	[Token(Token = "0x60000AC")]
	[Address(RVA = "0x1BFB1EC", Offset = "0x1BF71EC", Length = "0x260")]
	public void SubscribeToFriendUpdates(EpicAccountId userId)
	{
	}

	[Token(Token = "0x60000AD")]
	[Address(RVA = "0x1BFB44C", Offset = "0x1BF744C", Length = "0x1A4")]
	private void UnsubscribeFromFriendUpdates(EpicAccountId userId)
	{
	}

	[Token(Token = "0x60000AE")]
	[Address(RVA = "0x1BFB5F0", Offset = "0x1BF75F0", Length = "0x184")]
	private void OnFriendsUpdateCallbackHandler(ref OnFriendsUpdateInfo data)
	{
	}

	[Token(Token = "0x60000AF")]
	[Address(RVA = "0x1BFB774", Offset = "0x1BF7774", Length = "0x194")]
	private void OnPresenceChangedCallbackHandler(ref PresenceChangedCallbackInfo data)
	{
	}

	[Token(Token = "0x60000B0")]
	[Address(RVA = "0x1BFB908", Offset = "0x1BF7908", Length = "0xB4")]
	public void OnLoggedIn()
	{
	}

	[Token(Token = "0x60000B1")]
	[Address(RVA = "0x1BFB9BC", Offset = "0x1BF79BC", Length = "0xE0")]
	public void OnLoggedOut()
	{
	}

	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x1BFBA9C", Offset = "0x1BF7A9C", Length = "0x2C")]
	public void OnAuthLogin(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x1BFBAC8", Offset = "0x1BF7AC8", Length = "0x8")]
	public void OnAuthLogout(Epic.OnlineServices.Auth.LogoutCallbackInfo logoutCallbackInfo)
	{
	}
}
