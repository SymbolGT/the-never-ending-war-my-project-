using System;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[Flags]
[Token(Token = "0x2000069")]
public enum WrappedPlatformFlags
{
	[Token(Token = "0x4000128")]
	None = 0,
	[Token(Token = "0x4000129")]
	LoadingInEditor = 1,
	[Token(Token = "0x400012A")]
	DisableOverlay = 2,
	[Token(Token = "0x400012B")]
	DisableSocialOverlay = 4,
	[Token(Token = "0x400012C")]
	Reserved1 = 8,
	[Token(Token = "0x400012D")]
	WindowsEnableOverlayD3D9 = 0x10,
	[Token(Token = "0x400012E")]
	WindowsEnableOverlayD3D10 = 0x20,
	[Token(Token = "0x400012F")]
	WindowsEnableOverlayOpengl = 0x40,
	[Token(Token = "0x4000130")]
	ConsoleEnableOverlayAutomaticUnloading = 0x80
}
