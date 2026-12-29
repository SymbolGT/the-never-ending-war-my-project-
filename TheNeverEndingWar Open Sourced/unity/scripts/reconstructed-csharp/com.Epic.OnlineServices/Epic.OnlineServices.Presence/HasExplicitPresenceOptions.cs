using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200031F")]
public struct HasExplicitPresenceOptions
{
	[Token(Token = "0x17000313")]
	[field: Token(Token = "0x400090E")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000E81")]
		[Address(RVA = "0x1B772FC", Offset = "0x1B732FC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E82")]
		[Address(RVA = "0x1B77304", Offset = "0x1B73304", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
