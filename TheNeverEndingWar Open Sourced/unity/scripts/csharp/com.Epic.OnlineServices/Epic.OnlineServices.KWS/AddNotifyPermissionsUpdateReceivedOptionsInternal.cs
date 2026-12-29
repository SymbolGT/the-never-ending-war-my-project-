using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000517")]
internal struct AddNotifyPermissionsUpdateReceivedOptionsInternal : ISettable<AddNotifyPermissionsUpdateReceivedOptions>, IDisposable
{
	[Token(Token = "0x4000DF9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60015E1")]
	[Address(RVA = "0x1B97EAC", Offset = "0x1B93EAC", Length = "0xC")]
	public void Set(ref AddNotifyPermissionsUpdateReceivedOptions other)
	{
	}

	[Token(Token = "0x60015E2")]
	[Address(RVA = "0x1B97EB8", Offset = "0x1B93EB8", Length = "0x4")]
	public void Dispose()
	{
	}
}
