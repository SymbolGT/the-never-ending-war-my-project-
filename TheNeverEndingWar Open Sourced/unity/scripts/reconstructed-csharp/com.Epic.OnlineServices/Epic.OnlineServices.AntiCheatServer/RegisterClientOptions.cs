using System;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x200070A")]
public struct RegisterClientOptions
{
	[Token(Token = "0x1700071B")]
	[field: Token(Token = "0x40012C6")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr ClientHandle
	{
		[Token(Token = "0x6001D6E")]
		[Address(RVA = "0x1BB9ED4", Offset = "0x1BB5ED4", Length = "0x8")]
		get;
		[Token(Token = "0x6001D6F")]
		[Address(RVA = "0x1BB9EDC", Offset = "0x1BB5EDC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700071C")]
	[field: Token(Token = "0x40012C7")]
	[field: FieldOffset(Offset = "0x8")]
	public AntiCheatCommonClientType ClientType
	{
		[Token(Token = "0x6001D70")]
		[Address(RVA = "0x1BB9EE4", Offset = "0x1BB5EE4", Length = "0x8")]
		get;
		[Token(Token = "0x6001D71")]
		[Address(RVA = "0x1BB9EEC", Offset = "0x1BB5EEC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700071D")]
	[field: Token(Token = "0x40012C8")]
	[field: FieldOffset(Offset = "0xC")]
	public AntiCheatCommonClientPlatform ClientPlatform
	{
		[Token(Token = "0x6001D72")]
		[Address(RVA = "0x1BB9EF4", Offset = "0x1BB5EF4", Length = "0x8")]
		get;
		[Token(Token = "0x6001D73")]
		[Address(RVA = "0x1BB9EFC", Offset = "0x1BB5EFC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700071E")]
	[field: Token(Token = "0x40012C9")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String AccountId_DEPRECATED
	{
		[Token(Token = "0x6001D74")]
		[Address(RVA = "0x1BB9F04", Offset = "0x1BB5F04", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001D75")]
		[Address(RVA = "0x1BB9F0C", Offset = "0x1BB5F0C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700071F")]
	[field: Token(Token = "0x40012CA")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String IpAddress
	{
		[Token(Token = "0x6001D76")]
		[Address(RVA = "0x1BB9F14", Offset = "0x1BB5F14", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001D77")]
		[Address(RVA = "0x1BB9F1C", Offset = "0x1BB5F1C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000720")]
	[field: Token(Token = "0x40012CB")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe ProductUserId UserId
	{
		[Token(Token = "0x6001D78")]
		[Address(RVA = "0x1BB9F24", Offset = "0x1BB5F24", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001D79")]
		[Address(RVA = "0x1BB9F2C", Offset = "0x1BB5F2C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000721")]
	[field: Token(Token = "0x40012CC")]
	[field: FieldOffset(Offset = "0x28")]
	public AntiCheatCommonClientSystemConfig RequiredSystemConfig
	{
		[Token(Token = "0x6001D7A")]
		[Address(RVA = "0x1BB9F34", Offset = "0x1BB5F34", Length = "0x8")]
		get;
		[Token(Token = "0x6001D7B")]
		[Address(RVA = "0x1BB9F3C", Offset = "0x1BB5F3C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000722")]
	[field: Token(Token = "0x40012CD")]
	[field: FieldOffset(Offset = "0x2C")]
	public int Reserved02
	{
		[Token(Token = "0x6001D7C")]
		[Address(RVA = "0x1BB9F44", Offset = "0x1BB5F44", Length = "0x8")]
		get;
		[Token(Token = "0x6001D7D")]
		[Address(RVA = "0x1BB9F4C", Offset = "0x1BB5F4C", Length = "0x8")]
		set;
	}
}
