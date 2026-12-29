using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000BA")]
public class UIConsoleInputField : MonoBehaviour
{
	[Token(Token = "0x40003B2")]
	[FieldOffset(Offset = "0x20")]
	public string CannotBeEmptyMessage;

	[Token(Token = "0x40003B3")]
	[FieldOffset(Offset = "0x28")]
	public Button InputFieldButton;

	[Token(Token = "0x40003B4")]
	[FieldOffset(Offset = "0x30")]
	public InputField InputField;

	[Token(Token = "0x40003B5")]
	[FieldOffset(Offset = "0x38")]
	private bool releaseFocus;

	[Token(Token = "0x40003B6")]
	[FieldOffset(Offset = "0x3C")]
	private TouchScreenKeyboard.Status prevKeyboardStatus;

	[Token(Token = "0x40003B7")]
	[FieldOffset(Offset = "0x40")]
	private bool keepOldTextInField;

	[Token(Token = "0x40003B8")]
	[FieldOffset(Offset = "0x48")]
	private string editText;

	[Token(Token = "0x40003B9")]
	[FieldOffset(Offset = "0x50")]
	private string oldEditText;

	[Token(Token = "0x60004F2")]
	[Address(RVA = "0x1C4CF80", Offset = "0x1C48F80", Length = "0xFC")]
	private void Awake()
	{
	}

	[Token(Token = "0x60004F3")]
	[Address(RVA = "0x1C4D07C", Offset = "0x1C4907C", Length = "0x78")]
	private void Update()
	{
	}

	[Token(Token = "0x60004F4")]
	[Address(RVA = "0x1C4D278", Offset = "0x1C49278", Length = "0x3C")]
	private void OnEdit(string currentText)
	{
	}

	[Token(Token = "0x60004F5")]
	[Address(RVA = "0x1C4D0F4", Offset = "0x1C490F4", Length = "0x184")]
	public void OnEndEdit(string value)
	{
	}

	[Token(Token = "0x60004F6")]
	[Address(RVA = "0x1C4D2B4", Offset = "0x1C492B4", Length = "0x148")]
	public void InputFieldOnClick()
	{
	}

	[Token(Token = "0x60004F7")]
	[Address(RVA = "0x1C4D44C", Offset = "0x1C4944C", Length = "0x74")]
	private void OnKeyboardCompleted(string result)
	{
	}

	[Token(Token = "0x60004F8")]
	[Address(RVA = "0x1C4D4C0", Offset = "0x1C494C0", Length = "0xA8")]
	public void FieldCannotBeEmptyValidator(SelectableStateHandler toUpdate)
	{
	}

	[Token(Token = "0x60004F9")]
	[Address(RVA = "0x1C4D568", Offset = "0x1C49568", Length = "0x60")]
	public UIConsoleInputField()
	{
	}
}
