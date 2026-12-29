using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000788")]
public struct ReceiveMessageFromPeerOptions
{
	[Token(Token = "0x170007A4")]
	[field: Token(Token = "0x400149A")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr PeerHandle
	{
		[Token(Token = "0x6001F2B")]
		[Address(RVA = "0x1BBF2A8", Offset = "0x1BBB2A8", Length = "0x8")]
		get;
		[Token(Token = "0x6001F2C")]
		[Address(RVA = "0x1BBF2B0", Offset = "0x1BBB2B0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007A5")]
	[field: Token(Token = "0x400149B")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ArraySegment<byte> Data
	{
		[Token(Token = "0x6001F2D")]
		[Address(RVA = "0x1BBF2B8", Offset = "0x1BBB2B8", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001F2E")]
		[Address(RVA = "0x1BBF2C4", Offset = "0x1BBB2C4", Length = "0xC")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
