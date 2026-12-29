using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x2000300")]
public struct BeginSnapshotOptions
{
	[Token(Token = "0x170002FE")]
	[field: Token(Token = "0x40008DA")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000E27")]
		[Address(RVA = "0x1B75BDC", Offset = "0x1B71BDC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E28")]
		[Address(RVA = "0x1B75BE4", Offset = "0x1B71BE4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
