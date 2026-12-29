using System;
using Cpp2ILInjected;

namespace Deloadify;

[Serializable]
[Token(Token = "0x2000230")]
internal class Account
{
	[Token(Token = "0x4001790")]
	[FieldOffset(Offset = "0x10")]
	public string id;

	[Token(Token = "0x4001791")]
	[FieldOffset(Offset = "0x18")]
	public string token;

	[Token(Token = "0x4001792")]
	[FieldOffset(Offset = "0x20")]
	public string ticket;

	[Token(Token = "0x4001793")]
	[FieldOffset(Offset = "0x28")]
	public string entityId;

	[Token(Token = "0x4001794")]
	[FieldOffset(Offset = "0x30")]
	public string entityType;

	[Token(Token = "0x4001795")]
	[FieldOffset(Offset = "0x38")]
	public string entityToken;

	[Token(Token = "0x60012A0")]
	[Address(RVA = "0x1A6C234", Offset = "0x1A68234", Length = "0x8")]
	public Account()
	{
	}
}
