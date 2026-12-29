using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200007C")]
public class SelectableStateHandler : MonoBehaviour
{
	[Token(Token = "0x200007D")]
	public struct InteractableState
	{
		[Token(Token = "0x400021C")]
		[FieldOffset(Offset = "0x0")]
		public bool Interactable;

		[Token(Token = "0x400021D")]
		[FieldOffset(Offset = "0x8")]
		public string TooltipText;

		[Token(Token = "0x6000320")]
		[Address(RVA = "0x1C30470", Offset = "0x1C2C470", Length = "0x10")]
		public unsafe InteractableState(bool shouldBeInteractable, string newTooltipText = "")
		{
			Interactable = shouldBeInteractable;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = newTooltipText;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x4000217")]
	[FieldOffset(Offset = "0x20")]
	private InteractableState _state;

	[CompilerGenerated]
	[Token(Token = "0x4000218")]
	private static Action m_StateUpdated;

	[SerializeField]
	[Token(Token = "0x4000219")]
	[FieldOffset(Offset = "0x30")]
	private UnityEvent<SelectableStateHandler> EventToUpdateState;

	[SerializeReference]
	[Token(Token = "0x400021A")]
	[FieldOffset(Offset = "0x38")]
	private UITooltip attachedTooltip;

	[SerializeReference]
	[Token(Token = "0x400021B")]
	[FieldOffset(Offset = "0x40")]
	private Selectable attachedSelectable;

	[Token(Token = "0x1700001D")]
	public InteractableState State
	{
		[Token(Token = "0x6000316")]
		[Address(RVA = "0x1C2FF40", Offset = "0x1C2BF40", Length = "0xC")]
		get
		{
			return _state;
		}
		[Token(Token = "0x6000317")]
		[Address(RVA = "0x1C2FF4C", Offset = "0x1C2BF4C", Length = "0x24")]
		set
		{
			_state = value;
			object obj = this + 40;
			IntPtr intPtr = default;
			obj = (nint)intPtr;
			// not recovered: Method not found @1833880
			ApplySelectableStateChange();
		}
	}

	[Token(Token = "0x14000005")]
	private static event Action StateUpdated
	{
		[CompilerGenerated]
		[Token(Token = "0x6000318")]
		[Address(RVA = "0x1C30060", Offset = "0x1C2C060", Length = "0xD8")]
		add
		{
			// not recovered: Unmanaged memory load: [3CE4330]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj4 = 0;
			Delegate obj5 = (Delegate)obj3;
			Delegate obj9 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Combine(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj8 = (((object)obj9 != obj5) ? obj9 : obj5);
				// not recovered: Method not found @1835088
				bool flag = (object)obj8 != obj5;
				obj5 = obj8;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x6000319")]
		[Address(RVA = "0x1C30138", Offset = "0x1C2C138", Length = "0xD8")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CE4330]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj4 = 0;
			Delegate obj5 = (Delegate)obj3;
			Delegate obj9 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Remove(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj8 = (((object)obj9 != obj5) ? obj9 : obj5);
				// not recovered: Method not found @1835088
				bool flag = (object)obj8 != obj5;
				obj5 = obj8;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x600031A")]
	[Address(RVA = "0x1C30210", Offset = "0x1C2C210", Length = "0x84")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4338]
		object obj2 = 0;
		Action value = new Action(this, (IntPtr)obj2);
		StateUpdated += value;
		UpdateSelectableState();
	}

	[Token(Token = "0x600031B")]
	[Address(RVA = "0x1C302E8", Offset = "0x1C2C2E8", Length = "0x7C")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4338]
		object obj2 = 0;
		Action value = new Action(this, (IntPtr)obj2);
		StateUpdated -= value;
	}

	[Token(Token = "0x600031C")]
	[Address(RVA = "0x1C30294", Offset = "0x1C2C294", Length = "0x54")]
	public void UpdateSelectableState()
	{
		((UnityEvent<System.__Canon>)(object)EventToUpdateState).Invoke((System.__Canon)(object)this);
	}

	[Token(Token = "0x600031D")]
	[Address(RVA = "0x1C2FF70", Offset = "0x1C2BF70", Length = "0xF0")]
	private void ApplySelectableStateChange()
	{
		if (attachedTooltip != null)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.SelectableStateHandler)+28]
			object obj4;
			if (string.IsNullOrEmpty((string)0))
			{
				// not recovered: Unmanaged memory load: [3CE0FF0]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v85 @ X8_v10+98]
				object obj3 = 0;
				obj4 = obj3;
			}
			else
			{
				// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.SelectableStateHandler)+28]
				obj4 = 0;
			}
			attachedTooltip.Hide();
			object obj5 = attachedTooltip + 32;
			obj5 = obj4;
			// not recovered: Method not found @1833880
		}
		if (attachedSelectable != null)
		{
			bool interactable = (byte)(_state & 1) != 0;
			attachedSelectable.interactable = interactable;
		}
	}

	[Token(Token = "0x600031E")]
	[Address(RVA = "0x1C30390", Offset = "0x1C2C390", Length = "0x64")]
	public static void NotifySelectableUpdate()
	{
		// not recovered: Unmanaged memory load: [3CE4330]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		object obj4 = obj3;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v37 @ X8_v5+40]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v37 @ X8_v5+28]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v37 @ X8_v5+18]
			object obj7 = 0;
			// not recovered: Indirect jump: v43 @ X2_v1 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x600031F")]
	[Address(RVA = "0x1C303F4", Offset = "0x1C2C3F4", Length = "0x7C")]
	public unsafe SelectableStateHandler()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		object obj3 = default;
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8));
		// not recovered: Method not found @1833880
		object obj4 = this + 40;
		_state = (InteractableState)0;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
