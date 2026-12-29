using System;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000785")]
internal struct PollStatusOptionsInternal : ISettable<PollStatusOptions>, IDisposable
{
	[Token(Token = "0x4001492")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001493")]
	[FieldOffset(Offset = "0x4")]
	private uint m_OutMessageLength;

	[Token(Token = "0x6001F23")]
	[Address(RVA = "0x1BBCB9C", Offset = "0x1BB8B9C", Length = "0x14")]
	public void Set(ref PollStatusOptions other)
	{
		m_ApiVersion = 1;
		m_OutMessageLength = other.OutMessageLength__BackingField;
	}

	[Token(Token = "0x6001F24")]
	[Address(RVA = "0x1BBF220", Offset = "0x1BBB220", Length = "0x4")]
	public void Dispose()
	{
	}
}
