using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200009C")]
public struct SetDisplayPreferenceOptions
{
	[Token(Token = "0x17000084")]
	[field: Token(Token = "0x40002FB")]
	[field: FieldOffset(Offset = "0x0")]
	public NotificationLocation NotificationLocation
	{
		[Token(Token = "0x60004FF")]
		[Address(RVA = "0x1B4D944", Offset = "0x1B49944", Length = "0x8")]
		get;
		[Token(Token = "0x6000500")]
		[Address(RVA = "0x1B4D94C", Offset = "0x1B4994C", Length = "0x8")]
		set;
	}
}
