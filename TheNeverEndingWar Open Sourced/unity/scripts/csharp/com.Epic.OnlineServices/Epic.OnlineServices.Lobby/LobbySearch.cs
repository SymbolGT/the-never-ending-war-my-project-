using System;
using Cpp2ILInjected;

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
	{
	}

	[Token(Token = "0x6001385")]
	[Address(RVA = "0x1B8D92C", Offset = "0x1B8992C", Length = "0xD4")]
	public Result CopySearchResultByIndex(ref LobbySearchCopySearchResultByIndexOptions options, out LobbyDetails outLobbyDetailsHandle)
	{
		outLobbyDetailsHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x6001386")]
	[Address(RVA = "0x1B8DA14", Offset = "0x1B89A14", Length = "0x17C")]
	public void Find(ref LobbySearchFindOptions options, object clientData, LobbySearchOnFindCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001387")]
	[Address(RVA = "0x1B8DCC0", Offset = "0x1B89CC0", Length = "0x88")]
	public uint GetSearchResultCount(ref LobbySearchGetSearchResultCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6001388")]
	[Address(RVA = "0x1B8DD54", Offset = "0x1B89D54", Length = "0x18")]
	public void Release()
	{
	}

	[Token(Token = "0x6001389")]
	[Address(RVA = "0x1B8DD6C", Offset = "0x1B89D6C", Length = "0xA0")]
	public Result RemoveParameter(ref LobbySearchRemoveParameterOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x600138A")]
	[Address(RVA = "0x1B8DE94", Offset = "0x1B89E94", Length = "0x9C")]
	public Result SetLobbyId(ref LobbySearchSetLobbyIdOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x600138B")]
	[Address(RVA = "0x1B8DFAC", Offset = "0x1B89FAC", Length = "0x9C")]
	public Result SetMaxResults(ref LobbySearchSetMaxResultsOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x600138C")]
	[Address(RVA = "0x1B8E05C", Offset = "0x1B8A05C", Length = "0xA0")]
	public Result SetParameter(ref LobbySearchSetParameterOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x600138D")]
	[Address(RVA = "0x1B8E1BC", Offset = "0x1B8A1BC", Length = "0x9C")]
	public Result SetTargetUserId(ref LobbySearchSetTargetUserIdOptions options)
	{
		return Result.Success;
	}
}
