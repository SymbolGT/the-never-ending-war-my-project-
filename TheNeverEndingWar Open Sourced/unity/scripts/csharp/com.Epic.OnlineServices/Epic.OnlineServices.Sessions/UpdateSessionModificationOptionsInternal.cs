using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001C5")]
internal struct UpdateSessionModificationOptionsInternal : ISettable<UpdateSessionModificationOptions>, IDisposable
{
	[Token(Token = "0x40005BE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40005BF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x6000940")]
	[Address(RVA = "0x1B60628", Offset = "0x1B5C628", Length = "0x7C")]
	public void Set(ref UpdateSessionModificationOptions other)
	{
	}

	[Token(Token = "0x6000941")]
	[Address(RVA = "0x1B60C5C", Offset = "0x1B5CC5C", Length = "0x58")]
	public void Dispose()
	{
	}
}
