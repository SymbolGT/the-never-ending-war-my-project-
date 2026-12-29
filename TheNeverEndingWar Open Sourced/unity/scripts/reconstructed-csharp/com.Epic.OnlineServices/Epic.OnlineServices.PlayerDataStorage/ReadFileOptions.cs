using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000395")]
public struct ReadFileOptions
{
	[Token(Token = "0x1700038B")]
	[field: Token(Token = "0x4000A2F")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001051")]
		[Address(RVA = "0x1B7FFEC", Offset = "0x1B7BFEC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001052")]
		[Address(RVA = "0x1B7FFF4", Offset = "0x1B7BFF4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700038C")]
	[field: Token(Token = "0x4000A30")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x6001053")]
		[Address(RVA = "0x1B7FFFC", Offset = "0x1B7BFFC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001054")]
		[Address(RVA = "0x1B80004", Offset = "0x1B7C004", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700038D")]
	[field: Token(Token = "0x4000A31")]
	[field: FieldOffset(Offset = "0x10")]
	public uint ReadChunkLengthBytes
	{
		[Token(Token = "0x6001055")]
		[Address(RVA = "0x1B8000C", Offset = "0x1B7C00C", Length = "0x8")]
		get;
		[Token(Token = "0x6001056")]
		[Address(RVA = "0x1B80014", Offset = "0x1B7C014", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700038E")]
	[field: Token(Token = "0x4000A32")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe OnReadFileDataCallback ReadFileDataCallback
	{
		[Token(Token = "0x6001057")]
		[Address(RVA = "0x1B8001C", Offset = "0x1B7C01C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001058")]
		[Address(RVA = "0x1B80024", Offset = "0x1B7C024", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700038F")]
	[field: Token(Token = "0x4000A33")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe OnFileTransferProgressCallback FileTransferProgressCallback
	{
		[Token(Token = "0x6001059")]
		[Address(RVA = "0x1B8002C", Offset = "0x1B7C02C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600105A")]
		[Address(RVA = "0x1B80034", Offset = "0x1B7C034", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
