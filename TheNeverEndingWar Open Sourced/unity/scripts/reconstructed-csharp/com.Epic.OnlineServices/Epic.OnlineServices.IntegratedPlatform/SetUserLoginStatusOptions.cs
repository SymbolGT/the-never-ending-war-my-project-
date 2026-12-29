using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000560")]
public struct SetUserLoginStatusOptions
{
	[Token(Token = "0x17000550")]
	[field: Token(Token = "0x4000E9A")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String PlatformType
	{
		[Token(Token = "0x60016E5")]
		[Address(RVA = "0x1B9CAE8", Offset = "0x1B98AE8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60016E6")]
		[Address(RVA = "0x1B9CAF0", Offset = "0x1B98AF0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000551")]
	[field: Token(Token = "0x4000E9B")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String LocalPlatformUserId
	{
		[Token(Token = "0x60016E7")]
		[Address(RVA = "0x1B9CAF8", Offset = "0x1B98AF8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60016E8")]
		[Address(RVA = "0x1B9CB00", Offset = "0x1B98B00", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000552")]
	[field: Token(Token = "0x4000E9C")]
	[field: FieldOffset(Offset = "0x10")]
	public LoginStatus CurrentLoginStatus
	{
		[Token(Token = "0x60016E9")]
		[Address(RVA = "0x1B9CB08", Offset = "0x1B98B08", Length = "0x8")]
		get;
		[Token(Token = "0x60016EA")]
		[Address(RVA = "0x1B9CB10", Offset = "0x1B98B10", Length = "0x8")]
		set;
	}
}
