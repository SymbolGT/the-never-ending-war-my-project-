using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000520")]
public struct GetPermissionsCountOptions
{
	[Token(Token = "0x1700051D")]
	[field: Token(Token = "0x4000E15")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001605")]
		[Address(RVA = "0x1B9839C", Offset = "0x1B9439C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001606")]
		[Address(RVA = "0x1B983A4", Offset = "0x1B943A4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
