using System;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200074A")]
internal struct SetClientDetailsOptionsInternal : ISettable<SetClientDetailsOptions>, IDisposable
{
	[Token(Token = "0x4001417")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001418")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientHandle;

	[Token(Token = "0x4001419")]
	[FieldOffset(Offset = "0x10")]
	private AntiCheatCommonClientFlags m_ClientFlags;

	[Token(Token = "0x400141A")]
	[FieldOffset(Offset = "0x14")]
	private AntiCheatCommonClientInput m_ClientInputMethod;

	[Token(Token = "0x6001E76")]
	[Address(RVA = "0x1BB8D0C", Offset = "0x1BB4D0C", Length = "0x24")]
	public void Set(ref SetClientDetailsOptions other)
	{
		m_ApiVersion = 1;
		m_ClientHandle = other.ClientHandle__BackingField;
		m_ClientFlags = other.ClientFlags__BackingField;
		m_ClientInputMethod = other.ClientInputMethod__BackingField;
	}

	[Token(Token = "0x6001E77")]
	[Address(RVA = "0x1BBB714", Offset = "0x1BB7714", Length = "0x4")]
	public void Dispose()
	{
	}
}
