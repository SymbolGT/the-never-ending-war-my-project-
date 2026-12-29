using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007C4")]
public struct CopyIdTokenOptions
{
	[Token(Token = "0x170007FB")]
	[field: Token(Token = "0x40015AD")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId AccountId
	{
		[Token(Token = "0x600205D")]
		[Address(RVA = "0x1BC4310", Offset = "0x1BC0310", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600205E")]
		[Address(RVA = "0x1BC4318", Offset = "0x1BC0318", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
