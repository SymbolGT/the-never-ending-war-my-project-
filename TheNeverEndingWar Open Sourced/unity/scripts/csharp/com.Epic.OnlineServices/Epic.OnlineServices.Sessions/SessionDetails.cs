using System;
using Cpp2ILInjected;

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
	{
	}

	[Token(Token = "0x6000827")]
	[Address(RVA = "0x1B5B5C8", Offset = "0x1B575C8", Length = "0xD8")]
	public Result CopyInfo(ref SessionDetailsCopyInfoOptions options, out SessionDetailsInfo? outSessionInfo)
	{
		outSessionInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x6000828")]
	[Address(RVA = "0x1B5B6AC", Offset = "0x1B576AC", Length = "0xE4")]
	public Result CopySessionAttributeByIndex(ref SessionDetailsCopySessionAttributeByIndexOptions options, out SessionDetailsAttribute? outSessionAttribute)
	{
		outSessionAttribute = null;
		return Result.Success;
	}

	[Token(Token = "0x6000829")]
	[Address(RVA = "0x1B5B7A4", Offset = "0x1B577A4", Length = "0xE4")]
	public Result CopySessionAttributeByKey(ref SessionDetailsCopySessionAttributeByKeyOptions options, out SessionDetailsAttribute? outSessionAttribute)
	{
		outSessionAttribute = null;
		return Result.Success;
	}

	[Token(Token = "0x600082A")]
	[Address(RVA = "0x1B5B904", Offset = "0x1B57904", Length = "0x88")]
	public uint GetSessionAttributeCount(ref SessionDetailsGetSessionAttributeCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x600082B")]
	[Address(RVA = "0x1B5B998", Offset = "0x1B57998", Length = "0x18")]
	public void Release()
	{
	}
}
