using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000118")]
public struct CopySessionHandleForPresenceOptions
{
	[Token(Token = "0x170000FD")]
	[field: Token(Token = "0x4000431")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60006CB")]
		[Address(RVA = "0x1B554A4", Offset = "0x1B514A4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60006CC")]
		[Address(RVA = "0x1B554AC", Offset = "0x1B514AC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
