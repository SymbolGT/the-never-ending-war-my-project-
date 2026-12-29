using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200089C")]
public struct SetPacketQueueSizeOptions
{
	[Token(Token = "0x17000902")]
	[field: Token(Token = "0x4001819")]
	[field: FieldOffset(Offset = "0x0")]
	public ulong IncomingPacketQueueMaxSizeBytes
	{
		[Token(Token = "0x60023C4")]
		[Address(RVA = "0x1BD2208", Offset = "0x1BCE208", Length = "0x8")]
		get;
		[Token(Token = "0x60023C5")]
		[Address(RVA = "0x1BD2210", Offset = "0x1BCE210", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000903")]
	[field: Token(Token = "0x400181A")]
	[field: FieldOffset(Offset = "0x8")]
	public ulong OutgoingPacketQueueMaxSizeBytes
	{
		[Token(Token = "0x60023C6")]
		[Address(RVA = "0x1BD2218", Offset = "0x1BCE218", Length = "0x8")]
		get;
		[Token(Token = "0x60023C7")]
		[Address(RVA = "0x1BD2220", Offset = "0x1BCE220", Length = "0x8")]
		set;
	}
}
