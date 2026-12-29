using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007B5")]
public struct AndroidCredentialsSystemAuthCredentialsOptions
{
	[Token(Token = "0x170007F3")]
	[field: Token(Token = "0x400157E")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String AccountPortalRedirectURL
	{
		[Token(Token = "0x600202D")]
		[Address(RVA = "0x1BC26CC", Offset = "0x1BBE6CC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600202E")]
		[Address(RVA = "0x1BC26D4", Offset = "0x1BBE6D4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
