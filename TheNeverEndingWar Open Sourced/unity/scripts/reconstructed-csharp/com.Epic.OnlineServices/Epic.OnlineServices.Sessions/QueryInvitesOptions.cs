using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200016A")]
public struct QueryInvitesOptions
{
	[Token(Token = "0x17000138")]
	[field: Token(Token = "0x40004A3")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60007E1")]
		[Address(RVA = "0x1B5AC7C", Offset = "0x1B56C7C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60007E2")]
		[Address(RVA = "0x1B5AC84", Offset = "0x1B56C84", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
