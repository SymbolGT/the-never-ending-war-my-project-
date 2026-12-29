using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000B7")]
public struct FileMetadata
{
	[Token(Token = "0x170000A0")]
	[field: Token(Token = "0x4000350")]
	[field: FieldOffset(Offset = "0x0")]
	public uint FileSizeBytes
	{
		[Token(Token = "0x600056E")]
		[Address(RVA = "0x1B4FA70", Offset = "0x1B4BA70", Length = "0x8")]
		get;
		[Token(Token = "0x600056F")]
		[Address(RVA = "0x1B4FA78", Offset = "0x1B4BA78", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000A1")]
	[field: Token(Token = "0x4000351")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String MD5Hash
	{
		[Token(Token = "0x6000570")]
		[Address(RVA = "0x1B4FA80", Offset = "0x1B4BA80", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000571")]
		[Address(RVA = "0x1B4FA88", Offset = "0x1B4BA88", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000A2")]
	[field: Token(Token = "0x4000352")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x6000572")]
		[Address(RVA = "0x1B4FA90", Offset = "0x1B4BA90", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000573")]
		[Address(RVA = "0x1B4FA98", Offset = "0x1B4BA98", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000A3")]
	[field: Token(Token = "0x4000353")]
	[field: FieldOffset(Offset = "0x18")]
	public uint UnencryptedDataSizeBytes
	{
		[Token(Token = "0x6000574")]
		[Address(RVA = "0x1B4FAA0", Offset = "0x1B4BAA0", Length = "0x8")]
		get;
		[Token(Token = "0x6000575")]
		[Address(RVA = "0x1B4FAA8", Offset = "0x1B4BAA8", Length = "0x8")]
		set;
	}
}
