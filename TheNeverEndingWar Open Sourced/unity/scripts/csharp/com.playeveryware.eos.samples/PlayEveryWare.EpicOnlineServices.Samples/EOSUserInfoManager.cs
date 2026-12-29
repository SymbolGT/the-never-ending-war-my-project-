using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.UserInfo;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000049")]
public class EOSUserInfoManager : IEOSSubManager, IConnectInterfaceEventListener, IEOSOnConnectLogin, IEOSOnConnectLogout, IAuthInterfaceEventListener, IEOSOnAuthLogin, IEOSOnAuthLogout
{
	[Token(Token = "0x200004A")]
	public delegate void OnUserInfoChangedCallback(UserInfoData NewUserInfo);

	[Token(Token = "0x200004B")]
	public delegate void OnUserInfoQueryIdCallback(EpicAccountId UserId, Result QueryResult);

	[Token(Token = "0x200004C")]
	public delegate void OnUserInfoQueryDisplayNameCallback(string DisplayName, Result QueryResult);

	[Token(Token = "0x4000162")]
	[FieldOffset(Offset = "0x10")]
	private UserInfoData LocalUserInfo;

	[Token(Token = "0x4000163")]
	[FieldOffset(Offset = "0x40")]
	private UserInfoInterface UserInfoHandle;

	[Token(Token = "0x4000164")]
	[FieldOffset(Offset = "0x48")]
	private Dictionary<EpicAccountId, UserInfoData> UserInfoIdMapping;

	[Token(Token = "0x4000165")]
	[FieldOffset(Offset = "0x50")]
	private Dictionary<string, UserInfoData> UserInfoDisplayNameMapping;

	[Token(Token = "0x4000166")]
	[FieldOffset(Offset = "0x58")]
	private List<OnUserInfoChangedCallback> LocalUserInfoChangedCallbacks;

	[Token(Token = "0x6000227")]
	[Address(RVA = "0x1C1F4A0", Offset = "0x1C1B4A0", Length = "0x1D0")]
	public EOSUserInfoManager()
	{
	}

	[Token(Token = "0x6000228")]
	[Address(RVA = "0x1C1F754", Offset = "0x1C1B754", Length = "0xD0")]
	public void OnConnectLogin(Epic.OnlineServices.Connect.LoginCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x6000229")]
	[Address(RVA = "0x1C1F824", Offset = "0x1C1B824", Length = "0xD0")]
	public void OnAuthLogin(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x600022A")]
	[Address(RVA = "0x1C1F8F4", Offset = "0x1C1B8F4", Length = "0x12C")]
	public void OnConnectLogout(Epic.OnlineServices.Connect.LogoutCallbackInfo logoutCallbackInfo)
	{
	}

	[Token(Token = "0x600022B")]
	[Address(RVA = "0x1C1FA20", Offset = "0x1C1BA20", Length = "0x12C")]
	public void OnAuthLogout(Epic.OnlineServices.Auth.LogoutCallbackInfo logoutCallbackInfo)
	{
	}

	[Token(Token = "0x600022C")]
	[Address(RVA = "0x1C1FB4C", Offset = "0x1C1BB4C", Length = "0xB4")]
	public void AddNotifyLocalUserInfoChanged(OnUserInfoChangedCallback Callback)
	{
	}

	[Token(Token = "0x600022D")]
	[Address(RVA = "0x1C1FC00", Offset = "0x1C1BC00", Length = "0x58")]
	public void RemoveNotifyLocalUserInfoChanged(OnUserInfoChangedCallback Callback)
	{
	}

	[Token(Token = "0x600022E")]
	[Address(RVA = "0x1C1FC58", Offset = "0x1C1BC58", Length = "0x14")]
	public UserInfoData GetLocalUserInfo()
	{
		return default;
	}

	[Token(Token = "0x600022F")]
	[Address(RVA = "0x1C1FC6C", Offset = "0x1C1BC6C", Length = "0x138")]
	public void ClearUserInfo()
	{
	}

	[Token(Token = "0x6000230")]
	[Address(RVA = "0x1C1F670", Offset = "0x1C1B670", Length = "0xE4")]
	private void UpdateLocalUserInfo()
	{
	}

	[Token(Token = "0x6000231")]
	[Address(RVA = "0x1C1FF78", Offset = "0x1C1BF78", Length = "0x90")]
	public UserInfoData GetUserInfoById(EpicAccountId UserId)
	{
		return default;
	}

	[Token(Token = "0x6000232")]
	[Address(RVA = "0x1C20008", Offset = "0x1C1C008", Length = "0x90")]
	public UserInfoData GetUserInfoByDisplayName(string DisplayName)
	{
		return default;
	}

	[Token(Token = "0x6000233")]
	[Address(RVA = "0x1C1FDA4", Offset = "0x1C1BDA4", Length = "0x1D4")]
	public void QueryUserInfoById(EpicAccountId UserId, OnUserInfoQueryIdCallback Callback = null)
	{
	}

	[Token(Token = "0x6000234")]
	[Address(RVA = "0x1C20098", Offset = "0x1C1C098", Length = "0x2FC")]
	private void OnQueryUserInfoIdCompleted(ref QueryUserInfoCallbackInfo data)
	{
	}

	[Token(Token = "0x6000235")]
	[Address(RVA = "0x1C20640", Offset = "0x1C1C640", Length = "0x1FC")]
	public void QueryUserInfoByDisplayName(string DisplayName, OnUserInfoQueryDisplayNameCallback Callback = null)
	{
	}

	[Token(Token = "0x6000236")]
	[Address(RVA = "0x1C2083C", Offset = "0x1C1C83C", Length = "0x32C")]
	private void OnQueryUserInfoDisplayNameCompleted(ref QueryUserInfoByDisplayNameCallbackInfo data)
	{
	}

	[Token(Token = "0x6000237")]
	[Address(RVA = "0x1C20394", Offset = "0x1C1C394", Length = "0x2AC")]
	private void AddUserInfo(UserInfoData UserInfo)
	{
	}
}
