using Cpp2ILInjected;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000D0")]
public static class InputUtility
{
	[Token(Token = "0x6000566")]
	[Address(RVA = "0x1C43CC8", Offset = "0x1C3FCC8", Length = "0x60")]
	public static bool TabWasPressed()
	{
		return false;
	}

	[Token(Token = "0x6000567")]
	[Address(RVA = "0x1C43D28", Offset = "0x1C3FD28", Length = "0x60")]
	public static bool ShiftIsPressed()
	{
		return false;
	}

	[Token(Token = "0x6000568")]
	[Address(RVA = "0x1C43EEC", Offset = "0x1C3FEEC", Length = "0xB4")]
	public static bool WasEnterPressed()
	{
		return false;
	}

	[Token(Token = "0x6000569")]
	[Address(RVA = "0x1C54650", Offset = "0x1C50650", Length = "0x58")]
	private static bool KeyDown(KeyCode keycode)
	{
		return false;
	}

	[Token(Token = "0x600056A")]
	[Address(RVA = "0x1C435E4", Offset = "0x1C3F5E4", Length = "0x50")]
	public static bool WasGamepadUsedLastFrame()
	{
		return false;
	}

	[Token(Token = "0x600056B")]
	[Address(RVA = "0x1C4D3FC", Offset = "0x1C493FC", Length = "0x50")]
	public static bool WasKeyboardUsedLastFrame()
	{
		return false;
	}

	[Token(Token = "0x600056C")]
	[Address(RVA = "0x1C43634", Offset = "0x1C3F634", Length = "0x50")]
	public static bool WasMouseUsedLastFrame()
	{
		return false;
	}
}
