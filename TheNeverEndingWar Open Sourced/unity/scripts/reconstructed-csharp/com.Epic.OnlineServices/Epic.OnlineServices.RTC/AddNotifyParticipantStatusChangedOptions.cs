using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002C4")]
public struct AddNotifyParticipantStatusChangedOptions
{
	[Token(Token = "0x170002AF")]
	[field: Token(Token = "0x400082C")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000D1E")]
		[Address(RVA = "0x1B71554", Offset = "0x1B6D554", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D1F")]
		[Address(RVA = "0x1B7155C", Offset = "0x1B6D55C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002B0")]
	[field: Token(Token = "0x400082D")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000D20")]
		[Address(RVA = "0x1B71564", Offset = "0x1B6D564", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D21")]
		[Address(RVA = "0x1B7156C", Offset = "0x1B6D56C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
