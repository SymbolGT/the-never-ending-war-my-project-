using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000A2")]
public struct ShowBlockPlayerOptions
{
	[Token(Token = "0x17000087")]
	[field: Token(Token = "0x4000304")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600050B")]
		[Address(RVA = "0x1B4D9BC", Offset = "0x1B499BC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600050C")]
		[Address(RVA = "0x1B4D9C4", Offset = "0x1B499C4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000088")]
	[field: Token(Token = "0x4000305")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x600050D")]
		[Address(RVA = "0x1B4D9CC", Offset = "0x1B499CC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600050E")]
		[Address(RVA = "0x1B4D9D4", Offset = "0x1B499D4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
