using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x2000706")]
public struct ProtectMessageOptions
{
	[Token(Token = "0x17000716")]
	[field: Token(Token = "0x40012B8")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr ClientHandle
	{
		[Token(Token = "0x6001D60")]
		[Address(RVA = "0x1BB9DC4", Offset = "0x1BB5DC4", Length = "0x8")]
		get;
		[Token(Token = "0x6001D61")]
		[Address(RVA = "0x1BB9DCC", Offset = "0x1BB5DCC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000717")]
	[field: Token(Token = "0x40012B9")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ArraySegment<byte> Data
	{
		[Token(Token = "0x6001D62")]
		[Address(RVA = "0x1BB9DD4", Offset = "0x1BB5DD4", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001D63")]
		[Address(RVA = "0x1BB9DE0", Offset = "0x1BB5DE0", Length = "0xC")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000718")]
	[field: Token(Token = "0x40012BA")]
	[field: FieldOffset(Offset = "0x18")]
	public uint OutBufferSizeBytes
	{
		[Token(Token = "0x6001D64")]
		[Address(RVA = "0x1BB9DEC", Offset = "0x1BB5DEC", Length = "0x8")]
		get;
		[Token(Token = "0x6001D65")]
		[Address(RVA = "0x1BB9DF4", Offset = "0x1BB5DF4", Length = "0x8")]
		set;
	}
}
