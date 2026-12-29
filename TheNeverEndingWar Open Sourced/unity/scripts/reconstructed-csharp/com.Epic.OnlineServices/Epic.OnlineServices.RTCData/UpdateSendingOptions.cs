using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x2000205")]
public struct UpdateSendingOptions
{
	[Token(Token = "0x170001E4")]
	[field: Token(Token = "0x400066B")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A41")]
		[Address(RVA = "0x1B650BC", Offset = "0x1B610BC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A42")]
		[Address(RVA = "0x1B650C4", Offset = "0x1B610C4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001E5")]
	[field: Token(Token = "0x400066C")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000A43")]
		[Address(RVA = "0x1B650CC", Offset = "0x1B610CC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A44")]
		[Address(RVA = "0x1B650D4", Offset = "0x1B610D4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001E6")]
	[field: Token(Token = "0x400066D")]
	[field: FieldOffset(Offset = "0x10")]
	public bool DataEnabled
	{
		[Token(Token = "0x6000A45")]
		[Address(RVA = "0x1B650DC", Offset = "0x1B610DC", Length = "0x8")]
		get;
		[Token(Token = "0x6000A46")]
		[Address(RVA = "0x1B650E4", Offset = "0x1B610E4", Length = "0x8")]
		set;
	}
}
