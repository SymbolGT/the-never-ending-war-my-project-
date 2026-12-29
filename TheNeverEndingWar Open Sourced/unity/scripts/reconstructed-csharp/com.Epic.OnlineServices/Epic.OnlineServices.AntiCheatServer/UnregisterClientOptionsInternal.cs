using System;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x2000711")]
internal struct UnregisterClientOptionsInternal : ISettable<UnregisterClientOptions>, IDisposable
{
	[Token(Token = "0x40012E5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40012E6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientHandle;

	[Token(Token = "0x6001D90")]
	[Address(RVA = "0x1BB9180", Offset = "0x1BB5180", Length = "0x14")]
	public void Set(ref UnregisterClientOptions other)
	{
		m_ApiVersion = 1;
		m_ClientHandle = other.ClientHandle__BackingField;
	}

	[Token(Token = "0x6001D91")]
	[Address(RVA = "0x1BBA088", Offset = "0x1BB6088", Length = "0x4")]
	public void Dispose()
	{
	}
}
