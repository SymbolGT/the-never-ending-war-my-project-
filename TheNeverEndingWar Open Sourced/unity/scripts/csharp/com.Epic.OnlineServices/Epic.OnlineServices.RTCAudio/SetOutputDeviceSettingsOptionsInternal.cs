using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200028D")]
internal struct SetOutputDeviceSettingsOptionsInternal : ISettable<SetOutputDeviceSettingsOptions>, IDisposable
{
	[Token(Token = "0x400077E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400077F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000780")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RealDeviceId;

	[Token(Token = "0x6000C2A")]
	[Address(RVA = "0x1B6E634", Offset = "0x1B6A634", Length = "0x8C")]
	public void Set(ref SetOutputDeviceSettingsOptions other)
	{
	}

	[Token(Token = "0x6000C2B")]
	[Address(RVA = "0x1B6E6C0", Offset = "0x1B6A6C0", Length = "0x64")]
	public void Dispose()
	{
	}
}
