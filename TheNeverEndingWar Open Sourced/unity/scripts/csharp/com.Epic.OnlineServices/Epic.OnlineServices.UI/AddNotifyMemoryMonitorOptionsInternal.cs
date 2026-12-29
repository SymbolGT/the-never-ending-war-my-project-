using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200005A")]
internal struct AddNotifyMemoryMonitorOptionsInternal : ISettable<AddNotifyMemoryMonitorOptions>, IDisposable
{
	[Token(Token = "0x40001FE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600042B")]
	[Address(RVA = "0x1B4A804", Offset = "0x1B46804", Length = "0xC")]
	public void Set(ref AddNotifyMemoryMonitorOptions other)
	{
	}

	[Token(Token = "0x600042C")]
	[Address(RVA = "0x1B4A810", Offset = "0x1B46810", Length = "0x4")]
	public void Dispose()
	{
	}
}
