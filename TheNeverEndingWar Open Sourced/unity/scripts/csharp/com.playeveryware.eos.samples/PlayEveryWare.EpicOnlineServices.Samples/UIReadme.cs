using Cpp2ILInjected;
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
	}

	[Token(Token = "0x6000375")]
	[Address(RVA = "0x1C33D14", Offset = "0x1C2FD14", Length = "0x74")]
	public void ToggleReadme()
	{
	}

	[Token(Token = "0x6000376")]
	[Address(RVA = "0x1C33D88", Offset = "0x1C2FD88", Length = "0x54")]
	public void CloseReadme()
	{
	}

	[Token(Token = "0x6000377")]
	[Address(RVA = "0x1C33DDC", Offset = "0x1C2FDDC", Length = "0x8")]
	public UIReadme()
	{
	}
}
