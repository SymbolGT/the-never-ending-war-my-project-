using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x2000708")]
public struct ReceiveMessageFromClientOptions
{
	[Token(Token = "0x17000719")]
	[field: Token(Token = "0x40012C0")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr ClientHandle
	{
		[Token(Token = "0x6001D68")]
		[Address(RVA = "0x1BB9E54", Offset = "0x1BB5E54", Length = "0x8")]
		get;
		[Token(Token = "0x6001D69")]
		[Address(RVA = "0x1BB9E5C", Offset = "0x1BB5E5C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700071A")]
	[field: Token(Token = "0x40012C1")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ArraySegment<byte> Data
	{
		[Token(Token = "0x6001D6A")]
		[Address(RVA = "0x1BB9E64", Offset = "0x1BB5E64", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001D6B")]
		[Address(RVA = "0x1BB9E70", Offset = "0x1BB5E70", Length = "0xC")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
