using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Sessions;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000040")]
public class Session
{
	[Token(Token = "0x4000115")]
	[FieldOffset(Offset = "0x10")]
	public string Name;

	[Token(Token = "0x4000116")]
	[FieldOffset(Offset = "0x18")]
	public string Id;

	[Token(Token = "0x4000117")]
	[FieldOffset(Offset = "0x20")]
	public string BucketId;

	[Token(Token = "0x4000118")]
	[FieldOffset(Offset = "0x28")]
	public uint MaxPlayers;

	[Token(Token = "0x4000119")]
	[FieldOffset(Offset = "0x2C")]
	public uint NumConnections;

	[Token(Token = "0x400011A")]
	[FieldOffset(Offset = "0x30")]
	public bool AllowJoinInProgress;

	[Token(Token = "0x400011B")]
	[FieldOffset(Offset = "0x31")]
	public bool InvitesAllowed;

	[Token(Token = "0x400011C")]
	[FieldOffset(Offset = "0x32")]
	public bool SanctionsEnabled;

	[Token(Token = "0x400011D")]
	[FieldOffset(Offset = "0x34")]
	public OnlineSessionPermissionLevel PermissionLevel;

	[Token(Token = "0x400011E")]
	[FieldOffset(Offset = "0x38")]
	public ActiveSession ActiveSession;

	[Token(Token = "0x400011F")]
	[FieldOffset(Offset = "0x40")]
	public List<SessionAttribute> Attributes;

	[Token(Token = "0x4000120")]
	[FieldOffset(Offset = "0x48")]
	public bool SearchResults;

	[Token(Token = "0x4000121")]
	[FieldOffset(Offset = "0x49")]
	public bool UpdateInProgress;

	[Token(Token = "0x4000122")]
	[FieldOffset(Offset = "0x4C")]
	public OnlineSessionState SessionState;

	[Token(Token = "0x4000123")]
	[FieldOffset(Offset = "0x50")]
	private bool? doesLocalUserOwnSession;

	[Token(Token = "0x60001A2")]
	[Address(RVA = "0x1C10E9C", Offset = "0x1C0CE9C", Length = "0x8C")]
	public bool InitFromInfoOfSessionDetails(SessionDetails session)
	{
		return false;
	}

	[Token(Token = "0x60001A3")]
	[Address(RVA = "0x1C10F28", Offset = "0x1C0CF28", Length = "0x538")]
	public void InitFromSessionInfo(SessionDetails Session, SessionDetailsInfo? sessionDetailsInfo)
	{
	}

	[Token(Token = "0x60001A4")]
	[Address(RVA = "0x1C11460", Offset = "0x1C0D460", Length = "0x21C")]
	public void InitActiveSession()
	{
	}

	[Token(Token = "0x60001A5")]
	[Address(RVA = "0x1C1167C", Offset = "0x1C0D67C", Length = "0x3C")]
	public bool IsValid()
	{
		return false;
	}

	[Token(Token = "0x60001A6")]
	[Address(RVA = "0x1C116B8", Offset = "0x1C0D6B8", Length = "0x134")]
	public override bool Equals(object other)
	{
		return false;
	}

	[Token(Token = "0x60001A7")]
	[Address(RVA = "0x1C117EC", Offset = "0x1C0D7EC", Length = "0x14")]
	public override int GetHashCode()
	{
		return 0;
	}

	[Token(Token = "0x60001A8")]
	[Address(RVA = "0x1C11800", Offset = "0x1C0D800", Length = "0x21C")]
	public bool DoesLocalUserOwnSession()
	{
		return false;
	}

	[Token(Token = "0x60001A9")]
	[Address(RVA = "0x1C11A1C", Offset = "0x1C0DA1C", Length = "0x27C")]
	public bool TryGetRegisteredUsers(out List<ProductUserId> userIds)
	{
		userIds = null;
		return false;
	}

	[Token(Token = "0x60001AA")]
	[Address(RVA = "0x1C11C98", Offset = "0x1C0DC98", Length = "0xEC")]
	public Session()
	{
	}
}
