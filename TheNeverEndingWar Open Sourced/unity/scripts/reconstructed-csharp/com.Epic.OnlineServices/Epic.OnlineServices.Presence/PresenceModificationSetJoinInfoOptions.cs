using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200033A")]
public struct PresenceModificationSetJoinInfoOptions
{
	[Token(Token = "0x1700032F")]
	[field: Token(Token = "0x4000965")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String JoinInfo
	{
		[Token(Token = "0x6000EF8")]
		[Address(RVA = "0x1B79EB4", Offset = "0x1B75EB4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000EF9")]
		[Address(RVA = "0x1B79EBC", Offset = "0x1B75EBC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
