using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001B7")]
public struct SessionSearchSetTargetUserIdOptions
{
	[Token(Token = "0x1700018A")]
	[field: Token(Token = "0x4000559")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x60008EE")]
		[Address(RVA = "0x1B5E008", Offset = "0x1B5A008", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60008EF")]
		[Address(RVA = "0x1B5E010", Offset = "0x1B5A010", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
