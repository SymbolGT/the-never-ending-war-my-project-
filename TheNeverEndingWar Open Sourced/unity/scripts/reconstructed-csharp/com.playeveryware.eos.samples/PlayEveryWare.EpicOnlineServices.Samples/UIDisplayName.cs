using System;
using Epic.OnlineServices;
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
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.AddConnectLoginListener(this);
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		instance2.AddConnectLogoutListener(this);
		EOSManager.EOSSingleton instance3 = EOSManager.Instance;
		instance3.AddAuthLoginListener(this);
		EOSManager.EOSSingleton instance4 = EOSManager.Instance;
		instance4.AddAuthLogoutListener(this);
		Text displayNameText = DisplayNameText;
		// not recovered: Unmanaged memory load: [3CE4448]
		object obj = 0;
		nint num = (nint)displayNameText;
		// not recovered: Indirect call: [v54 @ X9_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		EOSManager.EOSSingleton instance5 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v128 @ X0_v20+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v95 @ X8_v11+8]
		if ((Handle)0 != null)
		{
			OnLogin();
		}
	}

	[Token(Token = "0x6000354")]
	[Address(RVA = "0x1C32DB8", Offset = "0x1C2EDB8", Length = "0x4")]
	private void OnDisable()
	{
		Clear();
	}

	[Token(Token = "0x6000355")]
	[Address(RVA = "0x1C32DBC", Offset = "0x1C2EDBC", Length = "0x138")]
	private void Clear()
	{
		while (true)
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			instance.RemoveConnectLoginListener(this);
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			instance2.RemoveConnectLogoutListener(this);
			EOSManager.EOSSingleton instance3 = EOSManager.Instance;
			instance3.RemoveAuthLoginListener(this);
			EOSManager.EOSSingleton instance4 = EOSManager.Instance;
			instance4.RemoveAuthLogoutListener(this);
			if (userInfoManager != null)
			{
				// not recovered: Unmanaged memory load: [3CE4450]
				object obj = 0;
				// not recovered: Unmanaged memory load: [3CE4458]
				object obj2 = 0;
				EOSUserInfoManager.OnUserInfoChangedCallback callback = new EOSUserInfoManager.OnUserInfoChangedCallback(this, (IntPtr)obj2);
				userInfoManager.RemoveNotifyLocalUserInfoChanged(callback);
			}
			Text displayNameText = DisplayNameText;
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj3 = 0;
			nint num = (nint)displayNameText;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v86 @ X9_v1 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v86 @ X9_v1 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v125 @ X8_v8+98]
			object obj7 = 0;
			object obj8 = obj7;
			// not recovered: Indirect jump: v89 @ X3_v3 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000356")]
	[Address(RVA = "0x1C32EF4", Offset = "0x1C2EEF4", Length = "0xC8")]
	private void OnLocalUserInfoChanged(UserInfoData UserInfo)
	{
		if ((object)UserInfo.UserId__BackingField != null && UserInfo.UserId__BackingField.IsValid())
		{
			Text displayNameText = DisplayNameText;
			string text = UserInfo.DisplayName__BackingField;
			nint num = (nint)displayNameText;
			// not recovered: Unmanaged memory load: [v87 @ X8_v10 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v87 @ X8_v10 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
			object obj2 = 0;
		}
		else
		{
			Text displayNameText2 = DisplayNameText;
			// not recovered: Unmanaged memory load: [3CE4448]
			object obj3 = 0;
			nint num2 = (nint)displayNameText2;
			string text2 = (string)obj3;
			// not recovered: Unmanaged memory load: [v53 @ X9_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v53 @ X9_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
			object obj2 = 0;
		}
		// not recovered: Indirect jump: v77 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000357")]
	[Address(RVA = "0x1C32C54", Offset = "0x1C2EC54", Length = "0x164")]
	private unsafe void OnLogin()
	{
		object obj = this + 40;
		EOSUserInfoManager eOSUserInfoManager = (EOSUserInfoManager)obj;
		bool flag = obj == null;
		object obj2 = !flag;
		if (obj2 == null)
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CE2AC8]
			object obj3 = 0;
			// not recovered: Method not found @207FFB0
			object obj4 = default;
			obj = obj4;
			// not recovered: Method not found @1833880
			eOSUserInfoManager = (EOSUserInfoManager)obj;
		}
		// not recovered: Unmanaged memory load: [3CE4450]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE4458]
		object obj6 = 0;
		EOSUserInfoManager.OnUserInfoChangedCallback callback = new EOSUserInfoManager.OnUserInfoChangedCallback(this, (IntPtr)obj6);
		eOSUserInfoManager.RemoveNotifyLocalUserInfoChanged(callback);
		EOSUserInfoManager.OnUserInfoChangedCallback callback2 = new EOSUserInfoManager.OnUserInfoChangedCallback(this, (IntPtr)obj6);
		userInfoManager.AddNotifyLocalUserInfoChanged(callback2);
		object obj7 = default;
		OnLocalUserInfoChanged((UserInfoData)(&obj7));
	}

	[Token(Token = "0x6000358")]
	[Address(RVA = "0x1C32FBC", Offset = "0x1C2EFBC", Length = "0x4")]
	public void OnAuthLogout(Epic.OnlineServices.Auth.LogoutCallbackInfo logoutCallbackInfo)
	{
		Clear();
	}

	[Token(Token = "0x6000359")]
	[Address(RVA = "0x1C32FC0", Offset = "0x1C2EFC0", Length = "0x4")]
	public void OnAuthLogin(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo)
	{
		OnLogin();
	}

	[Token(Token = "0x600035A")]
	[Address(RVA = "0x1C32FC4", Offset = "0x1C2EFC4", Length = "0x4")]
	public void OnConnectLogout(Epic.OnlineServices.Connect.LogoutCallbackInfo loginCallbackInfo)
	{
		Clear();
	}

	[Token(Token = "0x600035B")]
	[Address(RVA = "0x1C32FC8", Offset = "0x1C2EFC8", Length = "0x4")]
	public void OnConnectLogin(Epic.OnlineServices.Connect.LoginCallbackInfo loginCallbackInfo)
	{
		OnLogin();
	}

	[Token(Token = "0x600035C")]
	[Address(RVA = "0x1C32FCC", Offset = "0x1C2EFCC", Length = "0x8")]
	public UIDisplayName()
	{
	}
}
