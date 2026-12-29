using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[RequireComponent(typeof(Selectable))]
[Token(Token = "0x2000091")]
public class UITooltip : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IDeselectHandler
{
	[CompilerGenerated]
	[Token(Token = "0x2000092")]
	private sealed class _003CShowTooltipWithDelay_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000283")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000284")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000285")]
		[FieldOffset(Offset = "0x20")]
		public float delay;

		[Token(Token = "0x4000286")]
		[FieldOffset(Offset = "0x28")]
		public UITooltip _003C_003E4__this;

		[Token(Token = "0x17000022")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x600039A")]
			[Address(RVA = "0x1C35304", Offset = "0x1C31304", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[Token(Token = "0x17000023")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x600039C")]
			[Address(RVA = "0x1C35344", Offset = "0x1C31344", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000397")]
		[Address(RVA = "0x1C35004", Offset = "0x1C31004", Length = "0x28")]
		public _003CShowTooltipWithDelay_003Ed__13(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		[Token(Token = "0x6000398")]
		[Address(RVA = "0x1C35048", Offset = "0x1C31048", Length = "0x4")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x6000399")]
		[Address(RVA = "0x1C3504C", Offset = "0x1C3104C", Length = "0x10C")]
		private bool MoveNext()
		{
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					_003C_003E1__state = -1;
					// not recovered: Unmanaged memory load: [3CE44D8]
					object obj = 0;
					object obj2 = obj;
					// not recovered: Unmanaged memory load: [v127 @ X8_v11+98]
					object obj3 = 0;
					if (obj3 != null)
					{
						((UITooltipManager)obj3).ShowTooltip(_003C_003E4__this);
						if ((object)_003C_003E4__this != null)
						{
							object obj4 = _003C_003E4__this + 48;
							obj4 = 0;
							// not recovered: Method not found @1833880
							goto IL_011f;
						}
					}
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4DC8]
				object obj5 = 0;
				_003C_003E1__state = -1;
				WaitForSeconds waitForSeconds = new WaitForSeconds(delay);
				object obj6 = this + 24;
				obj6 = waitForSeconds;
				// not recovered: Method not found @1833880
				_003C_003E1__state = 1;
			}
			goto IL_011f;
			IL_011f:
			return _003C_003E1__state == 0;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600039B")]
		[Address(RVA = "0x1C3530C", Offset = "0x1C3130C", Length = "0x38")]
		void IEnumerator.Reset()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}
	}

	[SerializeField]
	[Tooltip("String that will appear in tooltip box.")]
	[Token(Token = "0x400027F")]
	[FieldOffset(Offset = "0x20")]
	private string text;

	[SerializeField]
	[Tooltip("Side of object on which to place tooltip. Auto selects side with most screen area.")]
	[Token(Token = "0x4000280")]
	[FieldOffset(Offset = "0x28")]
	private UITooltipPosition position;

	[Tooltip("Maximum width of tooltip. -1 to fit screen.")]
	[Token(Token = "0x4000281")]
	[FieldOffset(Offset = "0x2C")]
	public float PreferredWidth = -1f;

	[Token(Token = "0x4000282")]
	[FieldOffset(Offset = "0x30")]
	private Coroutine tooltipTimer;

	[Token(Token = "0x17000020")]
	public string Text
	{
		[Token(Token = "0x600038B")]
		[Address(RVA = "0x1C34C5C", Offset = "0x1C30C5C", Length = "0x8")]
		get
		{
			return text;
		}
		[Token(Token = "0x600038C")]
		[Address(RVA = "0x1C30364", Offset = "0x1C2C364", Length = "0x2C")]
		set
		{
			Hide();
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000021")]
	public UITooltipPosition Position
	{
		[Token(Token = "0x600038D")]
		[Address(RVA = "0x1C34D48", Offset = "0x1C30D48", Length = "0x8")]
		get
		{
			return position;
		}
		[Token(Token = "0x600038E")]
		[Address(RVA = "0x1C34D50", Offset = "0x1C30D50", Length = "0x24")]
		set
		{
			Hide();
			position = value;
		}
	}

	[Token(Token = "0x600038F")]
	[Address(RVA = "0x1C34C64", Offset = "0x1C30C64", Length = "0xE4")]
	private void Hide()
	{
		// not recovered: Unmanaged memory load: [3CE44D8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
		object obj3 = 0;
		if ((UnityEngine.Object)obj3 != null)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v81 @ X8_v9+98]
			object obj5 = 0;
			((UITooltipManager)obj5).HideTooltip(this);
		}
	}

	[Token(Token = "0x6000390")]
	[Address(RVA = "0x1C34E2C", Offset = "0x1C30E2C", Length = "0x118")]
	public void OnPointerEnter(PointerEventData eventData)
	{
		// not recovered: Unmanaged memory load: [3CE44D8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
		object obj3 = 0;
		if ((UnityEngine.Object)obj3 != null && !string.IsNullOrEmpty(text))
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v112 @ X8_v9+98]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v98 @ X8_v11+40]
			IEnumerator routine = ShowTooltipWithDelay(0f);
			Coroutine coroutine = StartCoroutine(routine);
			object obj7 = this + 48;
			obj7 = coroutine;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000391")]
	[Address(RVA = "0x1C34FC0", Offset = "0x1C30FC0", Length = "0x44")]
	public void OnPointerExit(PointerEventData eventData)
	{
		object obj = this + 48;
		if (obj != null)
		{
			StopCoroutine((Coroutine)obj);
			tooltipTimer = null;
			// not recovered: Method not found @1833880
		}
		Hide();
	}

	[IteratorStateMachine(typeof(_003CShowTooltipWithDelay_003Ed__13))]
	[Token(Token = "0x6000392")]
	[Address(RVA = "0x1C34F44", Offset = "0x1C30F44", Length = "0x7C")]
	private IEnumerator ShowTooltipWithDelay(float delay)
	{
		// not recovered: Unmanaged memory load: [3CE44E0]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 40;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000393")]
	[Address(RVA = "0x1C3502C", Offset = "0x1C3102C", Length = "0x4")]
	public void OnDeselect(BaseEventData eventData)
	{
		Hide();
	}

	[Token(Token = "0x6000394")]
	[Address(RVA = "0x1C35030", Offset = "0x1C31030", Length = "0x4")]
	public void OnDisable()
	{
		Hide();
	}

	[Token(Token = "0x6000395")]
	[Address(RVA = "0x1C35034", Offset = "0x1C31034", Length = "0x4")]
	public void OnDestroy()
	{
		Hide();
	}

	[Token(Token = "0x6000396")]
	[Address(RVA = "0x1C35038", Offset = "0x1C31038", Length = "0x10")]
	public UITooltip()
	{
	}
}
