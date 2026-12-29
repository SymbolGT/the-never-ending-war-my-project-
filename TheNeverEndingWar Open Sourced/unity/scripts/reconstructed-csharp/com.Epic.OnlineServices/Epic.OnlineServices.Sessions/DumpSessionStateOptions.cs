using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000122")]
public struct DumpSessionStateOptions
{
	[Token(Token = "0x1700010B")]
	[field: Token(Token = "0x4000450")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x60006F1")]
		[Address(RVA = "0x1B5593C", Offset = "0x1B5193C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60006F2")]
		[Address(RVA = "0x1B55944", Offset = "0x1B51944", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
