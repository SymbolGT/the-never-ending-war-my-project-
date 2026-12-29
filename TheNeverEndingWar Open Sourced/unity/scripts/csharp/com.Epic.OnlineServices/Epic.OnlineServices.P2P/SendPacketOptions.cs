using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200089B")]
public struct SendPacketOptions
{
	[Token(Token = "0x170008FA")]
	[field: Token(Token = "0x4001811")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60023B4")]
		[Address(RVA = "0x1BD2158", Offset = "0x1BCE158", Length = "0x8")]
		get;
		[Token(Token = "0x60023B5")]
		[Address(RVA = "0x1BD2160", Offset = "0x1BCE160", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008FB")]
	[field: Token(Token = "0x4001812")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId RemoteUserId
	{
		[Token(Token = "0x60023B6")]
		[Address(RVA = "0x1BD2168", Offset = "0x1BCE168", Length = "0x8")]
		get;
		[Token(Token = "0x60023B7")]
		[Address(RVA = "0x1BD2170", Offset = "0x1BCE170", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008FC")]
	[field: Token(Token = "0x4001813")]
	[field: FieldOffset(Offset = "0x10")]
	public SocketId? SocketId
	{
		[Token(Token = "0x60023B8")]
		[Address(RVA = "0x1BD2178", Offset = "0x1BCE178", Length = "0x14")]
		get;
		[Token(Token = "0x60023B9")]
		[Address(RVA = "0x1BD218C", Offset = "0x1BCE18C", Length = "0x24")]
		set;
	}

	[Token(Token = "0x170008FD")]
	[field: Token(Token = "0x4001814")]
	[field: FieldOffset(Offset = "0x38")]
	public byte Channel
	{
		[Token(Token = "0x60023BA")]
		[Address(RVA = "0x1BD21B0", Offset = "0x1BCE1B0", Length = "0x8")]
		get;
		[Token(Token = "0x60023BB")]
		[Address(RVA = "0x1BD21B8", Offset = "0x1BCE1B8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008FE")]
	[field: Token(Token = "0x4001815")]
	[field: FieldOffset(Offset = "0x40")]
	public ArraySegment<byte> Data
	{
		[Token(Token = "0x60023BC")]
		[Address(RVA = "0x1BD21C0", Offset = "0x1BCE1C0", Length = "0xC")]
		get;
		[Token(Token = "0x60023BD")]
		[Address(RVA = "0x1BD21CC", Offset = "0x1BCE1CC", Length = "0xC")]
		set;
	}

	[Token(Token = "0x170008FF")]
	[field: Token(Token = "0x4001816")]
	[field: FieldOffset(Offset = "0x50")]
	public bool AllowDelayedDelivery
	{
		[Token(Token = "0x60023BE")]
		[Address(RVA = "0x1BD21D8", Offset = "0x1BCE1D8", Length = "0x8")]
		get;
		[Token(Token = "0x60023BF")]
		[Address(RVA = "0x1BD21E0", Offset = "0x1BCE1E0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000900")]
	[field: Token(Token = "0x4001817")]
	[field: FieldOffset(Offset = "0x54")]
	public PacketReliability Reliability
	{
		[Token(Token = "0x60023C0")]
		[Address(RVA = "0x1BD21E8", Offset = "0x1BCE1E8", Length = "0x8")]
		get;
		[Token(Token = "0x60023C1")]
		[Address(RVA = "0x1BD21F0", Offset = "0x1BCE1F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000901")]
	[field: Token(Token = "0x4001818")]
	[field: FieldOffset(Offset = "0x58")]
	public bool DisableAutoAcceptConnection
	{
		[Token(Token = "0x60023C2")]
		[Address(RVA = "0x1BD21F8", Offset = "0x1BCE1F8", Length = "0x8")]
		get;
		[Token(Token = "0x60023C3")]
		[Address(RVA = "0x1BD2200", Offset = "0x1BCE200", Length = "0x8")]
		set;
	}
}
