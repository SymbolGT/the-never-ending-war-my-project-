using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000011")]
internal class CachedTypeAllocationException : AllocationException
{
	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x1B30090", Offset = "0x1B2C090", Length = "0xA8")]
	public CachedTypeAllocationException(IntPtr pointer, Type foundType, Type expectedType)
		: base(null)
	{
	}
}
