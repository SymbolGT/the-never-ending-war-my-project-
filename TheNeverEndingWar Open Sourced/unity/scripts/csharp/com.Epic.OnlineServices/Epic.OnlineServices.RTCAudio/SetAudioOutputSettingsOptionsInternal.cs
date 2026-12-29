using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000289")]
internal struct SetAudioOutputSettingsOptionsInternal : ISettable<SetAudioOutputSettingsOptions>, IDisposable
{
	[Token(Token = "0x4000771")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000772")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000773")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DeviceId;

	[Token(Token = "0x4000774")]
	[FieldOffset(Offset = "0x18")]
	private float m_Volume;

	[Token(Token = "0x6000C1C")]
	[Address(RVA = "0x1B6E3E8", Offset = "0x1B6A3E8", Length = "0x98")]
	public void Set(ref SetAudioOutputSettingsOptions other)
	{
	}

	[Token(Token = "0x6000C1D")]
	[Address(RVA = "0x1B6E480", Offset = "0x1B6A480", Length = "0x64")]
	public void Dispose()
	{
	}
}
