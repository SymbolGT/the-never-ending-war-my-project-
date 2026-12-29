using System;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007B9")]
public sealed class AuthInterface : Handle
{
	[Token(Token = "0x4001588")]
	public const int ANDROID_CREDENTIALSOPTIONS_API_LATEST = 1;

	[Token(Token = "0x4001589")]
	public const int ACCOUNTFEATURERESTRICTEDINFO_API_LATEST = 1;

	[Token(Token = "0x400158A")]
	public const int ADDNOTIFYLOGINSTATUSCHANGED_API_LATEST = 1;

	[Token(Token = "0x400158B")]
	public const int CANCELLOGIN_API_LATEST = 1;

	[Token(Token = "0x400158C")]
	public const int COPYIDTOKEN_API_LATEST = 1;

	[Token(Token = "0x400158D")]
	public const int COPYUSERAUTHTOKEN_API_LATEST = 1;

	[Token(Token = "0x400158E")]
	public const int CREDENTIALS_API_LATEST = 4;

	[Token(Token = "0x400158F")]
	public const int DELETEPERSISTENTAUTH_API_LATEST = 2;

	[Token(Token = "0x4001590")]
	public const int IDTOKEN_API_LATEST = 1;

	[Token(Token = "0x4001591")]
	public const int LINKACCOUNT_API_LATEST = 1;

	[Token(Token = "0x4001592")]
	public const int LOGIN_API_LATEST = 4;

	[Token(Token = "0x4001593")]
	public const int LOGOUT_API_LATEST = 1;

	[Token(Token = "0x4001594")]
	public const int PINGRANTINFO_API_LATEST = 2;

	[Token(Token = "0x4001595")]
	public const int QUERYIDTOKEN_API_LATEST = 1;

	[Token(Token = "0x4001596")]
	public const int TOKEN_API_LATEST = 2;

	[Token(Token = "0x4001597")]
	public const int VERIFYIDTOKEN_API_LATEST = 1;

	[Token(Token = "0x4001598")]
	public const int VERIFYUSERAUTH_API_LATEST = 1;

