using System;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200089D")]
internal struct SetPacketQueueSizeOptionsInternal : ISettable<SetPacketQueueSizeOptions>, IDisposable
{
	[Token(Token = "0x400181B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400181C")]
	[FieldOffset(Offset = "0x8")]
	private ulong m_IncomingPacketQueueMaxSizeBytes;

	[Token(Token = "0x400181D")]
	[FieldOffset(Offset = "0x10")]
	private ulong m_OutgoingPacketQueueMaxSizeBytes;

	[Token(Token = "0x60023C8")]
	[Address(RVA = "0x1BCEF3C", Offset = "0x1BCAF3C", Length = "0x1C")]
	public void Set(ref SetPacketQueueSizeOptions other)
	{
		m_ApiVersion = 1;
		m_IncomingPacketQueueMaxSizeBytes = other.IncomingPacketQueueMaxSizeBytes__BackingField;
		m_OutgoingPacketQueueMaxSizeBytes = other.OutgoingPacketQueueMaxSizeBytes__BackingField;
	}

	[Token(Token = "0x60023C9")]
	[Address(RVA = "0x1BD2228", Offset = "0x1BCE228", Length = "0x4")]
	public void Dispose()
	{
	}
}
