using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000402")]
public struct GetInviteCountOptions
{
	[Token(Token = "0x17000404")]
	[field: Token(Token = "0x4000B74")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60011D5")]
		[Address(RVA = "0x1B85304", Offset = "0x1B81304", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60011D6")]
		[Address(RVA = "0x1B8530C", Offset = "0x1B8130C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
