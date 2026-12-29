using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Logging;

[Token(Token = "0x20003D0")]
public struct LogMessage
{
	[Token(Token = "0x170003D5")]
	[field: Token(Token = "0x4000B07")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Category
	{
		[Token(Token = "0x600113A")]
		[Address(RVA = "0x1B837E4", Offset = "0x1B7F7E4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600113B")]
		[Address(RVA = "0x1B837EC", Offset = "0x1B7F7EC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003D6")]
	[field: Token(Token = "0x4000B08")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Message
	{
		[Token(Token = "0x600113C")]
		[Address(RVA = "0x1B837F4", Offset = "0x1B7F7F4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600113D")]
		[Address(RVA = "0x1B837FC", Offset = "0x1B7F7FC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003D7")]
	[field: Token(Token = "0x4000B09")]
	[field: FieldOffset(Offset = "0x10")]
	public LogLevel Level
	{
		[Token(Token = "0x600113E")]
		[Address(RVA = "0x1B83804", Offset = "0x1B7F804", Length = "0x8")]
		get;
		[Token(Token = "0x600113F")]
		[Address(RVA = "0x1B8380C", Offset = "0x1B7F80C", Length = "0x8")]
		set;
	}
}
