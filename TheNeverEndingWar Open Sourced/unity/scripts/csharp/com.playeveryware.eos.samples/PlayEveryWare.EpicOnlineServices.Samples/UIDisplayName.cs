using Cpp2ILInjected;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.UserInfo;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000083")]
public class UIDisplayName : MonoBehaviour, IAuthInterfaceEventListener, IEOSOnAuthLogin, IEOSOnAuthLogout, IConnectInterfaceEventListener, IEOSOnConnectLogin, IEOSOnConnectLogout
{
	[Token(Token = "0x4000246")]
	[FieldOffset(Offset = "0x20")]
	public Text DisplayNameText;

	[Token(Token = "0x4000247")]
	[FieldOffset(Offset = "0x28")]
	private EOSUserInfoManager userInfoManager;

	[Token(Token = "0x4000248")]
	private const string NoUser = "No Local User";

	[Token(Token = "0x6000353")]
	[Address(RVA = "0x1C32B00", Offset = "0x1C2EB00", Length = "0x154")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000354")]
	[Address(RVA = "0x1C32DB8", Offset = "0x1C2EDB8", Length = "0x4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000355")]
	[Address(RVA = "0x1C32DBC", Offset = "0x1C2EDBC", Length = "0x138")]
	private void Clear()
	{
	}

	[Token(Token = "0x6000356")]
	[Address(RVA = "0x1C32EF4", Offset = "0x1C2EEF4", Length = "0xC8")]
	private void OnLocalUserInfoChanged(UserInfoData UserInfo)
	{
	}

	[Token(Token = "0x6000357")]
	[Address(RVA = "0x1C32C54", Offset = "0x1C2EC54", Length = "0x164")]
	private void OnLogin()
	{
	}

	[Token(Token = "0x6000358")]
	[Address(RVA = "0x1C32FBC", Offset = "0x1C2EFBC", Length = "0x4")]
	public void OnAuthLogout(Epic.OnlineServices.Auth.LogoutCallbackInfo logoutCallbackInfo)
	{
	}

	[Token(Token = "0x6000359")]
	[Address(RVA = "0x1C32FC0", Offset = "0x1C2EFC0", Length = "0x4")]
	public void OnAuthLogin(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x600035A")]
	[Address(RVA = "0x1C32FC4", Offset = "0x1C2EFC4", Length = "0x4")]
	public void OnConnectLogout(Epic.OnlineServices.Connect.LogoutCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x600035B")]
	[Address(RVA = "0x1C32FC8", Offset = "0x1C2EFC8", Length = "0x4")]
	public void OnConnectLogin(Epic.OnlineServices.Connect.LoginCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x600035C")]
	[Address(RVA = "0x1C32FCC", Offset = "0x1C2EFCC", Length = "0x8")]
	public UIDisplayName()
	{
	}
}
