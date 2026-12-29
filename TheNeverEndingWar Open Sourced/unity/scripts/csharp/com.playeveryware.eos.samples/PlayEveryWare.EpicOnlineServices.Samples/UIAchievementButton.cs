using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200006D")]
public class UIAchievementButton : MonoBehaviour
{
	[Token(Token = "0x40001D9")]
	[FieldOffset(Offset = "0x20")]
	public int index;

	[Token(Token = "0x40001DA")]
	[FieldOffset(Offset = "0x28")]
	public RawImage IconImage;

	[Token(Token = "0x40001DB")]
	[FieldOffset(Offset = "0x30")]
	public Text NameText;

	[Token(Token = "0x40001DC")]
	[FieldOffset(Offset = "0x38")]
	public UnityEvent<int> OnClick;

	[Token(Token = "0x60002DB")]
	[Address(RVA = "0x1C2C328", Offset = "0x1C28328", Length = "0xA4")]
	public void SetIconTexture(Texture2D texture)
	{
	}

	[Token(Token = "0x60002DC")]
	[Address(RVA = "0x1C2C3CC", Offset = "0x1C283CC", Length = "0x20")]
	public void SetNameText(string Text)
	{
	}

	[Token(Token = "0x60002DD")]
	[Address(RVA = "0x1C2C3EC", Offset = "0x1C283EC", Length = "0x5C")]
	public void OnButtonClicked()
	{
	}

	[Token(Token = "0x60002DE")]
	[Address(RVA = "0x1C2C448", Offset = "0x1C28448", Length = "0x8")]
	public UIAchievementButton()
	{
	}
}
