using System;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200009B")]
public class UIFriendEntry : MonoBehaviour
{
	[Token(Token = "0x40002A7")]
	[FieldOffset(Offset = "0x20")]
	public Text Status;

	[Token(Token = "0x40002A8")]
	[FieldOffset(Offset = "0x28")]
	public Text DisplayName;

	[Token(Token = "0x40002A9")]
	[FieldOffset(Offset = "0x30")]
	public Button FriendInteractButton;

	[Token(Token = "0x40002AA")]
	[FieldOffset(Offset = "0x38")]
	public Text FriendInteractButtonText;

	[Token(Token = "0x40002AB")]
	[FieldOffset(Offset = "0x40")]
	private FriendData friendData;

	[Token(Token = "0x40002AC")]
	[FieldOffset(Offset = "0x48")]
	public Action<FriendData> FriendInteractOnClick;

	[Token(Token = "0x40002AD")]
	[FieldOffset(Offset = "0x50")]
	public Action<ProductUserId, string> ReportOnClick;

	[Token(Token = "0x60003CA")]
	[Address(RVA = "0x1C378AC", Offset = "0x1C338AC", Length = "0x48")]
	public void SetFriendData(FriendData data)
	{
		object obj = this + 64;
		obj = data;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v10 @ X20_v2-18]
		object obj2 = 0;
		object obj3 = obj2;
		string text = data.Name;
		// not recovered: Unmanaged memory load: [v33 @ X8_v1+5E8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v33 @ X8_v1+5E0]
		object obj5 = 0;
		// not recovered: Indirect jump: v38 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60003CB")]
	[Address(RVA = "0x1C378F4", Offset = "0x1C338F4", Length = "0x30")]
	public void EnableFriendButton(bool enable = true)
	{
		GameObject gameObject = FriendInteractButton.gameObject;
		gameObject.SetActive(enable);
	}

	[Token(Token = "0x60003CC")]
	[Address(RVA = "0x1C37924", Offset = "0x1C33924", Length = "0x1C")]
	public void EnableFriendButtonInteraction(bool enable = true)
	{
		FriendInteractButton.interactable = enable;
	}

	[Token(Token = "0x60003CD")]
	[Address(RVA = "0x1C37940", Offset = "0x1C33940", Length = "0x20")]
	public void SetFriendbuttonText(string text)
	{
		Text friendInteractButtonText = FriendInteractButtonText;
		nint num = (nint)friendInteractButtonText;
		// not recovered: Unmanaged memory load: [v3 @ X8_v1 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v3 @ X8_v1 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
		object obj2 = 0;
		// not recovered: Indirect jump: v5 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60003CE")]
	[Address(RVA = "0x1C37960", Offset = "0x1C33960", Length = "0xC4")]
	public void FriendInteractOnClickHandler()
	{
		object message;
		if (friendData != null)
		{
			Action<FriendData> friendInteractOnClick = FriendInteractOnClick;
			if (FriendInteractOnClick == null)
			{
				// not recovered: Unmanaged memory load: [3CE4648]
				message = 0;
				goto IL_008b;
			}
			// not recovered: Indirect jump: v40.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE4640]
		message = 0;
		goto IL_008b;
		IL_008b:
		Debug.LogError(message);
	}

	[Token(Token = "0x60003CF")]
	[Address(RVA = "0x1C37A24", Offset = "0x1C33A24", Length = "0x8")]
	public UIFriendEntry()
	{
	}
}
