using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x2000798")]
public struct AndroidInitializeOptions
{
	[Token(Token = "0x170007BB")]
	[field: Token(Token = "0x40014D2")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr AllocateMemoryFunction
	{
		[Token(Token = "0x6001F6C")]
		[Address(RVA = "0x1BBF994", Offset = "0x1BBB994", Length = "0x8")]
		get;
		[Token(Token = "0x6001F6D")]
		[Address(RVA = "0x1BBF99C", Offset = "0x1BBB99C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007BC")]
	[field: Token(Token = "0x40014D3")]
	[field: FieldOffset(Offset = "0x8")]
	public IntPtr ReallocateMemoryFunction
	{
		[Token(Token = "0x6001F6E")]
		[Address(RVA = "0x1BBF9A4", Offset = "0x1BBB9A4", Length = "0x8")]
		get;
		[Token(Token = "0x6001F6F")]
		[Address(RVA = "0x1BBF9AC", Offset = "0x1BBB9AC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007BD")]
	[field: Token(Token = "0x40014D4")]
	[field: FieldOffset(Offset = "0x10")]
	public IntPtr ReleaseMemoryFunction
	{
		[Token(Token = "0x6001F70")]
		[Address(RVA = "0x1BBF9B4", Offset = "0x1BBB9B4", Length = "0x8")]
		get;
		[Token(Token = "0x6001F71")]
		[Address(RVA = "0x1BBF9BC", Offset = "0x1BBB9BC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007BE")]
	[field: Token(Token = "0x40014D5")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String ProductName
	{
		[Token(Token = "0x6001F72")]
		[Address(RVA = "0x1BBF9C4", Offset = "0x1BBB9C4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001F73")]
		[Address(RVA = "0x1BBF9CC", Offset = "0x1BBB9CC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007BF")]
	[field: Token(Token = "0x40014D6")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String ProductVersion
	{
		[Token(Token = "0x6001F74")]
		[Address(RVA = "0x1BBF9D4", Offset = "0x1BBB9D4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001F75")]
		[Address(RVA = "0x1BBF9DC", Offset = "0x1BBB9DC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007C0")]
	[field: Token(Token = "0x40014D7")]
	[field: FieldOffset(Offset = "0x28")]
	public IntPtr Reserved
	{
		[Token(Token = "0x6001F76")]
		[Address(RVA = "0x1BBF9E4", Offset = "0x1BBB9E4", Length = "0x8")]
		get;
		[Token(Token = "0x6001F77")]
		[Address(RVA = "0x1BBF9EC", Offset = "0x1BBB9EC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007C1")]
	[field: Token(Token = "0x40014D8")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe AndroidInitializeOptionsSystemInitializeOptions? SystemInitializeOptions
	{
		[CompilerGenerated]
		[Token(Token = "0x6001F78")]
		[Address(RVA = "0x1BBF9F4", Offset = "0x1BBB9F4", Length = "0xC")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Platform.AndroidInitializeOptions)+40]
			_ = 0;
			return (AndroidInitializeOptionsSystemInitializeOptions?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001F79")]
		[Address(RVA = "0x1BBFA00", Offset = "0x1BBBA00", Length = "0x1C")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
			field = value;
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Platform.AndroidInitializeOptionsSystemInitializeOptions>)+10]
			_ = 0;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007C2")]
	public unsafe InitializeThreadAffinity? OverrideThreadAffinity
	{
		[CompilerGenerated]
		[Token(Token = "0x6001F7A")]
		[Address(RVA = "0x1BBFA1C", Offset = "0x1BBBA1C", Length = "0x10")]
		readonly get
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
			// not recovered: Method not found @3AE3D60
			InitializeThreadAffinity? result = default;
			return result;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001F7B")]
		[Address(RVA = "0x1BBFA2C", Offset = "0x1BBBA2C", Length = "0xC")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
			// not recovered: Method not found @3AE3E70
		}
	}
}
