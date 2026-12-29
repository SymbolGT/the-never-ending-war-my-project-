
namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000896")]
internal struct PacketQueueInfoInternal : IGettable<PacketQueueInfo>
{
	[Token(Token = "0x4001802")]
	[FieldOffset(Offset = "0x0")]
	private ulong m_IncomingPacketQueueMaxSizeBytes;

	[Token(Token = "0x4001803")]
	[FieldOffset(Offset = "0x8")]
	private ulong m_IncomingPacketQueueCurrentSizeBytes;

	[Token(Token = "0x4001804")]
	[FieldOffset(Offset = "0x10")]
	private ulong m_IncomingPacketQueueCurrentPacketCount;

	[Token(Token = "0x4001805")]
	[FieldOffset(Offset = "0x18")]
	private ulong m_OutgoingPacketQueueMaxSizeBytes;

	[Token(Token = "0x4001806")]
	[FieldOffset(Offset = "0x20")]
	private ulong m_OutgoingPacketQueueCurrentSizeBytes;

	[Token(Token = "0x4001807")]
	[FieldOffset(Offset = "0x28")]
	private ulong m_OutgoingPacketQueueCurrentPacketCount;

	[Token(Token = "0x60023B1")]
	[Address(RVA = "0x1BD2114", Offset = "0x1BCE114", Length = "0x40")]
	public void Get(out PacketQueueInfo other)
	{
		other.IncomingPacketQueueCurrentPacketCount__BackingField = 0uL;
		other.OutgoingPacketQueueCurrentSizeBytes__BackingField = 0uL;
		other.IncomingPacketQueueMaxSizeBytes__BackingField = 0uL;
		other.IncomingPacketQueueMaxSizeBytes__BackingField = m_IncomingPacketQueueMaxSizeBytes;
		other.IncomingPacketQueueCurrentSizeBytes__BackingField = m_IncomingPacketQueueCurrentSizeBytes;
		other.IncomingPacketQueueCurrentPacketCount__BackingField = m_IncomingPacketQueueCurrentPacketCount;
		other.OutgoingPacketQueueMaxSizeBytes__BackingField = m_OutgoingPacketQueueMaxSizeBytes;
		other.OutgoingPacketQueueCurrentSizeBytes__BackingField = m_OutgoingPacketQueueCurrentSizeBytes;
		other.OutgoingPacketQueueCurrentPacketCount__BackingField = m_OutgoingPacketQueueCurrentPacketCount;
	}
}
