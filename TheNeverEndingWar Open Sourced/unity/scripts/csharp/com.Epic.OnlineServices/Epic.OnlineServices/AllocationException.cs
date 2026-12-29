using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x200000F")]
internal class AllocationException : Exception
{
	[Token(Token = "0x600009F")]
	[Address(RVA = "0x1B2FFAC", Offset = "0x1B2BFAC", Length = "0x44")]
	public AllocationException(string message)
	{
	}
}
