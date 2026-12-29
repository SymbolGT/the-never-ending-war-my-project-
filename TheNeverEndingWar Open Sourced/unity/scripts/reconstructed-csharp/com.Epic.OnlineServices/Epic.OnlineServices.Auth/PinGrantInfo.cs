using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007FC")]
public struct PinGrantInfo
{
	[Token(Token = "0x1700082E")]
	[field: Token(Token = "0x4001618")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String UserCode
	{
		[Token(Token = "0x6002126")]
		[Address(RVA = "0x1BC7808", Offset = "0x1BC3808", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002127")]
		[Address(RVA = "0x1BC7810", Offset = "0x1BC3810", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700082F")]
	[field: Token(Token = "0x4001619")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String VerificationURI
	{
		[Token(Token = "0x6002128")]
		[Address(RVA = "0x1BC7818", Offset = "0x1BC3818", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002129")]
		[Address(RVA = "0x1BC7820", Offset = "0x1BC3820", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000830")]
	[field: Token(Token = "0x400161A")]
	[field: FieldOffset(Offset = "0x10")]
	public int ExpiresIn
	{
		[Token(Token = "0x600212A")]
		[Address(RVA = "0x1BC7828", Offset = "0x1BC3828", Length = "0x8")]
		get;
		[Token(Token = "0x600212B")]
		[Address(RVA = "0x1BC7830", Offset = "0x1BC3830", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000831")]
	[field: Token(Token = "0x400161B")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String VerificationURIComplete
	{
		[Token(Token = "0x600212C")]
		[Address(RVA = "0x1BC7838", Offset = "0x1BC3838", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600212D")]
		[Address(RVA = "0x1BC7840", Offset = "0x1BC3840", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
