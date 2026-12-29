using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200087F")]
public struct OnIncomingPacketQueueFullInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40017C8")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x170008D3")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6002339")]
		[Address(RVA = "0x1BD0960", Offset = "0x1BCC960", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600233A")]
		[Address(RVA = "0x1BD0968", Offset = "0x1BCC968", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008D4")]
	[field: Token(Token = "0x40017C9")]
	[field: FieldOffset(Offset = "0x8")]
	public ulong PacketQueueMaxSizeBytes
	{
		[Token(Token = "0x600233B")]
		[Address(RVA = "0x1BD0970", Offset = "0x1BCC970", Length = "0x8")]
		get;
		[Token(Token = "0x600233C")]
		[Address(RVA = "0x1BD0978", Offset = "0x1BCC978", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008D5")]
	[field: Token(Token = "0x40017CA")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong PacketQueueCurrentSizeBytes
	{
		[Token(Token = "0x600233D")]
		[Address(RVA = "0x1BD0980", Offset = "0x1BCC980", Length = "0x8")]
		get;
		[Token(Token = "0x600233E")]
		[Address(RVA = "0x1BD0988", Offset = "0x1BCC988", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008D6")]
	[field: Token(Token = "0x40017CB")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId OverflowPacketLocalUserId
	{
		[Token(Token = "0x600233F")]
		[Address(RVA = "0x1BD0990", Offset = "0x1BCC990", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002340")]
		[Address(RVA = "0x1BD0998", Offset = "0x1BCC998", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008D7")]
	[field: Token(Token = "0x40017CC")]
	[field: FieldOffset(Offset = "0x20")]
	public byte OverflowPacketChannel
	{
		[Token(Token = "0x6002341")]
		[Address(RVA = "0x1BD09A0", Offset = "0x1BCC9A0", Length = "0x8")]
		get;
		[Token(Token = "0x6002342")]
		[Address(RVA = "0x1BD09A8", Offset = "0x1BCC9A8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008D8")]
	[field: Token(Token = "0x40017CD")]
	[field: FieldOffset(Offset = "0x24")]
	public uint OverflowPacketSizeBytes
	{
		[Token(Token = "0x6002343")]
		[Address(RVA = "0x1BD09B0", Offset = "0x1BCC9B0", Length = "0x8")]
		get;
		[Token(Token = "0x6002344")]
		[Address(RVA = "0x1BD09B8", Offset = "0x1BCC9B8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6002345")]
	[Address(RVA = "0x1BD09C0", Offset = "0x1BCC9C0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6002346")]
	[Address(RVA = "0x1BD09C8", Offset = "0x1BCC9C8", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
