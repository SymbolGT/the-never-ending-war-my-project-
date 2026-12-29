using System;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000552")]
public sealed class IntegratedPlatformInterface : Handle
{
	[Token(Token = "0x4000E7A")]
	public const int ADDNOTIFYUSERLOGINSTATUSCHANGED_API_LATEST = 1;

	[Token(Token = "0x4000E7B")]
	public const int CLEARUSERPRELOGOUTCALLBACK_API_LATEST = 1;

	[Token(Token = "0x4000E7C")]
	public const int CREATEINTEGRATEDPLATFORMOPTIONSCONTAINER_API_LATEST = 1;

	[Token(Token = "0x4000E7D")]
	public const int FINALIZEDEFERREDUSERLOGOUT_API_LATEST = 1;

	[Token(Token = "0x4000E7E")]
	public const int INTEGRATEDPLATFORMOPTIONSCONTAINER_ADD_API_LATEST = 1;

	[Token(Token = "0x4000E7F")]
	public const int OPTIONS_API_LATEST = 1;

	[Token(Token = "0x4000E80")]
	public const int SETUSERLOGINSTATUS_API_LATEST = 1;

	[Token(Token = "0x4000E81")]
	public const int SETUSERPRELOGOUTCALLBACK_API_LATEST = 1;

	[Token(Token = "0x60016B8")]
	[Address(RVA = "0x1B9B818", Offset = "0x1B97818", Length = "0x8")]
	public IntegratedPlatformInterface()
	{
	}

	[Token(Token = "0x60016B9")]
	[Address(RVA = "0x1B9B820", Offset = "0x1B97820", Length = "0x8")]
	public IntegratedPlatformInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x60016BA")]
	[Address(RVA = "0x1B9B828", Offset = "0x1B97828", Length = "0x188")]
	public unsafe ulong AddNotifyUserLoginStatusChanged(ref AddNotifyUserLoginStatusChangedOptions options, object clientData, OnUserLoginStatusChangedCallback callbackFunction)
	{
		OnUserLoginStatusChangedCallback onUserLoginStatusChangedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onUserLoginStatusChangedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyUserLoginStatusChangedOptions reference = ref *(AddNotifyUserLoginStatusChangedOptions*)1;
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
				obj5 = onUserLoginStatusChangedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyUserLoginStatusChangedOptions*)obj3;
				if (!flag2)
				{
					OnUserLoginStatusChangedCallbackInternal callbackFunction2 = OnUserLoginStatusChangedCallbackInternalImplementation.Delegate;
					AddNotifyUserLoginStatusChangedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_IntegratedPlatform_AddNotifyUserLoginStatusChanged(base.InnerHandle__BackingField, ref options2, clientDataPointer, callbackFunction2);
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

	[Token(Token = "0x60016BB")]
	[Address(RVA = "0x1B9BA64", Offset = "0x1B97A64", Length = "0x7C")]
	public void ClearUserPreLogoutCallback(ref ClearUserPreLogoutCallbackOptions options)
	{
		ClearUserPreLogoutCallbackOptionsInternal options2 = default;
		Bindings.EOS_IntegratedPlatform_ClearUserPreLogoutCallback(base.InnerHandle__BackingField, ref options2);
		Helper.Dispose(ref options2);
	}

	[Token(Token = "0x60016BC")]
	[Address(RVA = "0x1B9BAE0", Offset = "0x1B97AE0", Length = "0xB0")]
	public static Result CreateIntegratedPlatformOptionsContainer(ref CreateIntegratedPlatformOptionsContainerOptions options, out IntegratedPlatformOptionsContainer outIntegratedPlatformOptionsContainerHandle)
	{
		// not recovered: Unmanaged memory load: [3CDEF00]
		object obj = 0;
		CreateIntegratedPlatformOptionsContainerOptionsInternal options2 = default;
		Result result = Bindings.EOS_IntegratedPlatform_CreateIntegratedPlatformOptionsContainer(ref options2, out var _);
		Helper.Dispose(ref options2);
		// not recovered: Method not found @1EA0CC8
		return result;
	}

	[Token(Token = "0x60016BD")]
	[Address(RVA = "0x1B9BB90", Offset = "0x1B97B90", Length = "0xA0")]
	public Result FinalizeDeferredUserLogout(ref FinalizeDeferredUserLogoutOptions options)
	{
		FinalizeDeferredUserLogoutOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_IntegratedPlatform_FinalizeDeferredUserLogout(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60016BE")]
	[Address(RVA = "0x1B9BC30", Offset = "0x1B97C30", Length = "0x74")]
	public void RemoveNotifyUserLoginStatusChanged(ulong notificationId)
	{
		Bindings.EOS_IntegratedPlatform_RemoveNotifyUserLoginStatusChanged(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x60016BF")]
	[Address(RVA = "0x1B9BCA4", Offset = "0x1B97CA4", Length = "0xA0")]
	public Result SetUserLoginStatus(ref SetUserLoginStatusOptions options)
	{
		SetUserLoginStatusOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_IntegratedPlatform_SetUserLoginStatus(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60016C0")]
	[Address(RVA = "0x1B9BDDC", Offset = "0x1B97DDC", Length = "0x178")]
	public unsafe Result SetUserPreLogoutCallback(ref SetUserPreLogoutCallbackOptions options, object clientData, OnUserPreLogoutCallback callbackFunction)
	{
		OnUserPreLogoutCallback onUserPreLogoutCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onUserPreLogoutCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref SetUserPreLogoutCallbackOptions reference = ref *(SetUserPreLogoutCallbackOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01a6;
				}
				if (array.Length == 0)
				{
					goto IL_01be;
				}
				object obj5 = array + 32;
				obj5 = onUserPreLogoutCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(SetUserPreLogoutCallbackOptions*)obj3;
				if (!flag2)
				{
					OnUserPreLogoutCallbackInternal callbackFunction2 = OnUserPreLogoutCallbackInternalImplementation.Delegate;
					SetUserPreLogoutCallbackOptionsInternal options2 = default;
					Result result = Bindings.EOS_IntegratedPlatform_SetUserPreLogoutCallback(base.InnerHandle__BackingField, ref options2, clientDataPointer, callbackFunction2);
					Helper.Dispose(ref options2);
					return result;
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
		goto IL_01a6;
		IL_01a6:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01be;
		IL_01be:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (Result)ex4;
	}
}
