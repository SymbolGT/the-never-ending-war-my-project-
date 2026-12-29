using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000467")]
public sealed class LobbySearch : Handle
{
	[Token(Token = "0x6001383")]
	[Address(RVA = "0x1B8D91C", Offset = "0x1B8991C", Length = "0x8")]
	public LobbySearch()
	{
	}

	[Token(Token = "0x6001384")]
	[Address(RVA = "0x1B8D924", Offset = "0x1B89924", Length = "0x8")]
	public LobbySearch(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6001385")]
	[Address(RVA = "0x1B8D92C", Offset = "0x1B8992C", Length = "0xD4")]
	public Result CopySearchResultByIndex(ref LobbySearchCopySearchResultByIndexOptions options, out LobbyDetails outLobbyDetailsHandle)
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDE4B8]
			object obj = 0;
			LobbySearchCopySearchResultByIndexOptionsInternal options2 = default;
			Result result = Bindings.EOS_LobbySearch_CopySearchResultByIndex(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001386")]
	[Address(RVA = "0x1B8DA14", Offset = "0x1B89A14", Length = "0x17C")]
	public unsafe void Find(ref LobbySearchFindOptions options, object clientData, LobbySearchOnFindCallback completionDelegate)
	{
		LobbySearchOnFindCallback lobbySearchOnFindCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (lobbySearchOnFindCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			LobbySearchFindOptionsInternal options2 = default;
			ref LobbySearchFindOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(LobbySearchFindOptions*)1;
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
				obj5 = lobbySearchOnFindCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(LobbySearchFindOptions*)obj3;
				if (!flag2)
				{
					LobbySearchOnFindCallbackInternal completionDelegate2 = LobbySearchOnFindCallbackInternalImplementation.Delegate;
					Bindings.EOS_LobbySearch_Find(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6001387")]
	[Address(RVA = "0x1B8DCC0", Offset = "0x1B89CC0", Length = "0x88")]
	public uint GetSearchResultCount(ref LobbySearchGetSearchResultCountOptions options)
	{
		if ((object)this != null)
		{
			LobbySearchGetSearchResultCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_LobbySearch_GetSearchResultCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6001388")]
	[Address(RVA = "0x1B8DD54", Offset = "0x1B89D54", Length = "0x18")]
	public void Release()
	{
		Bindings.EOS_LobbySearch_Release(base.InnerHandle__BackingField);
	}

	[Token(Token = "0x6001389")]
	[Address(RVA = "0x1B8DD6C", Offset = "0x1B89D6C", Length = "0xA0")]
	public Result RemoveParameter(ref LobbySearchRemoveParameterOptions options)
	{
		LobbySearchRemoveParameterOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbySearch_RemoveParameter(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600138A")]
	[Address(RVA = "0x1B8DE94", Offset = "0x1B89E94", Length = "0x9C")]
	public Result SetLobbyId(ref LobbySearchSetLobbyIdOptions options)
	{
		LobbySearchSetLobbyIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbySearch_SetLobbyId(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600138B")]
	[Address(RVA = "0x1B8DFAC", Offset = "0x1B89FAC", Length = "0x9C")]
	public Result SetMaxResults(ref LobbySearchSetMaxResultsOptions options)
	{
		if ((object)this != null)
		{
			LobbySearchSetMaxResultsOptionsInternal options2 = default;
			Result result = Bindings.EOS_LobbySearch_SetMaxResults(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600138C")]
	[Address(RVA = "0x1B8E05C", Offset = "0x1B8A05C", Length = "0xA0")]
	public Result SetParameter(ref LobbySearchSetParameterOptions options)
	{
		LobbySearchSetParameterOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbySearch_SetParameter(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600138D")]
	[Address(RVA = "0x1B8E1BC", Offset = "0x1B8A1BC", Length = "0x9C")]
	public Result SetTargetUserId(ref LobbySearchSetTargetUserIdOptions options)
	{
		LobbySearchSetTargetUserIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbySearch_SetTargetUserId(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}
}
