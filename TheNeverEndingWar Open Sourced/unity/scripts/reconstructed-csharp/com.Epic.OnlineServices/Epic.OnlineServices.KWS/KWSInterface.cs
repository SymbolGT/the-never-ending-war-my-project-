using System;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000522")]
public sealed class KWSInterface : Handle
{
	[Token(Token = "0x4000E18")]
	public const int ADDNOTIFYPERMISSIONSUPDATERECEIVED_API_LATEST = 1;

	[Token(Token = "0x4000E19")]
	public const int COPYPERMISSIONBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000E1A")]
	public const int CREATEUSER_API_LATEST = 1;

	[Token(Token = "0x4000E1B")]
	public const int GETPERMISSIONBYKEY_API_LATEST = 1;

	[Token(Token = "0x4000E1C")]
	public const int GETPERMISSIONSCOUNT_API_LATEST = 1;

	[Token(Token = "0x4000E1D")]
	public const int MAX_PERMISSIONS = 16;

	[Token(Token = "0x4000E1E")]
	public const int MAX_PERMISSION_LENGTH = 32;

	[Token(Token = "0x4000E1F")]
	public const int PERMISSIONSTATUS_API_LATEST = 1;

	[Token(Token = "0x4000E20")]
	public const int QUERYAGEGATE_API_LATEST = 1;

	[Token(Token = "0x4000E21")]
	public const int QUERYPERMISSIONS_API_LATEST = 1;

	[Token(Token = "0x4000E22")]
	public const int REQUESTPERMISSIONS_API_LATEST = 1;

	[Token(Token = "0x4000E23")]
	public const int UPDATEPARENTEMAIL_API_LATEST = 1;

	[Token(Token = "0x6001609")]
	[Address(RVA = "0x1B98480", Offset = "0x1B94480", Length = "0x8")]
	public KWSInterface()
	{
	}

