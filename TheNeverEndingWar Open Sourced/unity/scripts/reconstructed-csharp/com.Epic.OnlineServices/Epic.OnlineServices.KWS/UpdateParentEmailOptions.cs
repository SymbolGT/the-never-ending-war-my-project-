using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000548")]
public struct UpdateParentEmailOptions
{
	[Token(Token = "0x17000545")]
	[field: Token(Token = "0x4000E6B")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60016A4")]
		[Address(RVA = "0x1B9B5AC", Offset = "0x1B975AC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60016A5")]
		[Address(RVA = "0x1B9B5B4", Offset = "0x1B975B4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000546")]
	[field: Token(Token = "0x4000E6C")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String ParentEmail
	{
		[Token(Token = "0x60016A6")]
		[Address(RVA = "0x1B9B5BC", Offset = "0x1B975BC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60016A7")]
		[Address(RVA = "0x1B9B5C4", Offset = "0x1B975C4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
