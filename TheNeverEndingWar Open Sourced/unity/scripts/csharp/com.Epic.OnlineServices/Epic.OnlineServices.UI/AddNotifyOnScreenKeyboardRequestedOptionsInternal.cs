using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200005C")]
internal struct AddNotifyOnScreenKeyboardRequestedOptionsInternal : ISettable<AddNotifyOnScreenKeyboardRequestedOptions>, IDisposable
{
	[Token(Token = "0x40001FF")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600042D")]
	[Address(RVA = "0x1B4A814", Offset = "0x1B46814", Length = "0xC")]
	public void Set(ref AddNotifyOnScreenKeyboardRequestedOptions other)
	{
	}

	[Token(Token = "0x600042E")]
	[Address(RVA = "0x1B4A820", Offset = "0x1B46820", Length = "0x4")]
	public void Dispose()
	{
	}
}
