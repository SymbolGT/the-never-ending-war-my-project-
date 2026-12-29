using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001AF")]
public struct SessionSearchRemoveParameterOptions
{
	[Token(Token = "0x17000184")]
	[field: Token(Token = "0x4000549")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x60008DA")]
		[Address(RVA = "0x1B5DE7C", Offset = "0x1B59E7C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60008DB")]
		[Address(RVA = "0x1B5DE84", Offset = "0x1B59E84", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000185")]
	[field: Token(Token = "0x400054A")]
	[field: FieldOffset(Offset = "0x8")]
	public ComparisonOp ComparisonOp
	{
		[Token(Token = "0x60008DC")]
		[Address(RVA = "0x1B5DE8C", Offset = "0x1B59E8C", Length = "0x8")]
		get;
		[Token(Token = "0x60008DD")]
		[Address(RVA = "0x1B5DE94", Offset = "0x1B59E94", Length = "0x8")]
		set;
	}
}
