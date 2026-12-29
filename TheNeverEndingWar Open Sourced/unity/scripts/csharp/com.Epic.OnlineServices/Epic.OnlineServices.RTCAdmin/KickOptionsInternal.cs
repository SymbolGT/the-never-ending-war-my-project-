using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002AD")]
internal struct KickOptionsInternal : ISettable<KickOptions>, IDisposable
{
	[Token(Token = "0x40007F4")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40007F5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40007F6")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6000CC2")]
	[Address(RVA = "0x1B6F960", Offset = "0x1B6B960", Length = "0x8C")]
	public void Set(ref KickOptions other)
	{
	}

	[Token(Token = "0x6000CC3")]
	[Address(RVA = "0x1B6F9EC", Offset = "0x1B6B9EC", Length = "0x64")]
	public void Dispose()
	{
	}
}
