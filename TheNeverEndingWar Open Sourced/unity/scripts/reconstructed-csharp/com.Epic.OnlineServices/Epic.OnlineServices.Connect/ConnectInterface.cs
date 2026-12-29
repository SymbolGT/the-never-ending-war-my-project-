using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000682")]
public sealed class ConnectInterface : Handle
{
	[Token(Token = "0x400119F")]
	public const int ADDNOTIFYAUTHEXPIRATION_API_LATEST = 1;

	[Token(Token = "0x40011A0")]
	public const int ADDNOTIFYLOGINSTATUSCHANGED_API_LATEST = 1;

	[Token(Token = "0x40011A1")]
	public const int COPYIDTOKEN_API_LATEST = 1;

	[Token(Token = "0x40011A2")]
	public const int COPYPRODUCTUSEREXTERNALACCOUNTBYACCOUNTID_API_LATEST = 1;

	[Token(Token = "0x40011A3")]
	public const int COPYPRODUCTUSEREXTERNALACCOUNTBYACCOUNTTYPE_API_LATEST = 1;

	[Token(Token = "0x40011A4")]
	public const int COPYPRODUCTUSEREXTERNALACCOUNTBYINDEX_API_LATEST = 1;

	[Token(Token = "0x40011A5")]
	public const int COPYPRODUCTUSERINFO_API_LATEST = 1;

	[Token(Token = "0x40011A6")]
	public const int CREATEDEVICEID_API_LATEST = 1;

	[Token(Token = "0x40011A7")]
	public const int CREATEDEVICEID_DEVICEMODEL_MAX_LENGTH = 64;

	[Token(Token = "0x40011A8")]
	public const int CREATEUSER_API_LATEST = 1;

	[Token(Token = "0x40011A9")]
	public const int CREDENTIALS_API_LATEST = 1;

	[Token(Token = "0x40011AA")]
	public const int DELETEDEVICEID_API_LATEST = 1;

	[Token(Token = "0x40011AB")]
	public const int EXTERNALACCOUNTINFO_API_LATEST = 1;

	[Token(Token = "0x40011AC")]
	public const int EXTERNAL_ACCOUNT_ID_MAX_LENGTH = 256;

	[Token(Token = "0x40011AD")]
	public const int GETEXTERNALACCOUNTMAPPINGS_API_LATEST = 1;

	[Token(Token = "0x40011AE")]
	public const int GETEXTERNALACCOUNTMAPPING_API_LATEST = 1;

	[Token(Token = "0x40011AF")]
	public const int GETPRODUCTUSEREXTERNALACCOUNTCOUNT_API_LATEST = 1;

	[Token(Token = "0x40011B0")]
	public const int GETPRODUCTUSERIDMAPPING_API_LATEST = 1;

	[Token(Token = "0x40011B1")]
	public const int IDTOKEN_API_LATEST = 1;

	[Token(Token = "0x40011B2")]
	public const int LINKACCOUNT_API_LATEST = 1;

	[Token(Token = "0x40011B3")]
	public const int LOGIN_API_LATEST = 2;

	[Token(Token = "0x40011B4")]
	public const int LOGOUT_API_LATEST = 1;

	[Token(Token = "0x40011B5")]
	public const int QUERYEXTERNALACCOUNTMAPPINGS_API_LATEST = 1;

	[Token(Token = "0x40011B6")]
	public const int QUERYEXTERNALACCOUNTMAPPINGS_MAX_ACCOUNT_IDS = 128;

	[Token(Token = "0x40011B7")]
	public const int QUERYPRODUCTUSERIDMAPPINGS_API_LATEST = 2;

	[Token(Token = "0x40011B8")]
	public const int TIME_UNDEFINED = -1;

	[Token(Token = "0x40011B9")]
	public const int TRANSFERDEVICEIDACCOUNT_API_LATEST = 1;

	[Token(Token = "0x40011BA")]
	public const int UNLINKACCOUNT_API_LATEST = 1;

