using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000BB")]
public static class Leaderboards
{
	[Token(Token = "0x600029A")]
	[Address(RVA = "0x2F7D1B0", Offset = "0x2F791B0", Length = "0x260")]
	public static Request<LeaderboardList> Get(string leaderboardName)
	{
		return null;
	}

	[Token(Token = "0x600029B")]
	[Address(RVA = "0x2F7D410", Offset = "0x2F79410", Length = "0x364")]
	public static Request<LeaderboardEntryList> GetEntries(string leaderboardName, int limit, LeaderboardFilterType filter, LeaderboardStartAt startAt)
	{
		return null;
	}

	[Token(Token = "0x600029C")]
	[Address(RVA = "0x2F7D774", Offset = "0x2F79774", Length = "0x2F8")]
	public static Request<LeaderboardEntryList> GetEntriesAfterRank(string leaderboardName, int limit, ulong afterRank)
	{
		return null;
	}

	[Token(Token = "0x600029D")]
	[Address(RVA = "0x2F7DA6C", Offset = "0x2F79A6C", Length = "0x3FC")]
	public static Request<LeaderboardEntryList> GetEntriesByIds(string leaderboardName, int limit, LeaderboardStartAt startAt, ulong[] userIDs)
	{
		return null;
	}

	[Token(Token = "0x600029E")]
	[Address(RVA = "0x2F7DE68", Offset = "0x2F79E68", Length = "0x338")]
	public static Request<bool> WriteEntry(string leaderboardName, long score, byte[] extraData = null, bool? forceUpdate = null)
	{
		return null;
	}

	[Token(Token = "0x600029F")]
	[Address(RVA = "0x2F7E1A0", Offset = "0x2F7A1A0", Length = "0x374")]
	public static Request<bool> WriteEntryWithSupplementaryMetric(string leaderboardName, long score, long supplementaryMetric, byte[] extraData = null, bool? forceUpdate = null)
	{
		return null;
	}

	[Token(Token = "0x60002A0")]
	[Address(RVA = "0x2F7E514", Offset = "0x2F7A514", Length = "0x24C")]
	public static Request ResetEntries(string leaderboardName)
	{
		return null;
	}

	[Token(Token = "0x60002A1")]
	[Address(RVA = "0x2F7E760", Offset = "0x2F7A760", Length = "0x224")]
	public static Request<LeaderboardList> GetNextLeaderboardListPage(LeaderboardList list)
	{
		return null;
	}

	[Token(Token = "0x60002A2")]
	[Address(RVA = "0x2F7E984", Offset = "0x2F7A984", Length = "0x224")]
	public static Request<LeaderboardEntryList> GetNextEntries(LeaderboardEntryList list)
	{
		return null;
	}

	[Token(Token = "0x60002A3")]
	[Address(RVA = "0x2F7EBA8", Offset = "0x2F7ABA8", Length = "0x224")]
	public static Request<LeaderboardList> GetPreviousLeaderboardListPage(LeaderboardList list)
	{
		return null;
	}

	[Token(Token = "0x60002A4")]
	[Address(RVA = "0x2F7EDCC", Offset = "0x2F7ADCC", Length = "0x224")]
	public static Request<LeaderboardEntryList> GetPreviousEntries(LeaderboardEntryList list)
	{
		return null;
	}
}
