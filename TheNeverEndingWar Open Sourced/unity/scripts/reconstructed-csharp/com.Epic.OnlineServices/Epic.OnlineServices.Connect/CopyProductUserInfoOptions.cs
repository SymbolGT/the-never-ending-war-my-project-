using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200068B")]
public struct CopyProductUserInfoOptions
{
	[Token(Token = "0x170006A3")]
	[field: Token(Token = "0x40011D0")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001B92")]
		[Address(RVA = "0x1BB1094", Offset = "0x1BAD094", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B93")]
		[Address(RVA = "0x1BB109C", Offset = "0x1BAD09C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
