using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002C6")]
public struct AddNotifyRoomBeforeJoinOptions
{
	[Token(Token = "0x170002B1")]
	[field: Token(Token = "0x4000831")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000D24")]
		[Address(RVA = "0x1B71664", Offset = "0x1B6D664", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D25")]
		[Address(RVA = "0x1B7166C", Offset = "0x1B6D66C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
