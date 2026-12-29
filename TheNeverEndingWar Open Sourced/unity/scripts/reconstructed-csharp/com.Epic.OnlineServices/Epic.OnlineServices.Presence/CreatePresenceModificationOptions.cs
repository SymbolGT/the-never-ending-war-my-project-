using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000319")]
public struct CreatePresenceModificationOptions
{
	[Token(Token = "0x1700030E")]
	[field: Token(Token = "0x4000901")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000E70")]
		[Address(RVA = "0x1B76F44", Offset = "0x1B72F44", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E71")]
		[Address(RVA = "0x1B76F4C", Offset = "0x1B72F4C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
