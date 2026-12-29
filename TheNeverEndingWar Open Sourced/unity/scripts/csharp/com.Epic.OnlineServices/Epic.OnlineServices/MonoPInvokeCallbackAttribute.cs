using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[AttributeUsage(AttributeTargets.Method)]
[Token(Token = "0x2000019")]
internal sealed class MonoPInvokeCallbackAttribute : Attribute
{
	[Token(Token = "0x60000AA")]
	[Address(RVA = "0x1B302A0", Offset = "0x1B2C2A0", Length = "0x8")]
	public MonoPInvokeCallbackAttribute(Type type)
	{
	}
}
