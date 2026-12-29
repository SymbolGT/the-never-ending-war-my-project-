using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002FA")]
public struct SetRoomSettingOptions
{
	[Token(Token = "0x170002F5")]
	[field: Token(Token = "0x40008C5")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000E0F")]
		[Address(RVA = "0x1B75974", Offset = "0x1B71974", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E10")]
		[Address(RVA = "0x1B7597C", Offset = "0x1B7197C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002F6")]
	[field: Token(Token = "0x40008C6")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000E11")]
		[Address(RVA = "0x1B75984", Offset = "0x1B71984", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E12")]
		[Address(RVA = "0x1B7598C", Offset = "0x1B7198C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002F7")]
	[field: Token(Token = "0x40008C7")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String SettingName
	{
		[Token(Token = "0x6000E13")]
		[Address(RVA = "0x1B75994", Offset = "0x1B71994", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E14")]
		[Address(RVA = "0x1B7599C", Offset = "0x1B7199C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002F8")]
	[field: Token(Token = "0x40008C8")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String SettingValue
	{
		[Token(Token = "0x6000E15")]
		[Address(RVA = "0x1B759A4", Offset = "0x1B719A4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E16")]
		[Address(RVA = "0x1B759AC", Offset = "0x1B719AC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
