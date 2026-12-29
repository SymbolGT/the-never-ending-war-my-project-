using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007AF")]
public struct RTCOptions
{
	[Token(Token = "0x170007EB")]
	[field: Token(Token = "0x400156C")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr PlatformSpecificOptions
	{
		[Token(Token = "0x6002011")]
		[Address(RVA = "0x1BC2190", Offset = "0x1BBE190", Length = "0x8")]
		get;
		[Token(Token = "0x6002012")]
		[Address(RVA = "0x1BC2198", Offset = "0x1BBE198", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007EC")]
	[field: Token(Token = "0x400156D")]
	[field: FieldOffset(Offset = "0x8")]
	public RTCBackgroundMode BackgroundMode
	{
		[Token(Token = "0x6002013")]
		[Address(RVA = "0x1BC21A0", Offset = "0x1BBE1A0", Length = "0x8")]
		get;
		[Token(Token = "0x6002014")]
		[Address(RVA = "0x1BC21A8", Offset = "0x1BBE1A8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007ED")]
	[field: Token(Token = "0x400156E")]
	[field: FieldOffset(Offset = "0x10")]
	public IntPtr Reserved
	{
		[Token(Token = "0x6002015")]
		[Address(RVA = "0x1BC21B0", Offset = "0x1BBE1B0", Length = "0x8")]
		get;
		[Token(Token = "0x6002016")]
		[Address(RVA = "0x1BC21B8", Offset = "0x1BBE1B8", Length = "0x8")]
		set;
	}
}
