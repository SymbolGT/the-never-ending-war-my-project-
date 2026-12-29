using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20000F9")]
public sealed class ActiveSession : Handle
{
	[Token(Token = "0x6000684")]
	[Address(RVA = "0x1B54648", Offset = "0x1B50648", Length = "0x8")]
	public ActiveSession()
	{
	}

	[Token(Token = "0x6000685")]
	[Address(RVA = "0x1B54650", Offset = "0x1B50650", Length = "0x28")]
	public ActiveSession(IntPtr innerHandle)
	{
		base.InnerHandle__BackingField = innerHandle;
	}

	[Token(Token = "0x6000686")]
	[Address(RVA = "0x1B54678", Offset = "0x1B50678", Length = "0xD0")]
	public Result CopyInfo(ref ActiveSessionCopyInfoOptions options, out ActiveSessionInfo? outActiveSessionInfo)
	{
		if ((object)this != null)
		{
			ActiveSessionCopyInfoOptionsInternal options2 = default;
			Result result = Bindings.EOS_ActiveSession_CopyInfo(base.InnerHandle__BackingField, ref options2, out var outActiveSessionInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<ActiveSessionInfoInternal, ActiveSessionInfo>(outActiveSessionInfo2, out outActiveSessionInfo);
			if (outActiveSessionInfo2 != (IntPtr)0)
			{
				Bindings.EOS_ActiveSession_Info_Release(outActiveSessionInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000687")]
	[Address(RVA = "0x1B54754", Offset = "0x1B50754", Length = "0xBC")]
	public ProductUserId GetRegisteredPlayerByIndex(ref ActiveSessionGetRegisteredPlayerByIndexOptions options)
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDBC30]
			object obj = 0;
			ActiveSessionGetRegisteredPlayerByIndexOptionsInternal options2 = default;
			IntPtr intPtr = Bindings.EOS_ActiveSession_GetRegisteredPlayerByIndex(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			ProductUserId result = default;
			return result;
		}
		return (ProductUserId)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000688")]
	[Address(RVA = "0x1B54824", Offset = "0x1B50824", Length = "0x84")]
	public uint GetRegisteredPlayerCount(ref ActiveSessionGetRegisteredPlayerCountOptions options)
	{
		if ((object)this != null)
		{
			ActiveSessionGetRegisteredPlayerCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_ActiveSession_GetRegisteredPlayerCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6000689")]
	[Address(RVA = "0x1B548B4", Offset = "0x1B508B4", Length = "0x14")]
	public void Release()
	{
		Bindings.EOS_ActiveSession_Release(base.InnerHandle__BackingField);
	}
}
