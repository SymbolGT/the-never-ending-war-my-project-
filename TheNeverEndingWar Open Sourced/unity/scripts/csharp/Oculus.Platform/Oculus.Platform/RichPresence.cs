using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000D6")]
public static class RichPresence
{
	[Token(Token = "0x6000308")]
	[Address(RVA = "0x2F88290", Offset = "0x2F84290", Length = "0x204")]
	public static Request Clear()
	{
		return null;
	}

	[Token(Token = "0x6000309")]
	[Address(RVA = "0x2F88494", Offset = "0x2F84494", Length = "0x218")]
	public static Request<DestinationList> GetDestinations()
	{
		return null;
	}

	[Token(Token = "0x600030A")]
	[Address(RVA = "0x2F886AC", Offset = "0x2F846AC", Length = "0x2F8")]
	public static Request Set(RichPresenceOptions richPresenceOptions)
	{
		return null;
	}

	[Token(Token = "0x600030B")]
	[Address(RVA = "0x2F889A4", Offset = "0x2F849A4", Length = "0x248")]
	public static Request SetDestination(string apiName)
	{
		return null;
	}

	[Token(Token = "0x600030C")]
	[Address(RVA = "0x2F88BEC", Offset = "0x2F84BEC", Length = "0x264")]
	public static Request SetIsJoinable(bool isJoinable)
	{
		return null;
	}

	[Token(Token = "0x600030D")]
	[Address(RVA = "0x2F88E50", Offset = "0x2F84E50", Length = "0x248")]
	public static Request SetLobbySession(string id)
	{
		return null;
	}

	[Token(Token = "0x600030E")]
	[Address(RVA = "0x2F89098", Offset = "0x2F85098", Length = "0x248")]
	public static Request SetMatchSession(string id)
	{
		return null;
	}

	[Token(Token = "0x600030F")]
	[Address(RVA = "0x2F892E0", Offset = "0x2F852E0", Length = "0x220")]
	public static Request<DestinationList> GetNextDestinationListPage(DestinationList list)
	{
		return null;
	}

	[Token(Token = "0x6000310")]
	[Address(RVA = "0x2F89500", Offset = "0x2F85500", Length = "0x220")]
	public static Request<DestinationList> GetPreviousDestinationListPage(DestinationList list)
	{
		return null;
	}
}
