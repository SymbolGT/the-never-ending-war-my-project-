using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002F0")]
public struct ParticipantMetadata
{
	[Token(Token = "0x170002E2")]
	[field: Token(Token = "0x4000891")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x6000DD1")]
		[Address(RVA = "0x1B74370", Offset = "0x1B70370", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000DD2")]
		[Address(RVA = "0x1B74378", Offset = "0x1B70378", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002E3")]
	[field: Token(Token = "0x4000892")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Value
	{
		[Token(Token = "0x6000DD3")]
		[Address(RVA = "0x1B74380", Offset = "0x1B70380", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000DD4")]
		[Address(RVA = "0x1B74388", Offset = "0x1B70388", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
