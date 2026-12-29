using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000086")]
public class UIKeyboard : MonoBehaviour
{
	[Token(Token = "0x2000087")]
	public delegate void OnKeyboardCompleted(string result);

	[Token(Token = "0x400024F")]
	public static UIKeyboard instance;

	[Token(Token = "0x4000250")]
	[FieldOffset(Offset = "0x20")]
	public GameObject KeyboardPanel;

	[Header("Alpha Keyboard")]
	[Token(Token = "0x4000251")]
	[FieldOffset(Offset = "0x28")]
	public GameObject AlphaKeyboard_ToggleA;

	[Token(Token = "0x4000252")]
	[FieldOffset(Offset = "0x30")]
	public GameObject AlphaKeyboard_ToggleB;

	[Token(Token = "0x4000253")]
	[FieldOffset(Offset = "0x38")]
	public GameObject AK_KeyboardSwitchButton;

	[Token(Token = "0x4000254")]
	[FieldOffset(Offset = "0x40")]
	public GameObject[] AlphaKeyboard_SelectableOnToggle;

	[Header("Numeric Keyboard")]
	[Token(Token = "0x4000255")]
	[FieldOffset(Offset = "0x48")]
	public GameObject NumericKeyboard_ToggleA;

	[Token(Token = "0x4000256")]
	[FieldOffset(Offset = "0x50")]
	public GameObject NumericKeyboard_ToggleB;

	[Token(Token = "0x4000257")]
	[FieldOffset(Offset = "0x58")]
	public GameObject NK_KeyboardSwitchButton;

	[Token(Token = "0x4000258")]
	[FieldOffset(Offset = "0x60")]
	public GameObject[] NumericKeyboard_SelectableOnToggle;

	[Token(Token = "0x4000259")]
	[FieldOffset(Offset = "0x68")]
	public InputField KeyboardInput;

	[Token(Token = "0x400025A")]
	[FieldOffset(Offset = "0x70")]
	private string currentInput;

	[Header("Controller")]
	[Token(Token = "0x400025B")]
	[FieldOffset(Offset = "0x78")]
	public GameObject UIFirstSelected;

	[Token(Token = "0x400025C")]
	[FieldOffset(Offset = "0x80")]
	private OnKeyboardCompleted KeyboardCallback;

	[Token(Token = "0x6000363")]
	[Address(RVA = "0x1C332C4", Offset = "0x1C2F2C4", Length = "0xCC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000364")]
	[Address(RVA = "0x1C33390", Offset = "0x1C2F390", Length = "0xD4")]
	private void Update()
	{
	}

	[Token(Token = "0x6000365")]
	[Address(RVA = "0x1C33780", Offset = "0x1C2F780", Length = "0xD0")]
	public void ShowKeyboard(string value, OnKeyboardCompleted ShowKeyboardCompleted)
	{
	}

	[Token(Token = "0x6000366")]
	[Address(RVA = "0x1C3391C", Offset = "0x1C2F91C", Length = "0x3C")]
	public void KeyOnClick(string value)
	{
	}

	[Token(Token = "0x6000367")]
	[Address(RVA = "0x1C33464", Offset = "0x1C2F464", Length = "0x60")]
	public void KeyBackspace()
	{
	}

	[Token(Token = "0x6000368")]
	[Address(RVA = "0x1C33958", Offset = "0x1C2F958", Length = "0x20")]
	private void updateKeyboardInput()
	{
	}

	[Token(Token = "0x6000369")]
	[Address(RVA = "0x1C33850", Offset = "0x1C2F850", Length = "0xCC")]
	public void ShowAlphaKeyboard(bool selectSwitchButton = true)
	{
	}

	[Token(Token = "0x600036A")]
	[Address(RVA = "0x1C33978", Offset = "0x1C2F978", Length = "0xB8")]
	public void ShowNumericKeyboard()
	{
	}

	[Token(Token = "0x600036B")]
	[Address(RVA = "0x1C334C4", Offset = "0x1C2F4C4", Length = "0x26C")]
	public void ToggleKeyboard()
	{
	}

	[Token(Token = "0x600036C")]
	[Address(RVA = "0x1C33730", Offset = "0x1C2F730", Length = "0x50")]
	public void KeyboardCompleted()
	{
	}

	[Token(Token = "0x600036D")]
	[Address(RVA = "0x1C33A30", Offset = "0x1C2FA30", Length = "0x34")]
	public UIKeyboard()
	{
	}
}
