using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000015")]
internal interface ICallbackInfoInternal
{
	[Token(Token = "0x17000009")]
	IntPtr ClientDataPointer
	{
		[Token(Token = "0x60000A6")]
		get;
	}
}
