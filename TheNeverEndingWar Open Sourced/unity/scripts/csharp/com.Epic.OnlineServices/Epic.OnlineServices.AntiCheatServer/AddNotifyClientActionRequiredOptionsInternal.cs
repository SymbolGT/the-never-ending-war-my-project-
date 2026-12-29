using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x20006F1")]
internal struct AddNotifyClientActionRequiredOptionsInternal : ISettable<AddNotifyClientActionRequiredOptions>, IDisposable
{
	[Token(Token = "0x4001296")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001D0E")]
	[Address(RVA = "0x1BB7014", Offset = "0x1BB3014", Length = "0xC")]
	public void Set(ref AddNotifyClientActionRequiredOptions other)
	{
	}

	[Token(Token = "0x6001D0F")]
	[Address(RVA = "0x1BB7020", Offset = "0x1BB3020", Length = "0x4")]
	public void Dispose()
	{
	}
}
