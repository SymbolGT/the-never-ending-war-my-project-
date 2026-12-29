using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200028B")]
internal struct SetInputDeviceSettingsOptionsInternal : ISettable<SetInputDeviceSettingsOptions>, IDisposable
{
	[Token(Token = "0x4000778")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000779")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400077A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RealDeviceId;

	[Token(Token = "0x400077B")]
	[FieldOffset(Offset = "0x18")]
	private int m_PlatformAEC;

	[Token(Token = "0x6000C24")]
	[Address(RVA = "0x1B6E514", Offset = "0x1B6A514", Length = "0x9C")]
	public void Set(ref SetInputDeviceSettingsOptions other)
	{
	}

	[Token(Token = "0x6000C25")]
	[Address(RVA = "0x1B6E5B0", Offset = "0x1B6A5B0", Length = "0x64")]
	public void Dispose()
	{
	}
}
