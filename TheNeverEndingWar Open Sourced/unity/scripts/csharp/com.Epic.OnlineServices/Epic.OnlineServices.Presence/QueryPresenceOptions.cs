using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000349")]
public struct QueryPresenceOptions
{
	[Token(Token = "0x1700033D")]
	[field: Token(Token = "0x4000987")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000F24")]
		[Address(RVA = "0x1B7A4A4", Offset = "0x1B764A4", Length = "0x8")]
		get;
		[Token(Token = "0x6000F25")]
		[Address(RVA = "0x1B7A4AC", Offset = "0x1B764AC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700033E")]
	[field: Token(Token = "0x4000988")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000F26")]
		[Address(RVA = "0x1B7A4B4", Offset = "0x1B764B4", Length = "0x8")]
		get;
		[Token(Token = "0x6000F27")]
		[Address(RVA = "0x1B7A4BC", Offset = "0x1B764BC", Length = "0x8")]
		set;
	}
}
