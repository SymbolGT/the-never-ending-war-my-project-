using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x20002A0")]
public struct UpdateSendingOptions
{
	[Token(Token = "0x17000282")]
	[field: Token(Token = "0x40007CC")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C8C")]
		[Address(RVA = "0x1B6F348", Offset = "0x1B6B348", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C8D")]
		[Address(RVA = "0x1B6F350", Offset = "0x1B6B350", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000283")]
	[field: Token(Token = "0x40007CD")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000C8E")]
		[Address(RVA = "0x1B6F358", Offset = "0x1B6B358", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C8F")]
		[Address(RVA = "0x1B6F360", Offset = "0x1B6B360", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000284")]
	[field: Token(Token = "0x40007CE")]
	[field: FieldOffset(Offset = "0x10")]
	public RTCAudioStatus AudioStatus
	{
		[Token(Token = "0x6000C90")]
		[Address(RVA = "0x1B6F368", Offset = "0x1B6B368", Length = "0x8")]
		get;
		[Token(Token = "0x6000C91")]
		[Address(RVA = "0x1B6F370", Offset = "0x1B6B370", Length = "0x8")]
		set;
	}
}
