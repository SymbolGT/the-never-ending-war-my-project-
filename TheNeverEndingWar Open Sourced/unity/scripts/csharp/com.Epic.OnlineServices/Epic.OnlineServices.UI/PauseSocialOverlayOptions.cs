using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000094")]
public struct PauseSocialOverlayOptions
{
	[Token(Token = "0x17000072")]
	[field: Token(Token = "0x40002D3")]
	[field: FieldOffset(Offset = "0x0")]
	public bool IsPaused
	{
		[Token(Token = "0x60004D3")]
		[Address(RVA = "0x1B4D620", Offset = "0x1B49620", Length = "0x8")]
		get;
		[Token(Token = "0x60004D4")]
		[Address(RVA = "0x1B4D628", Offset = "0x1B49628", Length = "0x8")]
		set;
	}
}
