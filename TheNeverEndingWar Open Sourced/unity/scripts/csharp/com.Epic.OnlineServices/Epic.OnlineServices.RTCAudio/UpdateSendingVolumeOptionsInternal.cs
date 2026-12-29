using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x20002A5")]
internal struct UpdateSendingVolumeOptionsInternal : ISettable<UpdateSendingVolumeOptions>, IDisposable
{
	[Token(Token = "0x40007E0")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40007E1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40007E2")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40007E3")]
	[FieldOffset(Offset = "0x18")]
	private float m_Volume;

	[Token(Token = "0x6000CA8")]
	[Address(RVA = "0x1B6F624", Offset = "0x1B6B624", Length = "0x98")]
	public void Set(ref UpdateSendingVolumeOptions other)
	{
	}

	[Token(Token = "0x6000CA9")]
	[Address(RVA = "0x1B6F6BC", Offset = "0x1B6B6BC", Length = "0x64")]
	public void Dispose()
	{
	}
}
