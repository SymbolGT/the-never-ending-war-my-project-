using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000480")]
internal struct LocalRTCOptionsInternal : ISettable<LocalRTCOptions>, IDisposable
{
	[Token(Token = "0x4000D0D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000D0E")]
	[FieldOffset(Offset = "0x4")]
	private uint m_Flags;

	[Token(Token = "0x4000D0F")]
	[FieldOffset(Offset = "0x8")]
	private int m_UseManualAudioInput;

	[Token(Token = "0x4000D10")]
	[FieldOffset(Offset = "0xC")]
	private int m_UseManualAudioOutput;

	[Token(Token = "0x4000D11")]
	[FieldOffset(Offset = "0x10")]
	private int m_LocalAudioDeviceInputStartsMuted;

	[Token(Token = "0x4000D12")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Reserved;

	[Token(Token = "0x60013D4")]
	[Address(RVA = "0x1B8EB30", Offset = "0x1B8AB30", Length = "0xB4")]
	public void Set(ref LocalRTCOptions other)
	{
	}

	[Token(Token = "0x60013D5")]
	[Address(RVA = "0x1B8EBE4", Offset = "0x1B8ABE4", Length = "0x58")]
	public void Dispose()
	{
	}
}
