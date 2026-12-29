using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200084C")]
public struct StatThresholds
{
	[Token(Token = "0x170008A6")]
	[field: Token(Token = "0x400172A")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Name
	{
		[Token(Token = "0x600228D")]
		[Address(RVA = "0x1BCC764", Offset = "0x1BC8764", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600228E")]
		[Address(RVA = "0x1BCC76C", Offset = "0x1BC876C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008A7")]
	[field: Token(Token = "0x400172B")]
	[field: FieldOffset(Offset = "0x8")]
	public int Threshold
	{
		[Token(Token = "0x600228F")]
		[Address(RVA = "0x1BCC774", Offset = "0x1BC8774", Length = "0x8")]
		get;
		[Token(Token = "0x6002290")]
		[Address(RVA = "0x1BCC77C", Offset = "0x1BC877C", Length = "0x8")]
		set;
	}
}
