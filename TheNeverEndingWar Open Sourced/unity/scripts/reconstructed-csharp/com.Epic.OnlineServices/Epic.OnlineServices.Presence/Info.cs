using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000323")]
public struct Info
{
	[Token(Token = "0x17000316")]
	[field: Token(Token = "0x4000916")]
	[field: FieldOffset(Offset = "0x0")]
	public Status Status
	{
		[Token(Token = "0x6000E8B")]
		[Address(RVA = "0x1B774F0", Offset = "0x1B734F0", Length = "0x8")]
		get;
		[Token(Token = "0x6000E8C")]
		[Address(RVA = "0x1B774F8", Offset = "0x1B734F8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000317")]
	[field: Token(Token = "0x4000917")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId UserId
	{
		[Token(Token = "0x6000E8D")]
		[Address(RVA = "0x1B77500", Offset = "0x1B73500", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E8E")]
		[Address(RVA = "0x1B77508", Offset = "0x1B73508", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000318")]
	[field: Token(Token = "0x4000918")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String ProductId
	{
		[Token(Token = "0x6000E8F")]
		[Address(RVA = "0x1B77510", Offset = "0x1B73510", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E90")]
		[Address(RVA = "0x1B77518", Offset = "0x1B73518", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000319")]
	[field: Token(Token = "0x4000919")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String ProductVersion
	{
		[Token(Token = "0x6000E91")]
		[Address(RVA = "0x1B77520", Offset = "0x1B73520", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E92")]
		[Address(RVA = "0x1B77528", Offset = "0x1B73528", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700031A")]
	[field: Token(Token = "0x400091A")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String Platform
	{
		[Token(Token = "0x6000E93")]
		[Address(RVA = "0x1B77530", Offset = "0x1B73530", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E94")]
		[Address(RVA = "0x1B77538", Offset = "0x1B73538", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700031B")]
	[field: Token(Token = "0x400091B")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String RichText
	{
		[Token(Token = "0x6000E95")]
		[Address(RVA = "0x1B77540", Offset = "0x1B73540", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E96")]
		[Address(RVA = "0x1B77548", Offset = "0x1B73548", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700031C")]
	[field: Token(Token = "0x400091C")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe DataRecord[] Records
	{
		[Token(Token = "0x6000E97")]
		[Address(RVA = "0x1B77550", Offset = "0x1B73550", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E98")]
		[Address(RVA = "0x1B77558", Offset = "0x1B73558", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700031D")]
	[field: Token(Token = "0x400091D")]
	[field: FieldOffset(Offset = "0x38")]
	public unsafe Utf8String ProductName
	{
		[Token(Token = "0x6000E99")]
		[Address(RVA = "0x1B77560", Offset = "0x1B73560", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E9A")]
		[Address(RVA = "0x1B77568", Offset = "0x1B73568", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700031E")]
	[field: Token(Token = "0x400091E")]
	[field: FieldOffset(Offset = "0x40")]
	public unsafe Utf8String IntegratedPlatform
	{
		[Token(Token = "0x6000E9B")]
		[Address(RVA = "0x1B77570", Offset = "0x1B73570", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E9C")]
		[Address(RVA = "0x1B77578", Offset = "0x1B73578", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
