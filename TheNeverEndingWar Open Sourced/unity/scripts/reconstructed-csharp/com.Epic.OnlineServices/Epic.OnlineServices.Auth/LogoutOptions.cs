using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007DF")]
public struct LogoutOptions
{
	[Token(Token = "0x17000824")]
	[field: Token(Token = "0x400160C")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60020C8")]
		[Address(RVA = "0x1BC5050", Offset = "0x1BC1050", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60020C9")]
		[Address(RVA = "0x1BC5058", Offset = "0x1BC1058", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
