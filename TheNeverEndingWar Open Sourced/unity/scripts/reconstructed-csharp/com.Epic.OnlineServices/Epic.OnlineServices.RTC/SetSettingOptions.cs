using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002FC")]
public struct SetSettingOptions
{
	[Token(Token = "0x170002F9")]
	[field: Token(Token = "0x40008CE")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SettingName
	{
		[Token(Token = "0x6000E19")]
		[Address(RVA = "0x1B75A30", Offset = "0x1B71A30", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E1A")]
		[Address(RVA = "0x1B75A38", Offset = "0x1B71A38", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002FA")]
	[field: Token(Token = "0x40008CF")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String SettingValue
	{
		[Token(Token = "0x6000E1B")]
		[Address(RVA = "0x1B75A40", Offset = "0x1B71A40", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E1C")]
		[Address(RVA = "0x1B75A48", Offset = "0x1B71A48", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
