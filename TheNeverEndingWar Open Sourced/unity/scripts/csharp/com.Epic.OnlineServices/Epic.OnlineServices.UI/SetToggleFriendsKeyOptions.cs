using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000A0")]
public struct SetToggleFriendsKeyOptions
{
	[Token(Token = "0x17000086")]
	[field: Token(Token = "0x4000301")]
	[field: FieldOffset(Offset = "0x0")]
	public KeyCombination KeyCombination
	{
		[Token(Token = "0x6000507")]
		[Address(RVA = "0x1B4D994", Offset = "0x1B49994", Length = "0x8")]
		get;
		[Token(Token = "0x6000508")]
		[Address(RVA = "0x1B4D99C", Offset = "0x1B4999C", Length = "0x8")]
		set;
	}
}
