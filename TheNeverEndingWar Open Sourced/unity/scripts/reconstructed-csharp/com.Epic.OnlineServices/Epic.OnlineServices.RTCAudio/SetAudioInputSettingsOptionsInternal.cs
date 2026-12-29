using System;
using System.Runtime.CompilerServices;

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
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SetAudioInputSettingsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.DeviceId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SetAudioInputSettingsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		ref int to = ref System.Runtime.CompilerServices.Unsafe.As<SetAudioInputSettingsOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 28));
		m_Volume = other.Volume__BackingField;
		Helper.Set(other.PlatformAEC__BackingField, ref to);
	}

	[Token(Token = "0x6000C15")]
	[Address(RVA = "0x1B6E354", Offset = "0x1B6A354", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SetAudioInputSettingsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SetAudioInputSettingsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
