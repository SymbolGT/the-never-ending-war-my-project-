using System;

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
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6001727")]
	[Address(RVA = "0x1B9D1B4", Offset = "0x1B991B4", Length = "0x184")]
	public unsafe void AcceptInvite(ref AcceptInviteOptions options, object clientData, OnAcceptInviteCallback completionDelegate)
	{
		OnAcceptInviteCallback onAcceptInviteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onAcceptInviteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AcceptInviteOptionsInternal options2 = default;
			ref AcceptInviteOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AcceptInviteOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onAcceptInviteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AcceptInviteOptions*)obj3;
				if (!flag2)
				{
					OnAcceptInviteCallbackInternal completionDelegate2 = OnAcceptInviteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Friends_AcceptInvite(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001728")]
	[Address(RVA = "0x1B9D3EC", Offset = "0x1B993EC", Length = "0x188")]
	public unsafe ulong AddNotifyBlockedUsersUpdate(ref AddNotifyBlockedUsersUpdateOptions options, object clientData, OnBlockedUsersUpdateCallback blockedUsersUpdateHandler)
	{
		OnBlockedUsersUpdateCallback onBlockedUsersUpdateCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onBlockedUsersUpdateCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyBlockedUsersUpdateOptions reference = ref *(AddNotifyBlockedUsersUpdateOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onBlockedUsersUpdateCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyBlockedUsersUpdateOptions*)obj3;
				if (!flag2)
				{
					OnBlockedUsersUpdateCallbackInternal blockedUsersUpdateHandler2 = OnBlockedUsersUpdateCallbackInternalImplementation.Delegate;
					AddNotifyBlockedUsersUpdateOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Friends_AddNotifyBlockedUsersUpdate(base.InnerHandle__BackingField, ref options2, clientDataPointer, blockedUsersUpdateHandler2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x6001729")]
	[Address(RVA = "0x1B9D628", Offset = "0x1B99628", Length = "0x188")]
	public unsafe ulong AddNotifyFriendsUpdate(ref AddNotifyFriendsUpdateOptions options, object clientData, OnFriendsUpdateCallback friendsUpdateHandler)
	{
		OnFriendsUpdateCallback onFriendsUpdateCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onFriendsUpdateCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyFriendsUpdateOptions reference = ref *(AddNotifyFriendsUpdateOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onFriendsUpdateCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyFriendsUpdateOptions*)obj3;
				if (!flag2)
				{
					OnFriendsUpdateCallbackInternal friendsUpdateHandler2 = OnFriendsUpdateCallbackInternalImplementation.Delegate;
					AddNotifyFriendsUpdateOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Friends_AddNotifyFriendsUpdate(base.InnerHandle__BackingField, ref options2, clientDataPointer, friendsUpdateHandler2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x600172A")]
	[Address(RVA = "0x1B9D864", Offset = "0x1B99864", Length = "0xC4")]
	public EpicAccountId GetBlockedUserAtIndex(ref GetBlockedUserAtIndexOptions options)
	{
		GetBlockedUserAtIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDBC28]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Friends_GetBlockedUserAtIndex(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			EpicAccountId result = default;
			return result;
		}
		return (EpicAccountId)(object)new NullReferenceException();
	}

	[Token(Token = "0x600172B")]
	[Address(RVA = "0x1B9D9B0", Offset = "0x1B999B0", Length = "0x9C")]
	public int GetBlockedUsersCount(ref GetBlockedUsersCountOptions options)
	{
		GetBlockedUsersCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			int result = Bindings.EOS_Friends_GetBlockedUsersCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x600172C")]
	[Address(RVA = "0x1B9DAC8", Offset = "0x1B99AC8", Length = "0xC4")]
	public EpicAccountId GetFriendAtIndex(ref GetFriendAtIndexOptions options)
	{
		GetFriendAtIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDBC28]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Friends_GetFriendAtIndex(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			EpicAccountId result = default;
			return result;
		}
		return (EpicAccountId)(object)new NullReferenceException();
	}

	[Token(Token = "0x600172D")]
	[Address(RVA = "0x1B9DC14", Offset = "0x1B99C14", Length = "0x9C")]
	public int GetFriendsCount(ref GetFriendsCountOptions options)
	{
		GetFriendsCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			int result = Bindings.EOS_Friends_GetFriendsCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x600172E")]
	[Address(RVA = "0x1B9DD2C", Offset = "0x1B99D2C", Length = "0xA0")]
	public FriendsStatus GetStatus(ref GetStatusOptions options)
	{
		GetStatusOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			FriendsStatus result = Bindings.EOS_Friends_GetStatus(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (FriendsStatus)ex;
	}

	[Token(Token = "0x600172F")]
	[Address(RVA = "0x1B9DE58", Offset = "0x1B99E58", Length = "0x17C")]
	public unsafe void QueryFriends(ref QueryFriendsOptions options, object clientData, OnQueryFriendsCallback completionDelegate)
	{
		OnQueryFriendsCallback onQueryFriendsCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryFriendsCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryFriendsOptionsInternal options2 = default;
			ref QueryFriendsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryFriendsOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v89 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onQueryFriendsCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(QueryFriendsOptions*)obj3;
				if (!flag2)
				{
					OnQueryFriendsCallbackInternal completionDelegate2 = OnQueryFriendsCallbackInternalImplementation.Delegate;
					Bindings.EOS_Friends_QueryFriends(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001730")]
	[Address(RVA = "0x1B9E104", Offset = "0x1B9A104", Length = "0x184")]
	public unsafe void RejectInvite(ref RejectInviteOptions options, object clientData, OnRejectInviteCallback completionDelegate)
	{
		OnRejectInviteCallback onRejectInviteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRejectInviteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			RejectInviteOptionsInternal options2 = default;
			ref RejectInviteOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(RejectInviteOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onRejectInviteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(RejectInviteOptions*)obj3;
				if (!flag2)
				{
					OnRejectInviteCallbackInternal completionDelegate2 = OnRejectInviteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Friends_RejectInvite(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001731")]
	[Address(RVA = "0x1B9E3C8", Offset = "0x1B9A3C8", Length = "0x74")]
	public void RemoveNotifyBlockedUsersUpdate(ulong notificationId)
	{
		Bindings.EOS_Friends_RemoveNotifyBlockedUsersUpdate(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6001732")]
	[Address(RVA = "0x1B9E43C", Offset = "0x1B9A43C", Length = "0x74")]
	public void RemoveNotifyFriendsUpdate(ulong notificationId)
	{
		Bindings.EOS_Friends_RemoveNotifyFriendsUpdate(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6001733")]
	[Address(RVA = "0x1B9E4B0", Offset = "0x1B9A4B0", Length = "0x184")]
	public unsafe void SendInvite(ref SendInviteOptions options, object clientData, OnSendInviteCallback completionDelegate)
	{
		OnSendInviteCallback onSendInviteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onSendInviteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			SendInviteOptionsInternal options2 = default;
			ref SendInviteOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(SendInviteOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onSendInviteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(SendInviteOptions*)obj3;
				if (!flag2)
				{
					OnSendInviteCallbackInternal completionDelegate2 = OnSendInviteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Friends_SendInvite(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}
}
