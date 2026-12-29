using System;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000797")]
internal struct UnregisterPeerOptionsInternal : ISettable<UnregisterPeerOptions>, IDisposable
{
	[Token(Token = "0x40014D0")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40014D1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PeerHandle;

	[Token(Token = "0x6001F6A")]
	[Address(RVA = "0x1BBD798", Offset = "0x1BB9798", Length = "0x14")]
	public void Set(ref UnregisterPeerOptions other)
	{
		m_ApiVersion = 1;
		m_PeerHandle = other.PeerHandle__BackingField;
	}

	[Token(Token = "0x6001F6B")]
	[Address(RVA = "0x1BBF990", Offset = "0x1BBB990", Length = "0x4")]
	public void Dispose()
	{
	}
}
