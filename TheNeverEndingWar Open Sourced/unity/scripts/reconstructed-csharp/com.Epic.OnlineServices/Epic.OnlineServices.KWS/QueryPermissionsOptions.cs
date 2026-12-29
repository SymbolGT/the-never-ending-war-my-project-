using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000540")]
public struct QueryPermissionsOptions
{
	[Token(Token = "0x1700053A")]
	[field: Token(Token = "0x4000E56")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001686")]
		[Address(RVA = "0x1B9B148", Offset = "0x1B97148", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001687")]
		[Address(RVA = "0x1B9B150", Offset = "0x1B97150", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
