using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000D9")]
public struct ReadFileDataCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400038D")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x170000C3")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60005F3")]
		[Address(RVA = "0x1B51EC8", Offset = "0x1B4DEC8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60005F4")]
		[Address(RVA = "0x1B51ED0", Offset = "0x1B4DED0", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000C4")]
	[field: Token(Token = "0x400038E")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60005F5")]
		[Address(RVA = "0x1B51ED8", Offset = "0x1B4DED8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005F6")]
		[Address(RVA = "0x1B51EE0", Offset = "0x1B4DEE0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000C5")]
	[field: Token(Token = "0x400038F")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x60005F7")]
		[Address(RVA = "0x1B51EE8", Offset = "0x1B4DEE8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005F8")]
		[Address(RVA = "0x1B51EF0", Offset = "0x1B4DEF0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000C6")]
	[field: Token(Token = "0x4000390")]
	[field: FieldOffset(Offset = "0x18")]
	public uint TotalFileSizeBytes
	{
		[Token(Token = "0x60005F9")]
		[Address(RVA = "0x1B51EF8", Offset = "0x1B4DEF8", Length = "0x8")]
		get;
		[Token(Token = "0x60005FA")]
		[Address(RVA = "0x1B51F00", Offset = "0x1B4DF00", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000C7")]
	[field: Token(Token = "0x4000391")]
	[field: FieldOffset(Offset = "0x1C")]
	public bool IsLastChunk
	{
		[Token(Token = "0x60005FB")]
		[Address(RVA = "0x1B51F08", Offset = "0x1B4DF08", Length = "0x8")]
		get;
		[Token(Token = "0x60005FC")]
		[Address(RVA = "0x1B51F10", Offset = "0x1B4DF10", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000C8")]
	[field: Token(Token = "0x4000392")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe ArraySegment<byte> DataChunk
	{
		[Token(Token = "0x60005FD")]
		[Address(RVA = "0x1B51F18", Offset = "0x1B4DF18", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005FE")]
		[Address(RVA = "0x1B51F24", Offset = "0x1B4DF24", Length = "0xC")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60005FF")]
	[Address(RVA = "0x1B51F30", Offset = "0x1B4DF30", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000600")]
	[Address(RVA = "0x1B51F38", Offset = "0x1B4DF38", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
