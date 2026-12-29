using System;
using Cpp2ILInjected;

namespace Deloadify;

[Serializable]
[Token(Token = "0x2000231")]
internal class Session
{
	[Token(Token = "0x4001796")]
	[FieldOffset(Offset = "0x10")]
	public string token;

	[Token(Token = "0x4001797")]
	[FieldOffset(Offset = "0x18")]
	public int beatEvery;

	[Token(Token = "0x4001798")]
	[FieldOffset(Offset = "0x1C")]
	public int newFor;

	[Token(Token = "0x4001799")]
	[FieldOffset(Offset = "0x20")]
	public bool updateSoon;

	[Token(Token = "0x400179A")]
	[FieldOffset(Offset = "0x28")]
	public string vault;

	[Token(Token = "0x400179B")]
	[FieldOffset(Offset = "0x30")]
	public string playerId;

	[Token(Token = "0x400179C")]
	[FieldOffset(Offset = "0x38")]
	public string backend;

	[Token(Token = "0x400179D")]
	[FieldOffset(Offset = "0x40")]
	public Account playfab;

	[Token(Token = "0x400179E")]
	[FieldOffset(Offset = "0x48")]
	public Account epic;

	[Token(Token = "0x400179F")]
	[FieldOffset(Offset = "0x50")]
	public Account nakama;

	[Token(Token = "0x60012A1")]
	[Address(RVA = "0x1A6C23C", Offset = "0x1A6823C", Length = "0x8")]
	public Session()
	{
	}
}
