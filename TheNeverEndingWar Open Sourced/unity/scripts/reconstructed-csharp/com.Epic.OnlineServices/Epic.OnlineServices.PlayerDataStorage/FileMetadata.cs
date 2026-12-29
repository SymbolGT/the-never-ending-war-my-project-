using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000363")]
public struct FileMetadata
{
	[Token(Token = "0x1700035D")]
	[field: Token(Token = "0x40009CB")]
	[field: FieldOffset(Offset = "0x0")]
	public uint FileSizeBytes
	{
		[Token(Token = "0x6000F82")]
		[Address(RVA = "0x1B7B3A4", Offset = "0x1B773A4", Length = "0x8")]
		get;
		[Token(Token = "0x6000F83")]
		[Address(RVA = "0x1B7B3AC", Offset = "0x1B773AC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700035E")]
	[field: Token(Token = "0x40009CC")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String MD5Hash
	{
		[Token(Token = "0x6000F84")]
		[Address(RVA = "0x1B7B3B4", Offset = "0x1B773B4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F85")]
		[Address(RVA = "0x1B7B3BC", Offset = "0x1B773BC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700035F")]
	[field: Token(Token = "0x40009CD")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x6000F86")]
		[Address(RVA = "0x1B7B3C4", Offset = "0x1B773C4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F87")]
		[Address(RVA = "0x1B7B3CC", Offset = "0x1B773CC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000360")]
	[field: Token(Token = "0x40009CE")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe DateTimeOffset? LastModifiedTime
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F88")]
		[Address(RVA = "0x1B7B3D4", Offset = "0x1B773D4", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.PlayerDataStorage.FileMetadata)+28]
			_ = 0;
			return (DateTimeOffset?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F89")]
		[Address(RVA = "0x1B7B3E8", Offset = "0x1B773E8", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<System.DateTimeOffset>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x17000361")]
	[field: Token(Token = "0x40009CF")]
	[field: FieldOffset(Offset = "0x30")]
	public uint UnencryptedDataSizeBytes
	{
		[Token(Token = "0x6000F8A")]
		[Address(RVA = "0x1B7B3FC", Offset = "0x1B773FC", Length = "0x8")]
		get;
		[Token(Token = "0x6000F8B")]
		[Address(RVA = "0x1B7B404", Offset = "0x1B77404", Length = "0x8")]
		set;
	}
}
