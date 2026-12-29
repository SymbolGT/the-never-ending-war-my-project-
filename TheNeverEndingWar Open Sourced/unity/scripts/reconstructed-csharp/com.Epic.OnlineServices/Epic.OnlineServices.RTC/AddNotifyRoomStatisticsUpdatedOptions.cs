using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002C8")]
public struct AddNotifyRoomStatisticsUpdatedOptions
{
	[Token(Token = "0x170002B2")]
	[field: Token(Token = "0x4000834")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000D28")]
		[Address(RVA = "0x1B71748", Offset = "0x1B6D748", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D29")]
		[Address(RVA = "0x1B71750", Offset = "0x1B6D750", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002B3")]
	[field: Token(Token = "0x4000835")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000D2A")]
		[Address(RVA = "0x1B71758", Offset = "0x1B6D758", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D2B")]
		[Address(RVA = "0x1B71760", Offset = "0x1B6D760", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
