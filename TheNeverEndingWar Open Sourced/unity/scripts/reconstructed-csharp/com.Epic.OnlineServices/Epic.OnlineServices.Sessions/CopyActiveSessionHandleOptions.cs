using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000112")]
public struct CopyActiveSessionHandleOptions
{
	[Token(Token = "0x170000FA")]
	[field: Token(Token = "0x4000428")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x60006BF")]
		[Address(RVA = "0x1B552C4", Offset = "0x1B512C4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60006C0")]
		[Address(RVA = "0x1B552CC", Offset = "0x1B512CC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
