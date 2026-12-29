using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000298")]
public struct UpdateReceivingOptions
{
	[Token(Token = "0x1700026F")]
	[field: Token(Token = "0x40007A8")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C5E")]
		[Address(RVA = "0x1B6EDC0", Offset = "0x1B6ADC0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C5F")]
		[Address(RVA = "0x1B6EDC8", Offset = "0x1B6ADC8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000270")]
	[field: Token(Token = "0x40007A9")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000C60")]
		[Address(RVA = "0x1B6EDD0", Offset = "0x1B6ADD0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C61")]
		[Address(RVA = "0x1B6EDD8", Offset = "0x1B6ADD8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000271")]
	[field: Token(Token = "0x40007AA")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId ParticipantId
	{
		[Token(Token = "0x6000C62")]
		[Address(RVA = "0x1B6EDE0", Offset = "0x1B6ADE0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C63")]
		[Address(RVA = "0x1B6EDE8", Offset = "0x1B6ADE8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000272")]
	[field: Token(Token = "0x40007AB")]
	[field: FieldOffset(Offset = "0x18")]
	public bool AudioEnabled
	{
		[Token(Token = "0x6000C64")]
		[Address(RVA = "0x1B6EDF0", Offset = "0x1B6ADF0", Length = "0x8")]
		get;
		[Token(Token = "0x6000C65")]
		[Address(RVA = "0x1B6EDF8", Offset = "0x1B6ADF8", Length = "0x8")]
		set;
	}
}
