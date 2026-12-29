using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x2000201")]
public struct UpdateReceivingOptions
{
	[Token(Token = "0x170001DA")]
	[field: Token(Token = "0x4000658")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A29")]
		[Address(RVA = "0x1B64E78", Offset = "0x1B60E78", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A2A")]
		[Address(RVA = "0x1B64E80", Offset = "0x1B60E80", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001DB")]
	[field: Token(Token = "0x4000659")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000A2B")]
		[Address(RVA = "0x1B64E88", Offset = "0x1B60E88", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A2C")]
		[Address(RVA = "0x1B64E90", Offset = "0x1B60E90", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001DC")]
	[field: Token(Token = "0x400065A")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId ParticipantId
	{
		[Token(Token = "0x6000A2D")]
		[Address(RVA = "0x1B64E98", Offset = "0x1B60E98", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A2E")]
		[Address(RVA = "0x1B64EA0", Offset = "0x1B60EA0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001DD")]
	[field: Token(Token = "0x400065B")]
	[field: FieldOffset(Offset = "0x18")]
	public bool DataEnabled
	{
		[Token(Token = "0x6000A2F")]
		[Address(RVA = "0x1B64EA8", Offset = "0x1B60EA8", Length = "0x8")]
		get;
		[Token(Token = "0x6000A30")]
		[Address(RVA = "0x1B64EB0", Offset = "0x1B60EB0", Length = "0x8")]
		set;
	}
}
