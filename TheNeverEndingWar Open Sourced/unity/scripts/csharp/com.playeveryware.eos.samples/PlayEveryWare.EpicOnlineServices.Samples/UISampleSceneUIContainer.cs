using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200008D")]
public class UISampleSceneUIContainer : MonoBehaviour
{
	[Token(Token = "0x4000272")]
	[FieldOffset(Offset = "0x20")]
	public LayoutElement ContainerLayout;

	[Token(Token = "0x4000273")]
	[FieldOffset(Offset = "0x28")]
	private float InitialFlexHeight;

	[Token(Token = "0x600037F")]
	[Address(RVA = "0x1C3433C", Offset = "0x1C3033C", Length = "0x30")]
	private void Start()
	{
	}

	[Token(Token = "0x6000380")]
	[Address(RVA = "0x1C3436C", Offset = "0x1C3036C", Length = "0x2D0")]
	public void ShowMenu()
	{
	}

	[Token(Token = "0x6000381")]
	[Address(RVA = "0x1C34708", Offset = "0x1C30708", Length = "0x2D0")]
	public void HideMenu()
	{
	}

	[Token(Token = "0x6000382")]
	[Address(RVA = "0x1C3463C", Offset = "0x1C3063C", Length = "0xCC")]
	private IEnumerable<SampleMenu> GetContainedSampleMenus()
	{
		return null;
	}

	[Token(Token = "0x6000383")]
	[Address(RVA = "0x1C3243C", Offset = "0x1C2E43C", Length = "0x30")]
	public void SetVisible(bool visible)
	{
	}

	[Token(Token = "0x6000384")]
	[Address(RVA = "0x1C349D8", Offset = "0x1C309D8", Length = "0x8")]
	public UISampleSceneUIContainer()
	{
	}
}
