using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000055")]
public struct AcknowledgeEventIdOptions
{
	[Token(Token = "0x1700004B")]
	[field: Token(Token = "0x40001F8")]
	[field: FieldOffset(Offset = "0x0")]
	public ulong UiEventId
	{
		[Token(Token = "0x6000423")]
		[Address(RVA = "0x1B4A7B4", Offset = "0x1B467B4", Length = "0x8")]
		get;
		[Token(Token = "0x6000424")]
		[Address(RVA = "0x1B4A7BC", Offset = "0x1B467BC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700004C")]
	[field: Token(Token = "0x40001F9")]
	[field: FieldOffset(Offset = "0x8")]
	public Result Result
	{
		[Token(Token = "0x6000425")]
		[Address(RVA = "0x1B4A7C4", Offset = "0x1B467C4", Length = "0x8")]
		get;
		[Token(Token = "0x6000426")]
		[Address(RVA = "0x1B4A7CC", Offset = "0x1B467CC", Length = "0x8")]
		set;
	}
}
