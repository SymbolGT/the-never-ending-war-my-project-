using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001A3")]
public sealed class SessionSearch : Handle
{
	[Token(Token = "0x60008B3")]
	[Address(RVA = "0x1B5CF98", Offset = "0x1B58F98", Length = "0x8")]
	public SessionSearch()
	{
	}

	[Token(Token = "0x60008B4")]
	[Address(RVA = "0x1B5CFA0", Offset = "0x1B58FA0", Length = "0x8")]
	public SessionSearch(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x60008B5")]
	[Address(RVA = "0x1B5CFA8", Offset = "0x1B58FA8", Length = "0xD4")]
	public Result CopySearchResultByIndex(ref SessionSearchCopySearchResultByIndexOptions options, out SessionDetails outSessionHandle)
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDC990]
			object obj = 0;
			SessionSearchCopySearchResultByIndexOptionsInternal options2 = default;
			Result result = Bindings.EOS_SessionSearch_CopySearchResultByIndex(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60008B6")]
	[Address(RVA = "0x1B5D090", Offset = "0x1B59090", Length = "0x17C")]
	public unsafe void Find(ref SessionSearchFindOptions options, object clientData, SessionSearchOnFindCallback completionDelegate)
	{
		SessionSearchOnFindCallback sessionSearchOnFindCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (sessionSearchOnFindCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			SessionSearchFindOptionsInternal options2 = default;
			ref SessionSearchFindOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(SessionSearchFindOptions*)1;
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
				obj5 = sessionSearchOnFindCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(SessionSearchFindOptions*)obj3;
				if (!flag2)
				{
					SessionSearchOnFindCallbackInternal completionDelegate2 = SessionSearchOnFindCallbackInternalImplementation.Delegate;
					Bindings.EOS_SessionSearch_Find(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x60008B7")]
	[Address(RVA = "0x1B5D33C", Offset = "0x1B5933C", Length = "0x88")]
	public uint GetSearchResultCount(ref SessionSearchGetSearchResultCountOptions options)
	{
		if ((object)this != null)
		{
			SessionSearchGetSearchResultCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_SessionSearch_GetSearchResultCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60008B8")]
	[Address(RVA = "0x1B5D3D0", Offset = "0x1B593D0", Length = "0x18")]
	public void Release()
	{
		Bindings.EOS_SessionSearch_Release(base.InnerHandle__BackingField);
	}

	[Token(Token = "0x60008B9")]
	[Address(RVA = "0x1B5D3E8", Offset = "0x1B593E8", Length = "0xA0")]
	public Result RemoveParameter(ref SessionSearchRemoveParameterOptions options)
	{
		SessionSearchRemoveParameterOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_SessionSearch_RemoveParameter(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60008BA")]
	[Address(RVA = "0x1B5D510", Offset = "0x1B59510", Length = "0x9C")]
	public Result SetMaxResults(ref SessionSearchSetMaxResultsOptions options)
	{
		if ((object)this != null)
		{
			SessionSearchSetMaxResultsOptionsInternal options2 = default;
			Result result = Bindings.EOS_SessionSearch_SetMaxResults(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60008BB")]
	[Address(RVA = "0x1B5D5C0", Offset = "0x1B595C0", Length = "0xA0")]
	public Result SetParameter(ref SessionSearchSetParameterOptions options)
	{
		SessionSearchSetParameterOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_SessionSearch_SetParameter(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60008BC")]
	[Address(RVA = "0x1B5D720", Offset = "0x1B59720", Length = "0x9C")]
	public Result SetSessionId(ref SessionSearchSetSessionIdOptions options)
	{
		SessionSearchSetSessionIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_SessionSearch_SetSessionId(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60008BD")]
	[Address(RVA = "0x1B5D838", Offset = "0x1B59838", Length = "0x9C")]
	public Result SetTargetUserId(ref SessionSearchSetTargetUserIdOptions options)
	{
		SessionSearchSetTargetUserIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_SessionSearch_SetTargetUserId(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}
}
