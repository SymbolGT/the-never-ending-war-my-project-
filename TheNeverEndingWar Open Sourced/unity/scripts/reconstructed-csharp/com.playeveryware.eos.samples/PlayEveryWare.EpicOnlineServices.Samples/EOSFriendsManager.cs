using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Friends;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.UI;
using Epic.OnlineServices.UserInfo;
using Unity.IL2CPP.Metadata;
using UnityEngine;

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
		// not recovered: Unmanaged memory load: [3CE24D8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE24E8]
		object obj2 = 0;
		Dictionary<System.__Canon, ulong> dictionary = new Dictionary<System.__Canon, ulong>();
		object obj3 = this + 136;
		obj3 = dictionary;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, ulong> dictionary2 = new Dictionary<System.__Canon, ulong>();
		object obj4 = this + 144;
		obj4 = dictionary2;
		// not recovered: Method not found @1833880
		base._002Ector();
		Dictionary<System.__Canon, System.__Canon> dictionary3 = new Dictionary<System.__Canon, System.__Canon>();
		object obj5 = this + 16;
		obj5 = dictionary3;
		// not recovered: Method not found @1833880
		CachedFriendsDirty = true;
		Dictionary<System.__Canon, System.__Canon> dictionary4 = new Dictionary<System.__Canon, System.__Canon>();
		object obj6 = this + 32;
		obj6 = dictionary4;
		// not recovered: Method not found @1833880
		_ = 1;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v156 @ X0_v30+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v136 @ X8_v8+38]
		FriendsInterface friendsInterface = ((PlatformInterface)0).GetFriendsInterface();
		object obj10 = this + 104;
		obj10 = friendsInterface;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		object obj11 = obj7;
		// not recovered: Unmanaged memory load: [v200 @ X0_v40+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v137 @ X8_v12+38]
		UserInfoInterface userInfoInterface = ((PlatformInterface)0).GetUserInfoInterface();
		object obj13 = this + 112;
		obj13 = userInfoInterface;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance3 = EOSManager.Instance;
		object obj14 = obj7;
		// not recovered: Unmanaged memory load: [v222 @ X0_v50+98]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v138 @ X8_v16+38]
		PresenceInterface presenceInterface = ((PlatformInterface)0).GetPresenceInterface();
		object obj16 = this + 120;
		obj16 = presenceInterface;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance4 = EOSManager.Instance;
		object obj17 = obj7;
		// not recovered: Unmanaged memory load: [v244 @ X0_v60+98]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v139 @ X8_v20+38]
		ConnectInterface connectInterface = ((PlatformInterface)0).GetConnectInterface();
		object obj19 = this + 128;
		obj19 = connectInterface;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600008E")]
	[Address(RVA = "0x1BF6FA8", Offset = "0x1BF2FA8", Length = "0x2C")]
	public unsafe bool GetCachedFriends(out Dictionary<EpicAccountId, FriendData> Friends)
	{
		ref Dictionary<EpicAccountId, FriendData> reference = ref *(Dictionary<EpicAccountId, FriendData>*)CachedFriends;
		// not recovered: Method not found @1833880
		CachedFriendsDirty = false;
		return CachedFriendsDirty;
	}

	[Token(Token = "0x600008F")]
	[Address(RVA = "0x1BF6FD4", Offset = "0x1BF2FD4", Length = "0x1A0")]
	public unsafe EpicAccountId GetAccountMapping(ProductUserId targetUserId)
	{
		bool flag = CachedFriends == null;
		ProductUserId productUserId = targetUserId;
		EOSFriendsManager eOSFriendsManager = this;
		EpicAccountId epicAccountId;
		object obj2;
		object obj3 = default;
		EpicAccountId epicAccountId2 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CE24F8]
			object obj = 0;
			productUserId = (ProductUserId)obj;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)CachedFriends).Values;
			bool flag2 = values == null;
			eOSFriendsManager = this;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CE2500]
				eOSFriendsManager = (EOSFriendsManager)0;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = values.GetEnumerator();
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = default;
				if (!enumerator2.MoveNext())
				{
					epicAccountId = null;
					obj2 = 5;
					// not recovered: Method not found @27B0764
					obj3 = 0;
					epicAccountId2 = null;
					ex = (NullReferenceException)(&enumerator2);
					productUserId = null;
					ex2 = (NullReferenceException)(&enumerator2);
					goto IL_00ef;
				}
				object obj4 = 0;
				NullReferenceException ex3 = new NullReferenceException();
				obj3 = 0;
				epicAccountId2 = null;
				ex = (NullReferenceException)(&enumerator2);
				productUserId = null;
			}
		}
		ex2 = new NullReferenceException();
		goto IL_01af;
		IL_01af:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex4;
		if ((nint)productUserId == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = 1;
			epicAccountId = epicAccountId2;
		}
		else
		{
			bool flag3 = (nint)productUserId != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag3)
			{
				goto IL_0358;
			}
			// not recovered: Method not found @3AE3D70
			object obj5 = default;
			epicAccountId = (EpicAccountId)obj5;
			// not recovered: Method not found @3AE3D80
			epicAccountId2 = (EpicAccountId)obj5;
		}
		// not recovered: Method not found @27B0764
		bool flag4 = (object)epicAccountId == null;
		object obj6 = !flag4;
		if (obj6 == null)
		{
			productUserId = null;
			ex2 = ex;
			obj2 = 0;
			goto IL_00ef;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		productUserId = null;
		ex4 = ex6;
		goto IL_0358;
		IL_0358:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		EpicAccountId result = default;
		return result;
		IL_0173:
		return epicAccountId;
		IL_00ef:
		bool flag5 = obj3 == null;
		object obj7 = !flag5;
		if (obj7 == null)
		{
			if ((nint)obj2 != 5)
			{
				bool flag6 = obj2 == null;
				object obj8 = !flag6;
				if (obj8 != null)
				{
					goto IL_0173;
				}
			}
			EpicAccountId epicAccountId3 = new EpicAccountId();
			epicAccountId = epicAccountId3;
			goto IL_0173;
		}
		goto IL_01af;
	}

	[Token(Token = "0x6000090")]
	[Address(RVA = "0x1BF7174", Offset = "0x1BF3174", Length = "0x94")]
	public string GetDisplayName(EpicAccountId targetAccountId)
	{
		if (CachedFriends != null)
		{
			if (!((Dictionary<System.__Canon, System.__Canon>)(object)CachedFriends).TryGetValue((System.__Canon)(object)targetAccountId, out System.__Canon value))
			{
				// not recovered: Unmanaged memory load: [3CE0FF0]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v61 @ X8_v9+98]
				return (string)0;
			}
			if (value != null)
			{
				return (string)(value + 40);
			}
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000091")]
	[Address(RVA = "0x1BF7208", Offset = "0x1BF3208", Length = "0x2C")]
	public unsafe bool GetCachedSearchResults(out Dictionary<EpicAccountId, FriendData> SearchResults)
	{
		ref Dictionary<EpicAccountId, FriendData> reference = ref *(Dictionary<EpicAccountId, FriendData>*)CachedSearchResults;
		// not recovered: Method not found @1833880
		CachedSearchResultsDirty = false;
		return CachedSearchResultsDirty;
	}

	[Token(Token = "0x6000092")]
	[Address(RVA = "0x1BF7234", Offset = "0x1BF3234", Length = "0x2C")]
	public void ClearCachedSearchResults()
	{
		// not recovered: Method not found @26BF84C
		CachedSearchResultsDirty = true;
	}

	[Obsolete("SendInvite is obsolete.  ErrorCode=NotImplemented")]
	[Token(Token = "0x6000093")]
	[Address(RVA = "0x1BF7260", Offset = "0x1BF3260", Length = "0x1DC")]
	public unsafe void SendInvite(EpicAccountId friendUserId, OnFriendsCallback AddFriendCompleted)
	{
		if (friendUserId.IsValid())
		{
			// not recovered: Unmanaged memory load: [3CE2520]
			object message = 0;
			Debug.LogError(message);
			if (AddFriendCompleted == null)
			{
				return;
			}
			IntPtr method_code = ((Delegate)AddFriendCompleted).method_code;
			IntPtr method = ((Delegate)AddFriendCompleted).method;
			IntPtr invoke_impl = ((Delegate)AddFriendCompleted).invoke_impl;
			// not recovered: Indirect jump: v115 @ X3_v5 (System.IntPtr) (should have been resolved before IL gen)
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v179 @ X0_v13+98]
		object obj3 = 0;
		// not recovered: Method not found @1833880
		object obj5 = default;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 8));
		// not recovered: Method not found @1833880
		object obj6 = this + 48;
		obj6 = AddFriendCompleted;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE2518]
		object obj7 = 0;
		object obj8 = default;
		OnSendInviteCallback completionDelegate = new OnSendInviteCallback(this, (IntPtr)obj8);
		// not recovered: Unmanaged memory load: [3CE2510]
		obj8 = 0;
		SendInviteOptions options = default;
		FriendsHandle.SendInvite(ref options, null, completionDelegate);
	}

	[Obsolete("OnSendInviteCompleted is obsolete.  ErrorCode=NotImplemented")]
	[Token(Token = "0x6000094")]
	[Address(RVA = "0x1BF743C", Offset = "0x1BF343C", Length = "0x210")]
	private unsafe void OnSendInviteCompleted(ref SendInviteCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object[] array = default;
		object obj3;
		IndexOutOfRangeException ex = default;
		object obj6;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Method not found @1833988
			bool flag = array == null;
			object obj4 = default;
			obj3 = (object)(&obj4);
			if (flag)
			{
				goto IL_02fe;
			}
			object obj5 = default;
			bool flag2 = obj5 == null;
			obj3 = (object)(&obj4);
			if (!flag2)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v156 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				// not recovered: Unmanaged memory load: [v156 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
				obj6 = 0;
				if (flag3)
				{
					goto IL_0322;
				}
			}
			if (array.Length != 0)
			{
				object obj7 = array + 32;
				obj7 = obj5;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2530]
				object format = 0;
				Debug.LogErrorFormat((string)format, array);
				OnFriendsCallback addFriendCallback = AddFriendCallback;
				if (AddFriendCallback != null)
				{
					// not recovered: Indirect call: v82.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				}
				return;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2528]
			object obj8 = 0;
			// not recovered: Method not found @1F2BB34
			bool flag4 = array == null;
			obj3 = 3;
			if (flag4)
			{
				goto IL_02fe;
			}
			object obj9 = default;
			bool flag5 = obj9 == null;
			obj3 = 3;
			if (!flag5)
			{
				nint num2 = (nint)array;
				// not recovered: Unmanaged memory load: [v181 @ X8_v19 (Il2CppClass<System.Object[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag6 = ex == null;
				// not recovered: Unmanaged memory load: [v181 @ X8_v19 (Il2CppClass<System.Object[]>)+40]
				obj6 = 0;
				if (flag6)
				{
					goto IL_0322;
				}
			}
			if (array.Length != 0)
			{
				object obj10 = array + 32;
				obj10 = obj9;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2538]
				object format2 = 0;
				Debug.LogFormat((string)format2, array);
				OnFriendsCallback addFriendCallback2 = AddFriendCallback;
				if (AddFriendCallback != null)
				{
					IntPtr method_code = ((Delegate)addFriendCallback2).method_code;
					IntPtr method = ((Delegate)addFriendCallback2).method;
					IntPtr invoke_impl = ((Delegate)addFriendCallback2).invoke_impl;
					// not recovered: Indirect jump: v100 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
				}
				return;
			}
		}
		goto IL_030c;
		IL_0322:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_02fe:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_030c;
		IL_030c:
		ex = new IndexOutOfRangeException();
		obj6 = obj3;
		goto IL_0322;
	}

	[Token(Token = "0x6000095")]
	[Address(RVA = "0x1BF764C", Offset = "0x1BF364C", Length = "0x1DC")]
	public unsafe void AcceptInvite(EpicAccountId friendUserId, OnFriendsCallback AcceptInviteCompleted)
	{
		if (friendUserId.IsValid())
		{
			// not recovered: Unmanaged memory load: [3CE2550]
			object message = 0;
			Debug.LogError(message);
			if (AcceptInviteCompleted == null)
			{
				return;
			}
			IntPtr method_code = ((Delegate)AcceptInviteCompleted).method_code;
			IntPtr method = ((Delegate)AcceptInviteCompleted).method;
			IntPtr invoke_impl = ((Delegate)AcceptInviteCompleted).invoke_impl;
			// not recovered: Indirect jump: v115 @ X3_v5 (System.IntPtr) (should have been resolved before IL gen)
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v179 @ X0_v13+98]
		object obj3 = 0;
		// not recovered: Method not found @1833880
		object obj5 = default;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 8));
		// not recovered: Method not found @1833880
		object obj6 = this + 64;
		obj6 = AcceptInviteCompleted;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE2548]
		object obj7 = 0;
		object obj8 = default;
		OnAcceptInviteCallback completionDelegate = new OnAcceptInviteCallback(this, (IntPtr)obj8);
		// not recovered: Unmanaged memory load: [3CE2540]
		obj8 = 0;
		AcceptInviteOptions options = default;
		FriendsHandle.AcceptInvite(ref options, null, completionDelegate);
	}

	[Token(Token = "0x6000096")]
	[Address(RVA = "0x1BF7828", Offset = "0x1BF3828", Length = "0x210")]
	private unsafe void OnAcceptInviteCompleted(ref AcceptInviteCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object[] array = default;
		object obj3;
		IndexOutOfRangeException ex = default;
		object obj6;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Method not found @1833988
			bool flag = array == null;
			object obj4 = default;
			obj3 = (object)(&obj4);
			if (flag)
			{
				goto IL_02fe;
			}
			object obj5 = default;
			bool flag2 = obj5 == null;
			obj3 = (object)(&obj4);
			if (!flag2)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v156 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				// not recovered: Unmanaged memory load: [v156 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
				obj6 = 0;
				if (flag3)
				{
					goto IL_0322;
				}
			}
			if (array.Length != 0)
			{
				object obj7 = array + 32;
				obj7 = obj5;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2560]
				object format = 0;
				Debug.LogErrorFormat((string)format, array);
				OnFriendsCallback acceptInviteCallback = AcceptInviteCallback;
				if (AcceptInviteCallback != null)
				{
					// not recovered: Indirect call: v82.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				}
				return;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2528]
			object obj8 = 0;
			// not recovered: Method not found @1F2BB34
			bool flag4 = array == null;
			obj3 = 3;
			if (flag4)
			{
				goto IL_02fe;
			}
			object obj9 = default;
			bool flag5 = obj9 == null;
			obj3 = 3;
			if (!flag5)
			{
				nint num2 = (nint)array;
				// not recovered: Unmanaged memory load: [v181 @ X8_v19 (Il2CppClass<System.Object[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag6 = ex == null;
				// not recovered: Unmanaged memory load: [v181 @ X8_v19 (Il2CppClass<System.Object[]>)+40]
				obj6 = 0;
				if (flag6)
				{
					goto IL_0322;
				}
			}
			if (array.Length != 0)
			{
				object obj10 = array + 32;
				obj10 = obj9;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2558]
				object format2 = 0;
				Debug.LogFormat((string)format2, array);
				OnFriendsCallback acceptInviteCallback2 = AcceptInviteCallback;
				if (AcceptInviteCallback != null)
				{
					IntPtr method_code = ((Delegate)acceptInviteCallback2).method_code;
					IntPtr method = ((Delegate)acceptInviteCallback2).method;
					IntPtr invoke_impl = ((Delegate)acceptInviteCallback2).invoke_impl;
					// not recovered: Indirect jump: v100 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
				}
				return;
			}
		}
		goto IL_030c;
		IL_0322:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_02fe:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_030c;
		IL_030c:
		ex = new IndexOutOfRangeException();
		obj6 = obj3;
		goto IL_0322;
	}

	[Token(Token = "0x6000097")]
	[Address(RVA = "0x1BF7A38", Offset = "0x1BF3A38", Length = "0x1DC")]
	public unsafe void RejectInvite(EpicAccountId friendUserId, OnFriendsCallback RejectInviteCompleted)
	{
		if (friendUserId.IsValid())
		{
			// not recovered: Unmanaged memory load: [3CE2578]
			object message = 0;
			Debug.LogError(message);
			if (RejectInviteCompleted == null)
			{
				return;
			}
			IntPtr method_code = ((Delegate)RejectInviteCompleted).method_code;
			IntPtr method = ((Delegate)RejectInviteCompleted).method;
			IntPtr invoke_impl = ((Delegate)RejectInviteCompleted).invoke_impl;
			// not recovered: Indirect jump: v115 @ X3_v5 (System.IntPtr) (should have been resolved before IL gen)
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v179 @ X0_v13+98]
		object obj3 = 0;
		// not recovered: Method not found @1833880
		object obj5 = default;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 8));
		// not recovered: Method not found @1833880
		object obj6 = this + 72;
		obj6 = RejectInviteCompleted;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE2570]
		object obj7 = 0;
		object obj8 = default;
		OnRejectInviteCallback completionDelegate = new OnRejectInviteCallback(this, (IntPtr)obj8);
		// not recovered: Unmanaged memory load: [3CE2568]
		obj8 = 0;
		RejectInviteOptions options = default;
		FriendsHandle.RejectInvite(ref options, null, completionDelegate);
	}

	[Token(Token = "0x6000098")]
	[Address(RVA = "0x1BF7C14", Offset = "0x1BF3C14", Length = "0x210")]
	private unsafe void OnRejectInviteCompleted(ref RejectInviteCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object[] array = default;
		object obj3;
		IndexOutOfRangeException ex = default;
		object obj6;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Method not found @1833988
			bool flag = array == null;
			object obj4 = default;
			obj3 = (object)(&obj4);
			if (flag)
			{
				goto IL_02fe;
			}
			object obj5 = default;
			bool flag2 = obj5 == null;
			obj3 = (object)(&obj4);
			if (!flag2)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v156 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				// not recovered: Unmanaged memory load: [v156 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
				obj6 = 0;
				if (flag3)
				{
					goto IL_0322;
				}
			}
			if (array.Length != 0)
			{
				object obj7 = array + 32;
				obj7 = obj5;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2580]
				object format = 0;
				Debug.LogErrorFormat((string)format, array);
				OnFriendsCallback rejectInviteCallback = RejectInviteCallback;
				if (RejectInviteCallback != null)
				{
					// not recovered: Indirect call: v82.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				}
				return;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2528]
			object obj8 = 0;
			// not recovered: Method not found @1F2BB34
			bool flag4 = array == null;
			obj3 = 3;
			if (flag4)
			{
				goto IL_02fe;
			}
			object obj9 = default;
			bool flag5 = obj9 == null;
			obj3 = 3;
			if (!flag5)
			{
				nint num2 = (nint)array;
				// not recovered: Unmanaged memory load: [v181 @ X8_v19 (Il2CppClass<System.Object[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag6 = ex == null;
				// not recovered: Unmanaged memory load: [v181 @ X8_v19 (Il2CppClass<System.Object[]>)+40]
				obj6 = 0;
				if (flag6)
				{
					goto IL_0322;
				}
			}
			if (array.Length != 0)
			{
				object obj10 = array + 32;
				obj10 = obj9;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2588]
				object format2 = 0;
				Debug.LogFormat((string)format2, array);
				OnFriendsCallback rejectInviteCallback2 = RejectInviteCallback;
				if (RejectInviteCallback != null)
				{
					IntPtr method_code = ((Delegate)rejectInviteCallback2).method_code;
					IntPtr method = ((Delegate)rejectInviteCallback2).method;
					IntPtr invoke_impl = ((Delegate)rejectInviteCallback2).invoke_impl;
					// not recovered: Indirect jump: v100 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
				}
				return;
			}
		}
		goto IL_030c;
		IL_0322:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_02fe:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_030c;
		IL_030c:
		ex = new IndexOutOfRangeException();
		obj6 = obj3;
		goto IL_0322;
	}

	[Token(Token = "0x6000099")]
	[Address(RVA = "0x1BF7E24", Offset = "0x1BF3E24", Length = "0xB8")]
	public void QueryFriends(OnFriendsCallback QueryFriendsCompleted)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v68 @ X0_v9+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v70 @ X8_v7+8]
		QueryFriends((EpicAccountId)0, QueryFriendsCompleted);
	}

	[Token(Token = "0x600009A")]
	[Address(RVA = "0x1BF7EDC", Offset = "0x1BF3EDC", Length = "0xDC")]
	public void QueryFriends(EpicAccountId userId, OnFriendsCallback QueryFriendsCompleted)
	{
		// not recovered: Unmanaged memory load: [3CE2590]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE2598]
		object obj2 = 0;
		// not recovered: Method not found @1833880
		object obj3 = this + 56;
		obj3 = QueryFriendsCompleted;
		// not recovered: Method not found @1833880
		OnQueryFriendsCallback onQueryFriendsCallback = new OnQueryFriendsCallback(this, (IntPtr)obj2);
		onQueryFriendsCallback._002Ector(this, (IntPtr)obj2);
		QueryFriendsOptions options = default;
		FriendsHandle.QueryFriends(ref options, null, onQueryFriendsCallback);
	}

	[Token(Token = "0x600009B")]
	[Address(RVA = "0x1BF7FB8", Offset = "0x1BF3FB8", Length = "0x83C")]
	private unsafe void QueryFriendsCallback(ref QueryFriendsCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4F58]
		FriendsStatus friendsStatus = FriendsStatus.NotFriends;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object[] array = default;
		GetFriendAtIndexOptions getFriendAtIndexOptions;
		GetFriendAtIndexOptions options;
		Result result = default;
		object[] array3;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator;
		Dictionary<System.__Canon, System.__Canon> dictionary;
		int num7;
		object[] array5;
		IndexOutOfRangeException ex = default;
		object[] array4;
		OnFriendsCallback queryFriendCallback;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj = 0;
			// not recovered: Method not found @1833988
			bool flag = array == null;
			object[] array2 = null;
			GetStatusOptions getStatusOptions = (GetStatusOptions)0;
			getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
			options = (GetFriendAtIndexOptions)0;
			GetFriendAtIndexOptions getFriendAtIndexOptions2 = (GetFriendAtIndexOptions)0;
			GetFriendsCountOptions getFriendsCountOptions = (GetFriendsCountOptions)0;
			result = data.ResultCode__BackingField;
			array3 = (object[])(&result);
			if (!flag)
			{
				Result result2 = default;
				bool flag2 = result2 == Result.Success;
				array3 = (object[])(&result);
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v531 @ X8_v103 (Il2CppClass<System.Object[]>)+40]
					array3 = (object[])0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					array2 = null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
					getStatusOptions = (GetStatusOptions)0;
					getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
					options = (GetFriendAtIndexOptions)0;
					getFriendAtIndexOptions2 = (GetFriendAtIndexOptions)0;
					getFriendsCountOptions = (GetFriendsCountOptions)0;
					result = data.ResultCode__BackingField;
					// not recovered: Unmanaged memory load: [v531 @ X8_v103 (Il2CppClass<System.Object[]>)+40]
					array4 = (object[])0;
					if (flag3)
					{
						goto IL_12d2;
					}
				}
				bool flag4 = array.Length == 0;
				array2 = null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
				getStatusOptions = (GetStatusOptions)0;
				getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
				options = (GetFriendAtIndexOptions)0;
				getFriendAtIndexOptions2 = (GetFriendAtIndexOptions)0;
				getFriendsCountOptions = (GetFriendsCountOptions)0;
				result = data.ResultCode__BackingField;
				if (flag4)
				{
					goto IL_12bc;
				}
				object obj2 = array + 32;
				obj2 = result2;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE25E0]
				object format = 0;
				Debug.LogErrorFormat((string)format, array);
				queryFriendCallback = QueryFriendCallback;
				if (QueryFriendCallback != null)
				{
					Result result3 = data.ResultCode__BackingField;
					goto IL_1450;
				}
				return;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2528]
			object obj3 = 0;
			nint num2 = (nint)obj3;
			// not recovered: Method not found @1F2BB34
			bool flag5 = array == null;
			object[] array2 = null;
			GetStatusOptions getStatusOptions = (GetStatusOptions)0;
			getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
			options = (GetFriendAtIndexOptions)0;
			GetFriendAtIndexOptions getFriendAtIndexOptions2 = (GetFriendAtIndexOptions)0;
			GetFriendsCountOptions getFriendsCountOptions = (GetFriendsCountOptions)0;
			array3 = (object[])3;
			array5 = array;
			if (!flag5)
			{
				Result result4 = default;
				bool flag6 = result4 == Result.Success;
				array3 = (object[])3;
				if (!flag6)
				{
					nint num3 = (nint)array;
					// not recovered: Unmanaged memory load: [v597 @ X8_v92 (Il2CppClass<System.Object[]>)+40]
					array3 = (object[])0;
					// not recovered: Method not found @1833984
					bool flag7 = ex == null;
					array2 = null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
					getStatusOptions = (GetStatusOptions)0;
					getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
					options = (GetFriendAtIndexOptions)0;
					getFriendAtIndexOptions2 = (GetFriendAtIndexOptions)0;
					getFriendsCountOptions = (GetFriendsCountOptions)0;
					// not recovered: Unmanaged memory load: [v597 @ X8_v92 (Il2CppClass<System.Object[]>)+40]
					array4 = (object[])0;
					array5 = array;
					if (flag7)
					{
						goto IL_12d2;
					}
				}
				bool flag8 = array.Length == 0;
				array2 = null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
				getStatusOptions = (GetStatusOptions)0;
				getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
				options = (GetFriendAtIndexOptions)0;
				getFriendAtIndexOptions2 = (GetFriendAtIndexOptions)0;
				getFriendsCountOptions = (GetFriendsCountOptions)0;
				array5 = array;
				if (flag8)
				{
					goto IL_12bc;
				}
				object obj4 = array + 32;
				obj4 = result4;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE25C0]
				object format2 = 0;
				Debug.LogFormat((string)format2, array);
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				bool flag9 = instance == null;
				array2 = null;
				getStatusOptions = (GetStatusOptions)0;
				getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
				options = (GetFriendAtIndexOptions)0;
				getFriendAtIndexOptions2 = (GetFriendAtIndexOptions)0;
				getFriendsCountOptions = (GetFriendsCountOptions)0;
				num2 = unchecked((nint)null);
				array3 = array;
				array5 = array;
				if (!flag9)
				{
					// not recovered: Unmanaged memory load: [3CD8890]
					array5 = (object[])0;
					nint num4 = (nint)array5;
					// not recovered: Unmanaged memory load: [v924 @ X0_v55 (Il2CppClass<System.Object[]>)+98]
					object obj5 = 0;
					// not recovered: Method not found @1833880
					bool flag10 = (object)FriendsHandle == null;
					getStatusOptions = (GetStatusOptions)0;
					getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
					options = (GetFriendAtIndexOptions)0;
					getFriendAtIndexOptions2 = (GetFriendAtIndexOptions)0;
					// not recovered: Unmanaged memory load: [v926 @ X8_v32+8]
					getFriendsCountOptions = (GetFriendsCountOptions)0;
					object[] array6 = (object[])66658304;
					num2 = unchecked((nint)null);
					// not recovered: Unmanaged memory load: [v926 @ X8_v32+8]
					array3 = (object[])0;
					if (!flag10)
					{
						int friendsCount = FriendsHandle.GetFriendsCount(ref getFriendsCountOptions);
						// not recovered: Unknown call target operand: "SzArrayNew"
						// not recovered: Unmanaged memory load: [3CD4FE0]
						object obj6 = 0;
						// not recovered: Method not found @1833988
						object[] array7 = default;
						bool flag11 = array7 == null;
						getStatusOptions = (GetStatusOptions)0;
						getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
						options = (GetFriendAtIndexOptions)0;
						getFriendAtIndexOptions2 = (GetFriendAtIndexOptions)0;
						array6 = (object[])66658304;
						num2 = unchecked((nint)null);
						result = (Result)friendsCount;
						array3 = (object[])(&result);
						if (!flag11)
						{
							EpicAccountId epicAccountId = default;
							bool flag12 = (object)epicAccountId == null;
							array3 = (object[])(&result);
							EpicAccountId epicAccountId2;
							if (!flag12)
							{
								nint num5 = (nint)array7;
								// not recovered: Unmanaged memory load: [v768 @ X8_v90 (Il2CppClass<System.Object[]>)+40]
								array3 = (object[])0;
								// not recovered: Method not found @1833984
								bool flag13 = ex == null;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
								getStatusOptions = (GetStatusOptions)0;
								getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
								options = (GetFriendAtIndexOptions)0;
								getFriendAtIndexOptions2 = (GetFriendAtIndexOptions)0;
								epicAccountId2 = epicAccountId;
								array6 = (object[])66658304;
								num2 = unchecked((nint)null);
								result = (Result)friendsCount;
								// not recovered: Unmanaged memory load: [v768 @ X8_v90 (Il2CppClass<System.Object[]>)+40]
								array4 = (object[])0;
								if (flag13)
								{
									goto IL_12d2;
								}
							}
							bool flag14 = array7.Length == 0;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
							getStatusOptions = (GetStatusOptions)0;
							getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
							options = (GetFriendAtIndexOptions)0;
							getFriendAtIndexOptions2 = (GetFriendAtIndexOptions)0;
							epicAccountId2 = epicAccountId;
							array6 = (object[])66658304;
							num2 = unchecked((nint)null);
							result = (Result)friendsCount;
							if (flag14)
							{
								goto IL_12bc;
							}
							object obj7 = array7 + 32;
							obj7 = epicAccountId;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CE25B8]
							object format3 = 0;
							Debug.LogFormat((string)format3, array7);
							EOSManager.EOSSingleton instance2 = EOSManager.Instance;
							bool flag15 = instance2 == null;
							getStatusOptions = (GetStatusOptions)0;
							getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
							options = (GetFriendAtIndexOptions)0;
							getFriendAtIndexOptions2 = (GetFriendAtIndexOptions)0;
							epicAccountId2 = epicAccountId;
							array6 = (object[])66658304;
							num2 = unchecked((nint)null);
							result = (Result)friendsCount;
							array3 = array7;
							if (!flag15)
							{
								nint num6 = (nint)array5;
								// not recovered: Unmanaged memory load: [v979 @ X0_v73 (Il2CppClass<System.Object[]>)+98]
								object obj8 = 0;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CE24E8]
								object obj9 = 0;
								dictionary = new Dictionary<System.__Canon, System.__Canon>();
								// not recovered: Unmanaged memory load: [3CE24F0]
								object obj10 = 0;
								array3 = (object[])obj10;
								bool flag16 = friendsCount < 1;
								getStatusOptions = (GetStatusOptions)0;
								getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
								// not recovered: Unmanaged memory load: [v981 @ X8_v44+8]
								GetFriendAtIndexOptions getFriendAtIndexOptions3 = (GetFriendAtIndexOptions)0;
								epicAccountId2 = epicAccountId;
								array6 = (object[])66658304;
								num2 = unchecked((nint)null);
								num7 = friendsCount;
								if (flag16)
								{
									goto IL_1013;
								}
								object obj12 = default;
								object obj11 = obj12;
								getStatusOptions = (GetStatusOptions)0;
								getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
								object obj13 = 0;
								// not recovered: Unmanaged memory load: [v981 @ X8_v44+8]
								GetFriendAtIndexOptions getFriendAtIndexOptions4 = (GetFriendAtIndexOptions)0;
								EpicAccountId epicAccountId3 = epicAccountId;
								nint num8 = unchecked((nint)null);
								int num9 = friendsCount;
								object[] array8 = array5;
								object[] array9 = default;
								object obj18 = default;
								object obj21 = default;
								while (true)
								{
									bool flag17 = (object)FriendsHandle == null;
									obj12 = obj11;
									object obj14 = obj13;
									// not recovered: Unmanaged memory load: [v981 @ X8_v44+8]
									options = (GetFriendAtIndexOptions)0;
									getFriendAtIndexOptions3 = getFriendAtIndexOptions4;
									epicAccountId2 = epicAccountId3;
									array6 = (object[])66658304;
									num2 = num8;
									result = (Result)num9;
									friendsStatus = friendsStatus;
									array5 = array8;
									if (flag17)
									{
										break;
									}
									EpicAccountId friendAtIndex = FriendsHandle.GetFriendAtIndex(ref options);
									bool flag18 = (object)friendAtIndex == null;
									obj12 = obj11;
									obj14 = obj13;
									// not recovered: Unmanaged memory load: [v981 @ X8_v44+8]
									options = (GetFriendAtIndexOptions)0;
									getFriendAtIndexOptions3 = getFriendAtIndexOptions4;
									epicAccountId2 = epicAccountId3;
									array6 = (object[])66658304;
									num2 = unchecked((nint)null);
									result = (Result)num9;
									array3 = (object[])(&options);
									friendsStatus = friendsStatus;
									array5 = array8;
									if (flag18)
									{
										break;
									}
									if (friendAtIndex.IsValid())
									{
										EOSManager.EOSSingleton instance3 = EOSManager.Instance;
										bool flag19 = instance3 == null;
										obj12 = obj11;
										getFriendAtIndexOptions = (GetFriendAtIndexOptions)0;
										obj14 = obj13;
										// not recovered: Unmanaged memory load: [v981 @ X8_v44+8]
										options = (GetFriendAtIndexOptions)0;
										getFriendAtIndexOptions3 = getFriendAtIndexOptions4;
										epicAccountId2 = friendAtIndex;
										array6 = (object[])66658304;
										num2 = unchecked((nint)null);
										result = (Result)num9;
										array3 = null;
										friendsStatus = friendsStatus;
										array5 = array8;
										if (flag19)
										{
											break;
										}
										nint num10 = (nint)array8;
										// not recovered: Unmanaged memory load: [v1096 @ X0_v110 (Il2CppClass<System.Object[]>)+98]
										object obj15 = 0;
										// not recovered: Method not found @1833880
										object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref getFriendAtIndexOptions, 8));
										// not recovered: Method not found @1833880
										bool flag20 = (object)FriendsHandle == null;
										obj12 = obj11;
										getStatusOptions = (GetStatusOptions)getFriendAtIndexOptions;
										obj14 = obj13;
										// not recovered: Unmanaged memory load: [v981 @ X8_v44+8]
										options = (GetFriendAtIndexOptions)0;
										getFriendAtIndexOptions3 = getFriendAtIndexOptions;
										epicAccountId2 = friendAtIndex;
										array6 = (object[])66658304;
										num2 = unchecked((nint)null);
										result = (Result)num9;
										array3 = (object[])(object)friendAtIndex;
										friendsStatus = friendsStatus;
										array5 = (object[])friendsCount;
										if (flag20)
										{
											break;
										}
										FriendsStatus status = FriendsHandle.GetStatus(ref getStatusOptions);
										// not recovered: Unknown call target operand: "SzArrayNew"
										// not recovered: Unmanaged memory load: [3CE2528]
										object obj17 = 0;
										num2 = (nint)obj17;
										// not recovered: Method not found @1F2BB34
										bool flag21 = array9 == null;
										obj12 = obj11;
										getStatusOptions = (GetStatusOptions)getFriendAtIndexOptions;
										obj14 = obj13;
										// not recovered: Unmanaged memory load: [v981 @ X8_v44+8]
										options = (GetFriendAtIndexOptions)0;
										getFriendAtIndexOptions3 = getFriendAtIndexOptions;
										epicAccountId2 = friendAtIndex;
										array6 = array9;
										result = (Result)num9;
										array3 = (object[])3;
										friendsStatus = status;
										array5 = (object[])friendsCount;
										if (flag21)
										{
											break;
										}
										bool flag22 = obj18 == null;
										array3 = (object[])3;
										if (!flag22)
										{
											nint num11 = (nint)array9;
											// not recovered: Unmanaged memory load: [v769 @ X8_v87 (Il2CppClass<System.Object[]>)+40]
											array3 = (object[])0;
											// not recovered: Method not found @1833984
											bool flag23 = ex == null;
											enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
											obj12 = obj11;
											getStatusOptions = (GetStatusOptions)getFriendAtIndexOptions;
											obj14 = obj13;
											// not recovered: Unmanaged memory load: [v981 @ X8_v44+8]
											options = (GetFriendAtIndexOptions)0;
											getFriendAtIndexOptions3 = getFriendAtIndexOptions;
											epicAccountId2 = friendAtIndex;
											array6 = array9;
											result = (Result)num9;
											// not recovered: Unmanaged memory load: [v769 @ X8_v87 (Il2CppClass<System.Object[]>)+40]
											array4 = (object[])0;
											friendsStatus = status;
											array5 = (object[])friendsCount;
											if (flag23)
											{
												goto IL_12d2;
											}
										}
										bool flag24 = array9.Length == 0;
										enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
										obj12 = obj11;
										getStatusOptions = (GetStatusOptions)getFriendAtIndexOptions;
										obj14 = obj13;
										// not recovered: Unmanaged memory load: [v981 @ X8_v44+8]
										options = (GetFriendAtIndexOptions)0;
										getFriendAtIndexOptions3 = getFriendAtIndexOptions;
										epicAccountId2 = friendAtIndex;
										array6 = array9;
										result = (Result)num9;
										friendsStatus = status;
										array5 = (object[])friendsCount;
										if (!flag24)
										{
											object obj19 = array9 + 32;
											obj19 = obj18;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CE25B0]
											object obj20 = 0;
											// not recovered: Method not found @1833988
											bool flag25 = obj21 == null;
											array3 = (object[])(&num9);
											if (!flag25)
											{
												nint num12 = (nint)array9;
												// not recovered: Unmanaged memory load: [v770 @ X8_v86 (Il2CppClass<System.Object[]>)+40]
												array3 = (object[])0;
												// not recovered: Method not found @1833984
												bool flag26 = ex == null;
												enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
												obj12 = obj11;
												getStatusOptions = (GetStatusOptions)getFriendAtIndexOptions;
												obj14 = obj13;
												// not recovered: Unmanaged memory load: [v981 @ X8_v44+8]
												options = (GetFriendAtIndexOptions)0;
												getFriendAtIndexOptions3 = getFriendAtIndexOptions;
												epicAccountId2 = friendAtIndex;
												array6 = array9;
												result = (Result)status;
												// not recovered: Unmanaged memory load: [v770 @ X8_v86 (Il2CppClass<System.Object[]>)+40]
												array4 = (object[])0;
												friendsStatus = status;
												array5 = (object[])friendsCount;
												if (flag26)
												{
													goto IL_12d2;
												}
											}
											object obj22 = array9.Length & 0xFFFFFFFEL;
											bool flag27 = obj22 == null;
											enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
											obj12 = obj11;
											getStatusOptions = (GetStatusOptions)getFriendAtIndexOptions;
											obj14 = obj13;
											// not recovered: Unmanaged memory load: [v981 @ X8_v44+8]
											options = (GetFriendAtIndexOptions)0;
											getFriendAtIndexOptions3 = getFriendAtIndexOptions;
											epicAccountId2 = friendAtIndex;
											array6 = array9;
											result = (Result)status;
											friendsStatus = status;
											array5 = (object[])friendsCount;
											if (!flag27)
											{
												object obj23 = array9 + 40;
												obj23 = obj21;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [3CE25C8]
												object format4 = 0;
												Debug.LogFormat((string)format4, array9);
												// not recovered: Unmanaged memory load: [3CE25A8]
												object obj24 = 0;
												object obj25 = new object();
												bool flag28 = obj25 == null;
												obj12 = obj11;
												getStatusOptions = (GetStatusOptions)getFriendAtIndexOptions;
												obj14 = obj13;
												// not recovered: Unmanaged memory load: [v981 @ X8_v44+8]
												options = (GetFriendAtIndexOptions)0;
												getFriendAtIndexOptions3 = getFriendAtIndexOptions;
												epicAccountId2 = friendAtIndex;
												array6 = (object[])obj25;
												num2 = unchecked((nint)null);
												result = (Result)status;
												array3 = null;
												friendsStatus = status;
												array5 = (object[])friendsCount;
												if (flag28)
												{
													break;
												}
												object obj26 = obj25 + 16;
												obj26 = data.LocalUserId__BackingField;
												// not recovered: Method not found @1833880
												object obj27 = obj25 + 24;
												obj27 = friendAtIndex;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [3CE25D0]
												object obj28 = 0;
												array3 = (object[])obj28;
												epicAccountId2 = (EpicAccountId)(obj25 + 40);
												epicAccountId2 = (EpicAccountId)obj28;
												// not recovered: Method not found @1833880
												bool flag29 = dictionary == null;
												obj12 = obj11;
												getStatusOptions = (GetStatusOptions)getFriendAtIndexOptions;
												obj14 = obj13;
												// not recovered: Unmanaged memory load: [v981 @ X8_v44+8]
												options = (GetFriendAtIndexOptions)0;
												getFriendAtIndexOptions3 = getFriendAtIndexOptions;
												array6 = (object[])obj25;
												num2 = unchecked((nint)null);
												result = (Result)status;
												friendsStatus = status;
												array5 = (object[])friendsCount;
												if (flag29)
												{
													break;
												}
												// not recovered: Unmanaged memory load: [3CE25A0]
												object obj29 = 0;
												obj11 = obj29;
												// not recovered: Unmanaged memory load: [v491 @ X0_v133 (System.Object)+18]
												dictionary.Add((System.__Canon)0, (System.__Canon)obj25);
												// not recovered: Unmanaged memory load: [3CD8890]
												array8 = (object[])0;
												getStatusOptions = (GetStatusOptions)getFriendAtIndexOptions;
												getFriendAtIndexOptions4 = getFriendAtIndexOptions;
												num2 = (nint)obj25;
												num9 = (int)status;
												// not recovered: Unmanaged memory load: [v491 @ X0_v133 (System.Object)+18]
												array3 = (object[])0;
												goto IL_0f9d;
											}
										}
										goto IL_12bc;
									}
									// not recovered: Unmanaged memory load: [3CE25D8]
									object message = 0;
									Debug.LogWarning(message);
									epicAccountId2 = friendAtIndex;
									num2 = unchecked((nint)null);
									array3 = null;
									goto IL_0f9d;
									IL_0f9d:
									obj14 = obj13 + 1;
									bool flag30 = friendsCount != (nint)obj14;
									obj12 = obj11;
									getFriendAtIndexOptions3 = getFriendAtIndexOptions4;
									array6 = (object[])66658304;
									num7 = num9;
									friendsStatus = friendsStatus;
									array5 = array8;
									obj13 = obj14;
									epicAccountId3 = epicAccountId2;
									num8 = num2;
									if (flag30)
									{
										continue;
									}
									goto IL_1013;
								}
							}
						}
					}
				}
			}
		}
		goto IL_1278;
		IL_1298:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_12a6;
		IL_12bc:
		ex = new IndexOutOfRangeException();
		array4 = array3;
		goto IL_12d2;
		IL_1569:
		Result result5;
		bool flag31 = result5 == Result.Success;
		object obj30 = !flag31;
		Result result6 = result5;
		if (obj30 != null)
		{
			goto IL_12f3;
		}
		object obj31;
		if ((nint)obj31 != 11)
		{
			bool flag32 = obj31 == null;
			object obj32 = !flag32;
			if (obj32 != null)
			{
				return;
			}
		}
		queryFriendCallback = QueryFriendCallback;
		if (QueryFriendCallback != null)
		{
			Result result3 = Result.Success;
			goto IL_1450;
		}
		return;
		IL_1546:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_12a6:
		NullReferenceException ex3 = new NullReferenceException();
		Result result7;
		result6 = result7;
		goto IL_12bc;
		IL_1278:
		NullReferenceException ex4 = new NullReferenceException();
		result7 = result6;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		goto IL_1298;
		IL_1013:
		object obj33 = this + 16;
		obj33 = dictionary;
		// not recovered: Method not found @1833880
		_ = 1;
		bool flag33 = obj33 == null;
		result = (Result)num7;
		array3 = (object[])(object)dictionary;
		object obj35 = default;
		ArgumentNullException ex5;
		object obj38;
		if (!flag33)
		{
			// not recovered: Unmanaged memory load: [3CE24F8]
			object obj34 = 0;
			array3 = (object[])obj34;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)obj33).Values;
			bool flag34 = values == null;
			result = (Result)num7;
			if (!flag34)
			{
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = values.GetEnumerator();
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
				GetFriendAtIndexOptions getFriendAtIndexOptions3;
				while (enumerator.MoveNext())
				{
					EOSManager.EOSSingleton instance4 = EOSManager.Instance;
					bool flag35 = instance4 == null;
					result7 = Result.Success;
					enumerator = enumerator3;
					obj35 = 0;
					getFriendAtIndexOptions3 = (GetFriendAtIndexOptions)enumerator3;
					result = (Result)(int)(&enumerator);
					array3 = null;
					if (flag35)
					{
						goto IL_1298;
					}
					// not recovered: Unmanaged memory load: [v184 @ X26_v3 (System.Object[])+389]
					bool flag36 = (nint)0 == 0;
					object obj36 = !flag36;
					if (obj36 == null)
					{
						_ = 1;
					}
					nint num13 = (nint)array5;
					bool flag37 = result6 == Result.Success;
					result7 = Result.Success;
					enumerator = enumerator3;
					obj35 = 0;
					getFriendAtIndexOptions3 = (GetFriendAtIndexOptions)enumerator3;
					result = (Result)(int)(&enumerator);
					array3 = null;
					if (!flag37)
					{
						// not recovered: Unmanaged memory load: [v710 @ X0_v92 (Il2CppClass<System.Object[]>)+98]
						object obj37 = 0;
						// not recovered: Unmanaged memory load: [v1064 @ X8_v59+8]
						nint num14 = 0;
						// not recovered: Unmanaged memory load: [v885 @ stack_-E8_v6 (Epic.OnlineServices.Result)+18]
						QueryPresenceInfo((EpicAccountId)num14, (EpicAccountId)0);
						// not recovered: Unmanaged memory load: [v885 @ stack_-E8_v6 (Epic.OnlineServices.Result)+18]
						QueryUserInfo((EpicAccountId)0, null);
						QueryFriendsConnectMappings();
						nint num2 = unchecked((nint)null);
						continue;
					}
					goto IL_12a6;
				}
				// not recovered: Method not found @27B0764
				result5 = Result.Success;
				enumerator = enumerator3;
				obj35 = 0;
				getFriendAtIndexOptions3 = (GetFriendAtIndexOptions)enumerator3;
				result = (Result)(int)(&enumerator);
				obj38 = 0;
				ex5 = (ArgumentNullException)(&enumerator);
				obj31 = 11;
				goto IL_1569;
			}
		}
		goto IL_1278;
		IL_1450:
		// not recovered: Indirect call: v220.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
		return;
		IL_12d2:
		// not recovered: Method not found @1833D8C
		ex5 = new ArgumentNullException();
		obj38 = 0;
		goto IL_12f3;
		IL_12f3:
		// not recovered: Method not found @186C100
		object obj39;
		OutOfMemoryException ex6;
		if ((nint)obj38 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			result6 = Result.NoConnection;
			obj39 = obj35;
		}
		else
		{
			bool flag38 = (nint)obj38 != 1;
			OutOfMemoryException ex7 = default;
			ex6 = ex7;
			if (flag38)
			{
				goto IL_1546;
			}
			// not recovered: Method not found @3AE3D70
			object obj40 = default;
			obj39 = obj40;
			// not recovered: Method not found @3AE3D80
			obj35 = obj40;
		}
		// not recovered: Method not found @27B0764
		bool flag39 = obj39 == null;
		object obj41 = !flag39;
		if (obj41 == null)
		{
			result5 = result6;
			obj38 = 0;
			ex5 = (ArgumentNullException)result;
			obj31 = 0;
			goto IL_1569;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		ex6 = ex8;
		obj38 = 0;
		goto IL_1546;
	}

	[Token(Token = "0x600009C")]
	[Address(RVA = "0x1BF87F4", Offset = "0x1BF47F4", Length = "0xE0")]
	private unsafe void QueryPresenceInfo(EpicAccountId localUserId, EpicAccountId targetUserId)
	{
		// not recovered: Unmanaged memory load: [3CE25E8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE25F0]
		object obj2 = 0;
		// not recovered: Method not found @1833880
		QueryPresenceOptions queryPresenceOptions = default;
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref queryPresenceOptions, 8));
		// not recovered: Method not found @1833880
		OnQueryPresenceCompleteCallback onQueryPresenceCompleteCallback = new OnQueryPresenceCompleteCallback(this, (IntPtr)obj2);
		onQueryPresenceCompleteCallback._002Ector(this, (IntPtr)obj2);
		QueryPresenceOptions options = default;
		PresenceHandle.QueryPresence(ref options, null, onQueryPresenceCompleteCallback);
	}

	[Token(Token = "0x600009D")]
	[Address(RVA = "0x1BF8FBC", Offset = "0x1BF4FBC", Length = "0x5A0")]
	private unsafe void OnQueryPresenceCompleted(ref QueryPresenceCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		GetJoinInfoOptions options = default;
		string format;
		object[] args;
		if (data.ResultCode__BackingField != Result.Success)
		{
			string text = ((Enum)(&options)).ToString();
			// not recovered: Unmanaged memory load: [3CE2660]
			object obj = 0;
			format = (string)obj + text;
			// not recovered: Unmanaged memory load: [3CD4F50]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v296 @ X20_v10+38]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v296 @ X20_v10+38]
			bool flag = (nint)0 == 0;
			object obj5 = !flag;
			if (obj5 == null)
			{
				throw new ArgumentNullException();
			}
			object obj6 = obj4;
			// not recovered: Unmanaged memory load: [v324 @ X0_v111+98]
			object obj7 = 0;
			args = (object[])obj7;
			goto IL_094b;
		}
		// not recovered: Unmanaged memory load: [3CE2650]
		object message = 0;
		Debug.Log(message);
		// not recovered: Method not found @1833880
		System.__Canon _Canon = (System.__Canon)(object)data.TargetUserId__BackingField;
		object obj9 = default;
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 8));
		// not recovered: Method not found @1833880
		bool flag2 = (object)PresenceHandle == null;
		CopyPresenceOptions copyPresenceOptions = (CopyPresenceOptions)data.LocalUserId__BackingField;
		IndexOutOfRangeException ex = default;
		if (!flag2)
		{
			CopyPresenceOptions options2 = default;
			if (PresenceHandle.CopyPresence(ref options2, out var outPresence) != Result.Success)
			{
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj10 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj11 = 0;
				// not recovered: Method not found @1833988
				object[] array = default;
				bool flag3 = array == null;
				object obj12 = 0;
				copyPresenceOptions = (CopyPresenceOptions)data.LocalUserId__BackingField;
				nint num = (nint)(&outPresence);
				_Canon = (System.__Canon)(&options);
				if (!flag3)
				{
					object obj13 = default;
					bool flag4 = obj13 == null;
					System.__Canon _Canon2 = (System.__Canon)(&options);
					if (!flag4)
					{
						nint num2 = (nint)array;
						// not recovered: Unmanaged memory load: [v496 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
						_Canon2 = (System.__Canon)0;
						// not recovered: Method not found @1833984
						bool flag5 = ex == null;
						obj12 = 0;
						copyPresenceOptions = (CopyPresenceOptions)data.LocalUserId__BackingField;
						num = (nint)(&outPresence);
						// not recovered: Unmanaged memory load: [v496 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
						_Canon = (System.__Canon)0;
						if (flag5)
						{
							goto IL_08f9;
						}
					}
					bool flag6 = array.Length == 0;
					obj12 = 0;
					copyPresenceOptions = (CopyPresenceOptions)data.LocalUserId__BackingField;
					num = (nint)(&outPresence);
					_Canon = _Canon2;
					if (flag6)
					{
						goto IL_08eb;
					}
					object obj14 = array + 32;
					obj14 = obj13;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2648]
					object obj15 = 0;
					format = (string)obj15;
					args = array;
					goto IL_094b;
				}
			}
			else
			{
				// not recovered: Method not found @1833880
				object obj17 = default;
				object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj17, 8));
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2640]
				object obj18 = 0;
				object obj19 = new object();
				Utf8String utf8String2 = default;
				Utf8String utf8String = (((Info)outPresence != (Info)(object)0) ? utf8String2 : null);
				string text2 = utf8String;
				bool flag7 = obj19 == null;
				object obj12 = 0;
				copyPresenceOptions = (CopyPresenceOptions)data.LocalUserId__BackingField;
				nint num = (nint)(&outPresence);
				_Canon = null;
				if (!flag7)
				{
					object obj20 = obj19 + 32;
					obj20 = text2;
					// not recovered: Method not found @1833880
					Utf8String utf8String4 = default;
					Utf8String utf8String3 = (((Info)outPresence != (Info)(object)0) ? utf8String4 : null);
					string text3 = utf8String3;
					object obj21 = obj19 + 40;
					obj21 = text3;
					// not recovered: Method not found @1833880
					Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum2;
					if ((Info)outPresence != (Info)(object)0)
					{
						Unity.IL2CPP.Metadata.__Il2CppInt32Enum value = default;
						Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum = value;
						_Il2CppInt32Enum2 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
						num = unchecked((nint)null);
					}
					else
					{
						Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum = default;
						_Il2CppInt32Enum2 = _Il2CppInt32Enum;
						num = (nint)(&outPresence);
					}
					Unity.IL2CPP.Metadata.__Il2CppInt32Enum value2 = _Il2CppInt32Enum2.Value;
					Utf8String utf8String5 = (((Info)outPresence != (Info)(object)0) ? null : null);
					string text4 = utf8String5;
					object obj22 = obj19 + 24;
					obj22 = text4;
					// not recovered: Method not found @1833880
					object obj23 = obj19 + 48;
					obj23 = 0;
					// not recovered: Method not found @1833880
					bool flag8 = (object)PresenceHandle == null;
					obj12 = 0;
					copyPresenceOptions = (CopyPresenceOptions)data.LocalUserId__BackingField;
					_Canon = null;
					if (!flag8)
					{
						Result joinInfo = PresenceHandle.GetJoinInfo(ref options, out var outBuffer);
						bool flag9 = joinInfo == Result.Success;
						object obj24 = !flag9;
						_Canon = (System.__Canon)(&options);
						if (obj24 == null)
						{
							string text5 = outBuffer;
							obj23 = text5;
							// not recovered: Method not found @1833880
							_Canon = (System.__Canon)(object)text5;
						}
						bool flag10 = CachedFriends == null;
						obj12 = 0;
						copyPresenceOptions = (CopyPresenceOptions)data.LocalUserId__BackingField;
						num = (nint)(&outBuffer);
						if (!flag10)
						{
							// not recovered: Unmanaged memory load: [3CE2508]
							object obj25 = 0;
							_Canon = (System.__Canon)(object)data.TargetUserId__BackingField;
							obj12 = obj25;
							if (((Dictionary<System.__Canon, System.__Canon>)(object)CachedFriends).TryGetValue((System.__Canon)(object)data.TargetUserId__BackingField, out System.__Canon value3))
							{
								bool flag11 = value3 == null;
								copyPresenceOptions = (CopyPresenceOptions)data.LocalUserId__BackingField;
								num = (nint)(&value3);
								if (!flag11)
								{
									object obj26 = value3 + 56;
									obj26 = obj19;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [3CD4F58]
									object obj27 = 0;
									CachedFriendsDirty = true;
									// not recovered: Unknown call target operand: "SzArrayNew"
									// not recovered: Unmanaged memory load: [3CE2528]
									object obj28 = 0;
									num = (nint)obj28;
									// not recovered: Method not found @1F2BB34
									object[] array2 = default;
									bool flag12 = array2 == null;
									copyPresenceOptions = (CopyPresenceOptions)data.LocalUserId__BackingField;
									_Canon = (System.__Canon)3;
									if (!flag12)
									{
										object obj29 = default;
										bool flag13 = obj29 == null;
										System.__Canon _Canon3 = (System.__Canon)3;
										if (!flag13)
										{
											nint num3 = (nint)array2;
											// not recovered: Unmanaged memory load: [v497 @ X8_v37 (Il2CppClass<System.Object[]>)+40]
											_Canon3 = (System.__Canon)0;
											// not recovered: Method not found @1833984
											bool flag14 = ex == null;
											copyPresenceOptions = (CopyPresenceOptions)data.LocalUserId__BackingField;
											// not recovered: Unmanaged memory load: [v497 @ X8_v37 (Il2CppClass<System.Object[]>)+40]
											_Canon = (System.__Canon)0;
											if (flag14)
											{
												goto IL_08f9;
											}
										}
										bool flag15 = array2.Length == 0;
										copyPresenceOptions = (CopyPresenceOptions)data.LocalUserId__BackingField;
										_Canon = _Canon3;
										if (!flag15)
										{
											object obj30 = array2 + 32;
											obj30 = obj29;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CE2658]
											object format2 = 0;
											Debug.LogFormat((string)format2, array2);
											return;
										}
										goto IL_08eb;
									}
								}
							}
							else
							{
								bool flag16 = (object)data.TargetUserId__BackingField == null;
								copyPresenceOptions = (CopyPresenceOptions)data.LocalUserId__BackingField;
								num = (nint)(&value3);
								if (!flag16)
								{
									Result result = data.TargetUserId__BackingField.ToString(out var outBuffer2);
									string value4 = outBuffer2;
									if (!string.IsNullOrEmpty(value4))
									{
										return;
									}
									// not recovered: Unmanaged memory load: [3CD4F58]
									object obj31 = 0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									// not recovered: Unmanaged memory load: [3CE2528]
									object obj32 = 0;
									num = (nint)obj32;
									// not recovered: Method not found @1F2BB34
									object[] array3 = default;
									bool flag17 = array3 == null;
									copyPresenceOptions = (CopyPresenceOptions)data.LocalUserId__BackingField;
									_Canon = (System.__Canon)3;
									if (!flag17)
									{
										// not recovered: Method not found @15D4A90
										// not recovered: Method not found @15D4AC4
										// not recovered: Unmanaged memory load: [3CE2668]
										object format3 = 0;
										Debug.LogWarningFormat((string)format3, array3);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_08eb;
		IL_094b:
		Debug.LogErrorFormat(format, args);
		return;
		IL_08f9:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_08eb:
		ex = new IndexOutOfRangeException();
		goto IL_08f9;
	}

	[Token(Token = "0x600009E")]
	[Address(RVA = "0x1BF8AB4", Offset = "0x1BF4AB4", Length = "0x508")]
	private unsafe void QueryFriendsConnectMappings()
	{
		// not recovered: Unmanaged memory load: [3CD8778]
		ConnectInterface connectInterface = (ConnectInterface)0;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag = instance == null;
		QueryExternalAccountMappingsOptions queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
		QueryExternalAccountMappingsOptions queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
		Utf8String outBuffer = null;
		Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
		object obj;
		ConnectInterface connectInterface3 = default;
		EpicAccountId epicAccountId = default;
		Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator3 = default;
		Result result;
		object obj17;
		object obj11;
		QueryExternalAccountMappingsOptions queryExternalAccountMappingsOptions3;
		NullReferenceException ex;
		ConnectInterface connectInterface2;
		nint num2;
		nint num;
		EpicAccountId epicAccountId2;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v280 @ X0_v60+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v189 @ X8_v30+10]
			bool flag2 = (Handle)0 == null;
			bool flag3 = !flag2;
			object obj4 = !flag3;
			if (obj4 != null)
			{
				return;
			}
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			bool flag4 = instance2 == null;
			queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
			queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
			num = 0;
			outBuffer = null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
			num2 = unchecked((nint)null);
			if (!flag4)
			{
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v689 @ X0_v67+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v190 @ X8_v34+10]
				bool flag5 = (nint)0 == 0;
				queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
				queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
				num = 0;
				outBuffer = null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
				num2 = unchecked((nint)null);
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [v190 @ X8_v34+10]
					if (!((ProductUserId)0).IsValid())
					{
						return;
					}
					bool flag6 = CachedFriends == null;
					queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
					queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
					num = 0;
					outBuffer = null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
					num2 = unchecked((nint)null);
					if (!flag6)
					{
						// not recovered: Method not found @26BEC84
						object obj7 = default;
						if (obj7 == null)
						{
							// not recovered: Unmanaged memory load: [3CE2638]
							object message = 0;
							Debug.LogError(message);
							return;
						}
						bool flag7 = CachedFriends == null;
						queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
						queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
						num = 0;
						outBuffer = null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
						num2 = unchecked((nint)null);
						if (!flag7)
						{
							// not recovered: Method not found @26BEC84
							// not recovered: Unmanaged memory load: [3CE2628]
							object obj8 = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							bool flag8 = CachedFriends == null;
							queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
							queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
							num = 0;
							outBuffer = null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
							IntPtr intPtr = default;
							num2 = intPtr;
							if (!flag8)
							{
								// not recovered: Unmanaged memory load: [3CE2610]
								connectInterface2 = (ConnectInterface)0;
								num2 = (nint)connectInterface2;
								Dictionary<System.__Canon, System.__Canon>.KeyCollection keys = ((Dictionary<System.__Canon, System.__Canon>)(object)CachedFriends).Keys;
								bool flag9 = keys == null;
								queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
								queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
								num = 0;
								outBuffer = null;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
								connectInterface = connectInterface3;
								if (!flag9)
								{
									Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator2 = keys.GetEnumerator();
									object obj9 = connectInterface3 + 32;
									num = 0;
									outBuffer = null;
									object obj10 = 0;
									while (enumerator.MoveNext())
									{
										bool flag10 = (object)epicAccountId == null;
										queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
										queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
										epicAccountId2 = null;
										enumerator = enumerator3;
										obj11 = 0;
										queryExternalAccountMappingsOptions3 = (QueryExternalAccountMappingsOptions)enumerator3;
										ex = (NullReferenceException)(&enumerator);
										connectInterface2 = (ConnectInterface)(&enumerator);
										num2 = unchecked((nint)null);
										connectInterface = connectInterface3;
										if (flag10)
										{
											goto IL_08c5;
										}
										result = epicAccountId.ToString(out outBuffer);
										bool flag11 = result == Result.Success;
										object obj12 = !flag11;
										if (obj12 != null)
										{
											goto IL_050d;
										}
										bool flag12 = (object)connectInterface3 == null;
										queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
										queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
										num = 0;
										epicAccountId2 = null;
										enumerator = enumerator3;
										obj11 = 0;
										queryExternalAccountMappingsOptions3 = (QueryExternalAccountMappingsOptions)enumerator3;
										ex = (NullReferenceException)(&enumerator);
										connectInterface2 = (ConnectInterface)(&enumerator);
										num2 = (nint)(&outBuffer);
										connectInterface = connectInterface3;
										if (!flag12)
										{
											object obj13 = obj10;
											// not recovered: Unmanaged memory load: [v175 @ X0_v79 (Epic.OnlineServices.Connect.ConnectInterface)+18]
											bool flag13 = (nint)obj13 < 0;
											object obj14 = !flag13;
											queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
											queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
											num = 0;
											epicAccountId2 = null;
											enumerator = enumerator3;
											obj11 = 0;
											queryExternalAccountMappingsOptions3 = (QueryExternalAccountMappingsOptions)enumerator3;
											ex = (NullReferenceException)(&enumerator);
											connectInterface2 = (ConnectInterface)(&enumerator);
											num2 = (nint)(&outBuffer);
											connectInterface = connectInterface3;
											if (obj14 == null)
											{
												object obj15 = (object)connectInterface3 + obj10;
												object obj16 = obj9 + obj10;
												// not recovered: Method not found @1833880
												obj10++;
												num = 0;
												continue;
											}
											goto IL_08d3;
										}
										goto IL_08e1;
									}
									obj17 = 9;
									goto IL_0a54;
								}
							}
						}
					}
				}
			}
		}
		goto IL_08af;
		IL_0a54:
		// not recovered: Method not found @27B03C4
		queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
		queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
		epicAccountId2 = null;
		enumerator = enumerator3;
		obj11 = 0;
		queryExternalAccountMappingsOptions3 = (QueryExternalAccountMappingsOptions)enumerator3;
		ex = (NullReferenceException)(&enumerator);
		connectInterface2 = (ConnectInterface)(&enumerator);
		num2 = unchecked((nint)null);
		NullReferenceException ex2 = (NullReferenceException)(&enumerator);
		connectInterface = connectInterface3;
		bool flag14 = (object)epicAccountId2 == null;
		object obj18 = !flag14;
		if (obj18 == null)
		{
			if ((nint)obj17 != 9)
			{
				bool flag15 = obj17 == null;
				object obj19 = !flag15;
				if (obj19 != null)
				{
					return;
				}
			}
			EOSManager.EOSSingleton instance3 = EOSManager.Instance;
			bool flag16 = instance3 == null;
			epicAccountId = epicAccountId2;
			if (!flag16)
			{
				object obj20 = obj;
				// not recovered: Unmanaged memory load: [v814 @ X0_v45+98]
				object obj21 = 0;
				// not recovered: Method not found @1833880
				object obj22 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref queryExternalAccountMappingsOptions, 16));
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2620]
				object obj23 = 0;
				object obj24 = default;
				OnQueryExternalAccountMappingsCallback onQueryExternalAccountMappingsCallback = new OnQueryExternalAccountMappingsCallback(this, (IntPtr)obj24);
				// not recovered: Unmanaged memory load: [3CE2618]
				obj24 = 0;
				num = (nint)obj24;
				onQueryExternalAccountMappingsCallback._002Ector(this, (IntPtr)obj24);
				bool flag17 = (object)ConnectHandle == null;
				// not recovered: Unmanaged memory load: [v816 @ X8_v21+10]
				queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
				// not recovered: Unmanaged memory load: [v816 @ X8_v21+10]
				queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
				epicAccountId = epicAccountId2;
				// not recovered: Unmanaged memory load: [v816 @ X8_v21+10]
				queryExternalAccountMappingsOptions3 = (QueryExternalAccountMappingsOptions)0;
				num2 = (nint)this;
				connectInterface = ConnectHandle;
				if (!flag17)
				{
					ConnectHandle.QueryExternalAccountMappings(ref queryExternalAccountMappingsOptions2, null, onQueryExternalAccountMappingsCallback);
					return;
				}
			}
			goto IL_08af;
		}
		goto IL_08ef;
		IL_08e1:
		ex2 = new NullReferenceException();
		goto IL_08ef;
		IL_08fe:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_090c;
		IL_08ef:
		// not recovered: Method not found @186C100
		goto IL_08fe;
		IL_091a:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex4 = new ArgumentNullException();
		nint num3 = unchecked((nint)null);
		ArgumentNullException ex5 = ex4;
		// not recovered: Method not found @15D59B4
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_050d:
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj25 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [3CD87B0]
		object obj26 = 0;
		// not recovered: Method not found @1833988
		object[] array = default;
		bool flag18 = array == null;
		queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
		queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
		Result result2 = result;
		num = 0;
		epicAccountId2 = null;
		enumerator = enumerator3;
		obj11 = 0;
		queryExternalAccountMappingsOptions3 = (QueryExternalAccountMappingsOptions)enumerator3;
		ex = (NullReferenceException)(&enumerator);
		connectInterface2 = (ConnectInterface)(&enumerator);
		num2 = (nint)(&result2);
		connectInterface = connectInterface3;
		if (flag18)
		{
			goto IL_08fe;
		}
		Result result3 = default;
		bool flag19 = result3 == Result.Success;
		nint num4 = (nint)(&result2);
		IndexOutOfRangeException ex6 = default;
		if (!flag19)
		{
			nint num5 = (nint)array;
			// not recovered: Unmanaged memory load: [v685 @ X8_v59 (Il2CppClass<System.Object[]>)+40]
			num4 = 0;
			// not recovered: Method not found @1833984
			bool flag20 = ex6 == null;
			queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
			queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
			num = 0;
			epicAccountId2 = null;
			enumerator = enumerator3;
			obj11 = 0;
			queryExternalAccountMappingsOptions3 = (QueryExternalAccountMappingsOptions)enumerator3;
			ex = (NullReferenceException)(&enumerator);
			connectInterface2 = (ConnectInterface)(&enumerator);
			// not recovered: Unmanaged memory load: [v685 @ X8_v59 (Il2CppClass<System.Object[]>)+40]
			num2 = 0;
			connectInterface = connectInterface3;
			if (flag20)
			{
				goto IL_091a;
			}
		}
		bool flag21 = array.Length == 0;
		queryExternalAccountMappingsOptions = (QueryExternalAccountMappingsOptions)0;
		queryExternalAccountMappingsOptions2 = (QueryExternalAccountMappingsOptions)0;
		num = 0;
		epicAccountId2 = null;
		enumerator = enumerator3;
		obj11 = 0;
		queryExternalAccountMappingsOptions3 = (QueryExternalAccountMappingsOptions)enumerator3;
		ex = (NullReferenceException)(&enumerator);
		connectInterface2 = (ConnectInterface)(&enumerator);
		num2 = num4;
		connectInterface = connectInterface3;
		if (flag21)
		{
			goto IL_090c;
		}
		object obj27 = array + 32;
		obj27 = result3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE2630]
		object format = 0;
		Debug.LogErrorFormat((string)format, array);
		num = 0;
		obj17 = 8;
		goto IL_0a54;
		IL_08af:
		NullReferenceException ex7 = new NullReferenceException();
		epicAccountId2 = epicAccountId;
		goto IL_08c5;
		IL_090c:
		ex6 = new IndexOutOfRangeException();
		goto IL_091a;
		IL_08d3:
		IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
		goto IL_08e1;
		IL_08c5:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_08d3;
	}

	[Token(Token = "0x600009F")]
	[Address(RVA = "0x1BF955C", Offset = "0x1BF555C", Length = "0x794")]
	private unsafe void OnQueryExternalAccountMappingsCompleted(ref QueryExternalAccountMappingsCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		NullReferenceException ex = default;
		if (data.ResultCode__BackingField != Result.Success)
		{
			string text = ((Enum)(&ex)).ToString();
			// not recovered: Unmanaged memory load: [3CE2698]
			object obj = 0;
			string format = (string)obj + text;
			// not recovered: Unmanaged memory load: [3CD4F50]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v361 @ X20_v28+38]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v361 @ X20_v28+38]
			bool flag = (nint)0 == 0;
			object obj5 = !flag;
			if (obj5 == null)
			{
				throw new ArgumentNullException();
			}
			object obj6 = obj4;
			// not recovered: Unmanaged memory load: [v389 @ X0_v143+98]
			object args = 0;
			Debug.LogErrorFormat(format, (object[])args);
			return;
		}
		// not recovered: Unmanaged memory load: [3CE2690]
		object message = 0;
		Debug.Log(message);
		// not recovered: Unmanaged memory load: [3CE2680]
		object obj7 = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		// not recovered: Unmanaged memory load: [3CE2678]
		object obj8 = 0;
		object obj9 = obj8;
		bool flag2 = CachedFriends == null;
		System.__Canon value = null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		GetExternalAccountMappingsOptions getExternalAccountMappingsOptions = (GetExternalAccountMappingsOptions)0;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		Utf8String utf8String = null;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		Dictionary<System.__Canon, System.__Canon> dictionary2 = default;
		Dictionary<System.__Canon, System.__Canon> dictionary3 = default;
		Handle handle;
		object obj17 = default;
		Dictionary<System.__Canon, System.__Canon> dictionary4;
		Dictionary<System.__Canon, System.__Canon> dictionary5;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator7;
		object obj23;
		NullReferenceException ex3 = default;
		Handle handle3;
		IndexOutOfRangeException ex2 = default;
		Handle handle2;
		Utf8String utf8String2;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [3CE24F8]
			object obj10 = 0;
			obj9 = obj10;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)CachedFriends).Values;
			bool flag3 = values == null;
			value = null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			getExternalAccountMappingsOptions = (GetExternalAccountMappingsOptions)0;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			utf8String = null;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			dictionary2 = dictionary;
			if (!flag3)
			{
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator5 = values.GetEnumerator();
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj11 = 0;
				object obj12 = (object)(&enumerator2);
				// not recovered: Unmanaged memory load: [3CE2688]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [3CE26B0]
				object format2 = 0;
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj14 = 0;
				// not recovered: Unmanaged memory load: [3CE26A0]
				object format3 = 0;
				getExternalAccountMappingsOptions = (GetExternalAccountMappingsOptions)0;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
				utf8String = null;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator6 = default;
				enumerator4 = enumerator6;
				object[] array = default;
				Result result4 = default;
				ProductUserId productUserId2 = default;
				Result result5 = default;
				object obj16;
				while (enumerator3.MoveNext())
				{
					if (dictionary3 != null)
					{
						bool flag4 = (Handle)dictionary3._count == null;
						bool flag5 = !flag4;
						object obj15 = !flag5;
						handle = null;
						nint num;
						if (obj15 == null)
						{
							bool flag6 = dictionary3._count == 0;
							value = null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							obj16 = (object)(&enumerator2);
							enumerator3 = enumerator6;
							dictionary2 = dictionary;
							num = unchecked((nint)null);
							obj17 = 0;
							ex = (NullReferenceException)(&enumerator3);
							dictionary4 = null;
							handle = null;
							if (flag6)
							{
								goto IL_0fa9;
							}
							bool flag7 = ((ProductUserId)dictionary3._count).IsValid();
							bool flag8 = !flag7;
							object obj18 = !flag8;
							handle = null;
							num = unchecked((nint)null);
							if (obj18 != null)
							{
								continue;
							}
						}
						bool flag9 = dictionary3._entries == null;
						num = unchecked((nint)null);
						if (!flag9)
						{
							Result result = ((EpicAccountId)(object)dictionary3._entries).ToString(out utf8String);
							ProductUserId productUserId;
							Result result3;
							if (result != Result.Success)
							{
								// not recovered: Unknown call target operand: "SzArrayNew"
								// not recovered: Method not found @1833988
								bool flag10 = array == null;
								value = null;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								Result result2 = result;
								productUserId = (ProductUserId)(object)array;
								result3 = result;
								obj16 = (object)(&enumerator2);
								enumerator3 = enumerator6;
								dictionary2 = dictionary;
								num = unchecked((nint)null);
								obj17 = 0;
								ex = (NullReferenceException)(&enumerator3);
								dictionary4 = null;
								handle = (Handle)(&result2);
								if (!flag10)
								{
									bool flag11 = result4 == Result.Success;
									handle = (Handle)(&result2);
									if (!flag11)
									{
										nint num2 = (nint)array;
										// not recovered: Unmanaged memory load: [v1241 @ X8_v58 (Il2CppClass<System.Object[]>)+40]
										handle = (Handle)0;
										// not recovered: Method not found @1833984
										bool flag12 = ex2 == null;
										value = null;
										enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
										result2 = result;
										productUserId = (ProductUserId)(object)array;
										result3 = result4;
										obj16 = (object)(&enumerator2);
										enumerator3 = enumerator6;
										dictionary2 = dictionary;
										num = unchecked((nint)null);
										obj17 = 0;
										ex = (NullReferenceException)(&enumerator3);
										dictionary4 = null;
										// not recovered: Unmanaged memory load: [v1241 @ X8_v58 (Il2CppClass<System.Object[]>)+40]
										handle2 = (Handle)0;
										if (flag12)
										{
											goto IL_1005;
										}
									}
									bool flag13 = array.Length == 0;
									value = null;
									enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
									result2 = result;
									productUserId = (ProductUserId)(object)array;
									result3 = result4;
									obj16 = (object)(&enumerator2);
									enumerator3 = enumerator6;
									dictionary2 = dictionary;
									num = unchecked((nint)null);
									obj17 = 0;
									ex = (NullReferenceException)(&enumerator3);
									dictionary4 = null;
									if (!flag13)
									{
										object obj19 = array + 32;
										obj19 = result4;
										// not recovered: Method not found @1833880
										Debug.LogErrorFormat((string)format3, array);
										result2 = result;
										productUserId = (ProductUserId)(object)array;
										result3 = result4;
										num = unchecked((nint)null);
										continue;
									}
									goto IL_0fb7;
								}
								goto IL_0fc5;
							}
							_ = 0;
							_ = 0;
							// not recovered: Method not found @1833880
							object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref enumerator2, 16));
							// not recovered: Method not found @1833880
							bool flag14 = (object)ConnectHandle == null;
							value = null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							getExternalAccountMappingsOptions = (GetExternalAccountMappingsOptions)enumerator2;
							result3 = result;
							obj16 = (object)(&enumerator2);
							enumerator3 = enumerator6;
							enumerator4 = enumerator2;
							dictionary2 = dictionary;
							num = unchecked((nint)null);
							obj17 = 0;
							ex = (NullReferenceException)(&enumerator3);
							dictionary4 = null;
							utf8String2 = utf8String;
							if (flag14)
							{
								goto IL_1022;
							}
							ProductUserId externalAccountMapping = ConnectHandle.GetExternalAccountMapping(ref getExternalAccountMappingsOptions);
							if (externalAccountMapping != null)
							{
								bool flag15 = (object)externalAccountMapping == null;
								value = null;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								getExternalAccountMappingsOptions = (GetExternalAccountMappingsOptions)enumerator2;
								productUserId = externalAccountMapping;
								result3 = result;
								obj16 = (object)(&enumerator2);
								enumerator3 = enumerator6;
								enumerator4 = enumerator2;
								dictionary2 = dictionary;
								num = unchecked((nint)null);
								obj17 = 0;
								ex = (NullReferenceException)(&enumerator3);
								dictionary4 = null;
								handle3 = null;
								if (flag15)
								{
									goto IL_1069;
								}
								if (externalAccountMapping.IsValid())
								{
									bool flag16 = dictionary == null;
									value = null;
									enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
									getExternalAccountMappingsOptions = (GetExternalAccountMappingsOptions)enumerator2;
									productUserId = externalAccountMapping;
									result3 = result;
									obj16 = (object)(&enumerator2);
									enumerator3 = enumerator6;
									enumerator4 = enumerator2;
									dictionary2 = dictionary;
									num = unchecked((nint)null);
									obj17 = 0;
									ex = (NullReferenceException)(&enumerator3);
									dictionary5 = null;
									obj9 = 0;
									if (!flag16)
									{
										// not recovered: Unmanaged memory load: [3CE2670]
										object obj21 = 0;
										nint num3 = (nint)obj21;
										dictionary.Add((System.__Canon)(object)dictionary3._entries, (System.__Canon)(object)externalAccountMapping);
										getExternalAccountMappingsOptions = (GetExternalAccountMappingsOptions)enumerator2;
										productUserId = externalAccountMapping;
										result3 = result;
										enumerator4 = enumerator2;
										num = (nint)externalAccountMapping;
										continue;
									}
									goto IL_10b6;
								}
							}
							// not recovered: Unknown call target operand: "SzArrayNew"
							num = (nint)obj13;
							// not recovered: Method not found @1F2BB34
							bool flag17 = (object)productUserId2 == null;
							value = null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							getExternalAccountMappingsOptions = (GetExternalAccountMappingsOptions)enumerator2;
							productUserId = productUserId2;
							result3 = result;
							obj16 = (object)(&enumerator2);
							enumerator3 = enumerator6;
							enumerator4 = enumerator2;
							dictionary2 = dictionary;
							obj17 = 0;
							ex = (NullReferenceException)(&enumerator3);
							dictionary4 = null;
							utf8String2 = (Utf8String)3;
							if (flag17)
							{
								goto IL_1030;
							}
							bool flag18 = result5 == Result.Success;
							utf8String2 = (Utf8String)3;
							if (!flag18)
							{
								nint num4 = (nint)productUserId2;
								// not recovered: Unmanaged memory load: [v1473 @ X8_v53 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+40]
								handle3 = (Handle)0;
								// not recovered: Method not found @1833984
								bool flag19 = ex3 == null;
								// not recovered: Unmanaged memory load: [v1473 @ X8_v53 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+40]
								utf8String2 = (Utf8String)0;
								value = null;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								getExternalAccountMappingsOptions = (GetExternalAccountMappingsOptions)enumerator2;
								productUserId = productUserId2;
								result3 = result5;
								obj16 = (object)(&enumerator2);
								enumerator3 = enumerator6;
								enumerator4 = enumerator2;
								dictionary2 = dictionary;
								obj17 = 0;
								ex = (NullReferenceException)(&enumerator3);
								dictionary4 = null;
								if (flag19)
								{
									goto IL_1077;
								}
							}
							// not recovered: Unmanaged memory load: [v1363 @ X0_v110 (Epic.OnlineServices.ProductUserId)+18]
							bool flag20 = (nint)0 == 0;
							value = null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							getExternalAccountMappingsOptions = (GetExternalAccountMappingsOptions)enumerator2;
							productUserId = productUserId2;
							result3 = result5;
							obj16 = (object)(&enumerator2);
							enumerator3 = enumerator6;
							enumerator4 = enumerator2;
							dictionary2 = dictionary;
							obj17 = 0;
							ex = (NullReferenceException)(&enumerator3);
							dictionary4 = null;
							if (!flag20)
							{
								object obj22 = productUserId2 + 32;
								obj22 = result5;
								// not recovered: Method not found @1833880
								Debug.LogWarningFormat((string)format2, (object[])(object)productUserId2);
								getExternalAccountMappingsOptions = (GetExternalAccountMappingsOptions)enumerator2;
								productUserId = productUserId2;
								result3 = result5;
								enumerator4 = enumerator2;
								num = unchecked((nint)null);
								continue;
							}
							goto IL_103e;
						}
					}
					else
					{
						NullReferenceException ex4 = new NullReferenceException();
						handle = null;
					}
					NullReferenceException ex5 = new NullReferenceException();
					value = null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					obj16 = (object)(&enumerator2);
					enumerator3 = enumerator6;
					dictionary2 = dictionary;
					obj17 = 0;
					ex = (NullReferenceException)(&enumerator3);
					dictionary4 = null;
					goto IL_0f9b;
				}
				// not recovered: Method not found @27B0764
				value = null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				obj16 = (object)(&enumerator2);
				enumerator3 = enumerator6;
				dictionary2 = dictionary;
				obj17 = 0;
				ex = (NullReferenceException)(&enumerator3);
				enumerator7 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				obj9 = 0;
				obj23 = 9;
				goto IL_129c;
			}
		}
		goto IL_10a0;
		IL_0fd3:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0fe1;
		IL_10c4:
		// not recovered: Method not found @186C100
		object obj24;
		OutOfMemoryException ex7;
		if ((nint)obj9 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			enumerator7 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)1;
			obj24 = obj17;
		}
		else
		{
			bool flag21 = (nint)obj9 != 1;
			OutOfMemoryException ex8 = default;
			ex7 = ex8;
			if (flag21)
			{
				goto IL_1279;
			}
			// not recovered: Method not found @3AE3D70
			object obj25 = default;
			obj24 = obj25;
			// not recovered: Method not found @3AE3D80
			obj17 = obj25;
			enumerator7 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)dictionary5;
		}
		// not recovered: Method not found @27B0764
		bool flag22 = obj24 == null;
		object obj26 = !flag22;
		if (obj26 == null)
		{
			obj9 = 0;
			obj23 = 0;
			goto IL_129c;
		}
		OutOfMemoryException ex9 = new OutOfMemoryException();
		obj9 = 0;
		ex7 = ex9;
		goto IL_1279;
		IL_1022:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_1030;
		IL_1069:
		ex3 = new NullReferenceException();
		goto IL_1077;
		IL_104c:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex11 = new ArgumentNullException();
		handle3 = null;
		goto IL_1069;
		IL_103e:
		IndexOutOfRangeException ex12 = new IndexOutOfRangeException();
		goto IL_104c;
		IL_0fc5:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_0fd3;
		IL_10a0:
		NullReferenceException ex14 = new NullReferenceException();
		dictionary5 = dictionary3;
		goto IL_10b6;
		IL_1030:
		NullReferenceException ex15 = new NullReferenceException();
		goto IL_103e;
		IL_0fef:
		ex2 = new IndexOutOfRangeException();
		handle2 = handle;
		goto IL_1005;
		IL_0fa9:
		NullReferenceException ex16 = new NullReferenceException();
		goto IL_0fb7;
		IL_0f9b:
		NullReferenceException ex17 = new NullReferenceException();
		goto IL_0fa9;
		IL_1077:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex18 = new ArgumentNullException();
		dictionary3 = dictionary4;
		obj9 = 0;
		goto IL_10a0;
		IL_10b6:
		NullReferenceException ex19 = new NullReferenceException();
		goto IL_10c4;
		IL_1005:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex20 = new ArgumentNullException();
		utf8String2 = null;
		goto IL_1022;
		IL_129c:
		bool flag23 = enumerator7 == (Dictionary<System.__Canon, System.__Canon>.Enumerator)(object)0;
		object obj27 = !flag23;
		dictionary5 = (Dictionary<System.__Canon, System.__Canon>)enumerator7;
		ex19 = (NullReferenceException)(object)dictionary2;
		if (obj27 == null)
		{
			if ((nint)obj23 != 9)
			{
				bool flag24 = obj23 == null;
				object obj28 = !flag24;
				if (obj28 != null)
				{
					return;
				}
			}
			bool flag25 = dictionary2 == null;
			dictionary3 = (Dictionary<System.__Canon, System.__Canon>)enumerator7;
			if (flag25)
			{
				goto IL_10a0;
			}
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator8 = dictionary2.GetEnumerator();
			// not recovered: Unmanaged memory load: [3CE2508]
			ProductUserId productUserId = (ProductUserId)0;
			// not recovered: Unmanaged memory load: [3CE2528]
			Result result3 = Result.Success;
			// not recovered: Unmanaged memory load: [3CE26A8]
			object obj16 = 0;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator9 = default;
			Dictionary<System.__Canon, System.__Canon> dictionary6 = default;
			Dictionary<System.__Canon, System.__Canon> dictionary7 = default;
			object obj30 = default;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator10;
			while (enumerator.MoveNext())
			{
				bool flag26 = CachedFriends == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator9;
				enumerator10 = enumerator7;
				enumerator4 = enumerator9;
				obj17 = 0;
				ex = (NullReferenceException)(&enumerator);
				dictionary4 = null;
				handle = null;
				if (flag26)
				{
					goto IL_0f9b;
				}
				nint num3 = (nint)productUserId;
				nint num;
				if (((Dictionary<System.__Canon, System.__Canon>)(object)CachedFriends).TryGetValue((System.__Canon)enumerator7, out value))
				{
					bool flag27 = value == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator9;
					enumerator10 = enumerator7;
					enumerator4 = enumerator9;
					num = (nint)(&value);
					obj17 = 0;
					ex = (NullReferenceException)(&enumerator);
					dictionary4 = null;
					handle = (Handle)enumerator7;
					if (!flag27)
					{
						object obj29 = value + 32;
						obj29 = dictionary6;
						// not recovered: Method not found @1833880
						num = (nint)(&value);
						continue;
					}
					goto IL_0fe1;
				}
				// not recovered: Unknown call target operand: "SzArrayNew"
				num = ((Result*)(int)result3)->value__;
				// not recovered: Method not found @1F2BB34
				bool flag28 = dictionary7 == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator9;
				enumerator10 = enumerator7;
				enumerator4 = enumerator9;
				obj17 = 0;
				ex = (NullReferenceException)(&enumerator);
				dictionary4 = null;
				handle = (Handle)3;
				if (flag28)
				{
					goto IL_0fd3;
				}
				bool flag29 = obj30 == null;
				handle = (Handle)3;
				if (!flag29)
				{
					nint num5 = (nint)dictionary7;
					// not recovered: Unmanaged memory load: [v1409 @ X8_v21 (Il2CppClass<System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>>)+40]
					utf8String2 = (Utf8String)0;
					// not recovered: Method not found @1833984
					bool flag30 = ex12 == null;
					// not recovered: Unmanaged memory load: [v1409 @ X8_v21 (Il2CppClass<System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>>)+40]
					handle = (Handle)0;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator9;
					enumerator10 = enumerator7;
					enumerator4 = enumerator9;
					obj17 = 0;
					ex = (NullReferenceException)(&enumerator);
					dictionary4 = null;
					if (flag30)
					{
						goto IL_104c;
					}
				}
				bool flag31 = dictionary7._entries == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator9;
				enumerator10 = enumerator7;
				enumerator4 = enumerator9;
				obj17 = 0;
				ex = (NullReferenceException)(&enumerator);
				dictionary4 = null;
				if (!flag31)
				{
					object obj31 = dictionary7 + 32;
					obj31 = obj30;
					// not recovered: Method not found @1833880
					Debug.LogErrorFormat((string)obj16, (object[])(object)dictionary7);
					num = unchecked((nint)null);
					continue;
				}
				goto IL_0fef;
			}
			// not recovered: Method not found @27AFA94
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator9;
			enumerator10 = enumerator7;
			enumerator4 = enumerator9;
			obj17 = 0;
			ex = (NullReferenceException)(&enumerator);
			dictionary5 = null;
			obj9 = 0;
			ex19 = (NullReferenceException)(&enumerator);
		}
		goto IL_10c4;
		IL_0fe1:
		NullReferenceException ex21 = new NullReferenceException();
		goto IL_0fef;
		IL_1279:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0fb7:
		IndexOutOfRangeException ex22 = new IndexOutOfRangeException();
		goto IL_0fc5;
	}

	[Token(Token = "0x60000A0")]
	[Address(RVA = "0x1BF9CF0", Offset = "0x1BF5CF0", Length = "0x1BC")]
	public unsafe void SearchFriendList(string displayName)
	{
		bool flag = CachedSearchResults == null;
		System.__Canon _Canon2 = default;
		System.__Canon _Canon = _Canon2;
		string text2 = default;
		string text = text2;
		object obj3 = default;
		NullReferenceException ex4 = default;
		NullReferenceException ex5;
		if (!flag)
		{
			// not recovered: Method not found @26BF84C
			CachedSearchResultsDirty = true;
			bool flag2 = CachedFriends == null;
			_Canon = _Canon2;
			text = null;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CE24F8]
				object obj = 0;
				text = (string)obj;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)CachedFriends).Values;
				bool flag3 = values == null;
				_Canon = _Canon2;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CE25A0]
					object obj2 = 0;
					Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = values.GetEnumerator();
					Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = default;
					Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
					Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4;
					while (enumerator2.MoveNext())
					{
						if (_Canon2 != null)
						{
							// not recovered: Unmanaged memory load: [v51 @ stack_-58 (System.__Canon)+28]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v51 @ stack_-58 (System.__Canon)+28]
								bool flag4 = ((string)0).Contains(text2);
								bool flag5 = !flag4;
								nint num = unchecked((nint)null);
								if (flag5)
								{
									continue;
								}
								bool flag6 = CachedSearchResults == null;
								num = unchecked((nint)null);
								if (!flag6)
								{
									Dictionary<EpicAccountId, FriendData> cachedSearchResults = CachedSearchResults;
									// not recovered: Unmanaged memory load: [v51 @ stack_-58 (System.__Canon)+18]
									((Dictionary<System.__Canon, System.__Canon>)(object)cachedSearchResults).Add((System.__Canon)0, _Canon2);
									num = (nint)_Canon2;
									continue;
								}
								goto IL_0208;
							}
						}
						else
						{
							NullReferenceException ex = new NullReferenceException();
						}
						NullReferenceException ex2 = new NullReferenceException();
						goto IL_0208;
						IL_0208:
						NullReferenceException ex3 = new NullReferenceException();
						_Canon = null;
						enumerator2 = enumerator3;
						obj3 = 0;
						enumerator4 = enumerator3;
						ex4 = (NullReferenceException)(&enumerator2);
						text = null;
						goto IL_0242;
					}
					// not recovered: Method not found @27B0764
					_Canon = null;
					enumerator2 = enumerator3;
					obj3 = 0;
					enumerator4 = enumerator3;
					ex4 = (NullReferenceException)(&enumerator2);
					text = null;
					ex5 = (NullReferenceException)(&enumerator2);
					goto IL_01c3;
				}
			}
		}
		goto IL_0242;
		IL_0242:
		ex5 = new NullReferenceException();
		goto IL_0250;
		IL_0250:
		// not recovered: Method not found @186C100
		object obj4;
		OutOfMemoryException ex6;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			_Canon = (System.__Canon)1;
			obj4 = obj3;
		}
		else
		{
			bool flag7 = (nint)text != 1;
			OutOfMemoryException ex7 = default;
			ex6 = ex7;
			if (flag7)
			{
				goto IL_03ae;
			}
			// not recovered: Method not found @3AE3D70
			object obj5 = default;
			obj4 = obj5;
			// not recovered: Method not found @3AE3D80
			obj3 = obj5;
		}
		// not recovered: Method not found @27B0764
		bool flag8 = obj4 == null;
		text = null;
		ex5 = ex4;
		if (flag8)
		{
			goto IL_01c3;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		text = null;
		ex6 = ex8;
		goto IL_03ae;
		IL_01c3:
		bool flag9 = _Canon == null;
		object obj6 = !flag9;
		if (obj6 == null)
		{
			return;
		}
		goto IL_0250;
		IL_03ae:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x1BF9EAC", Offset = "0x1BF5EAC", Length = "0xC8")]
	public void QueryUserInfo(string displayName, OnFriendsCallback QueryUserInfoCompleted)
	{
		// not recovered: Method not found @26BF84C
		CachedSearchResultsDirty = true;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v92 @ X0_v11+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v69 @ X8_v9+8]
		IntPtr intPtr = default;
		QueryUserInfo((EpicAccountId)0, displayName, (OnFriendsCallback)(nint)intPtr);
	}

	[Token(Token = "0x60000A2")]
	[Address(RVA = "0x1BF9F74", Offset = "0x1BF5F74", Length = "0x110")]
	public unsafe void QueryUserInfo(EpicAccountId localUserId, string displayName, OnFriendsCallback QueryUserInfoCompleted)
	{
		// not recovered: Unmanaged memory load: [3CE26C0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE26B8]
		object obj2 = 0;
		// not recovered: Method not found @1833880
		Utf8String utf8String = displayName;
		QueryUserInfoByDisplayNameOptions queryUserInfoByDisplayNameOptions = default;
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref queryUserInfoByDisplayNameOptions, 8));
		// not recovered: Method not found @1833880
		OnQueryUserInfoByDisplayNameCallback completionDelegate = new OnQueryUserInfoByDisplayNameCallback(this, (IntPtr)obj2);
		QueryUserInfoByDisplayNameOptions options = default;
		UserInfoHandle.QueryUserInfoByDisplayName(ref options, null, completionDelegate);
	}

	[Token(Token = "0x60000A3")]
	[Address(RVA = "0x1BFA084", Offset = "0x1BF6084", Length = "0x294")]
	private unsafe void QueryUserInfoByDisplaynameCompleted(ref QueryUserInfoByDisplayNameCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object[] array = default;
		EpicAccountId epicAccountId;
		IndexOutOfRangeException ex = default;
		EpicAccountId epicAccountId2;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Method not found @1833988
			bool flag = array == null;
			object obj3 = default;
			epicAccountId = (EpicAccountId)(&obj3);
			if (!flag)
			{
				object obj4 = default;
				bool flag2 = obj4 == null;
				epicAccountId = (EpicAccountId)(&obj3);
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v163 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
					epicAccountId = (EpicAccountId)0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					// not recovered: Unmanaged memory load: [v163 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
					epicAccountId2 = (EpicAccountId)0;
					if (flag3)
					{
						goto IL_03cb;
					}
				}
				if (array.Length != 0)
				{
					object obj5 = array + 32;
					obj5 = obj4;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE26D0]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					return;
				}
				goto IL_03b5;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2528]
			object obj6 = 0;
			nint num2 = (nint)obj6;
			// not recovered: Method not found @1F2BB34
			bool flag4 = array == null;
			epicAccountId = (EpicAccountId)3;
			if (!flag4)
			{
				object obj7 = default;
				bool flag5 = obj7 == null;
				epicAccountId = (EpicAccountId)3;
				if (!flag5)
				{
					nint num3 = (nint)array;
					// not recovered: Unmanaged memory load: [v189 @ X8_v26 (Il2CppClass<System.Object[]>)+40]
					epicAccountId = (EpicAccountId)0;
					// not recovered: Method not found @1833984
					bool flag6 = ex == null;
					// not recovered: Unmanaged memory load: [v189 @ X8_v26 (Il2CppClass<System.Object[]>)+40]
					epicAccountId2 = (EpicAccountId)0;
					if (flag6)
					{
						goto IL_03cb;
					}
				}
				if (array.Length == 0)
				{
					goto IL_03b5;
				}
				object obj8 = array + 32;
				obj8 = obj7;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE26C8]
				object format2 = 0;
				Debug.LogFormat((string)format2, array);
				// not recovered: Unmanaged memory load: [3CE25A8]
				object obj9 = 0;
				object obj10 = new object();
				string text = data.DisplayName__BackingField;
				bool flag7 = obj10 == null;
				num2 = unchecked((nint)null);
				epicAccountId = null;
				if (!flag7)
				{
					object obj11 = obj10 + 40;
					obj11 = text;
					// not recovered: Method not found @1833880
					_ = 0;
					object obj12 = obj10 + 16;
					obj12 = data.LocalUserId__BackingField;
					// not recovered: Method not found @1833880
					epicAccountId = data.TargetUserId__BackingField;
					object obj13 = obj10 + 24;
					obj13 = data.TargetUserId__BackingField;
					// not recovered: Method not found @1833880
					bool flag8 = CachedSearchResults == null;
					num2 = unchecked((nint)null);
					if (!flag8)
					{
						Dictionary<EpicAccountId, FriendData> cachedSearchResults = CachedSearchResults;
						// not recovered: Unmanaged memory load: [v232 @ X0_v24 (System.Object)+18]
						((Dictionary<System.__Canon, System.__Canon>)(object)cachedSearchResults).Add((System.__Canon)0, (System.__Canon)obj10);
						CachedSearchResultsDirty = true;
						return;
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_03b5;
		IL_03cb:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_03b5:
		ex = new IndexOutOfRangeException();
		epicAccountId2 = epicAccountId;
		goto IL_03cb;
	}

	[Token(Token = "0x60000A4")]
	[Address(RVA = "0x1BFA318", Offset = "0x1BF6318", Length = "0x1A4")]
	public unsafe void AddFriend(EpicAccountId friendUserId)
	{
		if (friendUserId.IsValid())
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v152 @ X0_v16+98]
			object obj3 = 0;
			// not recovered: Method not found @1833880
			object obj5 = default;
			object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 8));
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE2518]
			object obj6 = 0;
			object obj7 = default;
			OnSendInviteCallback onSendInviteCallback = new OnSendInviteCallback(this, (IntPtr)obj7);
			// not recovered: Unmanaged memory load: [3CE26D8]
			obj7 = 0;
			onSendInviteCallback._002Ector(this, (IntPtr)obj7);
			SendInviteOptions options = default;
			FriendsHandle.SendInvite(ref options, null, onSendInviteCallback);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE26E0]
			object message = 0;
			Debug.LogError(message);
		}
	}

	[Token(Token = "0x60000A5")]
	[Address(RVA = "0x1BFA4BC", Offset = "0x1BF64BC", Length = "0x184")]
	private unsafe void SendInviteCompleted(ref SendInviteCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			object obj4;
			object obj5 = default;
			IndexOutOfRangeException ex = default;
			object obj6;
			if (array != null)
			{
				object obj3 = default;
				bool flag = obj3 == null;
				obj4 = (object)(&obj5);
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v128 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
					obj4 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v128 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					if (flag2)
					{
						goto IL_01b8;
					}
				}
				if (array.Length != 0)
				{
					object obj7 = array + 32;
					obj7 = obj3;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE26E8]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj4 = (object)(&obj5);
			}
			ex = new IndexOutOfRangeException();
			obj6 = obj4;
			goto IL_01b8;
		}
		// not recovered: Unmanaged memory load: [3CE26F0]
		object message = 0;
		Debug.Log(message);
		QueryFriends(data.LocalUserId__BackingField, null);
		return;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60000A6")]
	[Address(RVA = "0x1BF88D4", Offset = "0x1BF48D4", Length = "0x1E0")]
	public unsafe void QueryUserInfo(EpicAccountId targetUserId, OnFriendsCallback QueryUserInfoCompleted)
	{
		if (targetUserId.IsValid())
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v179 @ X0_v18+98]
			object obj3 = 0;
			// not recovered: Method not found @1833880
			object obj5 = default;
			object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 8));
			// not recovered: Method not found @1833880
			object obj6 = this + 96;
			obj6 = QueryUserInfoCompleted;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE2600]
			object obj7 = 0;
			object obj8 = default;
			OnQueryUserInfoCallback completionDelegate = new OnQueryUserInfoCallback(this, (IntPtr)obj8);
			// not recovered: Unmanaged memory load: [3CE25F8]
			obj8 = 0;
			QueryUserInfoOptions options = default;
			UserInfoHandle.QueryUserInfo(ref options, null, completionDelegate);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2608]
			object message = 0;
			Debug.LogError(message);
			if (QueryUserInfoCompleted != null)
			{
				IntPtr method_code = ((Delegate)QueryUserInfoCompleted).method_code;
				IntPtr method = ((Delegate)QueryUserInfoCompleted).method;
				IntPtr invoke_impl = ((Delegate)QueryUserInfoCompleted).invoke_impl;
				// not recovered: Indirect jump: v112 @ X3_v3 (System.IntPtr) (should have been resolved before IL gen)
			}
		}
	}

	[Token(Token = "0x60000A7")]
	[Address(RVA = "0x1BFA640", Offset = "0x1BF6640", Length = "0x454")]
	private unsafe void OnQueryUserInfoCompleted(ref QueryUserInfoCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		CopyUserInfoOptions options = default;
		OnFriendsCallback queryUserInfoCallback;
		if (data.ResultCode__BackingField != Result.Success)
		{
			string text = ((Enum)(&options)).ToString();
			// not recovered: Unmanaged memory load: [3CE26F8]
			object obj = 0;
			string format = (string)obj + text;
			// not recovered: Unmanaged memory load: [3CD4F50]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v287 @ X22_v10+38]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v287 @ X22_v10+38]
			bool flag = (nint)0 == 0;
			object obj5 = !flag;
			if (obj5 == null)
			{
				throw new ArgumentNullException();
			}
			object obj6 = obj4;
			// not recovered: Unmanaged memory load: [v322 @ X0_v70+98]
			object args = 0;
			Debug.LogErrorFormat(format, (object[])args);
			queryUserInfoCallback = QueryUserInfoCallback;
			if (QueryUserInfoCallback != null)
			{
				Result result = data.ResultCode__BackingField;
				CopyUserInfoOptions copyUserInfoOptions = (CopyUserInfoOptions)0;
				goto IL_0706;
			}
			return;
		}
		// not recovered: Unmanaged memory load: [3CE2718]
		object message = 0;
		Debug.Log(message);
		OnFriendsCallback queryUserInfoCallback2 = QueryUserInfoCallback;
		if (QueryUserInfoCallback != null)
		{
			nint method = ((Delegate)queryUserInfoCallback2).method;
			// not recovered: Indirect call: v291.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Method not found @1833880
		System.__Canon _Canon = (System.__Canon)(object)data.TargetUserId__BackingField;
		object obj8 = default;
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj8, 8));
		// not recovered: Method not found @1833880
		IndexOutOfRangeException ex = default;
		if ((object)UserInfoHandle != null)
		{
			Result result2 = UserInfoHandle.CopyUserInfo(ref options, out var outUserInfo);
			if (result2 != Result.Success)
			{
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj9 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj10 = 0;
				// not recovered: Method not found @1833988
				object[] array = default;
				bool flag2 = array == null;
				object obj11 = 0;
				nint method = (nint)(&outUserInfo);
				object obj12 = default;
				_Canon = (System.__Canon)(&obj12);
				if (!flag2)
				{
					object obj13 = default;
					bool flag3 = obj13 == null;
					System.__Canon _Canon2 = (System.__Canon)(&obj12);
					if (!flag3)
					{
						nint num = (nint)array;
						// not recovered: Unmanaged memory load: [v454 @ X8_v40 (Il2CppClass<System.Object[]>)+40]
						_Canon2 = (System.__Canon)0;
						// not recovered: Method not found @1833984
						bool flag4 = ex == null;
						obj11 = 0;
						method = (nint)(&outUserInfo);
						// not recovered: Unmanaged memory load: [v454 @ X8_v40 (Il2CppClass<System.Object[]>)+40]
						_Canon = (System.__Canon)0;
						if (flag4)
						{
							goto IL_06b3;
						}
					}
					bool flag5 = array.Length == 0;
					obj11 = 0;
					method = (nint)(&outUserInfo);
					_Canon = _Canon2;
					if (flag5)
					{
						goto IL_06a5;
					}
					object obj14 = array + 32;
					obj14 = obj13;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2700]
					object format2 = 0;
					Debug.LogErrorFormat((string)format2, array);
					queryUserInfoCallback = QueryUserInfoCallback;
					bool flag6 = QueryUserInfoCallback == null;
					object obj15 = !flag6;
					obj11 = 0;
					CopyUserInfoOptions copyUserInfoOptions = (CopyUserInfoOptions)data.LocalUserId__BackingField;
					Result result = result2;
					if (obj15 == null)
					{
						return;
					}
					goto IL_0706;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CE25A8]
				object obj16 = 0;
				object obj17 = new object();
				bool flag7 = obj17 == null;
				object obj11 = 0;
				nint method = (nint)(&outUserInfo);
				_Canon = null;
				if (!flag7)
				{
					object obj18 = obj17 + 16;
					obj18 = data.LocalUserId__BackingField;
					// not recovered: Method not found @1833880
					object obj19 = obj17 + 24;
					obj19 = data.TargetUserId__BackingField;
					// not recovered: Method not found @1833880
					Utf8String utf8String2 = default;
					Utf8String utf8String = (((UserInfoData)outUserInfo != (UserInfoData)(object)0) ? utf8String2 : null);
					string text2 = utf8String;
					object obj20 = obj17 + 40;
					obj20 = text2;
					// not recovered: Method not found @1833880
					bool flag8 = CachedFriends == null;
					obj11 = 0;
					method = (nint)(&outUserInfo);
					_Canon = (System.__Canon)(object)text2;
					if (!flag8)
					{
						// not recovered: Unmanaged memory load: [3CE2508]
						object obj21 = 0;
						_Canon = (System.__Canon)obj19;
						obj11 = obj21;
						if (((Dictionary<System.__Canon, System.__Canon>)(object)CachedFriends).TryGetValue((System.__Canon)obj19, out System.__Canon value))
						{
							// not recovered: Unmanaged memory load: [3CE2710]
							object message2 = 0;
							Debug.Log(message2);
							bool flag9 = value == null;
							method = (nint)(&value);
							_Canon = null;
							if (!flag9)
							{
								_Canon = (System.__Canon)obj18;
								object obj22 = value + 16;
								obj22 = obj18;
								// not recovered: Method not found @1833880
								bool flag10 = value == null;
								method = (nint)(&value);
								if (!flag10)
								{
									object obj23 = value + 40;
									obj23 = obj20;
									// not recovered: Method not found @1833880
									CachedFriendsDirty = true;
									goto IL_0653;
								}
							}
						}
						else
						{
							bool flag11 = CachedFriends == null;
							method = (nint)(&value);
							if (!flag11)
							{
								// not recovered: Unmanaged memory load: [3CE25A0]
								object obj24 = 0;
								obj11 = obj24;
								Dictionary<EpicAccountId, FriendData> cachedFriends = CachedFriends;
								// not recovered: Unmanaged memory load: [v378 @ X0_v26 (System.Object)+18]
								((Dictionary<System.__Canon, System.__Canon>)(object)cachedFriends).Add((System.__Canon)0, (System.__Canon)obj17);
								// not recovered: Unmanaged memory load: [3CE2708]
								object message3 = 0;
								CachedFriendsDirty = true;
								Debug.Log(message3);
								goto IL_0653;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_06a5;
		IL_0706:
		// not recovered: Indirect call: v175.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
		return;
		IL_0653:
		queryUserInfoCallback = QueryUserInfoCallback;
		if (QueryUserInfoCallback != null)
		{
			CopyUserInfoOptions copyUserInfoOptions = (CopyUserInfoOptions)data.LocalUserId__BackingField;
			Result result = Result.Success;
			goto IL_0706;
		}
		return;
		IL_06a5:
		ex = new IndexOutOfRangeException();
		goto IL_06b3;
		IL_06b3:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60000A8")]
	[Address(RVA = "0x1BFAA94", Offset = "0x1BF6A94", Length = "0x248")]
	public void ShowFriendsOverlay(OnFriendsCallback ShowFriendsOverlayCompleted)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v116 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v90 @ X8_v8+38]
		if ((Handle)0 == null)
		{
			// not recovered: Unmanaged memory load: [3CE2730]
			object message = 0;
			Debug.Log(message);
			return;
		}
		object obj4 = this + 80;
		obj4 = ShowFriendsOverlayCompleted;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v182 @ X0_v20+98]
		object obj6 = 0;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance3 = EOSManager.Instance;
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v202 @ X0_v27+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v92 @ X8_v17+38]
		UIInterface uIInterface = ((PlatformInterface)0).GetUIInterface();
		// not recovered: Unmanaged memory load: [3CE2728]
		object obj9 = 0;
		object obj10 = default;
		OnShowFriendsCallback completionDelegate = new OnShowFriendsCallback(this, (IntPtr)obj10);
		// not recovered: Unmanaged memory load: [3CE2720]
		obj10 = 0;
		ShowFriendsOptions options = default;
		uIInterface.ShowFriends(ref options, null, completionDelegate);
	}

	[Token(Token = "0x60000A9")]
	[Address(RVA = "0x1BFACDC", Offset = "0x1BF6CDC", Length = "0x1BC")]
	private unsafe void OnShowFriendsCallback(ref ShowFriendsCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			object obj = default;
			string text = ((Enum)(&obj)).ToString();
			// not recovered: Unmanaged memory load: [3CE2740]
			object obj2 = 0;
			string format = (string)obj2 + text;
			// not recovered: Unmanaged memory load: [3CD4F50]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v151 @ X22_v4+38]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v151 @ X22_v4+38]
			bool flag = (nint)0 == 0;
			object obj6 = !flag;
			if (obj6 == null)
			{
				throw new ArgumentNullException();
			}
			object obj7 = obj5;
			// not recovered: Unmanaged memory load: [v165 @ X0_v16+98]
			object args = 0;
			Debug.LogErrorFormat(format, (object[])args);
			OnFriendsCallback showFriendsOverlayCallback = ShowFriendsOverlayCallback;
			if (ShowFriendsOverlayCallback != null)
			{
				// not recovered: Indirect call: v86.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2738]
			object message = 0;
			Debug.Log(message);
			OnFriendsCallback showFriendsOverlayCallback2 = ShowFriendsOverlayCallback;
			if (ShowFriendsOverlayCallback != null)
			{
				IntPtr method_code = ((Delegate)showFriendsOverlayCallback2).method_code;
				IntPtr method = ((Delegate)showFriendsOverlayCallback2).method;
				IntPtr invoke_impl = ((Delegate)showFriendsOverlayCallback2).invoke_impl;
				// not recovered: Indirect jump: v114 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
			}
		}
	}

	[Token(Token = "0x60000AA")]
	[Address(RVA = "0x1BFAE98", Offset = "0x1BF6E98", Length = "0x198")]
	public void HideFriendsOverlay(OnFriendsCallback HideFriendsOverlayCompleted)
	{
		object obj = this + 88;
		obj = HideFriendsOverlayCompleted;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v108 @ X0_v13+98]
		object obj4 = 0;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v152 @ X0_v20+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CE2750]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CE2748]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v87 @ X8_v13+38]
		UIInterface uIInterface = ((PlatformInterface)0).GetUIInterface();
		OnHideFriendsCallback completionDelegate = new OnHideFriendsCallback(this, (IntPtr)obj8);
		HideFriendsOptions options = default;
		uIInterface.HideFriends(ref options, null, completionDelegate);
	}

	[Token(Token = "0x60000AB")]
	[Address(RVA = "0x1BFB030", Offset = "0x1BF7030", Length = "0x1BC")]
	private unsafe void OnHideFriendsCallback(ref HideFriendsCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			object obj = default;
			string text = ((Enum)(&obj)).ToString();
			// not recovered: Unmanaged memory load: [3CE2760]
			object obj2 = 0;
			string format = (string)obj2 + text;
			// not recovered: Unmanaged memory load: [3CD4F50]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v151 @ X22_v4+38]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v151 @ X22_v4+38]
			bool flag = (nint)0 == 0;
			object obj6 = !flag;
			if (obj6 == null)
			{
				throw new ArgumentNullException();
			}
			object obj7 = obj5;
			// not recovered: Unmanaged memory load: [v165 @ X0_v16+98]
			object args = 0;
			Debug.LogErrorFormat(format, (object[])args);
			OnFriendsCallback hideFriendsOverlayCallback = HideFriendsOverlayCallback;
			if (HideFriendsOverlayCallback != null)
			{
				// not recovered: Indirect call: v86.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2758]
			object message = 0;
			Debug.Log(message);
			OnFriendsCallback hideFriendsOverlayCallback2 = HideFriendsOverlayCallback;
			if (HideFriendsOverlayCallback != null)
			{
				IntPtr method_code = ((Delegate)hideFriendsOverlayCallback2).method_code;
				IntPtr method = ((Delegate)hideFriendsOverlayCallback2).method;
				IntPtr invoke_impl = ((Delegate)hideFriendsOverlayCallback2).invoke_impl;
				// not recovered: Indirect jump: v114 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
			}
		}
	}

	[Token(Token = "0x60000AC")]
	[Address(RVA = "0x1BFB1EC", Offset = "0x1BF71EC", Length = "0x260")]
	public void SubscribeToFriendUpdates(EpicAccountId userId)
	{
		bool flag = userId == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null && userId.IsValid())
		{
			UnsubscribeFromFriendUpdates(userId);
			// not recovered: Unmanaged memory load: [3CE2780]
			object obj2 = 0;
			object obj3 = default;
			OnFriendsUpdateCallback friendsUpdateHandler = new OnFriendsUpdateCallback(this, (IntPtr)obj3);
			// not recovered: Unmanaged memory load: [3CE2770]
			obj3 = 0;
			AddNotifyFriendsUpdateOptions options = default;
			ulong num = FriendsHandle.AddNotifyFriendsUpdate(ref options, null, friendsUpdateHandler);
			if (num != 0)
			{
				((Dictionary<System.__Canon, ulong>)(object)FriendNotifications)[(System.__Canon)(object)userId] = num;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CE2790]
				object message = 0;
				Debug.LogError(message);
			}
			// not recovered: Unmanaged memory load: [3CE2788]
			object obj4 = 0;
			object obj5 = default;
			OnPresenceChangedCallback notificationHandler = new OnPresenceChangedCallback(this, (IntPtr)obj5);
			// not recovered: Unmanaged memory load: [3CE2778]
			obj5 = 0;
			AddNotifyOnPresenceChangedOptions options2 = default;
			ulong num2 = PresenceHandle.AddNotifyOnPresenceChanged(ref options2, null, notificationHandler);
			if (num2 != 0)
			{
				((Dictionary<System.__Canon, ulong>)(object)PresenceNotifications)[(System.__Canon)(object)userId] = num2;
				return;
			}
			if (num != 0)
			{
			}
			// not recovered: Unmanaged memory load: [3CE27A0]
			object message2 = 0;
			Debug.LogError(message2);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2798]
			object message3 = 0;
			Debug.LogWarning(message3);
		}
	}

	[Token(Token = "0x60000AD")]
	[Address(RVA = "0x1BFB44C", Offset = "0x1BF744C", Length = "0x1A4")]
	private void UnsubscribeFromFriendUpdates(EpicAccountId userId)
	{
		bool flag = userId == null;
		bool flag2 = !flag;
		object obj = !flag2;
		object message;
		if (obj == null && userId.IsValid())
		{
			if (FriendNotifications != null && PresenceNotifications != null)
			{
				if (((Dictionary<System.__Canon, ulong>)(object)FriendNotifications).TryGetValue((System.__Canon)(object)userId, out ulong value))
				{
					FriendsHandle.RemoveNotifyFriendsUpdate(value);
					bool flag3 = ((Dictionary<System.__Canon, ulong>)(object)FriendNotifications).Remove((System.__Canon)(object)userId);
				}
				if (((Dictionary<System.__Canon, ulong>)(object)PresenceNotifications).TryGetValue((System.__Canon)(object)userId, out ulong value2))
				{
					PresenceHandle.RemoveNotifyOnPresenceChanged(value2);
					bool flag4 = ((Dictionary<System.__Canon, ulong>)(object)PresenceNotifications).Remove((System.__Canon)(object)userId);
				}
				return;
			}
			// not recovered: Unmanaged memory load: [3CE27B8]
			object obj2 = 0;
			message = obj2;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE27C0]
			object obj3 = 0;
			message = obj3;
		}
		Debug.LogWarning(message);
	}

	[Token(Token = "0x60000AE")]
	[Address(RVA = "0x1BFB5F0", Offset = "0x1BF75F0", Length = "0x184")]
	private void OnFriendsUpdateCallbackHandler(ref OnFriendsUpdateInfo data)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v104 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v106 @ X8_v8+8]
		if (!((Handle)0 == data.LocalUserId__BackingField))
		{
			return;
		}
		if (data.CurrentStatus__BackingField != FriendsStatus.NotFriends)
		{
			if (!((Dictionary<System.__Canon, System.__Canon>)(object)CachedFriends).TryGetValue((System.__Canon)(object)data.TargetUserId__BackingField, out System.__Canon _))
			{
				QueryFriends(null);
				return;
			}
			// not recovered: Unmanaged memory load: [v71 @ stack_-28_v5 (System.__Canon)+30]
			if ((nint)0 == (nint)data.CurrentStatus__BackingField)
			{
				return;
			}
			_ = data.CurrentStatus__BackingField;
		}
		else
		{
			if (!((Dictionary<System.__Canon, System.__Canon>)(object)CachedFriends).ContainsKey((System.__Canon)(object)data.TargetUserId__BackingField))
			{
				return;
			}
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)CachedFriends).Remove((System.__Canon)(object)data.TargetUserId__BackingField);
		}
		CachedFriendsDirty = true;
	}

	[Token(Token = "0x60000AF")]
	[Address(RVA = "0x1BFB774", Offset = "0x1BF7774", Length = "0x194")]
	private unsafe void OnPresenceChangedCallbackHandler(ref PresenceChangedCallbackInfo data)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag = instance == null;
		ref PresenceChangedCallbackInfo reference = ref data;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			AuthInterface eOSAuthInterface = instance.GetEOSAuthInterface();
			bool flag2 = eOSAuthInterface != null;
			bool flag3 = !flag2;
			nint num = unchecked((nint)null);
			nint num2;
			if (!flag3)
			{
				bool flag4 = (object)eOSAuthInterface == null;
				num2 = unchecked((nint)null);
				reference = ref *(PresenceChangedCallbackInfo*)null;
				if (flag4)
				{
					goto IL_0236;
				}
				LoginStatus loginStatus = eOSAuthInterface.GetLoginStatus(data.LocalUserId__BackingField);
				bool flag5 = loginStatus != LoginStatus.LoggedIn;
				num = unchecked((nint)null);
				if (!flag5)
				{
					QueryPresenceInfo(data.LocalUserId__BackingField, data.PresenceUserId__BackingField);
					return;
				}
			}
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE2528]
			object obj2 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			num2 = (nint)obj2;
			// not recovered: Method not found @1F2BB34
			object[] array = default;
			bool flag6 = array == null;
			reference = ref *(PresenceChangedCallbackInfo*)3;
			if (!flag6)
			{
				object obj3 = default;
				bool flag7 = obj3 == null;
				ref PresenceChangedCallbackInfo reference2 = ref *(PresenceChangedCallbackInfo*)3;
				if (!flag7)
				{
					nint num3 = (nint)array;
					// not recovered: Unmanaged memory load: [v155 @ X8_v13 (Il2CppClass<System.Object[]>)+40]
					reference2 = ref *(PresenceChangedCallbackInfo*)null;
					// not recovered: Method not found @1833984
					bool flag8 = ex == null;
					// not recovered: Unmanaged memory load: [v155 @ X8_v13 (Il2CppClass<System.Object[]>)+40]
					reference = ref *(PresenceChangedCallbackInfo*)null;
					if (flag8)
					{
						goto IL_0252;
					}
				}
				bool flag9 = array.Length == 0;
				reference = ref reference2;
				if (!flag9)
				{
					// not recovered: Unmanaged memory load: [3CE27D8]
					object format = 0;
					object obj4 = array + 32;
					obj4 = obj3;
					// not recovered: Method not found @1833880
					Debug.LogFormat((string)format, array);
					return;
				}
				goto IL_0244;
			}
		}
		goto IL_0236;
		IL_0236:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0244;
		IL_0244:
		ex = new IndexOutOfRangeException();
		goto IL_0252;
		IL_0252:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60000B0")]
	[Address(RVA = "0x1BFB908", Offset = "0x1BF7908", Length = "0xB4")]
	public void OnLoggedIn()
	{
		QueryFriends(null);
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v69 @ X8_v7+8]
		SubscribeToFriendUpdates((EpicAccountId)0);
	}

	[Token(Token = "0x60000B1")]
	[Address(RVA = "0x1BFB9BC", Offset = "0x1BF79BC", Length = "0xE0")]
	public void OnLoggedOut()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v77 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v60 @ X8_v8+8]
		if ((Handle)0 != null)
		{
			// not recovered: Unmanaged memory load: [v60 @ X8_v8+8]
			if (((EpicAccountId)0).IsValid())
			{
				// not recovered: Unmanaged memory load: [v60 @ X8_v8+8]
				UnsubscribeFromFriendUpdates((EpicAccountId)0);
			}
		}
	}

	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x1BFBA9C", Offset = "0x1BF7A9C", Length = "0x2C")]
	public void OnAuthLogin(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo)
	{
		QueryFriends(null);
		SubscribeToFriendUpdates(loginCallbackInfo.LocalUserId__BackingField);
	}

	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x1BFBAC8", Offset = "0x1BF7AC8", Length = "0x8")]
	public void OnAuthLogout(Epic.OnlineServices.Auth.LogoutCallbackInfo logoutCallbackInfo)
	{
		UnsubscribeFromFriendUpdates(logoutCallbackInfo.LocalUserId__BackingField);
	}
}
