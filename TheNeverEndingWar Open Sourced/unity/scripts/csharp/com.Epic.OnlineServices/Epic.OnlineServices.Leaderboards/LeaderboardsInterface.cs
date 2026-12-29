using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004FE")]
public sealed class LeaderboardsInterface : Handle
{
	[Token(Token = "0x4000DB9")]
	public const int COPYLEADERBOARDDEFINITIONBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000DBA")]
	public const int COPYLEADERBOARDDEFINITIONBYLEADERBOARDID_API_LATEST = 1;

	[Token(Token = "0x4000DBB")]
	public const int COPYLEADERBOARDRECORDBYINDEX_API_LATEST = 2;

	[Token(Token = "0x4000DBC")]
	public const int COPYLEADERBOARDRECORDBYUSERID_API_LATEST = 2;

	[Token(Token = "0x4000DBD")]
	public const int COPYLEADERBOARDUSERSCOREBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000DBE")]
	public const int COPYLEADERBOARDUSERSCOREBYUSERID_API_LATEST = 1;

	[Token(Token = "0x4000DBF")]
	public const int DEFINITION_API_LATEST = 1;

	[Token(Token = "0x4000DC0")]
	public const int GETLEADERBOARDDEFINITIONCOUNT_API_LATEST = 1;

	[Token(Token = "0x4000DC1")]
	public const int GETLEADERBOARDRECORDCOUNT_API_LATEST = 1;

	[Token(Token = "0x4000DC2")]
	public const int GETLEADERBOARDUSERSCORECOUNT_API_LATEST = 1;

	[Token(Token = "0x4000DC3")]
	public const int LEADERBOARDRECORD_API_LATEST = 2;

	[Token(Token = "0x4000DC4")]
	public const int LEADERBOARDUSERSCORE_API_LATEST = 1;

	[Token(Token = "0x4000DC5")]
	public const int QUERYLEADERBOARDDEFINITIONS_API_LATEST = 2;

	[Token(Token = "0x4000DC6")]
	public const int QUERYLEADERBOARDRANKS_API_LATEST = 2;

	[Token(Token = "0x4000DC7")]
	public const int QUERYLEADERBOARDUSERSCORES_API_LATEST = 2;

	[Token(Token = "0x4000DC8")]
	public const int TIME_UNDEFINED = -1;

	[Token(Token = "0x4000DC9")]
	public const int USERSCORESQUERYSTATINFO_API_LATEST = 1;

	[Token(Token = "0x600157B")]
	[Address(RVA = "0x1B95CF8", Offset = "0x1B91CF8", Length = "0x8")]
	public LeaderboardsInterface()
	{
	}

	[Token(Token = "0x600157C")]
	[Address(RVA = "0x1B95D00", Offset = "0x1B91D00", Length = "0x8")]
	public LeaderboardsInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x600157D")]
	[Address(RVA = "0x1B95D08", Offset = "0x1B91D08", Length = "0xE4")]
	public Result CopyLeaderboardDefinitionByIndex(ref CopyLeaderboardDefinitionByIndexOptions options, out Definition? outLeaderboardDefinition)
	{
		outLeaderboardDefinition = null;
		return Result.Success;
	}

	[Token(Token = "0x600157E")]
	[Address(RVA = "0x1B95DEC", Offset = "0x1B91DEC", Length = "0xE4")]
	public Result CopyLeaderboardDefinitionByLeaderboardId(ref CopyLeaderboardDefinitionByLeaderboardIdOptions options, out Definition? outLeaderboardDefinition)
	{
		outLeaderboardDefinition = null;
		return Result.Success;
	}

	[Token(Token = "0x600157F")]
	[Address(RVA = "0x1B95ED0", Offset = "0x1B91ED0", Length = "0xE4")]
	public Result CopyLeaderboardRecordByIndex(ref CopyLeaderboardRecordByIndexOptions options, out LeaderboardRecord? outLeaderboardRecord)
	{
		outLeaderboardRecord = null;
		return Result.Success;
	}

	[Token(Token = "0x6001580")]
	[Address(RVA = "0x1B95FB4", Offset = "0x1B91FB4", Length = "0xE4")]
	public Result CopyLeaderboardRecordByUserId(ref CopyLeaderboardRecordByUserIdOptions options, out LeaderboardRecord? outLeaderboardRecord)
	{
		outLeaderboardRecord = null;
		return Result.Success;
	}

	[Token(Token = "0x6001581")]
	[Address(RVA = "0x1B96098", Offset = "0x1B92098", Length = "0xE4")]
	public Result CopyLeaderboardUserScoreByIndex(ref CopyLeaderboardUserScoreByIndexOptions options, out LeaderboardUserScore? outLeaderboardUserScore)
	{
		outLeaderboardUserScore = null;
		return Result.Success;
	}

	[Token(Token = "0x6001582")]
	[Address(RVA = "0x1B9617C", Offset = "0x1B9217C", Length = "0xE8")]
	public Result CopyLeaderboardUserScoreByUserId(ref CopyLeaderboardUserScoreByUserIdOptions options, out LeaderboardUserScore? outLeaderboardUserScore)
	{
		outLeaderboardUserScore = null;
		return Result.Success;
	}

	[Token(Token = "0x6001583")]
	[Address(RVA = "0x1B96264", Offset = "0x1B92264", Length = "0x88")]
	public uint GetLeaderboardDefinitionCount(ref GetLeaderboardDefinitionCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6001584")]
	[Address(RVA = "0x1B962EC", Offset = "0x1B922EC", Length = "0x88")]
	public uint GetLeaderboardRecordCount(ref GetLeaderboardRecordCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6001585")]
	[Address(RVA = "0x1B96374", Offset = "0x1B92374", Length = "0x9C")]
	public uint GetLeaderboardUserScoreCount(ref GetLeaderboardUserScoreCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6001586")]
	[Address(RVA = "0x1B96410", Offset = "0x1B92410", Length = "0x180")]
	public void QueryLeaderboardDefinitions(ref QueryLeaderboardDefinitionsOptions options, object clientData, OnQueryLeaderboardDefinitionsCompleteCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001587")]
	[Address(RVA = "0x1B96718", Offset = "0x1B92718", Length = "0x184")]
	public void QueryLeaderboardRanks(ref QueryLeaderboardRanksOptions options, object clientData, OnQueryLeaderboardRanksCompleteCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001588")]
	[Address(RVA = "0x1B969DC", Offset = "0x1B929DC", Length = "0x184")]
	public void QueryLeaderboardUserScores(ref QueryLeaderboardUserScoresOptions options, object clientData, OnQueryLeaderboardUserScoresCompleteCallback completionDelegate)
	{
	}
}
