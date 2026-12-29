using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000182")]
public struct SessionDetailsCopySessionAttributeByKeyOptions
{
	[Token(Token = "0x17000155")]
	[field: Token(Token = "0x40004E2")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String AttrKey
	{
		[Token(Token = "0x6000837")]
		[Address(RVA = "0x1B5BAD4", Offset = "0x1B57AD4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000838")]
		[Address(RVA = "0x1B5BADC", Offset = "0x1B57ADC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
