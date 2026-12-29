using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000126")]
public struct EndSessionOptions
{
	[Token(Token = "0x1700010F")]
	[field: Token(Token = "0x4000457")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x60006FD")]
		[Address(RVA = "0x1B55AF4", Offset = "0x1B51AF4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60006FE")]
		[Address(RVA = "0x1B55AFC", Offset = "0x1B51AFC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
