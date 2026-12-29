using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200028A")]
public struct SetInputDeviceSettingsOptions
{
	[Token(Token = "0x17000256")]
	[field: Token(Token = "0x4000775")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C1E")]
		[Address(RVA = "0x1B6E4E4", Offset = "0x1B6A4E4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C1F")]
		[Address(RVA = "0x1B6E4EC", Offset = "0x1B6A4EC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000257")]
	[field: Token(Token = "0x4000776")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RealDeviceId
	{
		[Token(Token = "0x6000C20")]
		[Address(RVA = "0x1B6E4F4", Offset = "0x1B6A4F4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C21")]
		[Address(RVA = "0x1B6E4FC", Offset = "0x1B6A4FC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000258")]
	[field: Token(Token = "0x4000777")]
	[field: FieldOffset(Offset = "0x10")]
	public bool PlatformAEC
	{
		[Token(Token = "0x6000C22")]
		[Address(RVA = "0x1B6E504", Offset = "0x1B6A504", Length = "0x8")]
		get;
		[Token(Token = "0x6000C23")]
		[Address(RVA = "0x1B6E50C", Offset = "0x1B6A50C", Length = "0x8")]
		set;
	}
}
