using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2ILInjected;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000A7")]
public class UIMemberEntry : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x20000A8")]
	private struct _003CChangePTTKeyButtonOnClick_003Ed__21 : IAsyncStateMachine
	{
		[Token(Token = "0x400030F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000310")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000311")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public UIMemberEntry _003C_003E4__this;

		[Token(Token = "0x4000312")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private Text _003CPTTtext_003E5__2;

		[Token(Token = "0x4000313")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

		[Token(Token = "0x6000430")]
		[Address(RVA = "0x1C4091C", Offset = "0x1C3C91C", Length = "0x75C")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000431")]
		[Address(RVA = "0x1C41078", Offset = "0x1C3D078", Length = "0xC")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x4000300")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	public Text MemberNameText;

	[Token(Token = "0x4000301")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
	public Text IsTalkingText;

	[Token(Token = "0x4000302")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
	public Button MuteButton;

	[Token(Token = "0x4000303")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
	public Button KickButton;

	[Token(Token = "0x4000304")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
	public Button Promotebutton;

	[Token(Token = "0x4000305")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
	public Toggle EnablePressToTalkToggle;

	[Token(Token = "0x4000306")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
	public bool PressToTalkEnabled;

	[Token(Token = "0x4000307")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x58")]
	public Button ChangePTTKeyButton;

	[Token(Token = "0x4000308")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x60")]
	private KeyCode PTTKey;

	[Token(Token = "0x4000309")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x68")]
	public Action<ProductUserId> MuteOnClick;

	[Token(Token = "0x400030A")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x70")]
	public Action<ProductUserId> KickOnClick;

	[Token(Token = "0x400030B")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x78")]
	public Action<ProductUserId> PromoteOnClick;

	[Token(Token = "0x400030C")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x80")]
	public Action<ProductUserId> EnablePressToTalkOnClick;

	[HideInInspector]
	[Token(Token = "0x400030D")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x88")]
	public string MemberName;

	[HideInInspector]
	[Token(Token = "0x400030E")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x90")]
	public ProductUserId ProductUserId;

	[Token(Token = "0x6000427")]
	[Address(RVA = "0x1C3FE3C", Offset = "0x1C3BE3C", Length = "0x138")]
	public void UpdateMemberData(LobbyMember Member)
	{
	}

	[Token(Token = "0x6000428")]
	[Address(RVA = "0x1C3FF74", Offset = "0x1C3BF74", Length = "0x664")]
	public void UpdateUI()
	{
	}

	[Token(Token = "0x6000429")]
	[Address(RVA = "0x1C4061C", Offset = "0x1C3C61C", Length = "0x90")]
	public void MemberEntryMuteButtonOnClick()
	{
	}

	[Token(Token = "0x600042A")]
	[Address(RVA = "0x1C406AC", Offset = "0x1C3C6AC", Length = "0x90")]
	public void MemberEntryKickButtonOnClick()
	{
	}

	[Token(Token = "0x600042B")]
	[Address(RVA = "0x1C4073C", Offset = "0x1C3C73C", Length = "0x90")]
	public void MemberEntryPromoteButtonOnClick()
	{
	}

	[Token(Token = "0x600042C")]
	[Address(RVA = "0x1C407CC", Offset = "0x1C3C7CC", Length = "0x90")]
	public void MemberEntryEnablePressToTalkToggleOnClick()
	{
	}

	[AsyncStateMachine(typeof(_003CChangePTTKeyButtonOnClick_003Ed__21))]
	[Token(Token = "0x600042D")]
	[Address(RVA = "0x1C4085C", Offset = "0x1C3C85C", Length = "0x7C")]
	public void ChangePTTKeyButtonOnClick()
	{
	}

	[Token(Token = "0x600042E")]
	[Address(RVA = "0x1C405D8", Offset = "0x1C3C5D8", Length = "0x44")]
	private bool HasPlatformMicrophonePermission()
	{
		return false;
	}

	[Token(Token = "0x600042F")]
	[Address(RVA = "0x1C408D8", Offset = "0x1C3C8D8", Length = "0x44")]
	public UIMemberEntry()
	{
	}
}
