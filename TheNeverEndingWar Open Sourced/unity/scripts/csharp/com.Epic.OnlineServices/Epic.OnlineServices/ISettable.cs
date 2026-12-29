using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000018")]
internal interface ISettable<T> : IDisposable where T : struct
{
	[Token(Token = "0x60000A9")]
	void Set(ref T other);
}
