using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000E4")]
public struct GetStatCountOptions
{
	[Token(Token = "0x170000D3")]
	[field: Token(Token = "0x40003C3")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x600062A")]
		[Address(RVA = "0x1B52ED8", Offset = "0x1B4EED8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600062B")]
		[Address(RVA = "0x1B52EE0", Offset = "0x1B4EEE0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
