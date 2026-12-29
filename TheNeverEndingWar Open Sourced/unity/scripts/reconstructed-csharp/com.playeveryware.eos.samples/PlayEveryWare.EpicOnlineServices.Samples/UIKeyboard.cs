using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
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
		// not recovered: Unmanaged memory load: [3CE4478]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X8_v3+98]
		object obj3 = 0;
		if ((UnityEngine.Object)obj3 == null)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v60 @ X8_v5+98]
			object obj5 = 0;
			obj5 = this;
			object obj6 = obj;
			// not recovered: Method not found @1833880
		}
		else
		{
			GameObject obj7 = gameObject;
			UnityEngine.Object.Destroy(obj7);
		}
	}

	[Token(Token = "0x6000364")]
	[Address(RVA = "0x1C33390", Offset = "0x1C2F390", Length = "0xD4")]
	private void Update()
	{
		// not recovered: Unmanaged memory load: [3CE4480]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v5+98]
		object obj3 = 0;
		Gamepad gamepad = (Gamepad)obj3;
		if (obj3 == null)
		{
			return;
		}
		ButtonControl bButton = ((Gamepad)obj3).bButton;
		if (bButton.wasPressedThisFrame)
		{
			KeyBackspace();
		}
		if (gamepad.leftStickButton__BackingField.wasPressedThisFrame)
		{
			ToggleKeyboard();
		}
		bool wasPressedThisFrame = gamepad.startButton__BackingField.wasPressedThisFrame;
		bool flag = !wasPressedThisFrame;
		object obj4 = !flag;
		if (obj4 == null)
		{
			ButtonControl yButton = ((Gamepad)obj3).yButton;
			if (!yButton.wasPressedThisFrame)
			{
				return;
			}
		}
		KeyboardCompleted();
	}

	[Token(Token = "0x6000365")]
	[Address(RVA = "0x1C33780", Offset = "0x1C2F780", Length = "0xD0")]
	public void ShowKeyboard(string value, OnKeyboardCompleted ShowKeyboardCompleted)
	{
		object obj = this + 112;
		obj = value;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v42 @ X22_v3-8]
		((InputField)0).text = currentInput;
		ShowAlphaKeyboard(selectSwitchButton: false);
		KeyboardPanel.SetActive(value: true);
		object obj2 = this + 128;
		obj2 = ShowKeyboardCompleted;
		// not recovered: Method not found @1833880
		EventSystem current = EventSystem.current;
		current.SetSelectedGameObject(UIFirstSelected);
	}

	[Token(Token = "0x6000366")]
	[Address(RVA = "0x1C3391C", Offset = "0x1C2F91C", Length = "0x3C")]
	public void KeyOnClick(string value)
	{
		object obj = this + 112;
		string text = (string)obj + value;
		obj = text;
		// not recovered: Method not found @1833880
		updateKeyboardInput();
	}

	[Token(Token = "0x6000367")]
	[Address(RVA = "0x1C33464", Offset = "0x1C2F464", Length = "0x60")]
	public void KeyBackspace()
	{
		object obj = this + 112;
		string text = (string)obj;
		int length = text._stringLength - 1;
		if (text._stringLength >= 1)
		{
			string text2 = text.Substring(0, length);
			currentInput = text2;
			// not recovered: Method not found @1833880
			updateKeyboardInput();
		}
	}

	[Token(Token = "0x6000368")]
	[Address(RVA = "0x1C33958", Offset = "0x1C2F958", Length = "0x20")]
	private void updateKeyboardInput()
	{
		KeyboardInput.text = currentInput;
	}

	[Token(Token = "0x6000369")]
	[Address(RVA = "0x1C33850", Offset = "0x1C2F850", Length = "0xCC")]
	public void ShowAlphaKeyboard(bool selectSwitchButton = true)
	{
		AlphaKeyboard_ToggleA.SetActive(value: true);
		AlphaKeyboard_ToggleB.SetActive(value: false);
		NumericKeyboard_ToggleA.SetActive(value: false);
		NumericKeyboard_ToggleB.SetActive(value: false);
		if (selectSwitchButton)
		{
			EventSystem current = EventSystem.current;
			current.SetSelectedGameObject(AK_KeyboardSwitchButton);
		}
	}

	[Token(Token = "0x600036A")]
	[Address(RVA = "0x1C33978", Offset = "0x1C2F978", Length = "0xB8")]
	public void ShowNumericKeyboard()
	{
		AlphaKeyboard_ToggleA.SetActive(value: false);
		AlphaKeyboard_ToggleB.SetActive(value: false);
		NumericKeyboard_ToggleA.SetActive(value: true);
		NumericKeyboard_ToggleB.SetActive(value: false);
		EventSystem current = EventSystem.current;
		current.SetSelectedGameObject(NK_KeyboardSwitchButton);
	}

	[Token(Token = "0x600036B")]
	[Address(RVA = "0x1C334C4", Offset = "0x1C2F4C4", Length = "0x26C")]
	public void ToggleKeyboard()
	{
		GameObject numericKeyboard_ToggleB;
		bool active;
		if ((object)AlphaKeyboard_ToggleA != null)
		{
			bool activeInHierarchy = AlphaKeyboard_ToggleA.activeInHierarchy;
			bool flag = !activeInHierarchy;
			object obj = !flag;
			if (obj != null)
			{
				goto IL_0087;
			}
			if ((object)AlphaKeyboard_ToggleB != null)
			{
				if (AlphaKeyboard_ToggleB.activeInHierarchy)
				{
					goto IL_0087;
				}
				if ((object)NumericKeyboard_ToggleA != null)
				{
					bool activeInHierarchy2 = NumericKeyboard_ToggleA.activeInHierarchy;
					bool flag2 = !activeInHierarchy2;
					object obj2 = !flag2;
					if (obj2 == null)
					{
						if ((object)NumericKeyboard_ToggleB == null)
						{
							goto IL_05c2;
						}
						if (!NumericKeyboard_ToggleB.activeInHierarchy)
						{
							return;
						}
					}
					if ((object)NumericKeyboard_ToggleA != null)
					{
						if (NumericKeyboard_ToggleA.activeInHierarchy)
						{
							if ((object)NumericKeyboard_ToggleA != null)
							{
								NumericKeyboard_ToggleA.SetActive(value: false);
								numericKeyboard_ToggleB = NumericKeyboard_ToggleB;
								if ((object)NumericKeyboard_ToggleB != null)
								{
									active = true;
									goto IL_0679;
								}
							}
						}
						else if ((object)NumericKeyboard_ToggleA != null)
						{
							NumericKeyboard_ToggleA.SetActive(value: true);
							numericKeyboard_ToggleB = NumericKeyboard_ToggleB;
							if ((object)NumericKeyboard_ToggleB != null)
							{
								active = false;
								goto IL_0679;
							}
						}
					}
				}
			}
		}
		goto IL_05c2;
		IL_05c2:
		NullReferenceException ex = new NullReferenceException();
		goto IL_05d0;
		IL_0087:
		GameObject alphaKeyboard_ToggleB;
		bool active2;
		if ((object)AlphaKeyboard_ToggleA != null)
		{
			if (AlphaKeyboard_ToggleA.activeInHierarchy)
			{
				if ((object)AlphaKeyboard_ToggleA != null)
				{
					AlphaKeyboard_ToggleA.SetActive(value: false);
					alphaKeyboard_ToggleB = AlphaKeyboard_ToggleB;
					if ((object)AlphaKeyboard_ToggleB != null)
					{
						active2 = true;
						goto IL_05f6;
					}
				}
			}
			else if ((object)AlphaKeyboard_ToggleA != null)
			{
				AlphaKeyboard_ToggleA.SetActive(value: true);
				alphaKeyboard_ToggleB = AlphaKeyboard_ToggleB;
				if ((object)AlphaKeyboard_ToggleB != null)
				{
					active2 = false;
					goto IL_05f6;
				}
			}
		}
		goto IL_05c2;
		IL_05f6:
		alphaKeyboard_ToggleB.SetActive(active2);
		GameObject[] alphaKeyboard_SelectableOnToggle = AlphaKeyboard_SelectableOnToggle;
		if (AlphaKeyboard_SelectableOnToggle == null)
		{
			goto IL_05c2;
		}
		object obj3 = alphaKeyboard_SelectableOnToggle.Length;
		if (alphaKeyboard_SelectableOnToggle.Length < 1)
		{
			return;
		}
		object obj4 = 0;
		object obj5 = 0;
		while (true)
		{
			bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
			object obj6 = !flag3;
			if (obj6 != null)
			{
				break;
			}
			object obj7 = (object)AlphaKeyboard_SelectableOnToggle + obj4;
			// not recovered: Unmanaged memory load: [v157 @ X8_v9+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v157 @ X8_v9+20]
				if (((GameObject)0).activeInHierarchy)
				{
					bool flag4 = obj5 == null;
					object obj8 = !flag4;
					if (obj8 == null)
					{
						obj5 = 1;
					}
					EventSystem current = EventSystem.current;
					if ((object)current == null)
					{
						goto IL_05c2;
					}
					// not recovered: Unmanaged memory load: [v157 @ X8_v9+20]
					current.SetSelectedGameObject((GameObject)0);
				}
				obj3 = alphaKeyboard_SelectableOnToggle.Length;
				obj4++;
				if ((nint)obj4 >= alphaKeyboard_SelectableOnToggle.Length)
				{
					return;
				}
				continue;
			}
			goto IL_05c2;
		}
		goto IL_05d0;
		IL_05d0:
		throw new IndexOutOfRangeException();
		IL_0679:
		numericKeyboard_ToggleB.SetActive(active);
		GameObject[] numericKeyboard_SelectableOnToggle = NumericKeyboard_SelectableOnToggle;
		if (NumericKeyboard_SelectableOnToggle == null)
		{
			goto IL_05c2;
		}
		object obj9 = numericKeyboard_SelectableOnToggle.Length;
		if (numericKeyboard_SelectableOnToggle.Length < 1)
		{
			return;
		}
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9);
			object obj12 = !flag5;
			if (obj12 != null)
			{
				break;
			}
			object obj13 = (object)NumericKeyboard_SelectableOnToggle + obj10;
			// not recovered: Unmanaged memory load: [v160 @ X8_v17+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v160 @ X8_v17+20]
				if (((GameObject)0).activeInHierarchy)
				{
					bool flag6 = obj11 == null;
					object obj14 = !flag6;
					if (obj14 == null)
					{
						obj11 = 1;
					}
					EventSystem current2 = EventSystem.current;
					if ((object)current2 == null)
					{
						goto IL_05c2;
					}
					// not recovered: Unmanaged memory load: [v160 @ X8_v17+20]
					current2.SetSelectedGameObject((GameObject)0);
				}
				obj9 = numericKeyboard_SelectableOnToggle.Length;
				obj10++;
				if ((nint)obj10 >= numericKeyboard_SelectableOnToggle.Length)
				{
					return;
				}
				continue;
			}
			goto IL_05c2;
		}
		goto IL_05d0;
	}

	[Token(Token = "0x600036C")]
	[Address(RVA = "0x1C33730", Offset = "0x1C2F730", Length = "0x50")]
	public void KeyboardCompleted()
	{
		KeyboardPanel.SetActive(value: false);
		OnKeyboardCompleted keyboardCallback = KeyboardCallback;
		if (KeyboardCallback != null)
		{
			InputField keyboardInput = KeyboardInput;
			string text = keyboardInput.m_Text;
			IntPtr method_code = ((Delegate)keyboardCallback).method_code;
			IntPtr method = ((Delegate)keyboardCallback).method;
			IntPtr invoke_impl = ((Delegate)keyboardCallback).invoke_impl;
			// not recovered: Indirect jump: v42 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x600036D")]
	[Address(RVA = "0x1C33A30", Offset = "0x1C2FA30", Length = "0x34")]
	public UIKeyboard()
	{
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v8 @ X8_v3+98]
		object obj2 = 0;
		object obj3 = this + 112;
		obj3 = obj2;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
