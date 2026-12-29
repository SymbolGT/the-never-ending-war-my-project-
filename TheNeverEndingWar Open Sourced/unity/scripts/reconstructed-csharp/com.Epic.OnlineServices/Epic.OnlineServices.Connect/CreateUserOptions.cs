using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000693")]
public struct CreateUserOptions
{
	[Token(Token = "0x170006AC")]
	[field: Token(Token = "0x40011E0")]
	[field: FieldOffset(Offset = "0x0")]
	public ContinuanceToken ContinuanceToken
	{
		[Token(Token = "0x6001BAC")]
		[Address(RVA = "0x1BB1470", Offset = "0x1BAD470", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BAD")]
		[Address(RVA = "0x1BB1478", Offset = "0x1BAD478", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
