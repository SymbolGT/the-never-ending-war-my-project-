using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001BC")]
public struct StartSessionOptions
{
	[Token(Token = "0x1700018E")]
	[field: Token(Token = "0x40005A5")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x600091E")]
		[Address(RVA = "0x1B608D8", Offset = "0x1B5C8D8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600091F")]
		[Address(RVA = "0x1B608E0", Offset = "0x1B5C8E0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
