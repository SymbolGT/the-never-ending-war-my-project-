using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200017B")]
public sealed class SessionDetails : Handle
{
	[Token(Token = "0x6000825")]
	[Address(RVA = "0x1B5B5B8", Offset = "0x1B575B8", Length = "0x8")]
	public SessionDetails()
	{
	}

	[Token(Token = "0x6000826")]
	[Address(RVA = "0x1B5B5C0", Offset = "0x1B575C0", Length = "0x8")]
	public SessionDetails(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6000827")]
	[Address(RVA = "0x1B5B5C8", Offset = "0x1B575C8", Length = "0xD8")]
	public Result CopyInfo(ref SessionDetailsCopyInfoOptions options, out SessionDetailsInfo? outSessionInfo)
	{
		if ((object)this != null)
		{
			SessionDetailsCopyInfoOptionsInternal options2 = default;
			Result result = Bindings.EOS_SessionDetails_CopyInfo(base.InnerHandle__BackingField, ref options2, out var outSessionInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<SessionDetailsInfoInternal, SessionDetailsInfo>(outSessionInfo2, out outSessionInfo);
			if (outSessionInfo2 != (IntPtr)0)
			{
				Bindings.EOS_SessionDetails_Info_Release(outSessionInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000828")]
	[Address(RVA = "0x1B5B6AC", Offset = "0x1B576AC", Length = "0xE4")]
	public Result CopySessionAttributeByIndex(ref SessionDetailsCopySessionAttributeByIndexOptions options, out SessionDetailsAttribute? outSessionAttribute)
	{
		if ((object)this != null)
		{
			SessionDetailsCopySessionAttributeByIndexOptionsInternal options2 = default;
			Result result = Bindings.EOS_SessionDetails_CopySessionAttributeByIndex(base.InnerHandle__BackingField, ref options2, out var outSessionAttribute2);
			Helper.Dispose(ref options2);
			Helper.Get<SessionDetailsAttributeInternal, SessionDetailsAttribute>(outSessionAttribute2, out outSessionAttribute);
			if (outSessionAttribute2 != (IntPtr)0)
			{
				Bindings.EOS_SessionDetails_Attribute_Release(outSessionAttribute2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000829")]
	[Address(RVA = "0x1B5B7A4", Offset = "0x1B577A4", Length = "0xE4")]
	public Result CopySessionAttributeByKey(ref SessionDetailsCopySessionAttributeByKeyOptions options, out SessionDetailsAttribute? outSessionAttribute)
	{
		SessionDetailsCopySessionAttributeByKeyOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_SessionDetails_CopySessionAttributeByKey(base.InnerHandle__BackingField, ref options2, out var outSessionAttribute2);
			Helper.Dispose(ref options2);
			Helper.Get<SessionDetailsAttributeInternal, SessionDetailsAttribute>(outSessionAttribute2, out outSessionAttribute);
			if (outSessionAttribute2 != (IntPtr)0)
			{
				Bindings.EOS_SessionDetails_Attribute_Release(outSessionAttribute2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600082A")]
	[Address(RVA = "0x1B5B904", Offset = "0x1B57904", Length = "0x88")]
	public uint GetSessionAttributeCount(ref SessionDetailsGetSessionAttributeCountOptions options)
	{
		if ((object)this != null)
		{
			SessionDetailsGetSessionAttributeCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_SessionDetails_GetSessionAttributeCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x600082B")]
	[Address(RVA = "0x1B5B998", Offset = "0x1B57998", Length = "0x18")]
	public void Release()
	{
		Bindings.EOS_SessionDetails_Release(base.InnerHandle__BackingField);
	}
}
