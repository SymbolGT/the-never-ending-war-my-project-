using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.UserInfo;
using UnityEngine;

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
		UserInfoInterface userInfoInterface;
		if (EOSManager.Instance != null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v108 @ X0_v32+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v79 @ X8_v9+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v79 @ X8_v9+38]
				userInfoInterface = ((PlatformInterface)0).GetUserInfoInterface();
				goto IL_005c;
			}
		}
		userInfoInterface = null;
		goto IL_005c;
		IL_005c:
		// not recovered: Unmanaged memory load: [3CE3A90]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CE3A98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE3AA8]
		object obj6 = 0;
		object obj7 = this + 64;
		obj7 = userInfoInterface;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, UserInfoData> dictionary = new Dictionary<System.__Canon, UserInfoData>();
		object obj8 = this + 72;
		obj8 = dictionary;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, UserInfoData> dictionary2 = new Dictionary<System.__Canon, UserInfoData>();
		object obj9 = this + 80;
		obj9 = dictionary2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj10 = this + 88;
		obj10 = list;
		// not recovered: Method not found @1833880
		UpdateLocalUserInfo();
	}

	[Token(Token = "0x6000228")]
	[Address(RVA = "0x1C1F754", Offset = "0x1C1B754", Length = "0xD0")]
	public void OnConnectLogin(Epic.OnlineServices.Connect.LoginCallbackInfo loginCallbackInfo)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		UserInfoInterface userInfoInterface2;
		if (instance != null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v80 @ X0_v16+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v56 @ X8_v9+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v56 @ X8_v9+38]
				UserInfoInterface userInfoInterface = ((PlatformInterface)0).GetUserInfoInterface();
				userInfoInterface2 = userInfoInterface;
				goto IL_005c;
			}
		}
		userInfoInterface2 = null;
		goto IL_005c;
		IL_005c:
		object obj4 = this + 64;
		obj4 = userInfoInterface2;
		// not recovered: Method not found @1833880
		UpdateLocalUserInfo();
	}

	[Token(Token = "0x6000229")]
	[Address(RVA = "0x1C1F824", Offset = "0x1C1B824", Length = "0xD0")]
	public void OnAuthLogin(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		UserInfoInterface userInfoInterface2;
		if (instance != null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v80 @ X0_v16+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v56 @ X8_v9+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v56 @ X8_v9+38]
				UserInfoInterface userInfoInterface = ((PlatformInterface)0).GetUserInfoInterface();
				userInfoInterface2 = userInfoInterface;
				goto IL_005c;
			}
		}
		userInfoInterface2 = null;
		goto IL_005c;
		IL_005c:
		object obj4 = this + 64;
		obj4 = userInfoInterface2;
		// not recovered: Method not found @1833880
		UpdateLocalUserInfo();
	}

	[Token(Token = "0x600022A")]
	[Address(RVA = "0x1C1F8F4", Offset = "0x1C1B8F4", Length = "0x12C")]
	public unsafe void OnConnectLogout(Epic.OnlineServices.Connect.LogoutCallbackInfo logoutCallbackInfo)
	{
		object obj = this + 16;
		obj = 0;
		_ = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v12 @ X19_v2+48]
		object obj4 = default;
		object obj5 = default;
		NullReferenceException ex = default;
		object obj2;
		NullReferenceException ex2;
		Epic.OnlineServices.Connect.LogoutCallbackInfo logoutCallbackInfo2 = default;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v12 @ X19_v2+48]
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)0).GetEnumerator();
			obj2 = 0;
			List<System.__Canon>.Enumerator enumerator2 = default;
			while (enumerator2.MoveNext())
			{
				object obj3 = 0;
			}
			// not recovered: Method not found @277284C
			obj4 = 0;
			obj5 = 0;
			ex = (NullReferenceException)(&enumerator2);
			logoutCallbackInfo2 = (Epic.OnlineServices.Connect.LogoutCallbackInfo)0;
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_00d0;
		}
		ex2 = new NullReferenceException();
		obj2 = 0;
		goto IL_0110;
		IL_00d0:
		bool flag = obj4 == null;
		object obj6 = !flag;
		if (obj6 == null)
		{
			return;
		}
		goto IL_0110;
		IL_0246:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0110:
		// not recovered: Method not found @186C100
		object obj7;
		OutOfMemoryException ex3;
		if (logoutCallbackInfo2 == (Epic.OnlineServices.Connect.LogoutCallbackInfo)(object)2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj4 = 1;
			obj7 = obj5;
		}
		else
		{
			bool flag2 = logoutCallbackInfo2 != (Epic.OnlineServices.Connect.LogoutCallbackInfo)(object)1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag2)
			{
				goto IL_0246;
			}
			// not recovered: Method not found @3AE3D70
			object obj8 = default;
			obj7 = obj8;
			// not recovered: Method not found @3AE3D80
			obj5 = obj8;
		}
		// not recovered: Method not found @277284C
		bool flag3 = obj7 == null;
		logoutCallbackInfo2 = (Epic.OnlineServices.Connect.LogoutCallbackInfo)0;
		ex2 = ex;
		if (flag3)
		{
			goto IL_00d0;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		logoutCallbackInfo2 = (Epic.OnlineServices.Connect.LogoutCallbackInfo)0;
		ex3 = ex5;
		goto IL_0246;
	}

	[Token(Token = "0x600022B")]
	[Address(RVA = "0x1C1FA20", Offset = "0x1C1BA20", Length = "0x12C")]
	public unsafe void OnAuthLogout(Epic.OnlineServices.Auth.LogoutCallbackInfo logoutCallbackInfo)
	{
		object obj = this + 16;
		obj = 0;
		_ = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v12 @ X19_v2+48]
		object obj4 = default;
		object obj5 = default;
		NullReferenceException ex = default;
		object obj2;
		NullReferenceException ex2;
		Epic.OnlineServices.Auth.LogoutCallbackInfo logoutCallbackInfo2 = default;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v12 @ X19_v2+48]
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)0).GetEnumerator();
			obj2 = 0;
			List<System.__Canon>.Enumerator enumerator2 = default;
			while (enumerator2.MoveNext())
			{
				object obj3 = 0;
			}
			// not recovered: Method not found @277284C
			obj4 = 0;
			obj5 = 0;
			ex = (NullReferenceException)(&enumerator2);
			logoutCallbackInfo2 = (Epic.OnlineServices.Auth.LogoutCallbackInfo)0;
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_00d0;
		}
		ex2 = new NullReferenceException();
		obj2 = 0;
		goto IL_0110;
		IL_00d0:
		bool flag = obj4 == null;
		object obj6 = !flag;
		if (obj6 == null)
		{
			return;
		}
		goto IL_0110;
		IL_0246:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0110:
		// not recovered: Method not found @186C100
		object obj7;
		OutOfMemoryException ex3;
		if (logoutCallbackInfo2 == (Epic.OnlineServices.Auth.LogoutCallbackInfo)(object)2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj4 = 1;
			obj7 = obj5;
		}
		else
		{
			bool flag2 = logoutCallbackInfo2 != (Epic.OnlineServices.Auth.LogoutCallbackInfo)(object)1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag2)
			{
				goto IL_0246;
			}
			// not recovered: Method not found @3AE3D70
			object obj8 = default;
			obj7 = obj8;
			// not recovered: Method not found @3AE3D80
			obj5 = obj8;
		}
		// not recovered: Method not found @277284C
		bool flag3 = obj7 == null;
		logoutCallbackInfo2 = (Epic.OnlineServices.Auth.LogoutCallbackInfo)0;
		ex2 = ex;
		if (flag3)
		{
			goto IL_00d0;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		logoutCallbackInfo2 = (Epic.OnlineServices.Auth.LogoutCallbackInfo)0;
		ex3 = ex5;
		goto IL_0246;
	}

	[Token(Token = "0x600022C")]
	[Address(RVA = "0x1C1FB4C", Offset = "0x1C1BB4C", Length = "0xB4")]
	public void AddNotifyLocalUserInfoChanged(OnUserInfoChangedCallback Callback)
	{
		List<System.__Canon> localUserInfoChangedCallbacks = (List<System.__Canon>)(object)LocalUserInfoChangedCallbacks;
		if (LocalUserInfoChangedCallbacks != null)
		{
			System.__Canon[] items = localUserInfoChangedCallbacks._items;
			int version = localUserInfoChangedCallbacks._version + 1;
			localUserInfoChangedCallbacks._version = version;
			if (localUserInfoChangedCallbacks._items != null)
			{
				bool flag = localUserInfoChangedCallbacks._size < items.Length;
				object obj = !flag;
				if (obj == null)
				{
					int size = localUserInfoChangedCallbacks._size + 1;
					localUserInfoChangedCallbacks._size = size;
					bool flag2 = localUserInfoChangedCallbacks._size < items.Length;
					object obj2 = !flag2;
					if (obj2 == null)
					{
						object obj3 = localUserInfoChangedCallbacks._items + localUserInfoChangedCallbacks._size;
						object obj4 = obj3 + 32;
						obj4 = Callback;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_0129;
				}
				((List<System.__Canon>)(object)LocalUserInfoChangedCallbacks).AddWithResize((System.__Canon)(object)Callback);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0129;
		IL_0129:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600022D")]
	[Address(RVA = "0x1C1FC00", Offset = "0x1C1BC00", Length = "0x58")]
	public void RemoveNotifyLocalUserInfoChanged(OnUserInfoChangedCallback Callback)
	{
		bool flag = ((List<System.__Canon>)(object)LocalUserInfoChangedCallbacks).Remove((System.__Canon)(object)Callback);
	}

	[Token(Token = "0x600022E")]
	[Address(RVA = "0x1C1FC58", Offset = "0x1C1BC58", Length = "0x14")]
	public unsafe UserInfoData GetLocalUserInfo()
	{
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.EOSUserInfoManager)+30]
		UserInfoData userInfoData = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UserInfoData*)(nint)userInfoData)->Nickname__BackingField, (Utf8String)0);
		System.Runtime.CompilerServices.Unsafe.Write(&((UserInfoData*)(nint)userInfoData)->UserId__BackingField, (EpicAccountId)LocalUserInfo);
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.EOSUserInfoManager)+20]
		System.Runtime.CompilerServices.Unsafe.Write(&((UserInfoData*)(nint)userInfoData)->DisplayName__BackingField, (Utf8String)0);
		return (UserInfoData)this;
	}

	[Token(Token = "0x600022F")]
	[Address(RVA = "0x1C1FC6C", Offset = "0x1C1BC6C", Length = "0x138")]
	public unsafe void ClearUserInfo()
	{
		// not recovered: Method not found @26BF84C
		// not recovered: Method not found @26BF84C
		object obj = this + 16;
		if (((EpicAccountId)obj).IsValid())
		{
			object obj2 = default;
			((Dictionary<System.__Canon, UserInfoData>)(object)UserInfoIdMapping).Add((System.__Canon)LocalUserInfo, (UserInfoData)(&obj2));
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.EOSUserInfoManager)+20]
			string value = (Utf8String)0;
			bool flag = string.IsNullOrEmpty(value);
			bool flag2 = !flag;
			object obj3 = !flag2;
			if (obj3 == null)
			{
				// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.EOSUserInfoManager)+20]
				string key = (Utf8String)0;
				((Dictionary<System.__Canon, UserInfoData>)(object)UserInfoDisplayNameMapping).Add((System.__Canon)(object)key, (UserInfoData)(&obj2));
			}
		}
	}

	[Token(Token = "0x6000230")]
	[Address(RVA = "0x1C1F670", Offset = "0x1C1B670", Length = "0xE4")]
	private void UpdateLocalUserInfo()
	{
		bool flag = UserInfoHandle == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v50 @ X0_v12+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v56 @ X8_v10+8]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v56 @ X8_v10+8]
			if (((EpicAccountId)0).IsValid())
			{
				// not recovered: Unmanaged memory load: [v56 @ X8_v10+8]
				QueryUserInfoById((EpicAccountId)0);
			}
		}
	}

	[Token(Token = "0x6000231")]
	[Address(RVA = "0x1C1FF78", Offset = "0x1C1BF78", Length = "0x90")]
	public unsafe UserInfoData GetUserInfoById(EpicAccountId UserId)
	{
		if (UserInfoIdMapping != null)
		{
			UserInfoData result = (UserInfoData)((Dictionary<System.__Canon, UserInfoData>)(object)UserInfoIdMapping).TryGetValue((System.__Canon)(object)UserId, out UserInfoData value);
			UserInfoData userInfoData = default;
			System.Runtime.CompilerServices.Unsafe.Write(&((UserInfoData*)(nint)userInfoData)->Nickname__BackingField, null);
			System.Runtime.CompilerServices.Unsafe.Write(&((UserInfoData*)(nint)userInfoData)->UserId__BackingField, (EpicAccountId)value);
			System.Runtime.CompilerServices.Unsafe.Write(&((UserInfoData*)(nint)userInfoData)->DisplayName__BackingField, null);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (UserInfoData)ex;
	}

	[Token(Token = "0x6000232")]
	[Address(RVA = "0x1C20008", Offset = "0x1C1C008", Length = "0x90")]
	public unsafe UserInfoData GetUserInfoByDisplayName(string DisplayName)
	{
		if (UserInfoDisplayNameMapping != null)
		{
			UserInfoData result = (UserInfoData)((Dictionary<System.__Canon, UserInfoData>)(object)UserInfoDisplayNameMapping).TryGetValue((System.__Canon)(object)DisplayName, out UserInfoData value);
			UserInfoData userInfoData = default;
			System.Runtime.CompilerServices.Unsafe.Write(&((UserInfoData*)(nint)userInfoData)->Nickname__BackingField, null);
			System.Runtime.CompilerServices.Unsafe.Write(&((UserInfoData*)(nint)userInfoData)->UserId__BackingField, (EpicAccountId)value);
			System.Runtime.CompilerServices.Unsafe.Write(&((UserInfoData*)(nint)userInfoData)->DisplayName__BackingField, null);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (UserInfoData)ex;
	}

	[Token(Token = "0x6000233")]
	[Address(RVA = "0x1C1FDA4", Offset = "0x1C1BDA4", Length = "0x1D4")]
	public unsafe void QueryUserInfoById(EpicAccountId UserId, OnUserInfoQueryIdCallback Callback = null)
	{
		if ((object)UserId != null && UserId.IsValid())
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v181 @ X0_v19+98]
			object obj3 = 0;
			// not recovered: Method not found @1833880
			object obj5 = default;
			object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 8));
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE2600]
			object obj6 = 0;
			object obj7 = default;
			OnQueryUserInfoCallback onQueryUserInfoCallback = new OnQueryUserInfoCallback(this, (IntPtr)obj7);
			// not recovered: Unmanaged memory load: [3CE3AD0]
			obj7 = 0;
			onQueryUserInfoCallback._002Ector(this, (IntPtr)obj7);
			QueryUserInfoOptions options = default;
			UserInfoHandle.QueryUserInfo(ref options, Callback, onQueryUserInfoCallback);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3AD8]
			object message = 0;
			Debug.LogError(message);
			if (Callback != null)
			{
				IntPtr method_code = ((Delegate)Callback).method_code;
				IntPtr method = ((Delegate)Callback).method;
				IntPtr invoke_impl = ((Delegate)Callback).invoke_impl;
				// not recovered: Indirect jump: v88 @ X4_v2 (System.IntPtr) (should have been resolved before IL gen)
			}
		}
	}

	[Token(Token = "0x6000234")]
	[Address(RVA = "0x1C20098", Offset = "0x1C1C098", Length = "0x2FC")]
	private unsafe void OnQueryUserInfoIdCompleted(ref QueryUserInfoCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		object obj3;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE3AF0]
			object obj2 = 0;
			obj3 = ((obj != obj2) ? null : data.ClientData__BackingField);
		}
		else
		{
			obj3 = null;
		}
		object obj6;
		CopyUserInfoOptions copyUserInfoOptions2 = default;
		IndexOutOfRangeException ex = default;
		object obj8;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			CopyUserInfoOptions copyUserInfoOptions = (CopyUserInfoOptions)0;
			obj6 = (object)(&copyUserInfoOptions2);
			if (flag)
			{
				goto IL_052c;
			}
			object obj7 = default;
			bool flag2 = obj7 == null;
			obj6 = (object)(&copyUserInfoOptions2);
			if (!flag2)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v327 @ X8_v39 (Il2CppClass<System.Object[]>)+40]
				obj6 = 0;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				copyUserInfoOptions = (CopyUserInfoOptions)0;
				// not recovered: Unmanaged memory load: [v327 @ X8_v39 (Il2CppClass<System.Object[]>)+40]
				obj8 = 0;
				if (flag3)
				{
					goto IL_0550;
				}
			}
			bool flag4 = array.Length == 0;
			copyUserInfoOptions = (CopyUserInfoOptions)0;
			if (flag4)
			{
				goto IL_053a;
			}
			object obj9 = array + 32;
			obj9 = obj7;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE3B08]
			object format = 0;
			Debug.LogErrorFormat((string)format, array);
			if (obj3 == null)
			{
				return;
			}
			Result result = data.ResultCode__BackingField;
			object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref data, 24));
			CopyUserInfoOptions copyUserInfoOptions3 = (CopyUserInfoOptions)0;
			object obj11 = obj10;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3B00]
			object message = 0;
			Debug.Log(message);
			// not recovered: Method not found @1833880
			object obj13 = default;
			object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj13, 8));
			object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref data, 24));
			obj6 = obj11;
			// not recovered: Method not found @1833880
			bool flag5 = (object)UserInfoHandle == null;
			CopyUserInfoOptions copyUserInfoOptions = (CopyUserInfoOptions)data.LocalUserId__BackingField;
			if (flag5)
			{
				goto IL_052c;
			}
			CopyUserInfoOptions options = default;
			Result result2 = UserInfoHandle.CopyUserInfo(ref options, out var outUserInfo);
			if (result2 != Result.Success)
			{
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj14 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj15 = 0;
				// not recovered: Method not found @1833988
				object[] array2 = default;
				bool flag6 = array2 == null;
				object obj16 = 0;
				copyUserInfoOptions = (CopyUserInfoOptions)data.LocalUserId__BackingField;
				nint num2 = (nint)(&outUserInfo);
				obj6 = (object)(&copyUserInfoOptions2);
				if (flag6)
				{
					goto IL_052c;
				}
				object obj17 = default;
				bool flag7 = obj17 == null;
				obj6 = (object)(&copyUserInfoOptions2);
				if (!flag7)
				{
					nint num3 = (nint)array2;
					// not recovered: Unmanaged memory load: [v369 @ X8_v27 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					// not recovered: Method not found @1833984
					bool flag8 = ex == null;
					obj16 = 0;
					copyUserInfoOptions = (CopyUserInfoOptions)data.LocalUserId__BackingField;
					num2 = (nint)(&outUserInfo);
					// not recovered: Unmanaged memory load: [v369 @ X8_v27 (Il2CppClass<System.Object[]>)+40]
					obj8 = 0;
					if (flag8)
					{
						goto IL_0550;
					}
				}
				bool flag9 = array2.Length == 0;
				obj16 = 0;
				copyUserInfoOptions = (CopyUserInfoOptions)data.LocalUserId__BackingField;
				num2 = (nint)(&outUserInfo);
				if (flag9)
				{
					goto IL_053a;
				}
				object obj18 = array2 + 32;
				obj18 = obj17;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE3AF8]
				object format2 = 0;
				Debug.LogErrorFormat((string)format2, array2);
				bool flag10 = obj3 == null;
				object obj19 = !flag10;
				CopyUserInfoOptions copyUserInfoOptions3 = (CopyUserInfoOptions)data.LocalUserId__BackingField;
				Result result = result2;
				if (obj19 == null)
				{
					return;
				}
			}
			else
			{
				bool flag11 = (UserInfoData)outUserInfo == (UserInfoData)(object)0;
				CopyUserInfoOptions copyUserInfoOptions3 = (CopyUserInfoOptions)data.LocalUserId__BackingField;
				if (!flag11)
				{
					UserInfoData value = outUserInfo.Value;
					object obj20 = default;
					AddUserInfo((UserInfoData)(&obj20));
					copyUserInfoOptions3 = copyUserInfoOptions2;
				}
				if (obj3 == null)
				{
					return;
				}
				Result result = data.ResultCode__BackingField;
			}
		}
		// not recovered: Indirect call: [v120 @ X22_v3 (System.Object)+18] (should have been resolved before IL gen)
		return;
		IL_052c:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_053a;
		IL_0550:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_053a:
		ex = new IndexOutOfRangeException();
		obj8 = obj6;
		goto IL_0550;
	}

	[Token(Token = "0x6000235")]
	[Address(RVA = "0x1C20640", Offset = "0x1C1C640", Length = "0x1FC")]
	public unsafe void QueryUserInfoByDisplayName(string DisplayName, OnUserInfoQueryDisplayNameCallback Callback = null)
	{
		if (string.IsNullOrEmpty(DisplayName))
		{
			// not recovered: Unmanaged memory load: [3CE3B28]
			object message = 0;
			Debug.LogError(message);
			if (Callback == null)
			{
				return;
			}
			IntPtr method_code = ((Delegate)Callback).method_code;
			IntPtr method = ((Delegate)Callback).method;
			IntPtr invoke_impl = ((Delegate)Callback).invoke_impl;
			// not recovered: Indirect jump: v88 @ X4_v3 (System.IntPtr) (should have been resolved before IL gen)
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v180 @ X0_v13+98]
		object obj3 = 0;
		// not recovered: Method not found @1833880
		Utf8String utf8String = DisplayName;
		object obj5 = default;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 8));
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE26C0]
		object obj6 = 0;
		object obj7 = default;
		OnQueryUserInfoByDisplayNameCallback completionDelegate = new OnQueryUserInfoByDisplayNameCallback(this, (IntPtr)obj7);
		// not recovered: Unmanaged memory load: [3CE3B20]
		obj7 = 0;
		QueryUserInfoByDisplayNameOptions options = default;
		UserInfoHandle.QueryUserInfoByDisplayName(ref options, Callback, completionDelegate);
	}

	[Token(Token = "0x6000236")]
	[Address(RVA = "0x1C2083C", Offset = "0x1C1C83C", Length = "0x32C")]
	private unsafe void OnQueryUserInfoDisplayNameCompleted(ref QueryUserInfoByDisplayNameCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		object obj3;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE3B30]
			object obj2 = 0;
			obj3 = ((obj != obj2) ? null : data.ClientData__BackingField);
		}
		else
		{
			obj3 = null;
		}
		string str = data.DisplayName__BackingField;
		string text = string.Copy(str);
		EpicAccountId epicAccountId;
		CopyUserInfoOptions copyUserInfoOptions2 = default;
		IndexOutOfRangeException ex = default;
		EpicAccountId epicAccountId2;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			CopyUserInfoOptions copyUserInfoOptions = (CopyUserInfoOptions)0;
			epicAccountId = (EpicAccountId)(&copyUserInfoOptions2);
			if (!flag)
			{
				object obj6 = default;
				bool flag2 = obj6 == null;
				epicAccountId = (EpicAccountId)(&copyUserInfoOptions2);
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v347 @ X8_v41 (Il2CppClass<System.Object[]>)+40]
					epicAccountId = (EpicAccountId)0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					copyUserInfoOptions = (CopyUserInfoOptions)0;
					// not recovered: Unmanaged memory load: [v347 @ X8_v41 (Il2CppClass<System.Object[]>)+40]
					epicAccountId2 = (EpicAccountId)0;
					if (flag3)
					{
						goto IL_0551;
					}
				}
				bool flag4 = array.Length == 0;
				copyUserInfoOptions = (CopyUserInfoOptions)0;
				if (!flag4)
				{
					object obj7 = array + 32;
					obj7 = obj6;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE3B40]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					CopyUserInfoOptions copyUserInfoOptions3 = (CopyUserInfoOptions)0;
					goto IL_022b;
				}
				goto IL_053b;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3B38]
			object message = 0;
			Debug.Log(message);
			// not recovered: Method not found @1833880
			epicAccountId = data.TargetUserId__BackingField;
			object obj9 = default;
			object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 8));
			// not recovered: Method not found @1833880
			bool flag5 = (object)UserInfoHandle == null;
			CopyUserInfoOptions copyUserInfoOptions = (CopyUserInfoOptions)data.LocalUserId__BackingField;
			if (!flag5)
			{
				CopyUserInfoOptions options = default;
				Result result = UserInfoHandle.CopyUserInfo(ref options, out var outUserInfo);
				if (result == Result.Success)
				{
					bool flag6 = (UserInfoData)outUserInfo == (UserInfoData)(object)0;
					CopyUserInfoOptions copyUserInfoOptions3 = (CopyUserInfoOptions)data.LocalUserId__BackingField;
					if (!flag6)
					{
						UserInfoData value = outUserInfo.Value;
						object obj10 = default;
						AddUserInfo((UserInfoData)(&obj10));
						copyUserInfoOptions3 = copyUserInfoOptions2;
					}
					goto IL_022b;
				}
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj11 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj12 = 0;
				// not recovered: Method not found @1833988
				object[] array2 = default;
				bool flag7 = array2 == null;
				object obj13 = 0;
				copyUserInfoOptions = (CopyUserInfoOptions)data.LocalUserId__BackingField;
				nint num2 = (nint)(&outUserInfo);
				epicAccountId = (EpicAccountId)(&copyUserInfoOptions2);
				if (!flag7)
				{
					object obj14 = default;
					bool flag8 = obj14 == null;
					epicAccountId = (EpicAccountId)(&copyUserInfoOptions2);
					if (!flag8)
					{
						nint num3 = (nint)array2;
						// not recovered: Unmanaged memory load: [v388 @ X8_v28 (Il2CppClass<System.Object[]>)+40]
						epicAccountId = (EpicAccountId)0;
						// not recovered: Method not found @1833984
						bool flag9 = ex == null;
						obj13 = 0;
						copyUserInfoOptions = (CopyUserInfoOptions)data.LocalUserId__BackingField;
						num2 = (nint)(&outUserInfo);
						// not recovered: Unmanaged memory load: [v388 @ X8_v28 (Il2CppClass<System.Object[]>)+40]
						epicAccountId2 = (EpicAccountId)0;
						if (flag9)
						{
							goto IL_0551;
						}
					}
					bool flag10 = array2.Length == 0;
					obj13 = 0;
					copyUserInfoOptions = (CopyUserInfoOptions)data.LocalUserId__BackingField;
					num2 = (nint)(&outUserInfo);
					if (!flag10)
					{
						object obj15 = array2 + 32;
						obj15 = obj14;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE3B48]
						object format2 = 0;
						Debug.LogErrorFormat((string)format2, array2);
						bool flag11 = obj3 == null;
						CopyUserInfoOptions copyUserInfoOptions3 = (CopyUserInfoOptions)data.LocalUserId__BackingField;
						Result result2 = result;
						if (!flag11)
						{
							goto IL_04cb;
						}
						return;
					}
					goto IL_053b;
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_053b;
		IL_022b:
		if (obj3 != null)
		{
			Result result2 = data.ResultCode__BackingField;
			goto IL_04cb;
		}
		return;
		IL_0551:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_053b:
		ex = new IndexOutOfRangeException();
		epicAccountId2 = epicAccountId;
		goto IL_0551;
		IL_04cb:
		// not recovered: Indirect call: [v125 @ X23_v3 (System.Object)+18] (should have been resolved before IL gen)
	}

	[Token(Token = "0x6000237")]
	[Address(RVA = "0x1C20394", Offset = "0x1C1C394", Length = "0x2AC")]
	private unsafe void AddUserInfo(UserInfoData UserInfo)
	{
		bool flag = UserInfoIdMapping == null;
		UserInfoData userInfoData = UserInfo;
		IntPtr intPtr = default;
		UserInfoData userInfoData2 = (UserInfoData)(nint)intPtr;
		object obj10 = default;
		object obj11 = default;
		UserInfoData userInfoData3 = default;
		NullReferenceException ex;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CE3B10]
			object obj = 0;
			EpicAccountId epicAccountId = UserInfo.UserId__BackingField;
			Utf8String utf8String = UserInfo.DisplayName__BackingField;
			Utf8String utf8String2 = UserInfo.Nickname__BackingField;
			object obj2 = obj;
			EpicAccountId epicAccountId2 = default;
			((Dictionary<System.__Canon, UserInfoData>)(object)UserInfoIdMapping)[(System.__Canon)(object)UserInfo.UserId__BackingField] = (UserInfoData)(&epicAccountId2);
			string value = UserInfo.DisplayName__BackingField;
			bool flag2 = string.IsNullOrEmpty(value);
			bool flag3 = !flag2;
			object obj3 = !flag3;
			epicAccountId2 = UserInfo.UserId__BackingField;
			userInfoData = (UserInfoData)0;
			userInfoData2 = (UserInfoData)(&epicAccountId2);
			if (obj3 == null)
			{
				string text = UserInfo.DisplayName__BackingField;
				bool flag4 = UserInfoDisplayNameMapping == null;
				epicAccountId2 = UserInfo.UserId__BackingField;
				userInfoData = (UserInfoData)0;
				userInfoData2 = (UserInfoData)(&epicAccountId2);
				if (flag4)
				{
					goto IL_032e;
				}
				epicAccountId = UserInfo.UserId__BackingField;
				utf8String = UserInfo.DisplayName__BackingField;
				// not recovered: Unmanaged memory load: [3CE3B18]
				object obj4 = 0;
				utf8String2 = UserInfo.Nickname__BackingField;
				obj2 = obj4;
				((Dictionary<System.__Canon, UserInfoData>)(object)UserInfoDisplayNameMapping)[(System.__Canon)(object)text] = (UserInfoData)(&epicAccountId2);
				epicAccountId2 = UserInfo.UserId__BackingField;
				userInfoData = (UserInfoData)text;
				userInfoData2 = (UserInfoData)(&epicAccountId2);
			}
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v390 @ X0_v37+98]
				object obj7 = 0;
				EpicAccountId epicAccountId3 = UserInfo.UserId__BackingField;
				// not recovered: Unmanaged memory load: [v101 @ X8_v21+8]
				if (!(epicAccountId3 == (Handle)0))
				{
					return;
				}
				utf8String = UserInfo.DisplayName__BackingField;
				epicAccountId = (EpicAccountId)UserInfo.Nickname__BackingField;
				object obj8 = this + 16;
				utf8String2 = (Utf8String)UserInfo.UserId__BackingField;
				_ = UserInfo.DisplayName__BackingField;
				_ = UserInfo.Nickname__BackingField;
				LocalUserInfo = (UserInfoData)UserInfo.UserId__BackingField;
				// not recovered: Method not found @1833880
				bool flag5 = LocalUserInfoChangedCallbacks == null;
				userInfoData = (UserInfoData)0;
				userInfoData2 = (UserInfoData)0;
				if (!flag5)
				{
					List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)LocalUserInfoChangedCallbacks).GetEnumerator();
					userInfoData2 = (UserInfoData)0;
					List<System.__Canon>.Enumerator enumerator2 = default;
					while (enumerator2.MoveNext())
					{
						object obj9 = 0;
					}
					// not recovered: Method not found @277284C
					obj10 = 0;
					obj11 = 0;
					userInfoData3 = (UserInfoData)(&enumerator2);
					userInfoData = (UserInfoData)0;
					ex = (NullReferenceException)(&enumerator2);
					goto IL_02fd;
				}
			}
		}
		goto IL_032e;
		IL_033c:
		// not recovered: Method not found @186C100
		object obj12;
		OutOfMemoryException ex2;
		if (userInfoData == (UserInfoData)(object)2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj10 = 1;
			obj12 = obj11;
		}
		else
		{
			bool flag6 = userInfoData != (UserInfoData)(object)1;
			OutOfMemoryException ex3 = default;
			ex2 = ex3;
			if (flag6)
			{
				goto IL_04c7;
			}
			// not recovered: Method not found @3AE3D70
			object obj13 = default;
			obj12 = obj13;
			// not recovered: Method not found @3AE3D80
			obj11 = obj13;
		}
		// not recovered: Method not found @277284C
		bool flag7 = obj12 == null;
		userInfoData3 = userInfoData3;
		userInfoData = (UserInfoData)0;
		ex = (NullReferenceException)userInfoData3;
		if (flag7)
		{
			goto IL_02fd;
		}
		OutOfMemoryException ex4 = new OutOfMemoryException();
		userInfoData = (UserInfoData)0;
		ex2 = ex4;
		goto IL_04c7;
		IL_032e:
		ex = new NullReferenceException();
		goto IL_033c;
		IL_02fd:
		bool flag8 = obj10 == null;
		object obj14 = !flag8;
		NullReferenceException ex5 = (NullReferenceException)userInfoData3;
		if (obj14 == null)
		{
			return;
		}
		goto IL_033c;
		IL_04c7:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}
}
