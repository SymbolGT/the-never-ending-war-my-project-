using System;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000097")]
public class UICustomInviteEntry : MonoBehaviour
{
	[Token(Token = "0x4000296")]
	[FieldOffset(Offset = "0x20")]
	public Text SenderText;

	[Token(Token = "0x4000297")]
	[FieldOffset(Offset = "0x28")]
	public Text PayloadText;

	[Token(Token = "0x4000298")]
	[FieldOffset(Offset = "0x30")]
	private Action<Utf8String> OnAccept;

	[Token(Token = "0x4000299")]
	[FieldOffset(Offset = "0x38")]
	private Action<Utf8String> OnReject;

	[NonSerialized]
	[Token(Token = "0x400029A")]
	[FieldOffset(Offset = "0x40")]
	public Utf8String InviteId;

	[Token(Token = "0x60003B1")]
	[Address(RVA = "0x1C364F8", Offset = "0x1C324F8", Length = "0xC4")]
	public void SetInviteData(CustomInviteData InviteData, string SenderName)
	{
		object obj = this + 64;
		obj = InviteData.InviteId;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v43 @ X22_v4-20]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Indirect call: [v68 @ X8_v4+5E0] (should have been resolved before IL gen)
		Text payloadText = PayloadText;
		string text = InviteData.Payload;
		nint num = (nint)payloadText;
		// not recovered: Unmanaged memory load: [v90 @ X8_v6 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v90 @ X8_v6 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
		object obj5 = 0;
		// not recovered: Indirect jump: v78 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60003B2")]
	[Address(RVA = "0x1C365BC", Offset = "0x1C325BC", Length = "0x30")]
	public void SetCallbacks(Action<Utf8String> AcceptCallback, Action<Utf8String> RejectCallback)
	{
		object obj = this + 48;
		obj = AcceptCallback;
		// not recovered: Method not found @1833880
		object obj2 = this + 56;
		obj2 = RejectCallback;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60003B3")]
	[Address(RVA = "0x1C365EC", Offset = "0x1C325EC", Length = "0x20")]
	public void OnAcceptButtonClicked()
	{
		Action<Utf8String> onAccept = OnAccept;
		if (OnAccept != null)
		{
			Utf8String inviteId = InviteId;
			IntPtr method_code = ((Delegate)onAccept).method_code;
			IntPtr method = ((Delegate)onAccept).method;
			IntPtr invoke_impl = ((Delegate)onAccept).invoke_impl;
			// not recovered: Indirect jump: v6 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x60003B4")]
	[Address(RVA = "0x1C3660C", Offset = "0x1C3260C", Length = "0x20")]
	public void OnRejectButtonClicked()
	{
		Action<Utf8String> onReject = OnReject;
		if (OnReject != null)
		{
			Utf8String inviteId = InviteId;
			IntPtr method_code = ((Delegate)onReject).method_code;
			IntPtr method = ((Delegate)onReject).method;
			IntPtr invoke_impl = ((Delegate)onReject).invoke_impl;
			// not recovered: Indirect jump: v6 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x60003B5")]
	[Address(RVA = "0x1C3662C", Offset = "0x1C3262C", Length = "0x8")]
	public UICustomInviteEntry()
	{
	}
}
