using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000731")]
public struct LogPlayerSpawnOptions
{
	[Token(Token = "0x17000740")]
	[field: Token(Token = "0x4001392")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr SpawnedPlayerHandle
	{
		[Token(Token = "0x6001DD8")]
		[Address(RVA = "0x1BBAB54", Offset = "0x1BB6B54", Length = "0x8")]
		get;
		[Token(Token = "0x6001DD9")]
		[Address(RVA = "0x1BBAB5C", Offset = "0x1BB6B5C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000741")]
	[field: Token(Token = "0x4001393")]
	[field: FieldOffset(Offset = "0x8")]
	public uint TeamId
	{
		[Token(Token = "0x6001DDA")]
		[Address(RVA = "0x1BBAB64", Offset = "0x1BB6B64", Length = "0x8")]
		get;
		[Token(Token = "0x6001DDB")]
		[Address(RVA = "0x1BBAB6C", Offset = "0x1BB6B6C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000742")]
	[field: Token(Token = "0x4001394")]
	[field: FieldOffset(Offset = "0xC")]
	public uint CharacterId
	{
		[Token(Token = "0x6001DDC")]
		[Address(RVA = "0x1BBAB74", Offset = "0x1BB6B74", Length = "0x8")]
		get;
		[Token(Token = "0x6001DDD")]
		[Address(RVA = "0x1BBAB7C", Offset = "0x1BB6B7C", Length = "0x8")]
		set;
	}
}
