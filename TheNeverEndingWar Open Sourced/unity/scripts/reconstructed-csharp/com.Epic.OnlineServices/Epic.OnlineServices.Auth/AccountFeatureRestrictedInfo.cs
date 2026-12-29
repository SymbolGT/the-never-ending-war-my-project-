using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007BA")]
public struct AccountFeatureRestrictedInfo
{
	[Token(Token = "0x170007F7")]
	[field: Token(Token = "0x4001599")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String VerificationURI
	{
		[Token(Token = "0x600204E")]
		[Address(RVA = "0x1BC4190", Offset = "0x1BC0190", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600204F")]
		[Address(RVA = "0x1BC4198", Offset = "0x1BC0198", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
