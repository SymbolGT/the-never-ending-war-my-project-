using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007CC")]
public struct DeletePersistentAuthOptions
{
	[Token(Token = "0x17000804")]
	[field: Token(Token = "0x40015C0")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String RefreshToken
	{
		[Token(Token = "0x6002077")]
		[Address(RVA = "0x1BC45C4", Offset = "0x1BC05C4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002078")]
		[Address(RVA = "0x1BC45CC", Offset = "0x1BC05CC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
