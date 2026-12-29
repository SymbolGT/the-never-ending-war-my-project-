using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001A1")]
public struct SessionModificationSetPermissionLevelOptions
{
	[Token(Token = "0x1700017D")]
	[field: Token(Token = "0x400053A")]
	[field: FieldOffset(Offset = "0x0")]
	public OnlineSessionPermissionLevel PermissionLevel
	{
		[Token(Token = "0x60008AF")]
		[Address(RVA = "0x1B5CF84", Offset = "0x1B58F84", Length = "0x8")]
		get;
		[Token(Token = "0x60008B0")]
		[Address(RVA = "0x1B5CF8C", Offset = "0x1B58F8C", Length = "0x8")]
		set;
	}
}
