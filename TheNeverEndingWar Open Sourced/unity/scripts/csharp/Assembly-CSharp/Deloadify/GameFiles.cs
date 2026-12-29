using System.Collections.Generic;
using System.IO;
using Cpp2ILInjected;

namespace Deloadify;

[Token(Token = "0x2000253")]
internal static class GameFiles
{
	[Token(Token = "0x4001818")]
	private const int Chunk = 1048576;

	[Token(Token = "0x17000276")]
	public static string Folder
	{
		[Token(Token = "0x6001303")]
		[Address(RVA = "0x1A73680", Offset = "0x1A6F680", Length = "0xCC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001304")]
	[Address(RVA = "0x1A7374C", Offset = "0x1A6F74C", Length = "0x1A8")]
	public static List<FileCheck> Check(string _1, int[] _2)
	{
		return null;
	}

	[Token(Token = "0x6001305")]
	[Address(RVA = "0x1A738F4", Offset = "0x1A6F8F4", Length = "0x65C")]
	private static FileCheck Read(string _1, int[] _2)
	{
		return null;
	}

	[Token(Token = "0x6001306")]
	[Address(RVA = "0x1A73F50", Offset = "0x1A6FF50", Length = "0x78")]
	private static int Fill(Stream _1, byte[] _2)
	{
		return 0;
	}
}
