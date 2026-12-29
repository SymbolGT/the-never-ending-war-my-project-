using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000683")]
public struct CopyIdTokenOptions
{
	[Token(Token = "0x1700069C")]
	[field: Token(Token = "0x40011BE")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001B7C")]
		[Address(RVA = "0x1BB0CA0", Offset = "0x1BACCA0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B7D")]
		[Address(RVA = "0x1BB0CA8", Offset = "0x1BACCA8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
