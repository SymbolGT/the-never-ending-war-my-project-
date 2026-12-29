using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200019D")]
public struct SessionModificationSetJoinInProgressAllowedOptions
{
	[Token(Token = "0x1700017B")]
	[field: Token(Token = "0x4000534")]
	[field: FieldOffset(Offset = "0x0")]
	public bool AllowJoinInProgress
	{
		[Token(Token = "0x60008A7")]
		[Address(RVA = "0x1B5CF5C", Offset = "0x1B58F5C", Length = "0x8")]
		get;
		[Token(Token = "0x60008A8")]
		[Address(RVA = "0x1B5CF64", Offset = "0x1B58F64", Length = "0x8")]
		set;
	}
}
