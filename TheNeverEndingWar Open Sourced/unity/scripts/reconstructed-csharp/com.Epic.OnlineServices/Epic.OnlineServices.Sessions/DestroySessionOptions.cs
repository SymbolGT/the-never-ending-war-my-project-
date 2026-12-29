using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000120")]
public struct DestroySessionOptions
{
	[Token(Token = "0x1700010A")]
	[field: Token(Token = "0x400044D")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x60006ED")]
		[Address(RVA = "0x1B55860", Offset = "0x1B51860", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60006EE")]
		[Address(RVA = "0x1B55868", Offset = "0x1B51868", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
