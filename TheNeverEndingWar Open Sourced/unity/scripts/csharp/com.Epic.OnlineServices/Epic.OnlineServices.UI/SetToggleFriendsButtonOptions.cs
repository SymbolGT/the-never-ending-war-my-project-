using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200009E")]
public struct SetToggleFriendsButtonOptions
{
	[Token(Token = "0x17000085")]
	[field: Token(Token = "0x40002FE")]
	[field: FieldOffset(Offset = "0x0")]
	public InputStateButtonFlags ButtonCombination
	{
		[Token(Token = "0x6000503")]
		[Address(RVA = "0x1B4D96C", Offset = "0x1B4996C", Length = "0x8")]
		get;
		[Token(Token = "0x6000504")]
		[Address(RVA = "0x1B4D974", Offset = "0x1B49974", Length = "0x8")]
		set;
	}
}
