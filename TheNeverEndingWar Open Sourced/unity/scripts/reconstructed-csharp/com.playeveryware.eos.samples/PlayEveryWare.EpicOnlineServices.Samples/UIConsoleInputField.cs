using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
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
		InputField inputField = InputField;
		// not recovered: Unmanaged memory load: [3CE4A10]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE50A0]
		object obj2 = 0;
		UnityAction<System.__Canon> call = new UnityAction<System.__Canon>(this, (IntPtr)obj2);
		((UnityEvent<System.__Canon>)(object)inputField.m_OnDidEndEdit).AddListener(call);
		InputField inputField2 = InputField;
		// not recovered: Unmanaged memory load: [3CE5098]
		object obj3 = 0;
		UnityAction<System.__Canon> call2 = new UnityAction<System.__Canon>(this, (IntPtr)obj3);
		((UnityEvent<System.__Canon>)(object)inputField2.m_OnValueChanged).AddListener(call2);
	}

	[Token(Token = "0x60004F3")]
	[Address(RVA = "0x1C4D07C", Offset = "0x1C4907C", Length = "0x78")]
	private void Update()
	{
		if (~(releaseFocus ? 1u : 0u) == 0)
		{
			releaseFocus = false;
			IntPtr intPtr = default;
			OnEndEdit((string)(nint)intPtr);
		}
		InputField inputField = InputField;
		if (inputField.m_Keyboard != null)
		{
			TouchScreenKeyboard.Status status = inputField.m_Keyboard.status;
			bool flag = prevKeyboardStatus == TouchScreenKeyboard.Status.Visible;
			object obj = !flag;
			if (obj == null && status != TouchScreenKeyboard.Status.Visible)
			{
				releaseFocus = true;
			}
			if (status == TouchScreenKeyboard.Status.Canceled && prevKeyboardStatus != TouchScreenKeyboard.Status.Canceled)
			{
				keepOldTextInField = true;
			}
			prevKeyboardStatus = status;
		}
	}

	[Token(Token = "0x60004F4")]
	[Address(RVA = "0x1C4D278", Offset = "0x1C49278", Length = "0x3C")]
	private void OnEdit(string currentText)
	{
		object obj = this + 72;
		object obj2 = this + 80;
		obj2 = obj;
		// not recovered: Method not found @1833880
		obj = currentText;
		// not recovered: Method not found @1833880
		SelectableStateHandler.NotifySelectableUpdate();
	}

	[Token(Token = "0x60004F5")]
	[Address(RVA = "0x1C4D0F4", Offset = "0x1C490F4", Length = "0x184")]
	public void OnEndEdit(string value)
	{
		EventSystem current = EventSystem.current;
		bool flag = current != null;
		bool flag2 = !flag;
		object obj = 0;
		if (!flag2)
		{
			EventSystem current2 = EventSystem.current;
			bool flag3 = (byte)(~(current2.m_SelectionGuard ? 1u : 0u)) != 0;
			object obj2 = !flag3;
			obj = 0;
			if (obj2 == null)
			{
				EventSystem current3 = EventSystem.current;
				bool flag4 = current3.m_CurrentSelected != null;
				bool flag5 = !flag4;
				obj = 0;
				if (!flag5)
				{
					EventSystem current4 = EventSystem.current;
					GameObject gameObject = InputFieldButton.gameObject;
					bool flag6 = current4.m_CurrentSelected != gameObject;
					bool flag7 = !flag6;
					obj = 0;
					if (!flag7)
					{
						EventSystem current5 = EventSystem.current;
						GameObject selectedGameObject = InputFieldButton.gameObject;
						current5.SetSelectedGameObject(selectedGameObject);
						obj = 0;
					}
				}
			}
		}
		if (~(keepOldTextInField ? 1u : 0u) == 0)
		{
			bool flag8 = string.IsNullOrEmpty(oldEditText);
			bool flag9 = !flag8;
			object obj3 = !flag9;
			if (obj3 == null)
			{
				object obj4 = this + 72;
				obj4 = oldEditText;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v107 @ X20_v11-18]
				((InputField)0).text = oldEditText;
				keepOldTextInField = false;
			}
		}
		SelectableStateHandler.NotifySelectableUpdate();
	}

	[Token(Token = "0x60004F6")]
	[Address(RVA = "0x1C4D2B4", Offset = "0x1C492B4", Length = "0x148")]
	public void InputFieldOnClick()
	{
		EventSystem current = EventSystem.current;
		bool flag = current == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		EventSystem current2 = EventSystem.current;
		bool flag3 = current2.m_CurrentSelected == null;
		bool flag4 = !flag3;
		object obj2 = !flag4;
		if (obj2 != null)
		{
			return;
		}
		EventSystem current3 = EventSystem.current;
		GameObject gameObject = InputField.gameObject;
		if (current3.m_CurrentSelected == gameObject)
		{
			return;
		}
		bool flag5 = InputUtility.WasGamepadUsedLastFrame();
		bool flag6 = !flag5;
		object obj3 = !flag6;
		if (obj3 == null)
		{
			bool flag7 = InputUtility.WasKeyboardUsedLastFrame();
			bool flag8 = !flag7;
			object obj4 = !flag8;
			if (obj4 == null && !InputUtility.WasMouseUsedLastFrame())
			{
				return;
			}
		}
		EventSystem current4 = EventSystem.current;
		GameObject selectedGameObject = InputField.gameObject;
		current4.SetSelectedGameObject(selectedGameObject);
	}

	[Token(Token = "0x60004F7")]
	[Address(RVA = "0x1C4D44C", Offset = "0x1C4944C", Length = "0x74")]
	private void OnKeyboardCompleted(string result)
	{
		InputField.text = result;
		InputField inputField = InputField;
		((UnityEvent<System.__Canon>)(object)inputField.m_OnDidEndEdit).Invoke((System.__Canon)(object)result);
	}

	[Token(Token = "0x60004F8")]
	[Address(RVA = "0x1C4D4C0", Offset = "0x1C494C0", Length = "0xA8")]
	public unsafe void FieldCannotBeEmptyValidator(SelectableStateHandler toUpdate)
	{
		InputField inputField = InputField;
		string newTooltipText;
		SelectableStateHandler.InteractableState state;
		bool shouldBeInteractable;
		SelectableStateHandler.InteractableState interactableState;
		if (string.IsNullOrEmpty(inputField.m_Text))
		{
			newTooltipText = CannotBeEmptyMessage;
			state = (SelectableStateHandler.InteractableState)0;
			shouldBeInteractable = false;
			interactableState = (SelectableStateHandler.InteractableState)(&state);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj = 0;
			newTooltipText = (string)obj;
			state = (SelectableStateHandler.InteractableState)0;
			shouldBeInteractable = true;
			interactableState = (SelectableStateHandler.InteractableState)(&state);
		}
		System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)interactableState, new SelectableStateHandler.InteractableState(shouldBeInteractable, newTooltipText));
		toUpdate.State = state;
	}

	[Token(Token = "0x60004F9")]
	[Address(RVA = "0x1C4D568", Offset = "0x1C49568", Length = "0x60")]
	public UIConsoleInputField()
	{
		// not recovered: Unmanaged memory load: [3CE50A8]
		object obj = 0;
		object obj2 = this + 32;
		obj2 = obj;
		// not recovered: Method not found @1833880
		prevKeyboardStatus = TouchScreenKeyboard.Status.Done;
		base._002Ector();
	}
}
