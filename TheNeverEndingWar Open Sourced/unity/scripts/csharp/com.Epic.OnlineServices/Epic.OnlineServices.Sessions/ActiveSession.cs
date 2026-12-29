using System;
using Cpp2ILInjected;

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
	}

	[Token(Token = "0x6000686")]
	[Address(RVA = "0x1B54678", Offset = "0x1B50678", Length = "0xD0")]
	public Result CopyInfo(ref ActiveSessionCopyInfoOptions options, out ActiveSessionInfo? outActiveSessionInfo)
	{
		outActiveSessionInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x6000687")]
	[Address(RVA = "0x1B54754", Offset = "0x1B50754", Length = "0xBC")]
	public ProductUserId GetRegisteredPlayerByIndex(ref ActiveSessionGetRegisteredPlayerByIndexOptions options)
	{
		return null;
	}

	[Token(Token = "0x6000688")]
	[Address(RVA = "0x1B54824", Offset = "0x1B50824", Length = "0x84")]
	public uint GetRegisteredPlayerCount(ref ActiveSessionGetRegisteredPlayerCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6000689")]
	[Address(RVA = "0x1B548B4", Offset = "0x1B508B4", Length = "0x14")]
	public void Release()
	{
	}
}