	[Token(Token = "0x600160A")]
	[Address(RVA = "0x1B98488", Offset = "0x1B94488", Length = "0x8")]
	public KWSInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x600160B")]
	[Address(RVA = "0x1B98490", Offset = "0x1B94490", Length = "0x188")]
	public unsafe ulong AddNotifyPermissionsUpdateReceived(ref AddNotifyPermissionsUpdateReceivedOptions options, object clientData, OnPermissionsUpdateReceivedCallback notificationFn)
	{
		OnPermissionsUpdateReceivedCallback onPermissionsUpdateReceivedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onPermissionsUpdateReceivedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyPermissionsUpdateReceivedOptions reference = ref *(AddNotifyPermissionsUpdateReceivedOptions*)1;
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
				obj5 = onPermissionsUpdateReceivedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyPermissionsUpdateReceivedOptions*)obj3;
				if (!flag2)
				{
					OnPermissionsUpdateReceivedCallbackInternal notificationFn2 = OnPermissionsUpdateReceivedCallbackInternalImplementation.Delegate;
					AddNotifyPermissionsUpdateReceivedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_KWS_AddNotifyPermissionsUpdateReceived(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x600160C")]
	[Address(RVA = "0x1B986CC", Offset = "0x1B946CC", Length = "0xE8")]
	public Result CopyPermissionByIndex(ref CopyPermissionByIndexOptions options, out PermissionStatus? outPermission)
	{
		CopyPermissionByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_KWS_CopyPermissionByIndex(base.InnerHandle__BackingField, ref options2, out var outPermission2);
			Helper.Dispose(ref options2);
			Helper.Get<PermissionStatusInternal, PermissionStatus>(outPermission2, out outPermission);
			if (outPermission2 != (IntPtr)0)
			{
				Bindings.EOS_KWS_PermissionStatus_Release(outPermission2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600160D")]
	[Address(RVA = "0x1B987B4", Offset = "0x1B947B4", Length = "0x180")]
	public unsafe void CreateUser(ref CreateUserOptions options, object clientData, OnCreateUserCallback completionDelegate)
	{
		OnCreateUserCallback onCreateUserCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onCreateUserCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			CreateUserOptionsInternal options2 = default;
			ref CreateUserOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(CreateUserOptions*)1;
			CreateUserOptionsInternal createUserOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				createUserOptionsInternal = (CreateUserOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onCreateUserCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(CreateUserOptions*)obj3;
				if (!flag3)
				{
					OnCreateUserCallbackInternal completionDelegate2 = OnCreateUserCallbackInternalImplementation.Delegate;
					Bindings.EOS_KWS_CreateUser(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			createUserOptionsInternal = (CreateUserOptionsInternal)0;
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
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600160E")]
	[Address(RVA = "0x1B989E8", Offset = "0x1B949E8", Length = "0xB0")]
	public Result GetPermissionByKey(ref GetPermissionByKeyOptions options, out KWSPermissionStatus outPermission)
	{
		GetPermissionByKeyOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_KWS_GetPermissionByKey(base.InnerHandle__BackingField, ref options2, out outPermission);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600160F")]
	[Address(RVA = "0x1B98A98", Offset = "0x1B94A98", Length = "0x9C")]
	public int GetPermissionsCount(ref GetPermissionsCountOptions options)
	{
		GetPermissionsCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			int result = Bindings.EOS_KWS_GetPermissionsCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x6001610")]
	[Address(RVA = "0x1B98B34", Offset = "0x1B94B34", Length = "0x180")]
	public unsafe void QueryAgeGate(ref QueryAgeGateOptions options, object clientData, OnQueryAgeGateCallback completionDelegate)
	{
		OnQueryAgeGateCallback onQueryAgeGateCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onQueryAgeGateCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryAgeGateOptionsInternal options2 = default;
			ref QueryAgeGateOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(QueryAgeGateOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v87 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				if (flag2)
				{
					goto IL_018b;
				}
				object obj5 = array + 32;
				obj5 = onQueryAgeGateCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryAgeGateOptions*)obj6;
				if (!flag3)
				{
					OnQueryAgeGateCallbackInternal completionDelegate2 = OnQueryAgeGateCallbackInternalImplementation.Delegate;
					Bindings.EOS_KWS_QueryAgeGate(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_018b;
		IL_018b:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001611")]
	[Address(RVA = "0x1B98D68", Offset = "0x1B94D68", Length = "0x184")]
	public unsafe void QueryPermissions(ref QueryPermissionsOptions options, object clientData, OnQueryPermissionsCallback completionDelegate)
	{
		OnQueryPermissionsCallback onQueryPermissionsCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onQueryPermissionsCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryPermissionsOptionsInternal options2 = default;
			ref QueryPermissionsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(QueryPermissionsOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v90 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				if (flag2)
				{
					goto IL_018b;
				}
				object obj5 = array + 32;
				obj5 = onQueryPermissionsCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryPermissionsOptions*)obj6;
				if (!flag3)
				{
					OnQueryPermissionsCallbackInternal completionDelegate2 = OnQueryPermissionsCallbackInternalImplementation.Delegate;
					Bindings.EOS_KWS_QueryPermissions(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_018b;
		IL_018b:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001612")]
	[Address(RVA = "0x1B98EEC", Offset = "0x1B94EEC", Length = "0x74")]
	public void RemoveNotifyPermissionsUpdateReceived(ulong inId)
	{
		Bindings.EOS_KWS_RemoveNotifyPermissionsUpdateReceived(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001613")]
	[Address(RVA = "0x1B98F60", Offset = "0x1B94F60", Length = "0x188")]
	public unsafe void RequestPermissions(ref RequestPermissionsOptions options, object clientData, OnRequestPermissionsCallback completionDelegate)
	{
		OnRequestPermissionsCallback onRequestPermissionsCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onRequestPermissionsCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			RequestPermissionsOptionsInternal options2 = default;
			ref RequestPermissionsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(RequestPermissionsOptions*)1;
			RequestPermissionsOptionsInternal requestPermissionsOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				requestPermissionsOptionsInternal = (RequestPermissionsOptionsInternal)0;
				if (flag2)
				{
					goto IL_019d;
				}
				object obj5 = array + 32;
				obj5 = onRequestPermissionsCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(RequestPermissionsOptions*)obj6;
				if (!flag3)
				{
					OnRequestPermissionsCallbackInternal completionDelegate2 = OnRequestPermissionsCallbackInternalImplementation.Delegate;
					Bindings.EOS_KWS_RequestPermissions(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			requestPermissionsOptionsInternal = (RequestPermissionsOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_019d;
		IL_019d:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001614")]
	[Address(RVA = "0x1B990E8", Offset = "0x1B950E8", Length = "0x18C")]
	public unsafe void UpdateParentEmail(ref UpdateParentEmailOptions options, object clientData, OnUpdateParentEmailCallback completionDelegate)
	{
		OnUpdateParentEmailCallback onUpdateParentEmailCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onUpdateParentEmailCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UpdateParentEmailOptionsInternal options2 = default;
			ref UpdateParentEmailOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(UpdateParentEmailOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v93 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				if (flag2)
				{
					goto IL_018b;
				}
				object obj5 = array + 32;
				obj5 = onUpdateParentEmailCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(UpdateParentEmailOptions*)obj6;
				if (!flag3)
				{
					OnUpdateParentEmailCallbackInternal completionDelegate2 = OnUpdateParentEmailCallbackInternalImplementation.Delegate;
					Bindings.EOS_KWS_UpdateParentEmail(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_018b;
		IL_018b:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}
}
