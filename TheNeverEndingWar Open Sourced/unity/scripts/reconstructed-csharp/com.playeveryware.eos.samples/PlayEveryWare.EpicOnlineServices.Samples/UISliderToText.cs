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
		Slider slider = sliderObject;
		nint num = (nint)slider;
		Text sliderText = SliderText;
		// not recovered: Indirect call: [v8 @ X9_v2 (Il2CppClass<UnityEngine.UI.Slider>)+410] (should have been resolved before IL gen)
		float num2 = default;
		string text = num2.ToString();
		nint num3 = (nint)sliderText;
		// not recovered: Indirect call: [v43 @ X8_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
	}

	[Token(Token = "0x600038A")]
	[Address(RVA = "0x1C34C54", Offset = "0x1C30C54", Length = "0x8")]
	public UISliderToText()
	{
	}
}
