using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000012")]
internal class CachedArrayAllocationException : AllocationException
{
	[Token(Token = "0x60000A2")]
	[Address(RVA = "0x1B30138", Offset = "0x1B2C138", Length = "0xE0")]
	public CachedArrayAllocationException(IntPtr pointer, int foundLength, int expectedLength)
		: base(null)
	{
	}
}
