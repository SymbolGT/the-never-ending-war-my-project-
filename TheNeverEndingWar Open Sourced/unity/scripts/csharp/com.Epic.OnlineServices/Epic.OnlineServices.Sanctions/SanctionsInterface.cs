using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001DD")]
public sealed class SanctionsInterface : Handle
{
	[Token(Token = "0x40005F6")]
	public const int COPYPLAYERSANCTIONBYINDEX_API_LATEST = 1;

	[Token(Token = "0x40005F7")]
	public const int CREATEPLAYERSANCTIONAPPEAL_API_LATEST = 1;

	[Token(Token = "0x40005F8")]
	public const int GETPLAYERSANCTIONCOUNT_API_LATEST = 1;

	[Token(Token = "0x40005F9")]
	public const int PLAYERSANCTION_API_LATEST = 2;

	[Token(Token = "0x40005FA")]
	public const int QUERYACTIVEPLAYERSANCTIONS_API_LATEST = 2;

	[Token(Token = "0x6000991")]
	[Address(RVA = "0x1B61DD0", Offset = "0x1B5DDD0", Length = "0x8")]
	public SanctionsInterface()
	{
	}

	[Token(Token = "0x6000992")]
	[Address(RVA = "0x1B61DD8", Offset = "0x1B5DDD8", Length = "0x8")]
	public SanctionsInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6000993")]
	[Address(RVA = "0x1B61DE0", Offset = "0x1B5DDE0", Length = "0xE8")]
	public Result CopyPlayerSanctionByIndex(ref CopyPlayerSanctionByIndexOptions options, out PlayerSanction? outSanction)
	{
		outSanction = null;
		return Result.Success;
	}

	[Token(Token = "0x6000994")]
	[Address(RVA = "0x1B61EC8", Offset = "0x1B5DEC8", Length = "0x180")]
	public void CreatePlayerSanctionAppeal(ref CreatePlayerSanctionAppealOptions options, object clientData, CreatePlayerSanctionAppealCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000995")]
	[Address(RVA = "0x1B62048", Offset = "0x1B5E048", Length = "0x9C")]
	public uint GetPlayerSanctionCount(ref GetPlayerSanctionCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6000996")]
	[Address(RVA = "0x1B620E4", Offset = "0x1B5E0E4", Length = "0x184")]
	public void QueryActivePlayerSanctions(ref QueryActivePlayerSanctionsOptions options, object clientData, OnQueryActivePlayerSanctionsCallback completionDelegate)
	{
	}
}
