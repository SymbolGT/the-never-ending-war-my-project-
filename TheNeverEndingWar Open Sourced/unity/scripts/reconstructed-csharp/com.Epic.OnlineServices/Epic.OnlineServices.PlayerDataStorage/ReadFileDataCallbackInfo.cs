using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000393")]
public struct ReadFileDataCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000A22")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000384")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001041")]
		[Address(RVA = "0x1B7FE28", Offset = "0x1B7BE28", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001042")]
		[Address(RVA = "0x1B7FE30", Offset = "0x1B7BE30", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000385")]
	[field: Token(Token = "0x4000A23")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001043")]
		[Address(RVA = "0x1B7FE38", Offset = "0x1B7BE38", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001044")]
		[Address(RVA = "0x1B7FE40", Offset = "0x1B7BE40", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000386")]
	[field: Token(Token = "0x4000A24")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x6001045")]
		[Address(RVA = "0x1B7FE48", Offset = "0x1B7BE48", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001046")]
		[Address(RVA = "0x1B7FE50", Offset = "0x1B7BE50", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000387")]
	[field: Token(Token = "0x4000A25")]
	[field: FieldOffset(Offset = "0x18")]
	public uint TotalFileSizeBytes
	{
		[Token(Token = "0x6001047")]
		[Address(RVA = "0x1B7FE58", Offset = "0x1B7BE58", Length = "0x8")]
		get;
		[Token(Token = "0x6001048")]
		[Address(RVA = "0x1B7FE60", Offset = "0x1B7BE60", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000388")]
	[field: Token(Token = "0x4000A26")]
	[field: FieldOffset(Offset = "0x1C")]
	public bool IsLastChunk
	{
		[Token(Token = "0x6001049")]
		[Address(RVA = "0x1B7FE68", Offset = "0x1B7BE68", Length = "0x8")]
		get;
		[Token(Token = "0x600104A")]
		[Address(RVA = "0x1B7FE70", Offset = "0x1B7BE70", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000389")]
	[field: Token(Token = "0x4000A27")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe ArraySegment<byte> DataChunk
	{
		[Token(Token = "0x600104B")]
		[Address(RVA = "0x1B7FE78", Offset = "0x1B7BE78", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600104C")]
		[Address(RVA = "0x1B7FE84", Offset = "0x1B7BE84", Length = "0xC")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600104D")]
	[Address(RVA = "0x1B7FE90", Offset = "0x1B7BE90", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600104E")]
	[Address(RVA = "0x1B7FE98", Offset = "0x1B7BE98", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
