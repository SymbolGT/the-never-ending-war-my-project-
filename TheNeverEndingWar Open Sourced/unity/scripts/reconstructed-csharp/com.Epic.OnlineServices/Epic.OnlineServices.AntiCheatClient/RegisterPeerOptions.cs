using System;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200078C")]
public struct RegisterPeerOptions
{
	[Token(Token = "0x170007A7")]
	[field: Token(Token = "0x40014A4")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr PeerHandle
	{
		[Token(Token = "0x6001F35")]
		[Address(RVA = "0x1BBF39C", Offset = "0x1BBB39C", Length = "0x8")]
		get;
		[Token(Token = "0x6001F36")]
		[Address(RVA = "0x1BBF3A4", Offset = "0x1BBB3A4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007A8")]
	[field: Token(Token = "0x40014A5")]
	[field: FieldOffset(Offset = "0x8")]
	public AntiCheatCommonClientType ClientType
	{
		[Token(Token = "0x6001F37")]
		[Address(RVA = "0x1BBF3AC", Offset = "0x1BBB3AC", Length = "0x8")]
		get;
		[Token(Token = "0x6001F38")]
		[Address(RVA = "0x1BBF3B4", Offset = "0x1BBB3B4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007A9")]
	[field: Token(Token = "0x40014A6")]
	[field: FieldOffset(Offset = "0xC")]
	public AntiCheatCommonClientPlatform ClientPlatform
	{
		[Token(Token = "0x6001F39")]
		[Address(RVA = "0x1BBF3BC", Offset = "0x1BBB3BC", Length = "0x8")]
		get;
		[Token(Token = "0x6001F3A")]
		[Address(RVA = "0x1BBF3C4", Offset = "0x1BBB3C4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007AA")]
	[field: Token(Token = "0x40014A7")]
	[field: FieldOffset(Offset = "0x10")]
	public uint AuthenticationTimeout
	{
		[Token(Token = "0x6001F3B")]
		[Address(RVA = "0x1BBF3CC", Offset = "0x1BBB3CC", Length = "0x8")]
		get;
		[Token(Token = "0x6001F3C")]
		[Address(RVA = "0x1BBF3D4", Offset = "0x1BBB3D4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007AB")]
	[field: Token(Token = "0x40014A8")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String AccountId_DEPRECATED
	{
		[Token(Token = "0x6001F3D")]
		[Address(RVA = "0x1BBF3DC", Offset = "0x1BBB3DC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001F3E")]
		[Address(RVA = "0x1BBF3E4", Offset = "0x1BBB3E4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007AC")]
	[field: Token(Token = "0x40014A9")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String IpAddress
	{
		[Token(Token = "0x6001F3F")]
		[Address(RVA = "0x1BBF3EC", Offset = "0x1BBB3EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001F40")]
		[Address(RVA = "0x1BBF3F4", Offset = "0x1BBB3F4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007AD")]
	[field: Token(Token = "0x40014AA")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe ProductUserId PeerProductUserId
	{
		[Token(Token = "0x6001F41")]
		[Address(RVA = "0x1BBF3FC", Offset = "0x1BBB3FC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001F42")]
		[Address(RVA = "0x1BBF404", Offset = "0x1BBB404", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
