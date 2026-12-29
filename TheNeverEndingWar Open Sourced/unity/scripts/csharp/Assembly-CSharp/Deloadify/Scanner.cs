using System.Collections.Generic;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Deloadify;

[Token(Token = "0x200028E")]
public static class Scanner
{
	[PreserveSig]
	[Token(Token = "0x60013CD")]
	[Address(RVA = "0x1A81458", Offset = "0x1A7D458", Length = "0x78")]
	private static extern int dl_scan(string _1, string _2, int _3, byte[] _4, int _5);

	[PreserveSig]
	[Token(Token = "0x60013CE")]
	[Address(RVA = "0x1A814D0", Offset = "0x1A7D4D0", Length = "0x10")]
	private static extern int dl_peek(byte[] _1, int _2);

	[Token(Token = "0x60013CF")]
	[Address(RVA = "0x1A76914", Offset = "0x1A72914", Length = "0x288")]
	public static Report Scan(string _1, string _2, bool _3)
	{
		return null;
	}

	[Token(Token = "0x60013D0")]
	[Address(RVA = "0x1A7683C", Offset = "0x1A7283C", Length = "0x64")]
	public static List<string> Peek()
	{
		return null;
	}

	[Token(Token = "0x60013D1")]
	[Address(RVA = "0x1A814E0", Offset = "0x1A7D4E0", Length = "0x1F4")]
	private static List<string> Read(byte[] _1)
	{
		return null;
	}

	[Token(Token = "0x60013D2")]
	[Address(RVA = "0x1A816D4", Offset = "0x1A7D6D4", Length = "0xE8")]
	private static void Put(List<string> _1, string _2)
	{
	}

	[Token(Token = "0x60013D3")]
	[Address(RVA = "0x1A77638", Offset = "0x1A73638", Length = "0x2F0")]
	internal static void Add(Report _1, string _2)
	{
	}
}
