using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200007C")]
public class SelectableStateHandler : MonoBehaviour
{
	[Token(Token = "0x200007D")]
	public struct InteractableState(bool shouldBeInteractable, string newTooltipText = "")
	{
		[Token(Token = "0x400021C")]
		[FieldOffset(Offset = "0x0")]
		public bool Interactable = false;

		[Token(Token = "0x400021D")]
		[FieldOffset(Offset = "0x8")]
		public string TooltipText = null;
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
			return default;
		}
		[Token(Token = "0x6000317")]
		[Address(RVA = "0x1C2FF4C", Offset = "0x1C2BF4C", Length = "0x24")]
		set
		{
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
		}
		[CompilerGenerated]
		[Token(Token = "0x6000319")]
		[Address(RVA = "0x1C30138", Offset = "0x1C2C138", Length = "0xD8")]
		remove
		{
		}
	}

	[Token(Token = "0x600031A")]
	[Address(RVA = "0x1C30210", Offset = "0x1C2C210", Length = "0x84")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600031B")]
	[Address(RVA = "0x1C302E8", Offset = "0x1C2C2E8", Length = "0x7C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600031C")]
	[Address(RVA = "0x1C30294", Offset = "0x1C2C294", Length = "0x54")]
	public void UpdateSelectableState()
	{
	}

	[Token(Token = "0x600031D")]
	[Address(RVA = "0x1C2FF70", Offset = "0x1C2BF70", Length = "0xF0")]
	private void ApplySelectableStateChange()
	{
	}

	[Token(Token = "0x600031E")]
	[Address(RVA = "0x1C30390", Offset = "0x1C2C390", Length = "0x64")]
	public static void NotifySelectableUpdate()
	{
	}

	[Token(Token = "0x600031F")]
	[Address(RVA = "0x1C303F4", Offset = "0x1C2C3F4", Length = "0x7C")]
	public SelectableStateHandler()
	{
	}
}
