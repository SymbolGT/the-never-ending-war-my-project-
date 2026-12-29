using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x200070E")]
public struct UnprotectMessageOptions
{
	[Token(Token = "0x17000725")]
	[field: Token(Token = "0x40012DC")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr ClientHandle
	{
		[Token(Token = "0x6001D86")]
		[Address(RVA = "0x1BB9FE8", Offset = "0x1BB5FE8", Length = "0x8")]
		get;
		[Token(Token = "0x6001D87")]
		[Address(RVA = "0x1BB9FF0", Offset = "0x1BB5FF0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000726")]
	[field: Token(Token = "0x40012DD")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ArraySegment<byte> Data
	{
		[Token(Token = "0x6001D88")]
		[Address(RVA = "0x1BB9FF8", Offset = "0x1BB5FF8", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001D89")]
		[Address(RVA = "0x1BBA004", Offset = "0x1BB6004", Length = "0xC")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000727")]
	[field: Token(Token = "0x40012DE")]
	[field: FieldOffset(Offset = "0x18")]
	public uint OutBufferSizeBytes
	{
		[Token(Token = "0x6001D8A")]
		[Address(RVA = "0x1BBA010", Offset = "0x1BB6010", Length = "0x8")]
		get;
		[Token(Token = "0x6001D8B")]
		[Address(RVA = "0x1BBA018", Offset = "0x1BB6018", Length = "0x8")]
		set;
	}
}
