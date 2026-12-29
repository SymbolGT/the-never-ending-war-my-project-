using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000010")]
internal class ExternalAllocationException : AllocationException
{
	[Token(Token = "0x60000A0")]
	[Address(RVA = "0x1B2FFF0", Offset = "0x1B2BFF0", Length = "0xA0")]
	public ExternalAllocationException(IntPtr pointer, Type type)
		: base(null)
	{
	}
}
