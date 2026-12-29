using Cpp2ILInjected;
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
	}

	[Token(Token = "0x6000528")]
	[Address(RVA = "0x1C50204", Offset = "0x1C4C204", Length = "0x50")]
	public void OnExitButtonClick()
	{
	}

	[Token(Token = "0x6000529")]
	[Address(RVA = "0x1C50254", Offset = "0x1C4C254", Length = "0x8")]
	public UISideBarMenu()
	{
	}
}
