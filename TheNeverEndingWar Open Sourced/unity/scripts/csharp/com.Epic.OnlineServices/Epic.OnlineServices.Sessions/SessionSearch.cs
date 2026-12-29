using System;
using Cpp2ILInjected;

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
	{
	}

	[Token(Token = "0x60008B5")]
	[Address(RVA = "0x1B5CFA8", Offset = "0x1B58FA8", Length = "0xD4")]
	public Result CopySearchResultByIndex(ref SessionSearchCopySearchResultByIndexOptions options, out SessionDetails outSessionHandle)
	{
		outSessionHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x60008B6")]
	[Address(RVA = "0x1B5D090", Offset = "0x1B59090", Length = "0x17C")]
	public void Find(ref SessionSearchFindOptions options, object clientData, SessionSearchOnFindCallback completionDelegate)
	{
	}

	[Token(Token = "0x60008B7")]
	[Address(RVA = "0x1B5D33C", Offset = "0x1B5933C", Length = "0x88")]
	public uint GetSearchResultCount(ref SessionSearchGetSearchResultCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x60008B8")]
	[Address(RVA = "0x1B5D3D0", Offset = "0x1B593D0", Length = "0x18")]
	public void Release()
	{
	}

	[Token(Token = "0x60008B9")]
	[Address(RVA = "0x1B5D3E8", Offset = "0x1B593E8", Length = "0xA0")]
	public Result RemoveParameter(ref SessionSearchRemoveParameterOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x60008BA")]
	[Address(RVA = "0x1B5D510", Offset = "0x1B59510", Length = "0x9C")]
	public Result SetMaxResults(ref SessionSearchSetMaxResultsOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x60008BB")]
	[Address(RVA = "0x1B5D5C0", Offset = "0x1B595C0", Length = "0xA0")]
	public Result SetParameter(ref SessionSearchSetParameterOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x60008BC")]
	[Address(RVA = "0x1B5D720", Offset = "0x1B59720", Length = "0x9C")]
	public Result SetSessionId(ref SessionSearchSetSessionIdOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x60008BD")]
	[Address(RVA = "0x1B5D838", Offset = "0x1B59838", Length = "0x9C")]
	public Result SetTargetUserId(ref SessionSearchSetTargetUserIdOptions options)
	{
		return Result.Success;
	}
}
