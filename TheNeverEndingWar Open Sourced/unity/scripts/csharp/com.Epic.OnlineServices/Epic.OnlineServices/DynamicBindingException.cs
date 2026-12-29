using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000013")]
internal class DynamicBindingException : Exception
{
	[Token(Token = "0x60000A3")]
	[Address(RVA = "0x1B30218", Offset = "0x1B2C218", Length = "0x88")]
	public DynamicBindingException(string bindingName)
	{
	}
}
