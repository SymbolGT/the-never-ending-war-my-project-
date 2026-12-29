using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200008F")]
public class UISliderToText : MonoBehaviour
{
	[Token(Token = "0x4000277")]
	[FieldOffset(Offset = "0x20")]
	public Slider sliderObject;

	[Token(Token = "0x4000278")]
	[FieldOffset(Offset = "0x28")]
	public Text SliderText;

	[Token(Token = "0x6000389")]
	[Address(RVA = "0x1C34BF0", Offset = "0x1C30BF0", Length = "0x64")]
	public void updateText()
	{
	}

	[Token(Token = "0x600038A")]
	[Address(RVA = "0x1C34C54", Offset = "0x1C30C54", Length = "0x8")]
	public UISliderToText()
	{
	}
}
