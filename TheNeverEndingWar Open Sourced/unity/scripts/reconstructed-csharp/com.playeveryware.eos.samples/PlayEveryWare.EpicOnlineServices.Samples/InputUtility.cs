using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000D0")]
public static class InputUtility
{
	[Token(Token = "0x6000566")]
	[Address(RVA = "0x1C43CC8", Offset = "0x1C3FCC8", Length = "0x60")]
	public static bool TabWasPressed()
	{
		// not recovered: Unmanaged memory load: [3CE4508]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v32 @ X8_v5+98]
		object obj3 = 0;
		if ((int)(~obj3) == 0)
		{
			KeyControl tabKey = ((Keyboard)obj3).tabKey;
			if (tabKey != null)
			{
				return tabKey.wasPressedThisFrame;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return (byte)(int)obj3 != 0;
	}

	[Token(Token = "0x6000567")]
	[Address(RVA = "0x1C43D28", Offset = "0x1C3FD28", Length = "0x60")]
	public static bool ShiftIsPressed()
	{
		// not recovered: Unmanaged memory load: [3CE4508]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v32 @ X8_v5+98]
		object obj3 = 0;
		object obj4 = obj3;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v34 @ X8_v7+190]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v34 @ X8_v7+190]
				return ((ButtonControl)0).isPressed;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x6000568")]
	[Address(RVA = "0x1C43EEC", Offset = "0x1C3FEEC", Length = "0xB4")]
	public static bool WasEnterPressed()
	{
		// not recovered: Unmanaged memory load: [3CE4508]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v34 @ X8_v3+98]
		object obj3 = 0;
		bool flag = obj3 == null;
		bool result = (byte)(int)obj3 != 0;
		if (!flag)
		{
			KeyControl enterKey = ((Keyboard)obj3).enterKey;
			if (enterKey != null)
			{
				if (enterKey.wasPressedThisFrame)
				{
					result = true;
					goto IL_0138;
				}
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v84 @ X8_v8+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					KeyControl numpadEnterKey = ((Keyboard)obj5).numpadEnterKey;
					if (numpadEnterKey != null)
					{
						return numpadEnterKey.wasPressedThisFrame;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_0138;
		IL_0138:
		return result;
	}

	[Token(Token = "0x6000569")]
	[Address(RVA = "0x1C54650", Offset = "0x1C50650", Length = "0x58")]
	private static bool KeyDown(KeyCode keycode)
	{
		return Input.GetKeyDown(keycode);
	}

	[Token(Token = "0x600056A")]
	[Address(RVA = "0x1C435E4", Offset = "0x1C3F5E4", Length = "0x50")]
	public static bool WasGamepadUsedLastFrame()
	{
		// not recovered: Unmanaged memory load: [3CE4480]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v32 @ X8_v5+98]
		object obj3 = 0;
		if ((int)(~obj3) == 0)
		{
			return ((InputDevice)obj3).wasUpdatedThisFrame;
		}
		return (byte)(int)obj3 != 0;
	}

	[Token(Token = "0x600056B")]
	[Address(RVA = "0x1C4D3FC", Offset = "0x1C493FC", Length = "0x50")]
	public static bool WasKeyboardUsedLastFrame()
	{
		// not recovered: Unmanaged memory load: [3CE4508]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v32 @ X8_v5+98]
		object obj3 = 0;
		if ((int)(~obj3) == 0)
		{
			return ((InputDevice)obj3).wasUpdatedThisFrame;
		}
		return (byte)(int)obj3 != 0;
	}

	[Token(Token = "0x600056C")]
	[Address(RVA = "0x1C43634", Offset = "0x1C3F634", Length = "0x50")]
	public static bool WasMouseUsedLastFrame()
	{
		// not recovered: Unmanaged memory load: [3CE4B40]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v32 @ X8_v5+98]
		object obj3 = 0;
		if ((int)(~obj3) == 0)
		{
			return ((InputDevice)obj3).wasUpdatedThisFrame;
		}
		return (byte)(int)obj3 != 0;
	}
}
