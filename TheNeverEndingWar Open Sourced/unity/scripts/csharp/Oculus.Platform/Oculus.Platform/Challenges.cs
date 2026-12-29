using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000098")]
public static class Challenges
{
	[Token(Token = "0x60001FA")]
	[Address(RVA = "0x2F70910", Offset = "0x2F6C910", Length = "0x28C")]
	public static Request<Challenge> Create(string leaderboardName, ChallengeOptions challengeOptions)
	{
		return null;
	}

	[Token(Token = "0x60001FB")]
	[Address(RVA = "0x2F70B9C", Offset = "0x2F6CB9C", Length = "0x274")]
	public static Request<Challenge> DeclineInvite(ulong challengeID)
	{
		return null;
	}

	[Token(Token = "0x60001FC")]
	[Address(RVA = "0x2F70E10", Offset = "0x2F6CE10", Length = "0x258")]
	public static Request Delete(ulong challengeID)
	{
		return null;
	}

	[Token(Token = "0x60001FD")]
	[Address(RVA = "0x2F71068", Offset = "0x2F6D068", Length = "0x274")]
	public static Request<Challenge> Get(ulong challengeID)
	{
		return null;
	}

	[Token(Token = "0x60001FE")]
	[Address(RVA = "0x2F712DC", Offset = "0x2F6D2DC", Length = "0x370")]
	public static Request<ChallengeEntryList> GetEntries(ulong challengeID, int limit, LeaderboardFilterType filter, LeaderboardStartAt startAt)
	{
		return null;
	}

	[Token(Token = "0x60001FF")]
	[Address(RVA = "0x2F7164C", Offset = "0x2F6D64C", Length = "0x2FC")]
	public static Request<ChallengeEntryList> GetEntriesAfterRank(ulong challengeID, int limit, ulong afterRank)
	{
		return null;
	}

	[Token(Token = "0x6000200")]
	[Address(RVA = "0x2F71948", Offset = "0x2F6D948", Length = "0x408")]
	public static Request<ChallengeEntryList> GetEntriesByIds(ulong challengeID, int limit, LeaderboardStartAt startAt, ulong[] userIDs)
	{
		return null;
	}

	[Token(Token = "0x6000201")]
	[Address(RVA = "0x2F71D50", Offset = "0x2F6DD50", Length = "0x2AC")]
	public static Request<ChallengeList> GetList(ChallengeOptions challengeOptions, int limit)
	{
		return null;
	}

	[Token(Token = "0x6000202")]
	[Address(RVA = "0x2F71FFC", Offset = "0x2F6DFFC", Length = "0x368")]
	public static Request<Challenge> InviteUsers(ulong challengeID, ulong[] userIDs)
	{
		return null;
	}

	[Token(Token = "0x6000203")]
	[Address(RVA = "0x2F72364", Offset = "0x2F6E364", Length = "0x274")]
	public static Request<Challenge> Join(ulong challengeID)
	{
		return null;
	}

	[Token(Token = "0x6000204")]
	[Address(RVA = "0x2F725D8", Offset = "0x2F6E5D8", Length = "0x274")]
	public static Request<Challenge> Leave(ulong challengeID)
	{
		return null;
	}

	[Token(Token = "0x6000205")]
	[Address(RVA = "0x2F7284C", Offset = "0x2F6E84C", Length = "0x2A0")]
	public static Request<Challenge> UpdateInfo(ulong challengeID, ChallengeOptions challengeOptions)
	{
		return null;
	}

	[Token(Token = "0x6000206")]
	[Address(RVA = "0x2F72AEC", Offset = "0x2F6EAEC", Length = "0x224")]
	public static Request<ChallengeList> GetNextChallenges(ChallengeList list)
	{
		return null;
	}

	[Token(Token = "0x6000207")]
	[Address(RVA = "0x2F72D10", Offset = "0x2F6ED10", Length = "0x224")]
	public static Request<ChallengeEntryList> GetNextEntries(ChallengeEntryList list)
	{
		return null;
	}

	[Token(Token = "0x6000208")]
	[Address(RVA = "0x2F72F34", Offset = "0x2F6EF34", Length = "0x224")]
	public static Request<ChallengeList> GetPreviousChallenges(ChallengeList list)
	{
		return null;
	}

	[Token(Token = "0x6000209")]
	[Address(RVA = "0x2F73158", Offset = "0x2F6F158", Length = "0x224")]
	public static Request<ChallengeEntryList> GetPreviousEntries(ChallengeEntryList list)
	{
		return null;
	}
}
