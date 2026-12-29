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
		// not recovered: Unmanaged memory load: [3CE4200]
		object obj = 0;
		IconImage.texture = texture;
		// not recovered: Method not found @1E45870
		RectTransform layoutRoot = default;
		LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRoot);
	}

	[Token(Token = "0x60002DC")]
	[Address(RVA = "0x1C2C3CC", Offset = "0x1C283CC", Length = "0x20")]
	public void SetNameText(string Text)
	{
		Text nameText = NameText;
		nint num = (nint)nameText;
		// not recovered: Unmanaged memory load: [v3 @ X8_v1 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v3 @ X8_v1 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
		object obj2 = 0;
		// not recovered: Indirect jump: v5 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002DD")]
	[Address(RVA = "0x1C2C3EC", Offset = "0x1C283EC", Length = "0x5C")]
	public void OnButtonClicked()
	{
		if (OnClick != null)
		{
			OnClick.Invoke(index);
		}
	}

	[Token(Token = "0x60002DE")]
	[Address(RVA = "0x1C2C448", Offset = "0x1C28448", Length = "0x8")]
	public UIAchievementButton()
	{
	}
}
