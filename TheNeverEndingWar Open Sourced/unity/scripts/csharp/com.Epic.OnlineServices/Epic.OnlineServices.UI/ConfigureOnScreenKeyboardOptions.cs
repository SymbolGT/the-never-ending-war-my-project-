using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200005D")]
public struct ConfigureOnScreenKeyboardOptions
{
	[Token(Token = "0x1700004D")]
	[field: Token(Token = "0x4000200")]
	[field: FieldOffset(Offset = "0x0")]
	public OnScreenKeyboardBehavior Behavior
	{
		[Token(Token = "0x600042F")]
		[Address(RVA = "0x1B4A824", Offset = "0x1B46824", Length = "0x8")]
		get;
		[Token(Token = "0x6000430")]
		[Address(RVA = "0x1B4A82C", Offset = "0x1B4682C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700004E")]
	[field: Token(Token = "0x4000201")]
	[field: FieldOffset(Offset = "0x4")]
	public bool IsDeviceChecksEnabled
	{
		[Token(Token = "0x6000431")]
		[Address(RVA = "0x1B4A834", Offset = "0x1B46834", Length = "0x8")]
		get;
		[Token(Token = "0x6000432")]
		[Address(RVA = "0x1B4A83C", Offset = "0x1B4683C", Length = "0x8")]
		set;
	}
}