	[Token(Token = "0x40011BB")]
	public const int USERLOGININFO_API_LATEST = 2;

	[Token(Token = "0x40011BC")]
	public const int USERLOGININFO_DISPLAYNAME_MAX_LENGTH = 32;

	[Token(Token = "0x40011BD")]
	public const int VERIFYIDTOKEN_API_LATEST = 1;

	[Token(Token = "0x6001B60")]
	[Address(RVA = "0x1BAEFF0", Offset = "0x1BAAFF0", Length = "0x8")]
	public ConnectInterface()
	{
	}

	[Token(Token = "0x6001B61")]
	[Address(RVA = "0x1BAEFF8", Offset = "0x1BAAFF8", Length = "0x8")]
	public ConnectInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6001B62")]
	[Address(RVA = "0x1BAF000", Offset = "0x1BAB000", Length = "0x18C")]
	public unsafe ulong AddNotifyAuthExpiration(ref AddNotifyAuthExpirationOptions options, object clientData, OnAuthExpirationCallback notification)
	{
		OnAuthExpirationCallback onAuthExpirationCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onAuthExpirationCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyAuthExpirationOptions reference = ref *(AddNotifyAuthExpirationOptions*)1;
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
				obj5 = onAuthExpirationCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyAuthExpirationOptions*)obj3;
				if (!flag2)
				{
					OnAuthExpirationCallbackInternal notification2 = OnAuthExpirationCallbackInternalImplementation.Delegate;
					AddNotifyAuthExpirationOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Connect_AddNotifyAuthExpiration(base.InnerHandle__BackingField, ref options2, clientDataPointer, notification2);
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

	[Token(Token = "0x6001B63")]
	[Address(RVA = "0x1BAF18C", Offset = "0x1BAB18C", Length = "0x18C")]
	public unsafe ulong AddNotifyLoginStatusChanged(ref AddNotifyLoginStatusChangedOptions options, object clientData, OnLoginStatusChangedCallback notification)
	{
		OnLoginStatusChangedCallback onLoginStatusChangedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onLoginStatusChangedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyLoginStatusChangedOptions reference = ref *(AddNotifyLoginStatusChangedOptions*)1;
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
				obj5 = onLoginStatusChangedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyLoginStatusChangedOptions*)obj3;
				if (!flag2)
				{
					OnLoginStatusChangedCallbackInternal notification2 = OnLoginStatusChangedCallbackInternalImplementation.Delegate;
					AddNotifyLoginStatusChangedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Connect_AddNotifyLoginStatusChanged(base.InnerHandle__BackingField, ref options2, clientDataPointer, notification2);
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

	[Token(Token = "0x6001B64")]
	[Address(RVA = "0x1BAF318", Offset = "0x1BAB318", Length = "0xE8")]
	public Result CopyIdToken(ref CopyIdTokenOptions options, out IdToken? outIdToken)
	{
		CopyIdTokenOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Connect_CopyIdToken(base.InnerHandle__BackingField, ref options2, out var outIdToken2);
			Helper.Dispose(ref options2);
			Helper.Get<IdTokenInternal, IdToken>(outIdToken2, out outIdToken);
			if (outIdToken2 != (IntPtr)0)
			{
				Bindings.EOS_Connect_IdToken_Release(outIdToken2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001B65")]
	[Address(RVA = "0x1BAF400", Offset = "0x1BAB400", Length = "0xEC")]
	public Result CopyProductUserExternalAccountByAccountId(ref CopyProductUserExternalAccountByAccountIdOptions options, out ExternalAccountInfo? outExternalAccountInfo)
	{
		CopyProductUserExternalAccountByAccountIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Connect_CopyProductUserExternalAccountByAccountId(base.InnerHandle__BackingField, ref options2, out var outExternalAccountInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<ExternalAccountInfoInternal, ExternalAccountInfo>(outExternalAccountInfo2, out outExternalAccountInfo);
			if (outExternalAccountInfo2 != (IntPtr)0)
			{
				Bindings.EOS_Connect_ExternalAccountInfo_Release(outExternalAccountInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001B66")]
	[Address(RVA = "0x1BAF4EC", Offset = "0x1BAB4EC", Length = "0xEC")]
	public Result CopyProductUserExternalAccountByAccountType(ref CopyProductUserExternalAccountByAccountTypeOptions options, out ExternalAccountInfo? outExternalAccountInfo)
	{
		CopyProductUserExternalAccountByAccountTypeOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Connect_CopyProductUserExternalAccountByAccountType(base.InnerHandle__BackingField, ref options2, out var outExternalAccountInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<ExternalAccountInfoInternal, ExternalAccountInfo>(outExternalAccountInfo2, out outExternalAccountInfo);
			if (outExternalAccountInfo2 != (IntPtr)0)
			{
				Bindings.EOS_Connect_ExternalAccountInfo_Release(outExternalAccountInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001B67")]
	[Address(RVA = "0x1BAF5D8", Offset = "0x1BAB5D8", Length = "0xEC")]
	public Result CopyProductUserExternalAccountByIndex(ref CopyProductUserExternalAccountByIndexOptions options, out ExternalAccountInfo? outExternalAccountInfo)
	{
		CopyProductUserExternalAccountByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Connect_CopyProductUserExternalAccountByIndex(base.InnerHandle__BackingField, ref options2, out var outExternalAccountInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<ExternalAccountInfoInternal, ExternalAccountInfo>(outExternalAccountInfo2, out outExternalAccountInfo);
			if (outExternalAccountInfo2 != (IntPtr)0)
			{
				Bindings.EOS_Connect_ExternalAccountInfo_Release(outExternalAccountInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001B68")]
	[Address(RVA = "0x1BAF6C4", Offset = "0x1BAB6C4", Length = "0xE8")]
	public Result CopyProductUserInfo(ref CopyProductUserInfoOptions options, out ExternalAccountInfo? outExternalAccountInfo)
	{
		CopyProductUserInfoOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Connect_CopyProductUserInfo(base.InnerHandle__BackingField, ref options2, out var outExternalAccountInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<ExternalAccountInfoInternal, ExternalAccountInfo>(outExternalAccountInfo2, out outExternalAccountInfo);
			if (outExternalAccountInfo2 != (IntPtr)0)
			{
				Bindings.EOS_Connect_ExternalAccountInfo_Release(outExternalAccountInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001B69")]
	[Address(RVA = "0x1BAF7AC", Offset = "0x1BAB7AC", Length = "0x184")]
	public unsafe void CreateDeviceId(ref CreateDeviceIdOptions options, object clientData, OnCreateDeviceIdCallback completionDelegate)
	{
		OnCreateDeviceIdCallback onCreateDeviceIdCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onCreateDeviceIdCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			CreateDeviceIdOptionsInternal options2 = default;
			ref CreateDeviceIdOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(CreateDeviceIdOptions*)1;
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
				obj5 = onCreateDeviceIdCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(CreateDeviceIdOptions*)obj6;
				if (!flag3)
				{
					OnCreateDeviceIdCallbackInternal completionDelegate2 = OnCreateDeviceIdCallbackInternalImplementation.Delegate;
					Bindings.EOS_Connect_CreateDeviceId(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6001B6A")]
	[Address(RVA = "0x1BAF930", Offset = "0x1BAB930", Length = "0x184")]
	public unsafe void CreateUser(ref CreateUserOptions options, object clientData, OnCreateUserCallback completionDelegate)
	{
		OnCreateUserCallback onCreateUserCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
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
			object obj2 = null;
			other = ref *(CreateUserOptions*)1;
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
				obj5 = onCreateUserCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(CreateUserOptions*)obj6;
				if (!flag3)
				{
					OnCreateUserCallbackInternal completionDelegate2 = OnCreateUserCallbackInternalImplementation.Delegate;
					Bindings.EOS_Connect_CreateUser(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6001B6B")]
	[Address(RVA = "0x1BAFAB4", Offset = "0x1BABAB4", Length = "0x184")]
	public unsafe void DeleteDeviceId(ref DeleteDeviceIdOptions options, object clientData, OnDeleteDeviceIdCallback completionDelegate)
	{
		OnDeleteDeviceIdCallback onDeleteDeviceIdCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onDeleteDeviceIdCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			DeleteDeviceIdOptionsInternal options2 = default;
			ref DeleteDeviceIdOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(DeleteDeviceIdOptions*)1;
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
				obj5 = onDeleteDeviceIdCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(DeleteDeviceIdOptions*)obj6;
				if (!flag3)
				{
					OnDeleteDeviceIdCallbackInternal completionDelegate2 = OnDeleteDeviceIdCallbackInternalImplementation.Delegate;
					Bindings.EOS_Connect_DeleteDeviceId(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6001B6C")]
	[Address(RVA = "0x1BAFC38", Offset = "0x1BABC38", Length = "0xCC")]
	public ProductUserId GetExternalAccountMapping(ref GetExternalAccountMappingsOptions options)
	{
		GetExternalAccountMappingsOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDBC30]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Connect_GetExternalAccountMapping(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			ProductUserId result = default;
			return result;
		}
		return (ProductUserId)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001B6D")]
	[Address(RVA = "0x1BAFD04", Offset = "0x1BABD04", Length = "0xA8")]
	public ProductUserId GetLoggedInUserByIndex(int index)
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDBC30]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Connect_GetLoggedInUserByIndex(base.InnerHandle__BackingField, index);
			// not recovered: Method not found @1EA0CC8
			ProductUserId result = default;
			return result;
		}
		return (ProductUserId)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001B6E")]
	[Address(RVA = "0x1BAFDAC", Offset = "0x1BABDAC", Length = "0x18")]
	public int GetLoggedInUsersCount()
	{
		if ((object)this != null)
		{
			return Bindings.EOS_Connect_GetLoggedInUsersCount(base.InnerHandle__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x6001B6F")]
	[Address(RVA = "0x1BAFDC4", Offset = "0x1BABDC4", Length = "0x24")]
	public LoginStatus GetLoginStatus(ProductUserId localUserId)
	{
		if ((object)this != null && (object)localUserId != null)
		{
			return Bindings.EOS_Connect_GetLoginStatus(base.InnerHandle__BackingField, ((Handle)localUserId).InnerHandle__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (LoginStatus)ex;
	}

	[Token(Token = "0x6001B70")]
	[Address(RVA = "0x1BAFDE8", Offset = "0x1BABDE8", Length = "0xA0")]
	public uint GetProductUserExternalAccountCount(ref GetProductUserExternalAccountCountOptions options)
	{
		GetProductUserExternalAccountCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Connect_GetProductUserExternalAccountCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6001B71")]
	[Address(RVA = "0x1BAFE88", Offset = "0x1BABE88", Length = "0xEC")]
	public Result GetProductUserIdMapping(ref GetProductUserIdMappingOptions options, out Utf8String outBuffer)
	{
		GetProductUserIdMappingOptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr intPtr = Helper.AddAllocation(257);
		if ((object)this != null)
		{
			int inOutBufferLength = default;
			Result result = Bindings.EOS_Connect_GetProductUserIdMapping(base.InnerHandle__BackingField, ref options2, intPtr, ref inOutBufferLength);
			Helper.Dispose(ref options2);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001B72")]
	[Address(RVA = "0x1BAFF74", Offset = "0x1BABF74", Length = "0x18C")]
	public unsafe void LinkAccount(ref LinkAccountOptions options, object clientData, OnLinkAccountCallback completionDelegate)
	{
		OnLinkAccountCallback onLinkAccountCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onLinkAccountCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			LinkAccountOptionsInternal options2 = default;
			ref LinkAccountOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(LinkAccountOptions*)1;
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
				obj5 = onLinkAccountCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(LinkAccountOptions*)obj6;
				if (!flag3)
				{
					OnLinkAccountCallbackInternal completionDelegate2 = OnLinkAccountCallbackInternalImplementation.Delegate;
					Bindings.EOS_Connect_LinkAccount(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6001B73")]
	[Address(RVA = "0x1BB0100", Offset = "0x1BAC100", Length = "0x18C")]
	public unsafe void Login(ref LoginOptions options, object clientData, OnLoginCallback completionDelegate)
	{
		OnLoginCallback onLoginCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onLoginCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			LoginOptionsInternal options2 = default;
			ref LoginOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(LoginOptions*)1;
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
				obj5 = onLoginCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(LoginOptions*)obj6;
				if (!flag3)
				{
					OnLoginCallbackInternal completionDelegate2 = OnLoginCallbackInternalImplementation.Delegate;
					Bindings.EOS_Connect_Login(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6001B74")]
	[Address(RVA = "0x1BB028C", Offset = "0x1BAC28C", Length = "0x184")]
	public unsafe void Logout(ref LogoutOptions options, object clientData, OnLogoutCallback completionDelegate)
	{
		OnLogoutCallback onLogoutCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onLogoutCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			LogoutOptionsInternal options2 = default;
			ref LogoutOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(LogoutOptions*)1;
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
				obj5 = onLogoutCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(LogoutOptions*)obj6;
				if (!flag3)
				{
					OnLogoutCallbackInternal completionDelegate2 = OnLogoutCallbackInternalImplementation.Delegate;
					Bindings.EOS_Connect_Logout(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6001B75")]
	[Address(RVA = "0x1BB0410", Offset = "0x1BAC410", Length = "0x18C")]
	public unsafe void QueryExternalAccountMappings(ref QueryExternalAccountMappingsOptions options, object clientData, OnQueryExternalAccountMappingsCallback completionDelegate)
	{
		OnQueryExternalAccountMappingsCallback onQueryExternalAccountMappingsCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onQueryExternalAccountMappingsCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryExternalAccountMappingsOptionsInternal options2 = default;
			ref QueryExternalAccountMappingsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(QueryExternalAccountMappingsOptions*)1;
			QueryExternalAccountMappingsOptionsInternal queryExternalAccountMappingsOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v95 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				queryExternalAccountMappingsOptionsInternal = (QueryExternalAccountMappingsOptionsInternal)0;
				if (flag2)
				{
					goto IL_019d;
				}
				object obj5 = array + 32;
				obj5 = onQueryExternalAccountMappingsCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryExternalAccountMappingsOptions*)obj6;
				if (!flag3)
				{
					OnQueryExternalAccountMappingsCallbackInternal completionDelegate2 = OnQueryExternalAccountMappingsCallbackInternalImplementation.Delegate;
					Bindings.EOS_Connect_QueryExternalAccountMappings(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			queryExternalAccountMappingsOptionsInternal = (QueryExternalAccountMappingsOptionsInternal)0;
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

	[Token(Token = "0x6001B76")]
	[Address(RVA = "0x1BB059C", Offset = "0x1BAC59C", Length = "0x18C")]
	public unsafe void QueryProductUserIdMappings(ref QueryProductUserIdMappingsOptions options, object clientData, OnQueryProductUserIdMappingsCallback completionDelegate)
	{
		OnQueryProductUserIdMappingsCallback onQueryProductUserIdMappingsCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onQueryProductUserIdMappingsCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryProductUserIdMappingsOptionsInternal options2 = default;
			ref QueryProductUserIdMappingsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(QueryProductUserIdMappingsOptions*)1;
			QueryProductUserIdMappingsOptionsInternal queryProductUserIdMappingsOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v95 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				queryProductUserIdMappingsOptionsInternal = (QueryProductUserIdMappingsOptionsInternal)0;
				if (flag2)
				{
					goto IL_019d;
				}
				object obj5 = array + 32;
				obj5 = onQueryProductUserIdMappingsCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryProductUserIdMappingsOptions*)obj6;
				if (!flag3)
				{
					OnQueryProductUserIdMappingsCallbackInternal completionDelegate2 = OnQueryProductUserIdMappingsCallbackInternalImplementation.Delegate;
					Bindings.EOS_Connect_QueryProductUserIdMappings(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			queryProductUserIdMappingsOptionsInternal = (QueryProductUserIdMappingsOptionsInternal)0;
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

	[Token(Token = "0x6001B77")]
	[Address(RVA = "0x1BB0728", Offset = "0x1BAC728", Length = "0x74")]
	public void RemoveNotifyAuthExpiration(ulong inId)
	{
		Bindings.EOS_Connect_RemoveNotifyAuthExpiration(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001B78")]
	[Address(RVA = "0x1BB079C", Offset = "0x1BAC79C", Length = "0x74")]
	public void RemoveNotifyLoginStatusChanged(ulong inId)
	{
		Bindings.EOS_Connect_RemoveNotifyLoginStatusChanged(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6001B79")]
	[Address(RVA = "0x1BB0810", Offset = "0x1BAC810", Length = "0x188")]
	public unsafe void TransferDeviceIdAccount(ref TransferDeviceIdAccountOptions options, object clientData, OnTransferDeviceIdAccountCallback completionDelegate)
	{
		OnTransferDeviceIdAccountCallback onTransferDeviceIdAccountCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onTransferDeviceIdAccountCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			TransferDeviceIdAccountOptionsInternal options2 = default;
			ref TransferDeviceIdAccountOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(TransferDeviceIdAccountOptions*)1;
			TransferDeviceIdAccountOptionsInternal transferDeviceIdAccountOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				transferDeviceIdAccountOptionsInternal = (TransferDeviceIdAccountOptionsInternal)0;
				if (flag2)
				{
					goto IL_019d;
				}
				object obj5 = array + 32;
				obj5 = onTransferDeviceIdAccountCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(TransferDeviceIdAccountOptions*)obj6;
				if (!flag3)
				{
					OnTransferDeviceIdAccountCallbackInternal completionDelegate2 = OnTransferDeviceIdAccountCallbackInternalImplementation.Delegate;
					Bindings.EOS_Connect_TransferDeviceIdAccount(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			transferDeviceIdAccountOptionsInternal = (TransferDeviceIdAccountOptionsInternal)0;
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

	[Token(Token = "0x6001B7A")]
	[Address(RVA = "0x1BB0998", Offset = "0x1BAC998", Length = "0x184")]
	public unsafe void UnlinkAccount(ref UnlinkAccountOptions options, object clientData, OnUnlinkAccountCallback completionDelegate)
	{
		OnUnlinkAccountCallback onUnlinkAccountCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onUnlinkAccountCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UnlinkAccountOptionsInternal options2 = default;
			ref UnlinkAccountOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(UnlinkAccountOptions*)1;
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
				obj5 = onUnlinkAccountCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(UnlinkAccountOptions*)obj6;
				if (!flag3)
				{
					OnUnlinkAccountCallbackInternal completionDelegate2 = OnUnlinkAccountCallbackInternalImplementation.Delegate;
					Bindings.EOS_Connect_UnlinkAccount(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6001B7B")]
	[Address(RVA = "0x1BB0B1C", Offset = "0x1BACB1C", Length = "0x184")]
	public unsafe void VerifyIdToken(ref VerifyIdTokenOptions options, object clientData, OnVerifyIdTokenCallback completionDelegate)
	{
		OnVerifyIdTokenCallback onVerifyIdTokenCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onVerifyIdTokenCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			VerifyIdTokenOptionsInternal options2 = default;
			ref VerifyIdTokenOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(VerifyIdTokenOptions*)1;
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
				obj5 = onVerifyIdTokenCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(VerifyIdTokenOptions*)obj6;
				if (!flag3)
				{
					OnVerifyIdTokenCallbackInternal completionDelegate2 = OnVerifyIdTokenCallbackInternalImplementation.Delegate;
					Bindings.EOS_Connect_VerifyIdToken(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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