	[Token(Token = "0x6002039")]
	[Address(RVA = "0x1BC2948", Offset = "0x1BBE948", Length = "0x184")]
	public unsafe void Login(ref AndroidLoginOptions options, object clientData, OnLoginCallback completionDelegate)
	{
		OnLoginCallback onLoginCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onLoginCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AndroidLoginOptionsInternal options2 = default;
			ref AndroidLoginOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AndroidLoginOptions*)1;
			AndroidLoginOptionsInternal androidLoginOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				androidLoginOptionsInternal = (AndroidLoginOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onLoginCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(AndroidLoginOptions*)obj3;
				if (!flag3)
				{
					OnLoginCallbackInternal completionDelegate2 = OnLoginCallbackInternalImplementation.Delegate;
					AndroidBindings.EOS_Auth_Login_Android(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			androidLoginOptionsInternal = (AndroidLoginOptionsInternal)0;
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

	[Token(Token = "0x600203A")]
	[Address(RVA = "0x1BC2ACC", Offset = "0x1BBEACC", Length = "0x8")]
	public AuthInterface()
	{
	}

	[Token(Token = "0x600203B")]
	[Address(RVA = "0x1BC2AD4", Offset = "0x1BBEAD4", Length = "0x8")]
	public AuthInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x600203C")]
	[Address(RVA = "0x1BC2ADC", Offset = "0x1BBEADC", Length = "0x18C")]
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
					ulong num2 = Bindings.EOS_Auth_AddNotifyLoginStatusChanged(base.InnerHandle__BackingField, ref options2, clientDataPointer, notification2);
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

	[Token(Token = "0x600203D")]
	[Address(RVA = "0x1BC2C74", Offset = "0x1BBEC74", Length = "0x170")]
	public unsafe void CancelLogin(ref CancelLoginOptions options, object clientData, OnCancelLoginCallback completionDelegate)
	{
		OnCancelLoginCallback onCancelLoginCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onCancelLoginCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref CancelLoginOptions reference = ref *(CancelLoginOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_017f;
				}
				object obj5 = array + 32;
				obj5 = onCancelLoginCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(CancelLoginOptions*)obj3;
				if (!flag2)
				{
					OnCancelLoginCallbackInternal completionDelegate2 = OnCancelLoginCallbackInternalImplementation.Delegate;
					CancelLoginOptionsInternal options2 = default;
					Bindings.EOS_Auth_CancelLogin(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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
		goto IL_017f;
		IL_017f:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600203E")]
	[Address(RVA = "0x1BC2EA4", Offset = "0x1BBEEA4", Length = "0xE4")]
	public Result CopyIdToken(ref CopyIdTokenOptions options, out IdToken? outIdToken)
	{
		CopyIdTokenOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Auth_CopyIdToken(base.InnerHandle__BackingField, ref options2, out var outIdToken2);
			Helper.Dispose(ref options2);
			Helper.Get<IdTokenInternal, IdToken>(outIdToken2, out outIdToken);
			if (outIdToken2 != (IntPtr)0)
			{
				Bindings.EOS_Auth_IdToken_Release(outIdToken2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600203F")]
	[Address(RVA = "0x1BC3004", Offset = "0x1BBF004", Length = "0xE4")]
	public Result CopyUserAuthToken(ref CopyUserAuthTokenOptions options, EpicAccountId localUserId, out Token? outUserAuthToken)
	{
		if ((object)this != null && (object)localUserId != null)
		{
			CopyUserAuthTokenOptionsInternal options2 = default;
			Result result = Bindings.EOS_Auth_CopyUserAuthToken(base.InnerHandle__BackingField, ref options2, ((Handle)localUserId).InnerHandle__BackingField, out var outUserAuthToken2);
			Helper.Dispose(ref options2);
			Helper.Get<TokenInternal, Token>(outUserAuthToken2, out outUserAuthToken);
			if (outUserAuthToken2 != (IntPtr)0)
			{
				Bindings.EOS_Auth_Token_Release(outUserAuthToken2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6002040")]
	[Address(RVA = "0x1BC30F4", Offset = "0x1BBF0F4", Length = "0x17C")]
	public unsafe void DeletePersistentAuth(ref DeletePersistentAuthOptions options, object clientData, OnDeletePersistentAuthCallback completionDelegate)
	{
		OnDeletePersistentAuthCallback onDeletePersistentAuthCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onDeletePersistentAuthCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			DeletePersistentAuthOptionsInternal options2 = default;
			ref DeletePersistentAuthOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(DeletePersistentAuthOptions*)1;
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
				obj5 = onDeletePersistentAuthCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(DeletePersistentAuthOptions*)obj3;
				if (!flag2)
				{
					OnDeletePersistentAuthCallbackInternal completionDelegate2 = OnDeletePersistentAuthCallbackInternalImplementation.Delegate;
					Bindings.EOS_Auth_DeletePersistentAuth(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6002041")]
	[Address(RVA = "0x1BC33A0", Offset = "0x1BBF3A0", Length = "0xA8")]
	public EpicAccountId GetLoggedInAccountByIndex(int index)
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDBC28]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Auth_GetLoggedInAccountByIndex(base.InnerHandle__BackingField, index);
			// not recovered: Method not found @1EA0CC8
			EpicAccountId result = default;
			return result;
		}
		return (EpicAccountId)(object)new NullReferenceException();
	}

	[Token(Token = "0x6002042")]
	[Address(RVA = "0x1BC3448", Offset = "0x1BBF448", Length = "0x18")]
	public int GetLoggedInAccountsCount()
	{
		if ((object)this != null)
		{
			return Bindings.EOS_Auth_GetLoggedInAccountsCount(base.InnerHandle__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x6002043")]
	[Address(RVA = "0x1BC3460", Offset = "0x1BBF460", Length = "0x24")]
	public LoginStatus GetLoginStatus(EpicAccountId localUserId)
	{
		if ((object)this != null && (object)localUserId != null)
		{
			return Bindings.EOS_Auth_GetLoginStatus(base.InnerHandle__BackingField, ((Handle)localUserId).InnerHandle__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (LoginStatus)ex;
	}

	[Token(Token = "0x6002044")]
	[Address(RVA = "0x1BC3484", Offset = "0x1BBF484", Length = "0xBC")]
	public EpicAccountId GetMergedAccountByIndex(EpicAccountId localUserId, uint index)
	{
		if ((object)this != null && (object)localUserId != null)
		{
			// not recovered: Unmanaged memory load: [3CDBC28]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Auth_GetMergedAccountByIndex(base.InnerHandle__BackingField, ((Handle)localUserId).InnerHandle__BackingField, index);
			// not recovered: Method not found @1EA0CC8
			EpicAccountId result = default;
			return result;
		}
		return (EpicAccountId)(object)new NullReferenceException();
	}

	[Token(Token = "0x6002045")]
	[Address(RVA = "0x1BC3540", Offset = "0x1BBF540", Length = "0x24")]
	public uint GetMergedAccountsCount(EpicAccountId localUserId)
	{
		if ((object)this != null && (object)localUserId != null)
		{
			return Bindings.EOS_Auth_GetMergedAccountsCount(base.InnerHandle__BackingField, ((Handle)localUserId).InnerHandle__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6002046")]
	[Address(RVA = "0x1BC3564", Offset = "0x1BBF564", Length = "0xC0")]
	public Result GetSelectedAccountId(EpicAccountId localUserId, out EpicAccountId outSelectedAccountId)
	{
		if ((object)this != null && (object)localUserId != null)
		{
			// not recovered: Unmanaged memory load: [3CDBC28]
			object obj = 0;
			Result result = Bindings.EOS_Auth_GetSelectedAccountId(base.InnerHandle__BackingField, ((Handle)localUserId).InnerHandle__BackingField, out var _);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6002047")]
	[Address(RVA = "0x1BC3624", Offset = "0x1BBF624", Length = "0x188")]
	public unsafe void LinkAccount(ref LinkAccountOptions options, object clientData, OnLinkAccountCallback completionDelegate)
	{
		OnLinkAccountCallback onLinkAccountCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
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
			object obj2 = obj3;
			other = ref *(LinkAccountOptions*)1;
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
				obj5 = onLinkAccountCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(LinkAccountOptions*)obj3;
				if (!flag2)
				{
					OnLinkAccountCallbackInternal completionDelegate2 = OnLinkAccountCallbackInternalImplementation.Delegate;
					Bindings.EOS_Auth_LinkAccount(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6002048")]
	[Address(RVA = "0x1BC3840", Offset = "0x1BBF840", Length = "0x184")]
	public unsafe void Login(ref LoginOptions options, object clientData, OnLoginCallback completionDelegate)
	{
		OnLoginCallback onLoginCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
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
			object obj2 = obj3;
			other = ref *(LoginOptions*)1;
			LoginOptionsInternal loginOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				loginOptionsInternal = (LoginOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onLoginCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(LoginOptions*)obj3;
				if (!flag3)
				{
					OnLoginCallbackInternal completionDelegate2 = OnLoginCallbackInternalImplementation.Delegate;
					Bindings.EOS_Auth_Login(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			loginOptionsInternal = (LoginOptionsInternal)0;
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

	[Token(Token = "0x6002049")]
	[Address(RVA = "0x1BC3A8C", Offset = "0x1BBFA8C", Length = "0x180")]
	public unsafe void Logout(ref LogoutOptions options, object clientData, OnLogoutCallback completionDelegate)
	{
		OnLogoutCallback onLogoutCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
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
			object obj2 = obj3;
			other = ref *(LogoutOptions*)1;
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
				obj5 = onLogoutCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(LogoutOptions*)obj3;
				if (!flag2)
				{
					OnLogoutCallbackInternal completionDelegate2 = OnLogoutCallbackInternalImplementation.Delegate;
					Bindings.EOS_Auth_Logout(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x600204A")]
	[Address(RVA = "0x1BC3C88", Offset = "0x1BBFC88", Length = "0x18C")]
	public unsafe void QueryIdToken(ref QueryIdTokenOptions options, object clientData, OnQueryIdTokenCallback completionDelegate)
	{
		OnQueryIdTokenCallback onQueryIdTokenCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onQueryIdTokenCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryIdTokenOptionsInternal options2 = default;
			ref QueryIdTokenOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(QueryIdTokenOptions*)1;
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
				obj5 = onQueryIdTokenCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryIdTokenOptions*)obj6;
				if (!flag3)
				{
					OnQueryIdTokenCallbackInternal completionDelegate2 = OnQueryIdTokenCallbackInternalImplementation.Delegate;
					Bindings.EOS_Auth_QueryIdToken(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x600204B")]
	[Address(RVA = "0x1BC3E14", Offset = "0x1BBFE14", Length = "0x74")]
	public void RemoveNotifyLoginStatusChanged(ulong inId)
	{
		Bindings.EOS_Auth_RemoveNotifyLoginStatusChanged(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x600204C")]
	[Address(RVA = "0x1BC3E88", Offset = "0x1BBFE88", Length = "0x184")]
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
					Bindings.EOS_Auth_VerifyIdToken(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x600204D")]
	[Address(RVA = "0x1BC400C", Offset = "0x1BC000C", Length = "0x184")]
	public unsafe void VerifyUserAuth(ref VerifyUserAuthOptions options, object clientData, OnVerifyUserAuthCallback completionDelegate)
	{
		OnVerifyUserAuthCallback onVerifyUserAuthCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onVerifyUserAuthCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			VerifyUserAuthOptionsInternal options2 = default;
			ref VerifyUserAuthOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(VerifyUserAuthOptions*)1;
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
				obj5 = onVerifyUserAuthCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(VerifyUserAuthOptions*)obj6;
				if (!flag3)
				{
					OnVerifyUserAuthCallbackInternal completionDelegate2 = OnVerifyUserAuthCallbackInternalImplementation.Delegate;
					Bindings.EOS_Auth_VerifyUserAuth(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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
