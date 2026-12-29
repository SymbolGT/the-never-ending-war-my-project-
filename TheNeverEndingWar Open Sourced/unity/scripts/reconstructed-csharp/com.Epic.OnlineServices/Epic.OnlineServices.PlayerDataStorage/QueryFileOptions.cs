using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200038F")]
public struct QueryFileOptions
{
	[Token(Token = "0x1700037D")]
	[field: Token(Token = "0x4000A15")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600102F")]
		[Address(RVA = "0x1B7FC40", Offset = "0x1B7BC40", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001030")]
		[Address(RVA = "0x1B7FC48", Offset = "0x1B7BC48", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700037E")]
	[field: Token(Token = "0x4000A16")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x6001031")]
		[Address(RVA = "0x1B7FC50", Offset = "0x1B7BC50", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001032")]
		[Address(RVA = "0x1B7FC58", Offset = "0x1B7BC58", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
