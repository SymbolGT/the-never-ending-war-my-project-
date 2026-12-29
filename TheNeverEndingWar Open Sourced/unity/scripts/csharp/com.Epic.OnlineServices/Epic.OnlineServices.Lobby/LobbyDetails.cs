using System;
using Cpp2ILInjected;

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
	{
	}

	[Token(Token = "0x600128B")]
	[Address(RVA = "0x1B86B80", Offset = "0x1B82B80", Length = "0xE4")]
	public Result CopyAttributeByIndex(ref LobbyDetailsCopyAttributeByIndexOptions options, out Attribute? outAttribute)
	{
		outAttribute = null;
		return Result.Success;
	}

	[Token(Token = "0x600128C")]
	[Address(RVA = "0x1B86C78", Offset = "0x1B82C78", Length = "0xE4")]
	public Result CopyAttributeByKey(ref LobbyDetailsCopyAttributeByKeyOptions options, out Attribute? outAttribute)
	{
		outAttribute = null;
		return Result.Success;
	}

	[Token(Token = "0x600128D")]
	[Address(RVA = "0x1B86DD8", Offset = "0x1B82DD8", Length = "0xD8")]
	public Result CopyInfo(ref LobbyDetailsCopyInfoOptions options, out LobbyDetailsInfo? outLobbyDetailsInfo)
	{
		outLobbyDetailsInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x600128E")]
	[Address(RVA = "0x1B86EBC", Offset = "0x1B82EBC", Length = "0xE8")]
	public Result CopyMemberAttributeByIndex(ref LobbyDetailsCopyMemberAttributeByIndexOptions options, out Attribute? outAttribute)
	{
		outAttribute = null;
		return Result.Success;
	}

	[Token(Token = "0x600128F")]
	[Address(RVA = "0x1B8702C", Offset = "0x1B8302C", Length = "0xE8")]
	public Result CopyMemberAttributeByKey(ref LobbyDetailsCopyMemberAttributeByKeyOptions options, out Attribute? outAttribute)
	{
		outAttribute = null;
		return Result.Success;
	}

	[Token(Token = "0x6001290")]
	[Address(RVA = "0x1B871A0", Offset = "0x1B831A0", Length = "0xE4")]
	public Result CopyMemberInfo(ref LobbyDetailsCopyMemberInfoOptions options, out LobbyDetailsMemberInfo? outLobbyDetailsMemberInfo)
	{
		outLobbyDetailsMemberInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x6001291")]
	[Address(RVA = "0x1B87300", Offset = "0x1B83300", Length = "0x88")]
	public uint GetAttributeCount(ref LobbyDetailsGetAttributeCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6001292")]
	[Address(RVA = "0x1B87394", Offset = "0x1B83394", Length = "0xB8")]
	public ProductUserId GetLobbyOwner(ref LobbyDetailsGetLobbyOwnerOptions options)
	{
		return null;
	}

	[Token(Token = "0x6001293")]
	[Address(RVA = "0x1B87458", Offset = "0x1B83458", Length = "0x9C")]
	public uint GetMemberAttributeCount(ref LobbyDetailsGetMemberAttributeCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6001294")]
	[Address(RVA = "0x1B87570", Offset = "0x1B83570", Length = "0xC0")]
	public ProductUserId GetMemberByIndex(ref LobbyDetailsGetMemberByIndexOptions options)
	{
		return null;
	}

	[Token(Token = "0x6001295")]
	[Address(RVA = "0x1B87644", Offset = "0x1B83644", Length = "0x88")]
	public uint GetMemberCount(ref LobbyDetailsGetMemberCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6001296")]
	[Address(RVA = "0x1B876D8", Offset = "0x1B836D8", Length = "0x18")]
	public void Release()
	{
	}
}
