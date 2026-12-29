using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200039C")]
public struct WriteFileOptions
{
	[Token(Token = "0x1700039A")]
	[field: Token(Token = "0x4000A4E")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001075")]
		[Address(RVA = "0x1B80350", Offset = "0x1B7C350", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001076")]
		[Address(RVA = "0x1B80358", Offset = "0x1B7C358", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700039B")]
	[field: Token(Token = "0x4000A4F")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x6001077")]
		[Address(RVA = "0x1B80360", Offset = "0x1B7C360", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001078")]
		[Address(RVA = "0x1B80368", Offset = "0x1B7C368", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700039C")]
	[field: Token(Token = "0x4000A50")]
	[field: FieldOffset(Offset = "0x10")]
	public uint ChunkLengthBytes
	{
		[Token(Token = "0x6001079")]
		[Address(RVA = "0x1B80370", Offset = "0x1B7C370", Length = "0x8")]
		get;
		[Token(Token = "0x600107A")]
		[Address(RVA = "0x1B80378", Offset = "0x1B7C378", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700039D")]
	[field: Token(Token = "0x4000A51")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe OnWriteFileDataCallback WriteFileDataCallback
	{
		[Token(Token = "0x600107B")]
		[Address(RVA = "0x1B80380", Offset = "0x1B7C380", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600107C")]
		[Address(RVA = "0x1B80388", Offset = "0x1B7C388", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700039E")]
	[field: Token(Token = "0x4000A52")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe OnFileTransferProgressCallback FileTransferProgressCallback
	{
		[Token(Token = "0x600107D")]
		[Address(RVA = "0x1B80390", Offset = "0x1B7C390", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600107E")]
		[Address(RVA = "0x1B80398", Offset = "0x1B7C398", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
