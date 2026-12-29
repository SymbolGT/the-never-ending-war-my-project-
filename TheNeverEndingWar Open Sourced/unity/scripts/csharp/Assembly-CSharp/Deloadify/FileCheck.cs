using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace Deloadify;

[Serializable]
[Token(Token = "0x2000252")]
public class FileCheck
{
	[Token(Token = "0x4001815")]
	[FieldOffset(Offset = "0x10")]
	public string name;

	[Token(Token = "0x4001816")]
	[FieldOffset(Offset = "0x18")]
	public long size;

	[Token(Token = "0x4001817")]
	[FieldOffset(Offset = "0x20")]
	public List<string> hashes;

	[Token(Token = "0x6001302")]
	[Address(RVA = "0x1A735F8", Offset = "0x1A6F5F8", Length = "0x88")]
	public FileCheck()
	{
	}
}
