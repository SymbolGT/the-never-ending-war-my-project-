using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000114")]
public struct CopySessionHandleByInviteIdOptions
{
	[Token(Token = "0x170000FB")]
	[field: Token(Token = "0x400042B")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String InviteId
	{
		[Token(Token = "0x60006C3")]
		[Address(RVA = "0x1B553A0", Offset = "0x1B513A0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60006C4")]
		[Address(RVA = "0x1B553A8", Offset = "0x1B513A8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
