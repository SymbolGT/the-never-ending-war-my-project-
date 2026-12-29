using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x200007E")]
public class UICameraPanel : UIBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200007F")]
	private sealed class _003CDelayUpdate_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000221")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000222")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000223")]
		[FieldOffset(Offset = "0x20")]
		public UICameraPanel _003C_003E4__this;

		[Token(Token = "0x1700001E")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x600032E")]
			[Address(RVA = "0x1C307CC", Offset = "0x1C2C7CC", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[Token(Token = "0x1700001F")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000330")]
			[Address(RVA = "0x1C3080C", Offset = "0x1C2C80C", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x600032B")]
		[Address(RVA = "0x1C306B8", Offset = "0x1C2C6B8", Length = "0x28")]
		public _003CDelayUpdate_003Ed__11(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		[Token(Token = "0x600032C")]
		[Address(RVA = "0x1C30744", Offset = "0x1C2C744", Length = "0x4")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x600032D")]
		[Address(RVA = "0x1C30748", Offset = "0x1C2C748", Length = "0x84")]
		private bool MoveNext()
		{
			UICameraPanel uICameraPanel = _003C_003E4__this;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					_003C_003E1__state = -1;
					if ((object)_003C_003E4__this == null)
					{
						goto IL_00fc;
					}
					_003C_003E4__this.UpdateCamera();
					uICameraPanel.updatePending = false;
				}
			}
			else
			{
				_003C_003E1__state = -1;
				if ((object)_003C_003E4__this == null)
				{
					goto IL_00fc;
				}
				uICameraPanel.updatePending = true;
				object obj = this + 24;
				obj = 0;
				// not recovered: Method not found @1833880
				_ = 1;
			}
			return _003C_003E1__state == 0;
			IL_00fc:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600032F")]
		[Address(RVA = "0x1C307D4", Offset = "0x1C2C7D4", Length = "0x38")]
		void IEnumerator.Reset()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}
	}

	[Token(Token = "0x400021E")]
	[FieldOffset(Offset = "0x20")]
	public Camera TargetCamera;

	[Token(Token = "0x400021F")]
	[FieldOffset(Offset = "0x28")]
	private Vector3[] corners;

	[Token(Token = "0x4000220")]
	[FieldOffset(Offset = "0x30")]
	private bool updatePending;

	[Token(Token = "0x6000321")]
	[Address(RVA = "0x1C30480", Offset = "0x1C2C480", Length = "0x4")]
	protected override void OnEnable()
	{
		UpdateCameraDelayed();
	}

	[Token(Token = "0x6000322")]
	[Address(RVA = "0x1C304D4", Offset = "0x1C2C4D4", Length = "0x4")]
	protected override void OnRectTransformDimensionsChange()
	{
		UpdateCameraDelayed();
	}

	[Token(Token = "0x6000323")]
	[Address(RVA = "0x1C304D8", Offset = "0x1C2C4D8", Length = "0x4")]
	protected override void OnCanvasHierarchyChanged()
	{
		UpdateCameraDelayed();
	}

	[Token(Token = "0x6000324")]
	[Address(RVA = "0x1C304DC", Offset = "0x1C2C4DC", Length = "0x4")]
	protected override void OnDidApplyAnimationProperties()
	{
		UpdateCameraDelayed();
	}

	[Token(Token = "0x6000325")]
	[Address(RVA = "0x1C304E0", Offset = "0x1C2C4E0", Length = "0x4")]
	protected override void OnTransformParentChanged()
	{
		UpdateCameraDelayed();
	}

	[Token(Token = "0x6000326")]
	[Address(RVA = "0x1C304E4", Offset = "0x1C2C4E4", Length = "0x4")]
	protected override void OnCanvasGroupChanged()
	{
		UpdateCameraDelayed();
	}

	[Token(Token = "0x6000327")]
	[Address(RVA = "0x1C304E8", Offset = "0x1C2C4E8", Length = "0x164")]
	private void UpdateCamera()
	{
		Transform transform = base.transform;
		// not recovered: Unmanaged memory load: [3CE4348]
		object obj = 0;
		if (transform == obj)
		{
			((RectTransform)transform).GetWorldCorners(corners);
			Vector3[] array = corners;
			if (array.Length != 0)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v194 @ X11_v5+98]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v75 @ X10_v2 (UnityEngine.Vector3[])+20]
				Vector3 vector = (Vector3)0;
				object obj5 = obj4 * 63;
				object obj6 = 0;
				while (true)
				{
					bool flag = array.Length < 3;
					object obj7 = !flag;
					object obj8 = array.Length - 3;
					bool flag2 = obj8 == null;
					object obj9 = ~obj7;
					object obj10 = obj9 | flag2;
					if (obj10 != null)
					{
						break;
					}
					object obj11 = vector - obj5;
					object obj12 = vector + obj5;
					obj6 += 12;
					// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
					// not recovered: Not implemented instruction: "Instruction BIF not yet implemented."
					// not recovered: Not implemented instruction: "Instruction BIF not yet implemented."
					object obj13 = obj12 - obj11;
					obj5 = obj13 * 63;
					vector = (Vector3)(obj11 + obj5);
					if ((nint)obj6 == 36)
					{
						int width = Screen.width;
						int height = Screen.height;
						object obj14 = vector - obj5;
						// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
						Rect rect = (Rect)(obj14 / obj13);
						TargetCamera.rect = rect;
						return;
					}
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000328")]
	[Address(RVA = "0x1C30484", Offset = "0x1C2C484", Length = "0x50")]
	private void UpdateCameraDelayed()
	{
		bool flag = (byte)(~(updatePending ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null)
		{
			GameObject gameObject = base.gameObject;
			if (gameObject.activeInHierarchy)
			{
				IEnumerator routine = DelayUpdate();
				Coroutine coroutine = StartCoroutine(routine);
			}
		}
	}

	[IteratorStateMachine(typeof(_003CDelayUpdate_003Ed__11))]
	[Token(Token = "0x6000329")]
	[Address(RVA = "0x1C3064C", Offset = "0x1C2C64C", Length = "0x6C")]
	private IEnumerator DelayUpdate()
	{
		// not recovered: Unmanaged memory load: [3CE4350]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x600032A")]
	[Address(RVA = "0x1C306E0", Offset = "0x1C2C6E0", Length = "0x64")]
	public UICameraPanel()
	{
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = this + 40;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
