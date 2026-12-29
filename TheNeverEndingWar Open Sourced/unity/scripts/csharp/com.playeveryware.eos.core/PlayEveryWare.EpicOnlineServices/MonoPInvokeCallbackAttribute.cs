using System;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Method)]
[Token(Token = "0x2000075")]
internal sealed class MonoPInvokeCallbackAttribute : Attribute
{
	[Token(Token = "0x6000232")]
	[Address(RVA = "0x1BE7844", Offset = "0x1BE3844", Length = "0x8")]
	public MonoPInvokeCallbackAttribute(Type type)
	{
	}
}
