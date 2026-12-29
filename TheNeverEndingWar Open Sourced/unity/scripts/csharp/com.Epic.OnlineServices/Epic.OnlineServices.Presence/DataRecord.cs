using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200031B")]
public struct DataRecord
{
	[Token(Token = "0x1700030F")]
	[field: Token(Token = "0x4000904")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x6000E74")]
		[Address(RVA = "0x1B77028", Offset = "0x1B73028", Length = "0x8")]
		get;
		[Token(Token = "0x6000E75")]
		[Address(RVA = "0x1B77030", Offset = "0x1B73030", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000310")]
	[field: Token(Token = "0x4000905")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String Value
	{
		[Token(Token = "0x6000E76")]
		[Address(RVA = "0x1B77038", Offset = "0x1B73038", Length = "0x8")]
		get;
		[Token(Token = "0x6000E77")]
		[Address(RVA = "0x1B77040", Offset = "0x1B73040", Length = "0x8")]
		set;
	}
}
