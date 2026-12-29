using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002EE")]
public struct Option
{
	[Token(Token = "0x170002E0")]
	[field: Token(Token = "0x400088C")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x6000DCC")]
		[Address(RVA = "0x1B7429C", Offset = "0x1B7029C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000DCD")]
		[Address(RVA = "0x1B742A4", Offset = "0x1B702A4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002E1")]
	[field: Token(Token = "0x400088D")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Value
	{
		[Token(Token = "0x6000DCE")]
		[Address(RVA = "0x1B742AC", Offset = "0x1B702AC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000DCF")]
		[Address(RVA = "0x1B742B4", Offset = "0x1B702B4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
