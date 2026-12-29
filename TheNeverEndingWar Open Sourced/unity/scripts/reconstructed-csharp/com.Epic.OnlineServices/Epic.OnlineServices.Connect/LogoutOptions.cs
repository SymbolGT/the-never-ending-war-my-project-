using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006B1")]
public struct LogoutOptions
{
	[Token(Token = "0x170006D6")]
	[field: Token(Token = "0x4001234")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001C1E")]
		[Address(RVA = "0x1BB25C0", Offset = "0x1BAE5C0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001C1F")]
		[Address(RVA = "0x1BB25C8", Offset = "0x1BAE5C8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
