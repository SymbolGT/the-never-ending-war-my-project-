using System;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000054")]
public sealed class UserInfoInterface : Handle
{
	[Token(Token = "0x40001E9")]
	public const int BESTDISPLAYNAME_API_LATEST = 1;

	[Token(Token = "0x40001EA")]
	public const int COPYBESTDISPLAYNAMEWITHPLATFORM_API_LATEST = 1;

	[Token(Token = "0x40001EB")]
	public const int COPYBESTDISPLAYNAME_API_LATEST = 1;

	[Token(Token = "0x40001EC")]
	public const int COPYEXTERNALUSERINFOBYACCOUNTID_API_LATEST = 1;

	[Token(Token = "0x40001ED")]
	public const int COPYEXTERNALUSERINFOBYACCOUNTTYPE_API_LATEST = 1;

	[Token(Token = "0x40001EE")]
	public const int COPYEXTERNALUSERINFOBYINDEX_API_LATEST = 1;

	[Token(Token = "0x40001EF")]
	public const int COPYUSERINFO_API_LATEST = 3;

	[Token(Token = "0x40001F0")]
	public const int EXTERNALUSERINFO_API_LATEST = 2;

	[Token(Token = "0x40001F1")]
	public const int GETEXTERNALUSERINFOCOUNT_API_LATEST = 1;

	[Token(Token = "0x40001F2")]
	public const int GETLOCALPLATFORMTYPE_API_LATEST = 1;

	[Token(Token = "0x40001F3")]
	public const int MAX_DISPLAYNAME_CHARACTERS = 16;

	[Token(Token = "0x40001F4")]
	public const int MAX_DISPLAYNAME_UTF8_LENGTH = 64;

	[Token(Token = "0x40001F5")]
	public const int QUERYUSERINFOBYDISPLAYNAME_API_LATEST = 1;

	[Token(Token = "0x40001F6")]
	public const int QUERYUSERINFOBYEXTERNALACCOUNT_API_LATEST = 1;

	[Token(Token = "0x40001F7")]
	public const int QUERYUSERINFO_API_LATEST = 1;

	[Token(Token = "0x6000416")]
	[Address(RVA = "0x1B49CB4", Offset = "0x1B45CB4", Length = "0x8")]
	public UserInfoInterface()
	{
	}

	[Token(Token = "0x6000417")]
	[Address(RVA = "0x1B49CBC", Offset = "0x1B45CBC", Length = "0x28")]
	public UserInfoInterface(IntPtr innerHandle)
	{
		base.InnerHandle__BackingField = innerHandle;
	}

