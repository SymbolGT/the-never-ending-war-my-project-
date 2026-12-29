using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000350")]
public struct SetPresenceOptions
{
	[Token(Token = "0x17000345")]
	[field: Token(Token = "0x4000995")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000F40")]
		[Address(RVA = "0x1B7AA44", Offset = "0x1B76A44", Length = "0x8")]
		get;
		[Token(Token = "0x6000F41")]
		[Address(RVA = "0x1B7AA4C", Offset = "0x1B76A4C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000346")]
	[field: Token(Token = "0x4000996")]
	[field: FieldOffset(Offset = "0x8")]
	public PresenceModification PresenceModificationHandle
	{
		[Token(Token = "0x6000F42")]
		[Address(RVA = "0x1B7AA54", Offset = "0x1B76A54", Length = "0x8")]
		get;
		[Token(Token = "0x6000F43")]
		[Address(RVA = "0x1B7AA5C", Offset = "0x1B76A5C", Length = "0x8")]
		set;
	}
}
