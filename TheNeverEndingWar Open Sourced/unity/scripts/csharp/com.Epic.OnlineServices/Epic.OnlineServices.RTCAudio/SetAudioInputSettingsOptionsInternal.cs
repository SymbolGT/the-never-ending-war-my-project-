using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000287")]
internal struct SetAudioInputSettingsOptionsInternal : ISettable<SetAudioInputSettingsOptions>, IDisposable
{
	[Token(Token = "0x4000769")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400076A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400076B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DeviceId;

	[Token(Token = "0x400076C")]
	[FieldOffset(Offset = "0x18")]
	private float m_Volume;

	[Token(Token = "0x400076D")]
	[FieldOffset(Offset = "0x1C")]
	private int m_PlatformAEC;

	[Token(Token = "0x6000C14")]
	[Address(RVA = "0x1B6E2B0", Offset = "0x1B6A2B0", Length = "0xA4")]
	public void Set(ref SetAudioInputSettingsOptions other)
	{
	}

	[Token(Token = "0x6000C15")]
	[Address(RVA = "0x1B6E354", Offset = "0x1B6A354", Length = "0x64")]
	public void Dispose()
	{
	}
}
