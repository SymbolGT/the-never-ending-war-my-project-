using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001B3")]
public struct SessionSearchSetParameterOptions
{
	[Token(Token = "0x17000187")]
	public unsafe AttributeData? Parameter
	{
		[CompilerGenerated]
		[Token(Token = "0x60008E4")]
		[Address(RVA = "0x1B5DF08", Offset = "0x1B59F08", Length = "0x10")]
		readonly get
		{
			// not recovered: Method not found @3AE3D60
			AttributeData? result = default;
			return result;
		}
		[CompilerGenerated]
		[Token(Token = "0x60008E5")]
		[Address(RVA = "0x1B5DF18", Offset = "0x1B59F18", Length = "0x20")]
		set
		{
			// not recovered: Method not found @3AE3E70
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000188")]
	[field: Token(Token = "0x4000552")]
	[field: FieldOffset(Offset = "0x48")]
	public ComparisonOp ComparisonOp
	{
		[Token(Token = "0x60008E6")]
		[Address(RVA = "0x1B5DF38", Offset = "0x1B59F38", Length = "0x8")]
		get;
		[Token(Token = "0x60008E7")]
		[Address(RVA = "0x1B5DF40", Offset = "0x1B59F40", Length = "0x8")]
		set;
	}
}
