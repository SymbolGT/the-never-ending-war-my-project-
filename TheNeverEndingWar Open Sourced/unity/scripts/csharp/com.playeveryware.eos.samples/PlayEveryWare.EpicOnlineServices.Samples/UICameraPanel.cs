using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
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
				return null;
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
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x600032B")]
		[Address(RVA = "0x1C306B8", Offset = "0x1C2C6B8", Length = "0x28")]
		public _003CDelayUpdate_003Ed__11(int _003C_003E1__state)
		{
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
			return false;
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
	}

	[Token(Token = "0x6000322")]
	[Address(RVA = "0x1C304D4", Offset = "0x1C2C4D4", Length = "0x4")]
	protected override void OnRectTransformDimensionsChange()
	{
	}

	[Token(Token = "0x6000323")]
	[Address(RVA = "0x1C304D8", Offset = "0x1C2C4D8", Length = "0x4")]
	protected override void OnCanvasHierarchyChanged()
	{
	}

	[Token(Token = "0x6000324")]
	[Address(RVA = "0x1C304DC", Offset = "0x1C2C4DC", Length = "0x4")]
	protected override void OnDidApplyAnimationProperties()
	{
	}

	[Token(Token = "0x6000325")]
	[Address(RVA = "0x1C304E0", Offset = "0x1C2C4E0", Length = "0x4")]
	protected override void OnTransformParentChanged()
	{
	}

	[Token(Token = "0x6000326")]
	[Address(RVA = "0x1C304E4", Offset = "0x1C2C4E4", Length = "0x4")]
	protected override void OnCanvasGroupChanged()
	{
	}

	[Token(Token = "0x6000327")]
	[Address(RVA = "0x1C304E8", Offset = "0x1C2C4E8", Length = "0x164")]
	private void UpdateCamera()
	{
	}

	[Token(Token = "0x6000328")]
	[Address(RVA = "0x1C30484", Offset = "0x1C2C484", Length = "0x50")]
	private void UpdateCameraDelayed()
	{
	}

	[IteratorStateMachine(typeof(_003CDelayUpdate_003Ed__11))]
	[Token(Token = "0x6000329")]
	[Address(RVA = "0x1C3064C", Offset = "0x1C2C64C", Length = "0x6C")]
	private IEnumerator DelayUpdate()
	{
		return null;
	}

	[Token(Token = "0x600032A")]
	[Address(RVA = "0x1C306E0", Offset = "0x1C2C6E0", Length = "0x64")]
	public UICameraPanel()
	{
	}
}
