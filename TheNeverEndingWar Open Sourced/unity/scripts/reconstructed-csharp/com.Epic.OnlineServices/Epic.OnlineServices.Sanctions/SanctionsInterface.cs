using System;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001DD")]
public sealed class SanctionsInterface : Handle
{
	[Token(Token = "0x40005F6")]
	public const int COPYPLAYERSANCTIONBYINDEX_API_LATEST = 1;

	[Token(Token = "0x40005F7")]
	public const int CREATEPLAYERSANCTIONAPPEAL_API_LATEST = 1;

	[Token(Token = "0x40005F8")]
	public const int GETPLAYERSANCTIONCOUNT_API_LATEST = 1;

	[Token(Token = "0x40005F9")]
	public const int PLAYERSANCTION_API_LATEST = 2;

	[Token(Token = "0x40005FA")]
	public const int QUERYACTIVEPLAYERSANCTIONS_API_LATEST = 2;

	[Token(Token = "0x6000991")]
	[Address(RVA = "0x1B61DD0", Offset = "0x1B5DDD0", Length = "0x8")]
	public SanctionsInterface()
	{
	}

	[Token(Token = "0x6000992")]
	[Address(RVA = "0x1B61DD8", Offset = "0x1B5DDD8", Length = "0x8")]
	public SanctionsInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6000993")]
	[Address(RVA = "0x1B61DE0", Offset = "0x1B5DDE0", Length = "0xE8")]
	public Result CopyPlayerSanctionByIndex(ref CopyPlayerSanctionByIndexOptions options, out PlayerSanction? outSanction)
	{
		CopyPlayerSanctionByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Sanctions_CopyPlayerSanctionByIndex(base.InnerHandle__BackingField, ref options2, out var outSanction2);
			Helper.Dispose(ref options2);
			Helper.Get<PlayerSanctionInternal, PlayerSanction>(outSanction2, out outSanction);
			if (outSanction2 != (IntPtr)0)
			{
				Bindings.EOS_Sanctions_PlayerSanction_Release(outSanction2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000994")]
	[Address(RVA = "0x1B61EC8", Offset = "0x1B5DEC8", Length = "0x180")]
	public unsafe void CreatePlayerSanctionAppeal(ref CreatePlayerSanctionAppealOptions options, object clientData, CreatePlayerSanctionAppealCallback completionDelegate)
	{
		CreatePlayerSanctionAppealCallback createPlayerSanctionAppealCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (createPlayerSanctionAppealCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			CreatePlayerSanctionAppealOptionsInternal options2 = default;
			ref CreatePlayerSanctionAppealOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(CreatePlayerSanctionAppealOptions*)1;
			CreatePlayerSanctionAppealOptionsInternal createPlayerSanctionAppealOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				createPlayerSanctionAppealOptionsInternal = (CreatePlayerSanctionAppealOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = createPlayerSanctionAppealCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(CreatePlayerSanctionAppealOptions*)obj3;
				if (!flag3)
				{
					CreatePlayerSanctionAppealCallbackInternal completionDelegate2 = CreatePlayerSanctionAppealCallbackInternalImplementation.Delegate;
					Bindings.EOS_Sanctions_CreatePlayerSanctionAppeal(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			createPlayerSanctionAppealOptionsInternal = (CreatePlayerSanctionAppealOptionsInternal)0;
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

	[Token(Token = "0x6000995")]
	[Address(RVA = "0x1B62048", Offset = "0x1B5E048", Length = "0x9C")]
	public uint GetPlayerSanctionCount(ref GetPlayerSanctionCountOptions options)
	{
		GetPlayerSanctionCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Sanctions_GetPlayerSanctionCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6000996")]
	[Address(RVA = "0x1B620E4", Offset = "0x1B5E0E4", Length = "0x184")]
	public unsafe void QueryActivePlayerSanctions(ref QueryActivePlayerSanctionsOptions options, object clientData, OnQueryActivePlayerSanctionsCallback completionDelegate)
	{
		OnQueryActivePlayerSanctionsCallback onQueryActivePlayerSanctionsCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryActivePlayerSanctionsCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryActivePlayerSanctionsOptionsInternal options2 = default;
			ref QueryActivePlayerSanctionsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryActivePlayerSanctionsOptions*)1;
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
				obj5 = onQueryActivePlayerSanctionsCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(QueryActivePlayerSanctionsOptions*)obj3;
				if (!flag2)
				{
					OnQueryActivePlayerSanctionsCallbackInternal completionDelegate2 = OnQueryActivePlayerSanctionsCallbackInternalImplementation.Delegate;
					Bindings.EOS_Sanctions_QueryActivePlayerSanctions(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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
