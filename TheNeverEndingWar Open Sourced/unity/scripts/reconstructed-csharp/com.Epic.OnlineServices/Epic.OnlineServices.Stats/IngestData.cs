using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000E6")]
public struct IngestData
{
	[Token(Token = "0x170000D4")]
	[field: Token(Token = "0x40003C6")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String StatName
	{
		[Token(Token = "0x600062E")]
		[Address(RVA = "0x1B52FB4", Offset = "0x1B4EFB4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600062F")]
		[Address(RVA = "0x1B52FBC", Offset = "0x1B4EFBC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000D5")]
	[field: Token(Token = "0x40003C7")]
	[field: FieldOffset(Offset = "0x8")]
	public int IngestAmount
	{
		[Token(Token = "0x6000630")]
		[Address(RVA = "0x1B52FC4", Offset = "0x1B4EFC4", Length = "0x8")]
		get;
		[Token(Token = "0x6000631")]
		[Address(RVA = "0x1B52FCC", Offset = "0x1B4EFCC", Length = "0x8")]
		set;
	}
}
