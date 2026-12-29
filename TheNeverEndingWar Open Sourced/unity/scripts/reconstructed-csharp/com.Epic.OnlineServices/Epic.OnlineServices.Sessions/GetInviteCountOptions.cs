using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000128")]
public struct GetInviteCountOptions
{
	[Token(Token = "0x17000110")]
	[field: Token(Token = "0x400045A")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000701")]
		[Address(RVA = "0x1B55BD0", Offset = "0x1B51BD0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000702")]
		[Address(RVA = "0x1B55BD8", Offset = "0x1B51BD8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
