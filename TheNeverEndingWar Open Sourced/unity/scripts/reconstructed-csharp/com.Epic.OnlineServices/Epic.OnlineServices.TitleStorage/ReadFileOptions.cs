using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000DB")]
public struct ReadFileOptions
{
	[Token(Token = "0x170000CA")]
	[field: Token(Token = "0x400039A")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000603")]
		[Address(RVA = "0x1B5207C", Offset = "0x1B4E07C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000604")]
		[Address(RVA = "0x1B52084", Offset = "0x1B4E084", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000CB")]
	[field: Token(Token = "0x400039B")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x6000605")]
		[Address(RVA = "0x1B5208C", Offset = "0x1B4E08C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000606")]
		[Address(RVA = "0x1B52094", Offset = "0x1B4E094", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000CC")]
	[field: Token(Token = "0x400039C")]
	[field: FieldOffset(Offset = "0x10")]
	public uint ReadChunkLengthBytes
	{
		[Token(Token = "0x6000607")]
		[Address(RVA = "0x1B5209C", Offset = "0x1B4E09C", Length = "0x8")]
		get;
		[Token(Token = "0x6000608")]
		[Address(RVA = "0x1B520A4", Offset = "0x1B4E0A4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000CD")]
	[field: Token(Token = "0x400039D")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe OnReadFileDataCallback ReadFileDataCallback
	{
		[Token(Token = "0x6000609")]
		[Address(RVA = "0x1B520AC", Offset = "0x1B4E0AC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600060A")]
		[Address(RVA = "0x1B520B4", Offset = "0x1B4E0B4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000CE")]
	[field: Token(Token = "0x400039E")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe OnFileTransferProgressCallback FileTransferProgressCallback
	{
		[Token(Token = "0x600060B")]
		[Address(RVA = "0x1B520BC", Offset = "0x1B4E0BC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600060C")]
		[Address(RVA = "0x1B520C4", Offset = "0x1B4E0C4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
