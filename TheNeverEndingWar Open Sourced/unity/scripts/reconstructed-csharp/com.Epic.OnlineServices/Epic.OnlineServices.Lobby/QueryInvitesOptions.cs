using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004D1")]
public struct QueryInvitesOptions
{
	[Token(Token = "0x170004C1")]
	[field: Token(Token = "0x4000D41")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60014E6")]
		[Address(RVA = "0x1B94B58", Offset = "0x1B90B58", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60014E7")]
		[Address(RVA = "0x1B94B60", Offset = "0x1B90B60", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
