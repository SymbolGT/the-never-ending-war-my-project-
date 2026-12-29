using System;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Metrics;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000030")]
public class EOSMetricsManager : IEOSSubManager, IAuthInterfaceEventListener, IEOSOnAuthLogin, IEOSOnAuthLogout
{
	[Token(Token = "0x40000E4")]
	[FieldOffset(Offset = "0x10")]
	private bool sessionActive;

	[Token(Token = "0x40000E5")]
	[FieldOffset(Offset = "0x18")]
	private MetricsInterface metricsHandle;

	[Token(Token = "0x6000167")]
	[Address(RVA = "0x1C0C908", Offset = "0x1C08908", Length = "0x84")]
	public EOSMetricsManager()
	{
		sessionActive = false;
		MetricsInterface eOSMetricsInterface = EOSManager.Instance.GetEOSMetricsInterface();
		object obj = this + 24;
		obj = eOSMetricsInterface;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000168")]
	[Address(RVA = "0x1C0C98C", Offset = "0x1C0898C", Length = "0x8")]
	public bool IsSessionActive()
	{
		return sessionActive;
	}

	[Token(Token = "0x6000169")]
	[Address(RVA = "0x1C0C994", Offset = "0x1C08994", Length = "0x2B4")]
	public unsafe void BeginSession(string DisplayName, UserControllerType ControllerType = UserControllerType.Unknown, string ServerIp = null, string SessionId = null)
	{
		if (~(sessionActive ? 1u : 0u) == 0)
		{
			// not recovered: Unmanaged memory load: [3CE30F0]
			object message = 0;
			Debug.LogError(message);
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v159 @ X0_v11+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v161 @ X8_v9+8]
		BeginPlayerSessionOptionsAccountId beginPlayerSessionOptionsAccountId = default;
		beginPlayerSessionOptionsAccountId.Epic = (EpicAccountId)0;
		// not recovered: Method not found @1833880
		Utf8String utf8String = DisplayName;
		BeginPlayerSessionOptions options = default;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 24));
		// not recovered: Method not found @1833880
		Utf8String utf8String2 = ServerIp;
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 40));
		// not recovered: Method not found @1833880
		Utf8String utf8String3 = SessionId;
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 48));
		// not recovered: Method not found @1833880
		if (metricsHandle.BeginPlayerSession(ref options) != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CE30E8]
			object obj7 = 0;
			object obj8 = default;
			string text = ((Enum)(&obj8)).ToString();
			string message2 = (string)obj7 + text;
			bool flag = (byte)(~(sessionActive ? 1u : 0u)) != 0;
			object obj9 = !flag;
			if (obj9 == null)
			{
			}
			Debug.Log(message2);
		}
		else
		{
			bool flag2 = (byte)(~(sessionActive ? 1u : 0u)) != 0;
			object obj10 = !flag2;
			if (obj10 == null)
			{
			}
			// not recovered: Unmanaged memory load: [3CE30E0]
			object message3 = 0;
			Debug.Log(message3);
			sessionActive = true;
		}
	}

	[Token(Token = "0x600016A")]
	[Address(RVA = "0x1C0CC48", Offset = "0x1C08C48", Length = "0x210")]
	public unsafe void EndSession()
	{
		bool flag = (byte)(~(sessionActive ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CE3100]
			object message = 0;
			Debug.LogError(message);
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v126 @ X0_v11+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v128 @ X8_v9+8]
		EndPlayerSessionOptionsAccountId endPlayerSessionOptionsAccountId = default;
		endPlayerSessionOptionsAccountId.Epic = (EpicAccountId)0;
		// not recovered: Method not found @1833880
		EndPlayerSessionOptions options = default;
		if (metricsHandle.EndPlayerSession(ref options) != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CE30F8]
			object obj5 = 0;
			object obj6 = default;
			string text = ((Enum)(&obj6)).ToString();
			string message2 = (string)obj5 + text;
			if (~(sessionActive ? 1u : 0u) == 0)
			{
			}
			Debug.Log(message2);
		}
		else
		{
			if (~(sessionActive ? 1u : 0u) == 0)
			{
			}
			// not recovered: Unmanaged memory load: [3CE3108]
			object message3 = 0;
			Debug.Log(message3);
			sessionActive = false;
		}
	}

	[Token(Token = "0x600016B")]
	[Address(RVA = "0x1C0CE58", Offset = "0x1C08E58", Length = "0x4")]
	public void OnAuthLogin(LoginCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x600016C")]
	[Address(RVA = "0x1C0CE5C", Offset = "0x1C08E5C", Length = "0x10")]
	public void OnAuthLogout(LogoutCallbackInfo logoutCallbackInfo)
	{
		if (~(sessionActive ? 1u : 0u) == 0)
		{
			EndSession();
		}
	}
}
