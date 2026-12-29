using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x2000304")]
public struct DeleteSnapshotOptions
{
	[Token(Token = "0x17000303")]
	[field: Token(Token = "0x40008E3")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000E35")]
		[Address(RVA = "0x1B75DF4", Offset = "0x1B71DF4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E36")]
		[Address(RVA = "0x1B75DFC", Offset = "0x1B71DFC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
