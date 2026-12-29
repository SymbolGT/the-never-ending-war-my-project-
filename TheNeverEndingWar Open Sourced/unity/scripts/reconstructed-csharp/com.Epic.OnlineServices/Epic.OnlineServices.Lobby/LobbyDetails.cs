using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200042B")]
public sealed class LobbyDetails : Handle
{
	[Token(Token = "0x6001289")]
	[Address(RVA = "0x1B86B70", Offset = "0x1B82B70", Length = "0x8")]
	public LobbyDetails()
	{
	}

	[Token(Token = "0x600128A")]
	[Address(RVA = "0x1B86B78", Offset = "0x1B82B78", Length = "0x8")]
	public LobbyDetails(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x600128B")]
	[Address(RVA = "0x1B86B80", Offset = "0x1B82B80", Length = "0xE4")]
	public Result CopyAttributeByIndex(ref LobbyDetailsCopyAttributeByIndexOptions options, out Attribute? outAttribute)
	{
		if ((object)this != null)
		{
			LobbyDetailsCopyAttributeByIndexOptionsInternal options2 = default;
			Result result = Bindings.EOS_LobbyDetails_CopyAttributeByIndex(base.InnerHandle__BackingField, ref options2, out var outAttribute2);
			Helper.Dispose(ref options2);
			Helper.Get<AttributeInternal, Attribute>(outAttribute2, out outAttribute);
			if (outAttribute2 != (IntPtr)0)
			{
				Bindings.EOS_Lobby_Attribute_Release(outAttribute2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600128C")]
	[Address(RVA = "0x1B86C78", Offset = "0x1B82C78", Length = "0xE4")]
	public Result CopyAttributeByKey(ref LobbyDetailsCopyAttributeByKeyOptions options, out Attribute? outAttribute)
	{
		LobbyDetailsCopyAttributeByKeyOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbyDetails_CopyAttributeByKey(base.InnerHandle__BackingField, ref options2, out var outAttribute2);
			Helper.Dispose(ref options2);
			Helper.Get<AttributeInternal, Attribute>(outAttribute2, out outAttribute);
			if (outAttribute2 != (IntPtr)0)
			{
				Bindings.EOS_Lobby_Attribute_Release(outAttribute2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600128D")]
	[Address(RVA = "0x1B86DD8", Offset = "0x1B82DD8", Length = "0xD8")]
	public Result CopyInfo(ref LobbyDetailsCopyInfoOptions options, out LobbyDetailsInfo? outLobbyDetailsInfo)
	{
		if ((object)this != null)
		{
			LobbyDetailsCopyInfoOptionsInternal options2 = default;
			Result result = Bindings.EOS_LobbyDetails_CopyInfo(base.InnerHandle__BackingField, ref options2, out var outLobbyDetailsInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<LobbyDetailsInfoInternal, LobbyDetailsInfo>(outLobbyDetailsInfo2, out outLobbyDetailsInfo);
			if (outLobbyDetailsInfo2 != (IntPtr)0)
			{
				Bindings.EOS_LobbyDetails_Info_Release(outLobbyDetailsInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600128E")]
	[Address(RVA = "0x1B86EBC", Offset = "0x1B82EBC", Length = "0xE8")]
	public Result CopyMemberAttributeByIndex(ref LobbyDetailsCopyMemberAttributeByIndexOptions options, out Attribute? outAttribute)
	{
		LobbyDetailsCopyMemberAttributeByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbyDetails_CopyMemberAttributeByIndex(base.InnerHandle__BackingField, ref options2, out var outAttribute2);
			Helper.Dispose(ref options2);
			Helper.Get<AttributeInternal, Attribute>(outAttribute2, out outAttribute);
			if (outAttribute2 != (IntPtr)0)
			{
				Bindings.EOS_Lobby_Attribute_Release(outAttribute2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600128F")]
	[Address(RVA = "0x1B8702C", Offset = "0x1B8302C", Length = "0xE8")]
	public Result CopyMemberAttributeByKey(ref LobbyDetailsCopyMemberAttributeByKeyOptions options, out Attribute? outAttribute)
	{
		LobbyDetailsCopyMemberAttributeByKeyOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbyDetails_CopyMemberAttributeByKey(base.InnerHandle__BackingField, ref options2, out var outAttribute2);
			Helper.Dispose(ref options2);
			Helper.Get<AttributeInternal, Attribute>(outAttribute2, out outAttribute);
			if (outAttribute2 != (IntPtr)0)
			{
				Bindings.EOS_Lobby_Attribute_Release(outAttribute2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001290")]
	[Address(RVA = "0x1B871A0", Offset = "0x1B831A0", Length = "0xE4")]
	public Result CopyMemberInfo(ref LobbyDetailsCopyMemberInfoOptions options, out LobbyDetailsMemberInfo? outLobbyDetailsMemberInfo)
	{
		LobbyDetailsCopyMemberInfoOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbyDetails_CopyMemberInfo(base.InnerHandle__BackingField, ref options2, out var outLobbyDetailsMemberInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<LobbyDetailsMemberInfoInternal, LobbyDetailsMemberInfo>(outLobbyDetailsMemberInfo2, out outLobbyDetailsMemberInfo);
			if (outLobbyDetailsMemberInfo2 != (IntPtr)0)
			{
				Bindings.EOS_LobbyDetails_MemberInfo_Release(outLobbyDetailsMemberInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001291")]
	[Address(RVA = "0x1B87300", Offset = "0x1B83300", Length = "0x88")]
	public uint GetAttributeCount(ref LobbyDetailsGetAttributeCountOptions options)
	{
		if ((object)this != null)
		{
			LobbyDetailsGetAttributeCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_LobbyDetails_GetAttributeCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6001292")]
	[Address(RVA = "0x1B87394", Offset = "0x1B83394", Length = "0xB8")]
	public ProductUserId GetLobbyOwner(ref LobbyDetailsGetLobbyOwnerOptions options)
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDBC30]
			object obj = 0;
			LobbyDetailsGetLobbyOwnerOptionsInternal options2 = default;
			IntPtr intPtr = Bindings.EOS_LobbyDetails_GetLobbyOwner(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			ProductUserId result = default;
			return result;
		}
		return (ProductUserId)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001293")]
	[Address(RVA = "0x1B87458", Offset = "0x1B83458", Length = "0x9C")]
	public uint GetMemberAttributeCount(ref LobbyDetailsGetMemberAttributeCountOptions options)
	{
		LobbyDetailsGetMemberAttributeCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_LobbyDetails_GetMemberAttributeCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6001294")]
	[Address(RVA = "0x1B87570", Offset = "0x1B83570", Length = "0xC0")]
	public ProductUserId GetMemberByIndex(ref LobbyDetailsGetMemberByIndexOptions options)
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDBC30]
			object obj = 0;
			LobbyDetailsGetMemberByIndexOptionsInternal options2 = default;
			IntPtr intPtr = Bindings.EOS_LobbyDetails_GetMemberByIndex(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			ProductUserId result = default;
			return result;
		}
		return (ProductUserId)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001295")]
	[Address(RVA = "0x1B87644", Offset = "0x1B83644", Length = "0x88")]
	public uint GetMemberCount(ref LobbyDetailsGetMemberCountOptions options)
	{
		if ((object)this != null)
		{
			LobbyDetailsGetMemberCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_LobbyDetails_GetMemberCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6001296")]
	[Address(RVA = "0x1B876D8", Offset = "0x1B836D8", Length = "0x18")]
	public void Release()
	{
		Bindings.EOS_LobbyDetails_Release(base.InnerHandle__BackingField);
	}
}
