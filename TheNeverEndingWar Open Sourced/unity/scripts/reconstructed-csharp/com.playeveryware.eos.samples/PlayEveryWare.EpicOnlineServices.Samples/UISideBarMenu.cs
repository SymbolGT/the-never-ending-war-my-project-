using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000C3")]
public class UISideBarMenu : MonoBehaviour
{
	[Token(Token = "0x40003DE")]
	[FieldOffset(Offset = "0x20")]
	public Button ExitButton;

	[Token(Token = "0x6000527")]
	[Address(RVA = "0x1C50108", Offset = "0x1C4C108", Length = "0xFC")]
	private void Awake()
	{
		GameObject gameObject = ExitButton.gameObject;
		// not recovered: Unmanaged memory load: [3CE0EF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v103 @ X8_v8+98]
		object obj3 = 0;
		object obj4 = obj3;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [3CE14F8]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v131 @ X8_v10+126]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v131 @ X8_v10+126]
		if ((nint)0 == 0)
		{
			goto IL_00bd;
		}
		// not recovered: Unmanaged memory load: [v131 @ X8_v10+90]
		object obj8 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v176 @ X10_v8-8]
			if (0 == (nint)obj6)
			{
				break;
			}
			obj7--;
			obj8 += 16;
			if ((nint)obj7 != 1)
			{
				continue;
			}
			goto IL_00bd;
		}
		object obj9 = obj8 + 13;
		object obj10 = obj5 + obj9;
		object obj11 = obj10 + 304;
		goto IL_016f;
		IL_00bd:
		// not recovered: Method not found @186D9C8
		goto IL_016f;
		IL_016f:
		// not recovered: Indirect call: [v191 @ X0_v7] (should have been resolved before IL gen)
		object obj12 = default;
		bool active = (byte)(obj12 & 1) != 0;
		gameObject.SetActive(active);
	}

	[Token(Token = "0x6000528")]
	[Address(RVA = "0x1C50204", Offset = "0x1C4C204", Length = "0x50")]
	public void OnExitButtonClick()
	{
		Application.Quit();
	}

	[Token(Token = "0x6000529")]
	[Address(RVA = "0x1C50254", Offset = "0x1C4C254", Length = "0x8")]
	public UISideBarMenu()
	{
	}
}
