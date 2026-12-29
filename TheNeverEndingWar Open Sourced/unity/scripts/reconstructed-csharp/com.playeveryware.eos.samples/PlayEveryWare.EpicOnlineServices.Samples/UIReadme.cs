using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000089")]
public class UIReadme : MonoBehaviour
{
	[Token(Token = "0x400025D")]
	[FieldOffset(Offset = "0x20")]
	public TextAsset ReadmeTextSource;

	[Token(Token = "0x400025E")]
	[FieldOffset(Offset = "0x28")]
	public GameObject ReadmePanel;

	[Token(Token = "0x400025F")]
	[FieldOffset(Offset = "0x30")]
	public ScrollRect ReadmeScrollRect;

	[Token(Token = "0x4000260")]
	[FieldOffset(Offset = "0x38")]
	public Text ReadmeDisplay;

	[Token(Token = "0x4000261")]
	[FieldOffset(Offset = "0x40")]
	public GameObject ReadmeButton;

	[Token(Token = "0x6000374")]
	[Address(RVA = "0x1C33C50", Offset = "0x1C2FC50", Length = "0xC4")]
	private void Awake()
	{
		if (ReadmeTextSource != null)
		{
			Text readmeDisplay = ReadmeDisplay;
			string text = ReadmeTextSource.text;
			nint num = (nint)readmeDisplay;
			// not recovered: Indirect call: [v83 @ X8_v6 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		}
		else
		{
			ReadmeButton.SetActive(value: false);
		}
		ReadmePanel.SetActive(value: false);
	}

	[Token(Token = "0x6000375")]
	[Address(RVA = "0x1C33D14", Offset = "0x1C2FD14", Length = "0x74")]
	public void ToggleReadme()
	{
		bool activeSelf = ReadmePanel.activeSelf;
		object obj = !activeSelf;
		bool active = (byte)(1 & obj) != 0;
		ReadmePanel.SetActive(active);
		if (ReadmePanel.activeSelf)
		{
			ReadmeScrollRect.verticalNormalizedPosition = 1f;
		}
	}

	[Token(Token = "0x6000376")]
	[Address(RVA = "0x1C33D88", Offset = "0x1C2FD88", Length = "0x54")]
	public void CloseReadme()
	{
		if (ReadmePanel.activeSelf)
		{
			ReadmePanel.SetActive(value: false);
			ReadmeScrollRect.verticalNormalizedPosition = 1f;
		}
	}

	[Token(Token = "0x6000377")]
	[Address(RVA = "0x1C33DDC", Offset = "0x1C2FDDC", Length = "0x8")]
	public UIReadme()
	{
	}
}
