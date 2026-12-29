using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000096")]
public struct PrePresentOptions
{
	[Token(Token = "0x17000073")]
	[field: Token(Token = "0x40002D6")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr PlatformSpecificData
	{
		[Token(Token = "0x60004D7")]
		[Address(RVA = "0x1B4D6A8", Offset = "0x1B496A8", Length = "0x8")]
		get;
		[Token(Token = "0x60004D8")]
		[Address(RVA = "0x1B4D6B0", Offset = "0x1B496B0", Length = "0x8")]
		set;
	}
}
