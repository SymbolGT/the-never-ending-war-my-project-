using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x200079A")]
public struct AndroidInitializeOptionsSystemInitializeOptions
{
	[Token(Token = "0x170007C3")]
	[field: Token(Token = "0x40014E3")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr Reserved
	{
		[Token(Token = "0x6001F7E")]
		[Address(RVA = "0x1BBFC4C", Offset = "0x1BBBC4C", Length = "0x8")]
		get;
		[Token(Token = "0x6001F7F")]
		[Address(RVA = "0x1BBFC54", Offset = "0x1BBBC54", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007C4")]
	[field: Token(Token = "0x40014E4")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String OptionalInternalDirectory
	{
		[Token(Token = "0x6001F80")]
		[Address(RVA = "0x1BBFC5C", Offset = "0x1BBBC5C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001F81")]
		[Address(RVA = "0x1BBFC64", Offset = "0x1BBBC64", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007C5")]
	[field: Token(Token = "0x40014E5")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String OptionalExternalDirectory
	{
		[Token(Token = "0x6001F82")]
		[Address(RVA = "0x1BBFC6C", Offset = "0x1BBBC6C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001F83")]
		[Address(RVA = "0x1BBFC74", Offset = "0x1BBBC74", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
