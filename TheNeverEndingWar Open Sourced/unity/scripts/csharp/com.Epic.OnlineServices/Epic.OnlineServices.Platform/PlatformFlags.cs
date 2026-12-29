using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[Flags]
[Token(Token = "0x20007AD")]
public enum PlatformFlags : ulong
{
	[Token(Token = "0x400155F")]
	None = 0uL,
	[Token(Token = "0x4001560")]
	LoadingInEditor = 1uL,
	[Token(Token = "0x4001561")]
	DisableOverlay = 2uL,
	[Token(Token = "0x4001562")]
	DisableSocialOverlay = 4uL,
	[Token(Token = "0x4001563")]
	Reserved1 = 8uL,
	[Token(Token = "0x4001564")]
	WindowsEnableOverlayD3D9 = 0x10uL,
	[Token(Token = "0x4001565")]
	WindowsEnableOverlayD3D10 = 0x20uL,
	[Token(Token = "0x4001566")]
	WindowsEnableOverlayOpengl = 0x40uL,
	[Token(Token = "0x4001567")]
	ConsoleEnableOverlayAutomaticUnloading = 0x80uL,
	[Token(Token = "0x4001568")]
	EnableOverlayDebugLogging = 0x100uL
}
