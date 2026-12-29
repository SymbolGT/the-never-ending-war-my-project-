using System;
using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000024")]
public class HorizonException : Exception
{
	[Token(Token = "0x600009D")]
	[Address(RVA = "0x2F656A4", Offset = "0x2F616A4", Length = "0x44")]
	public HorizonException(string message)
	{
	}
}
