using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Flags]
[Token(Token = "0x200006B")]
public enum InputStateButtonFlags
{
	[Token(Token = "0x4000217")]
	None = 0,
	[Token(Token = "0x4000218")]
	DPadLeft = 1,
	[Token(Token = "0x4000219")]
	DPadRight = 2,
	[Token(Token = "0x400021A")]
	DPadDown = 4,
	[Token(Token = "0x400021B")]
	DPadUp = 8,
	[Token(Token = "0x400021C")]
	FaceButtonLeft = 0x10,
	[Token(Token = "0x400021D")]
	FaceButtonRight = 0x20,
	[Token(Token = "0x400021E")]
	FaceButtonBottom = 0x40,
	[Token(Token = "0x400021F")]
	FaceButtonTop = 0x80,
	[Token(Token = "0x4000220")]
	LeftShoulder = 0x100,
	[Token(Token = "0x4000221")]
	RightShoulder = 0x200,
	[Token(Token = "0x4000222")]
	LeftTrigger = 0x400,
	[Token(Token = "0x4000223")]
	RightTrigger = 0x800,
	[Token(Token = "0x4000224")]
	SpecialLeft = 0x1000,
	[Token(Token = "0x4000225")]
	SpecialRight = 0x2000,
	[Token(Token = "0x4000226")]
	LeftThumbstick = 0x4000,
	[Token(Token = "0x4000227")]
	RightThumbstick = 0x8000
}
