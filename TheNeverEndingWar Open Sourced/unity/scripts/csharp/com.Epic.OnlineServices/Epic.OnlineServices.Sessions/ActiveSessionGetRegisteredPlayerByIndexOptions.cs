using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20000FC")]
public struct ActiveSessionGetRegisteredPlayerByIndexOptions
{
	[Token(Token = "0x170000EE")]
	[field: Token(Token = "0x4000406")]
	[field: FieldOffset(Offset = "0x0")]
	public uint PlayerIndex
	{
		[Token(Token = "0x600068C")]
		[Address(RVA = "0x1B548CC", Offset = "0x1B508CC", Length = "0x8")]
		get;
		[Token(Token = "0x600068D")]
		[Address(RVA = "0x1B548D4", Offset = "0x1B508D4", Length = "0x8")]
		set;
	}
}