	[Token(Token = "0x6000418")]
	[Address(RVA = "0x1B49CE4", Offset = "0x1B45CE4", Length = "0xE0")]
	public Result CopyBestDisplayName(ref CopyBestDisplayNameOptions options, out BestDisplayName? outBestDisplayName)
	{
		CopyBestDisplayNameOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_UserInfo_CopyBestDisplayName(base.InnerHandle__BackingField, ref options2, out var outBestDisplayName2);
			Helper.Dispose(ref options2);
			Helper.Get<BestDisplayNameInternal, BestDisplayName>(outBestDisplayName2, out outBestDisplayName);
			if (outBestDisplayName2 != (IntPtr)0)
			{
				Bindings.EOS_UserInfo_BestDisplayName_Release(outBestDisplayName2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000419")]
	[Address(RVA = "0x1B49DC4", Offset = "0x1B45DC4", Length = "0xE0")]
	public Result CopyBestDisplayNameWithPlatform(ref CopyBestDisplayNameWithPlatformOptions options, out BestDisplayName? outBestDisplayName)
	{
		CopyBestDisplayNameWithPlatformOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_UserInfo_CopyBestDisplayNameWithPlatform(base.InnerHandle__BackingField, ref options2, out var outBestDisplayName2);
			Helper.Dispose(ref options2);
			Helper.Get<BestDisplayNameInternal, BestDisplayName>(outBestDisplayName2, out outBestDisplayName);
			if (outBestDisplayName2 != (IntPtr)0)
			{
				Bindings.EOS_UserInfo_BestDisplayName_Release(outBestDisplayName2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600041A")]
	[Address(RVA = "0x1B49EA4", Offset = "0x1B45EA4", Length = "0xE0")]
	public Result CopyExternalUserInfoByAccountId(ref CopyExternalUserInfoByAccountIdOptions options, out ExternalUserInfo? outExternalUserInfo)
	{
		CopyExternalUserInfoByAccountIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_UserInfo_CopyExternalUserInfoByAccountId(base.InnerHandle__BackingField, ref options2, out var outExternalUserInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<ExternalUserInfoInternal, ExternalUserInfo>(outExternalUserInfo2, out outExternalUserInfo);
			if (outExternalUserInfo2 != (IntPtr)0)
			{
				Bindings.EOS_UserInfo_ExternalUserInfo_Release(outExternalUserInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600041B")]
	[Address(RVA = "0x1B49F84", Offset = "0x1B45F84", Length = "0xE0")]
	public Result CopyExternalUserInfoByAccountType(ref CopyExternalUserInfoByAccountTypeOptions options, out ExternalUserInfo? outExternalUserInfo)
	{
		CopyExternalUserInfoByAccountTypeOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_UserInfo_CopyExternalUserInfoByAccountType(base.InnerHandle__BackingField, ref options2, out var outExternalUserInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<ExternalUserInfoInternal, ExternalUserInfo>(outExternalUserInfo2, out outExternalUserInfo);
			if (outExternalUserInfo2 != (IntPtr)0)
			{
				Bindings.EOS_UserInfo_ExternalUserInfo_Release(outExternalUserInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600041C")]
	[Address(RVA = "0x1B4A064", Offset = "0x1B46064", Length = "0xE0")]
	public Result CopyExternalUserInfoByIndex(ref CopyExternalUserInfoByIndexOptions options, out ExternalUserInfo? outExternalUserInfo)
	{
		CopyExternalUserInfoByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_UserInfo_CopyExternalUserInfoByIndex(base.InnerHandle__BackingField, ref options2, out var outExternalUserInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<ExternalUserInfoInternal, ExternalUserInfo>(outExternalUserInfo2, out outExternalUserInfo);
			if (outExternalUserInfo2 != (IntPtr)0)
			{
				Bindings.EOS_UserInfo_ExternalUserInfo_Release(outExternalUserInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600041D")]
	[Address(RVA = "0x1B4A144", Offset = "0x1B46144", Length = "0xE0")]
	public Result CopyUserInfo(ref CopyUserInfoOptions options, out UserInfoData? outUserInfo)
	{
		CopyUserInfoOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_UserInfo_CopyUserInfo(base.InnerHandle__BackingField, ref options2, out var outUserInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<UserInfoDataInternal, UserInfoData>(outUserInfo2, out outUserInfo);
			if (outUserInfo2 != (IntPtr)0)
			{
				Bindings.EOS_UserInfo_Release(outUserInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600041E")]
	[Address(RVA = "0x1B4A224", Offset = "0x1B46224", Length = "0x9C")]
	public uint GetExternalUserInfoCount(ref GetExternalUserInfoCountOptions options)
	{
		GetExternalUserInfoCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_UserInfo_GetExternalUserInfoCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x600041F")]
	[Address(RVA = "0x1B4A2C0", Offset = "0x1B462C0", Length = "0x84")]
	public uint GetLocalPlatformType(ref GetLocalPlatformTypeOptions options)
	{
		if ((object)this != null)
		{
			GetLocalPlatformTypeOptionsInternal options2 = default;
			uint result = Bindings.EOS_UserInfo_GetLocalPlatformType(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6000420")]
	[Address(RVA = "0x1B4A344", Offset = "0x1B46344", Length = "0x17C")]
	public unsafe void QueryUserInfo(ref QueryUserInfoOptions options, object clientData, OnQueryUserInfoCallback completionDelegate)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (completionDelegate != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryUserInfoOptionsInternal options2 = default;
			ref QueryUserInfoOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryUserInfoOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v90 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = completionDelegate;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(QueryUserInfoOptions*)obj3;
				if (!flag2)
				{
					OnQueryUserInfoCallbackInternal completionDelegate2 = OnQueryUserInfoCallbackInternalImplementation.Delegate;
					Bindings.EOS_UserInfo_QueryUserInfo(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000421")]
	[Address(RVA = "0x1B4A4C0", Offset = "0x1B464C0", Length = "0x17C")]
	public unsafe void QueryUserInfoByDisplayName(ref QueryUserInfoByDisplayNameOptions options, object clientData, OnQueryUserInfoByDisplayNameCallback completionDelegate)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (completionDelegate != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryUserInfoByDisplayNameOptionsInternal options2 = default;
			ref QueryUserInfoByDisplayNameOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryUserInfoByDisplayNameOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v90 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = completionDelegate;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(QueryUserInfoByDisplayNameOptions*)obj3;
				if (!flag2)
				{
					OnQueryUserInfoByDisplayNameCallbackInternal completionDelegate2 = OnQueryUserInfoByDisplayNameCallbackInternalImplementation.Delegate;
					Bindings.EOS_UserInfo_QueryUserInfoByDisplayName(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000422")]
	[Address(RVA = "0x1B4A63C", Offset = "0x1B4663C", Length = "0x178")]
	public unsafe void QueryUserInfoByExternalAccount(ref QueryUserInfoByExternalAccountOptions options, object clientData, OnQueryUserInfoByExternalAccountCallback completionDelegate)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (completionDelegate != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryUserInfoByExternalAccountOptionsInternal options2 = default;
			ref QueryUserInfoByExternalAccountOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryUserInfoByExternalAccountOptions*)1;
			QueryUserInfoByExternalAccountOptionsInternal queryUserInfoByExternalAccountOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v89 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				queryUserInfoByExternalAccountOptionsInternal = (QueryUserInfoByExternalAccountOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = completionDelegate;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryUserInfoByExternalAccountOptions*)obj3;
				if (!flag3)
				{
					OnQueryUserInfoByExternalAccountCallbackInternal completionDelegate2 = OnQueryUserInfoByExternalAccountCallbackInternalImplementation.Delegate;
					Bindings.EOS_UserInfo_QueryUserInfoByExternalAccount(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			queryUserInfoByExternalAccountOptionsInternal = (QueryUserInfoByExternalAccountOptionsInternal)0;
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
}
