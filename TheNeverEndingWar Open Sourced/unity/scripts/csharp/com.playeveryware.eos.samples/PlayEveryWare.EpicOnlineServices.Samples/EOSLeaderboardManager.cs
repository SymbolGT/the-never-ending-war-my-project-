using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Leaderboards;
using Epic.OnlineServices.Stats;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200001E")]
public class EOSLeaderboardManager : IEOSSubManager
{
	[Token(Token = "0x200001F")]
	public delegate void OnLeaderboardCallback(Result result);

	[Token(Token = "0x400007C")]
	[FieldOffset(Offset = "0x10")]
	private LeaderboardsInterface LeaderboardsHandle;

	[Token(Token = "0x400007D")]
	[FieldOffset(Offset = "0x18")]
	private StatsInterface StatsHandle;

	[Token(Token = "0x400007E")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, Definition> CachedLeaderboardDefinitions;

	[Token(Token = "0x400007F")]
	[FieldOffset(Offset = "0x28")]
	private bool CachedLeaderboardDefinitionsDirty;

	[Token(Token = "0x4000080")]
	[FieldOffset(Offset = "0x30")]
	private List<LeaderboardRecord> CachedLeaderboardRecords;

	[Token(Token = "0x4000081")]
	[FieldOffset(Offset = "0x38")]
	private bool CachedLeaderboardRecordsDirty;

	[Token(Token = "0x4000082")]
	[FieldOffset(Offset = "0x40")]
	private Dictionary<string, List<LeaderboardUserScore>> CachedLeaderboardUserScores;

	[Token(Token = "0x4000083")]
	[FieldOffset(Offset = "0x48")]
	private bool CachedLeaderboardUserScoresDirty;

	[Token(Token = "0x4000084")]
	[FieldOffset(Offset = "0x50")]
	private DateTimeOffset? EOS_LEADERBOARDS_TIME_UNDEFINED;

	[Token(Token = "0x4000085")]
	[FieldOffset(Offset = "0x68")]
	private OnLeaderboardCallback QueryDefinitionsCallback;

	[Token(Token = "0x4000086")]
	[FieldOffset(Offset = "0x70")]
	private OnLeaderboardCallback QueryRanksCallback;

	[Token(Token = "0x4000087")]
	[FieldOffset(Offset = "0x78")]
	private OnLeaderboardCallback QueryUserScoresCallback;

	[Token(Token = "0x60000C9")]
	[Address(RVA = "0x1BFD71C", Offset = "0x1BF971C", Length = "0x268")]
	public EOSLeaderboardManager()
	{
	}

	[Token(Token = "0x60000CA")]
	[Address(RVA = "0x1BFD984", Offset = "0x1BF9984", Length = "0x8")]
	public void OnLoggedIn()
	{
	}

	[Token(Token = "0x60000CB")]
	[Address(RVA = "0x1BFDB78", Offset = "0x1BF9B78", Length = "0x7C")]
	public void OnLoggedOut()
	{
	}

	[Token(Token = "0x60000CC")]
	[Address(RVA = "0x1BFDBF4", Offset = "0x1BF9BF4", Length = "0x2C")]
	public bool GetCachedLeaderboardDefinitions(out Dictionary<string, Definition> LeaderboardDefinitions)
	{
		LeaderboardDefinitions = null;
		return false;
	}

	[Token(Token = "0x60000CD")]
	[Address(RVA = "0x1BFDC20", Offset = "0x1BF9C20", Length = "0x2C")]
	public bool GetCachedLeaderboardRecords(out List<LeaderboardRecord> LeaderboardsRecords)
	{
		LeaderboardsRecords = null;
		return false;
	}

	[Token(Token = "0x60000CE")]
	[Address(RVA = "0x1BFDC4C", Offset = "0x1BF9C4C", Length = "0x2C")]
	public bool GetCachedLeaderboardUserScores(out Dictionary<string, List<LeaderboardUserScore>> LeaderboardUserScores)
	{
		LeaderboardUserScores = null;
		return false;
	}

	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x1BFD98C", Offset = "0x1BF998C", Length = "0x1EC")]
	public void QueryDefinitions(OnLeaderboardCallback QueryDefinitionsCompleted)
	{
	}

	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x1BFDC78", Offset = "0x1BF9C78", Length = "0x24C")]
	private void CacheLeaderboardDefinitions()
	{
	}

	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x1BFDEC4", Offset = "0x1BF9EC4", Length = "0xF4")]
	public List<string> GetCachedDefinitionIds()
	{
		return null;
	}

	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x1BFDFB8", Offset = "0x1BF9FB8", Length = "0xCC")]
	public Definition? GetCachedDefinitionFromId(string leaderboardId)
	{
		return null;
	}

	[Token(Token = "0x60000D3")]
	[Address(RVA = "0x1BFE084", Offset = "0x1BFA084", Length = "0x1B8")]
	private void LeaderboardDefinitionsReceivedCallbackFn(ref OnQueryLeaderboardDefinitionsCompleteCallbackInfo data)
	{
	}

	[Token(Token = "0x60000D4")]
	[Address(RVA = "0x1BFE23C", Offset = "0x1BFA23C", Length = "0x190")]
	public void QueryRanks(string leaderboardId, OnLeaderboardCallback QueryRanksCompleted)
	{
	}

	[Token(Token = "0x60000D5")]
	[Address(RVA = "0x1BFE3CC", Offset = "0x1BFA3CC", Length = "0x268")]
	private void CacheLeaderboardRecords()
	{
	}

	[Token(Token = "0x60000D6")]
	[Address(RVA = "0x1BFE634", Offset = "0x1BFA634", Length = "0x1B8")]
	private void LeaderboardRanksReceivedCallbackFn(ref OnQueryLeaderboardRanksCompleteCallbackInfo data)
	{
	}

	[Token(Token = "0x60000D7")]
	[Address(RVA = "0x1BFE7EC", Offset = "0x1BFA7EC", Length = "0x4B0")]
	public void QueryUserScores(List<string> leaderboardIds, List<ProductUserId> userIds, OnLeaderboardCallback QueryUserScoresCompleted)
	{
	}

	[Token(Token = "0x60000D8")]
	[Address(RVA = "0x1BFEC9C", Offset = "0x1BFAC9C", Length = "0x58")]
	public Result CopyUserScore(ProductUserId userId, out LeaderboardRecord? record)
	{
		record = null;
		return Result.Success;
	}

	[Token(Token = "0x60000D9")]
	[Address(RVA = "0x1BFECF4", Offset = "0x1BFACF4", Length = "0x480")]
	private void CacheLeaderboardUserScores()
	{
	}

	[Token(Token = "0x60000DA")]
	[Address(RVA = "0x1BFF174", Offset = "0x1BFB174", Length = "0x70")]
	public List<LeaderboardUserScore> GetCachedUserScoresFromLeaderboardId(string leaderboardId)
	{
		return null;
	}

	[Token(Token = "0x60000DB")]
	[Address(RVA = "0x1BFF1E4", Offset = "0x1BFB1E4", Length = "0x1B8")]
	private void LeaderboardUserScoresReceivedCallbackFn(ref OnQueryLeaderboardUserScoresCompleteCallbackInfo data)
	{
	}
}
