using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000895")]
public struct PacketQueueInfo
{
	[Token(Token = "0x170008F4")]
	[field: Token(Token = "0x40017FC")]
	[field: FieldOffset(Offset = "0x0")]
	public ulong IncomingPacketQueueMaxSizeBytes
	{
		[Token(Token = "0x60023A5")]
		[Address(RVA = "0x1BD20B4", Offset = "0x1BCE0B4", Length = "0x8")]
		get;
		[Token(Token = "0x60023A6")]
		[Address(RVA = "0x1BD20BC", Offset = "0x1BCE0BC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008F5")]
	[field: Token(Token = "0x40017FD")]
	[field: FieldOffset(Offset = "0x8")]
	public ulong IncomingPacketQueueCurrentSizeBytes
	{
		[Token(Token = "0x60023A7")]
		[Address(RVA = "0x1BD20C4", Offset = "0x1BCE0C4", Length = "0x8")]
		get;
		[Token(Token = "0x60023A8")]
		[Address(RVA = "0x1BD20CC", Offset = "0x1BCE0CC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008F6")]
	[field: Token(Token = "0x40017FE")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong IncomingPacketQueueCurrentPacketCount
	{
		[Token(Token = "0x60023A9")]
		[Address(RVA = "0x1BD20D4", Offset = "0x1BCE0D4", Length = "0x8")]
		get;
		[Token(Token = "0x60023AA")]
		[Address(RVA = "0x1BD20DC", Offset = "0x1BCE0DC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008F7")]
	[field: Token(Token = "0x40017FF")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong OutgoingPacketQueueMaxSizeBytes
	{
		[Token(Token = "0x60023AB")]
		[Address(RVA = "0x1BD20E4", Offset = "0x1BCE0E4", Length = "0x8")]
		get;
		[Token(Token = "0x60023AC")]
		[Address(RVA = "0x1BD20EC", Offset = "0x1BCE0EC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008F8")]
	[field: Token(Token = "0x4001800")]
	[field: FieldOffset(Offset = "0x20")]
	public ulong OutgoingPacketQueueCurrentSizeBytes
	{
		[Token(Token = "0x60023AD")]
		[Address(RVA = "0x1BD20F4", Offset = "0x1BCE0F4", Length = "0x8")]
		get;
		[Token(Token = "0x60023AE")]
		[Address(RVA = "0x1BD20FC", Offset = "0x1BCE0FC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008F9")]
	[field: Token(Token = "0x4001801")]
	[field: FieldOffset(Offset = "0x28")]
	public ulong OutgoingPacketQueueCurrentPacketCount
	{
		[Token(Token = "0x60023AF")]
		[Address(RVA = "0x1BD2104", Offset = "0x1BCE104", Length = "0x8")]
		get;
		[Token(Token = "0x60023B0")]
		[Address(RVA = "0x1BD210C", Offset = "0x1BCE10C", Length = "0x8")]
		set;
	}
}
