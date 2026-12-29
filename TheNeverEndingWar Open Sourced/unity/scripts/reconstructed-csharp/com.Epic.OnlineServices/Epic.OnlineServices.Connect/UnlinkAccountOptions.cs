using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006E8")]
public struct UnlinkAccountOptions
{
	[Token(Token = "0x170006FD")]
	[field: Token(Token = "0x4001273")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001CE4")]
		[Address(RVA = "0x1BB69F4", Offset = "0x1BB29F4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CE5")]
		[Address(RVA = "0x1BB69FC", Offset = "0x1BB29FC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
