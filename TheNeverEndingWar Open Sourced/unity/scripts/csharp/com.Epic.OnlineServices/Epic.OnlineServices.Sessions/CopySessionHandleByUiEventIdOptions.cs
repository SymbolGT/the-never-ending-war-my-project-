using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000116")]
public struct CopySessionHandleByUiEventIdOptions
{
	[Token(Token = "0x170000FC")]
	[field: Token(Token = "0x400042E")]
	[field: FieldOffset(Offset = "0x0")]
	public ulong UiEventId
	{
		[Token(Token = "0x60006C7")]
		[Address(RVA = "0x1B5547C", Offset = "0x1B5147C", Length = "0x8")]
		get;
		[Token(Token = "0x60006C8")]
		[Address(RVA = "0x1B55484", Offset = "0x1B51484", Length = "0x8")]
		set;
	}
}
