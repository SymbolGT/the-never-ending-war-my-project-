using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200029D")]
internal struct UpdateReceivingVolumeOptionsInternal : ISettable<UpdateReceivingVolumeOptions>, IDisposable
{
	[Token(Token = "0x40007BE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40007BF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40007C0")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40007C1")]
	[FieldOffset(Offset = "0x18")]
	private float m_Volume;

	[Token(Token = "0x6000C7C")]
	[Address(RVA = "0x1B6F0CC", Offset = "0x1B6B0CC", Length = "0x98")]
	public void Set(ref UpdateReceivingVolumeOptions other)
	{
	}

	[Token(Token = "0x6000C7D")]
	[Address(RVA = "0x1B6F164", Offset = "0x1B6B164", Length = "0x64")]
	public void Dispose()
	{
	}
}
