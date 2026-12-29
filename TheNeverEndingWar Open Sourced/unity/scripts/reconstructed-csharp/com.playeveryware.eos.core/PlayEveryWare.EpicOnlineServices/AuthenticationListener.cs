using System;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000013")]
public class AuthenticationListener : IAuthInterfaceEventListener, IEOSOnAuthLogin, IEOSOnAuthLogout, IConnectInterfaceEventListener, IEOSOnConnectLogin, IEOSOnConnectLogout, IDisposable
{
	[Token(Token = "0x2000014")]
	public enum LoginChangeKind
	{
		[Token(Token = "0x400001C")]
		Auth,
		[Token(Token = "0x400001D")]
		Connect
	}

	[Token(Token = "0x2000015")]
	public delegate void AuthenticationChangedEventHandler(bool authenticated, LoginChangeKind changeType);

	[CompilerGenerated]
	[Token(Token = "0x4000018")]
	[FieldOffset(Offset = "0x10")]
	private AuthenticationChangedEventHandler m_AuthenticationChanged;

	[Token(Token = "0x4000019")]
	private static readonly Lazy<AuthenticationListener> s_LazyInstance;

	[Token(Token = "0x400001A")]
	[FieldOffset(Offset = "0x18")]
	private bool? _isAuthenticated;

	[Token(Token = "0x17000003")]
	public static AuthenticationListener Instance
	{
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x1BD46FC", Offset = "0x1BD06FC", Length = "0x78")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0F58]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [3CE0F60]
				object obj4 = 0;
				// not recovered: Method not found @2A00CDC
				AuthenticationListener result = default;
				return result;
			}
			return (AuthenticationListener)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x17000004")]
	public unsafe bool IsAuthenticated
	{
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x1BD4C8C", Offset = "0x1BD0C8C", Length = "0x18")]
		get
		{
			bool? flag = (bool?)(object)(this + 24);
			if (flag != (object)0)
			{
				return ((bool?*)flag)->Value;
			}
			return false;
		}
	}

	[Token(Token = "0x14000002")]
	public event AuthenticationChangedEventHandler AuthenticationChanged
	{
		[CompilerGenerated]
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x1BD459C", Offset = "0x1BD059C", Length = "0xB0")]
		add
		{
			// not recovered: Unmanaged memory load: [3CE0F50]
			object obj = 0;
			object obj2 = this + 16;
			Delegate obj3 = (Delegate)obj2;
			Delegate obj6 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Combine(obj3, value);
				if ((object)obj4 != null && obj4 != obj)
				{
					break;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj5 = (((object)obj6 != obj3) ? obj6 : obj3);
				// not recovered: Method not found @1835088
				bool flag = (object)obj5 != obj3;
				obj3 = obj5;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x1BD464C", Offset = "0x1BD064C", Length = "0xB0")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CE0F50]
			object obj = 0;
			object obj2 = this + 16;
			Delegate obj3 = (Delegate)obj2;
			Delegate obj6 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Remove(obj3, value);
				if ((object)obj4 != null && obj4 != obj)
				{
					break;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj5 = (((object)obj6 != obj3) ? obj6 : obj3);
				// not recovered: Method not found @1835088
				bool flag = (object)obj5 != obj3;
				obj3 = obj5;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x1BD4774", Offset = "0x1BD0774", Length = "0x9C")]
	private AuthenticationListener()
	{
		EOSManager.Instance.AddAuthLoginListener(this);
		EOSManager.Instance.AddAuthLogoutListener(this);
		EOSManager.Instance.AddConnectLoginListener(this);
		EOSManager.Instance.AddConnectLogoutListener(this);
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x1BD4CA4", Offset = "0x1BD0CA4", Length = "0x110")]
	private void TriggerAuthenticationChangedEvent(bool attemptedState, Result attemptResult, LoginChangeKind changeType)
	{
		if (attemptResult != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE0FA0]
			object format = 0;
			// not recovered: Method not found @1833988
			object arg = default;
			string message = string.Format((string)format, arg);
			Debug.LogWarning(message);
		}
		else
		{
			bool? flag = attemptedState;
			AuthenticationChangedEventHandler authenticationChangedEventHandler = this.m_AuthenticationChanged;
			_isAuthenticated = (bool?)(object)0;
			if (this.m_AuthenticationChanged != null)
			{
				// not recovered: Indirect call: v72.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
			}
		}
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x1BD4DB4", Offset = "0x1BD0DB4", Length = "0x10")]
	public void OnAuthLogin(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo)
	{
		TriggerAuthenticationChangedEvent(attemptedState: true, loginCallbackInfo.ResultCode__BackingField, LoginChangeKind.Auth);
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x1BD4DC4", Offset = "0x1BD0DC4", Length = "0x10")]
	public void OnAuthLogout(Epic.OnlineServices.Auth.LogoutCallbackInfo logoutCallbackInfo)
	{
		TriggerAuthenticationChangedEvent(attemptedState: false, logoutCallbackInfo.ResultCode__BackingField, LoginChangeKind.Auth);
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x1BD4DD4", Offset = "0x1BD0DD4", Length = "0x10")]
	public void OnConnectLogin(Epic.OnlineServices.Connect.LoginCallbackInfo loginCallbackInfo)
	{
		TriggerAuthenticationChangedEvent(attemptedState: true, loginCallbackInfo.ResultCode__BackingField, LoginChangeKind.Connect);
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x1BD4DE4", Offset = "0x1BD0DE4", Length = "0x10")]
	public void OnConnectLogout(Epic.OnlineServices.Connect.LogoutCallbackInfo logoutCallbackInfo)
	{
		TriggerAuthenticationChangedEvent(attemptedState: false, logoutCallbackInfo.ResultCode__BackingField, LoginChangeKind.Connect);
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x1BD4DF4", Offset = "0x1BD0DF4", Length = "0x90")]
	public void Dispose()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.RemoveAuthLoginListener(this);
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		instance2.RemoveAuthLogoutListener(this);
		EOSManager.EOSSingleton instance3 = EOSManager.Instance;
		instance3.RemoveConnectLoginListener(this);
		EOSManager.EOSSingleton instance4 = EOSManager.Instance;
		instance4.RemoveConnectLogoutListener(this);
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0x1BD5254", Offset = "0x1BD1254", Length = "0x118")]
	static AuthenticationListener()
	{
		// not recovered: Unmanaged memory load: [3CE0FA8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE0FB0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE0FC8]
		object obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [3CE0FC0]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE0FB8]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CE0F58]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v62 @ X0_v3+98]
		object obj8 = 0;
		Func<System.__Canon> func = new Func<System.__Canon>(obj8, (IntPtr)obj3);
		object obj9 = null;
		// not recovered: Method not found @2A004BC
		object obj10 = obj7;
		// not recovered: Unmanaged memory load: [v88 @ X8_v5+98]
		object obj11 = 0;
		obj11 = obj9;
		object obj12 = obj7;
		// not recovered: Method not found @1833880
	}
}
