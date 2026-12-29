using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000737")]
public struct LogPlayerUseAbilityOptions
{
	[Token(Token = "0x1700075D")]
	[field: Token(Token = "0x40013CF")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr PlayerHandle
	{
		[Token(Token = "0x6001E18")]
		[Address(RVA = "0x1BBAEE0", Offset = "0x1BB6EE0", Length = "0x8")]
		get;
		[Token(Token = "0x6001E19")]
		[Address(RVA = "0x1BBAEE8", Offset = "0x1BB6EE8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700075E")]
	[field: Token(Token = "0x40013D0")]
	[field: FieldOffset(Offset = "0x8")]
	public uint AbilityId
	{
		[Token(Token = "0x6001E1A")]
		[Address(RVA = "0x1BBAEF0", Offset = "0x1BB6EF0", Length = "0x8")]
		get;
		[Token(Token = "0x6001E1B")]
		[Address(RVA = "0x1BBAEF8", Offset = "0x1BB6EF8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700075F")]
	[field: Token(Token = "0x40013D1")]
	[field: FieldOffset(Offset = "0xC")]
	public uint AbilityDurationMs
	{
		[Token(Token = "0x6001E1C")]
		[Address(RVA = "0x1BBAF00", Offset = "0x1BB6F00", Length = "0x8")]
		get;
		[Token(Token = "0x6001E1D")]
		[Address(RVA = "0x1BBAF08", Offset = "0x1BB6F08", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000760")]
	[field: Token(Token = "0x40013D2")]
	[field: FieldOffset(Offset = "0x10")]
	public uint AbilityCooldownMs
	{
		[Token(Token = "0x6001E1E")]
		[Address(RVA = "0x1BBAF10", Offset = "0x1BB6F10", Length = "0x8")]
		get;
		[Token(Token = "0x6001E1F")]
		[Address(RVA = "0x1BBAF18", Offset = "0x1BB6F18", Length = "0x8")]
		set;
	}
}
