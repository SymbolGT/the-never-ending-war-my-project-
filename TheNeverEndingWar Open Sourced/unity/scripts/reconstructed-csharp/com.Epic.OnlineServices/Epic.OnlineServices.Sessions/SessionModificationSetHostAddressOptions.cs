using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000199")]
public struct SessionModificationSetHostAddressOptions
{
	[Token(Token = "0x17000179")]
	[field: Token(Token = "0x400052E")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String HostAddress
	{
		[Token(Token = "0x600089F")]
		[Address(RVA = "0x1B5CEE0", Offset = "0x1B58EE0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60008A0")]
		[Address(RVA = "0x1B5CEE8", Offset = "0x1B58EE8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
