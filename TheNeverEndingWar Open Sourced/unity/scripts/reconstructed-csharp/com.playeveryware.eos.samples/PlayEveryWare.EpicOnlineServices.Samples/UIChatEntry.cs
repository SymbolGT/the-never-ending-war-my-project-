using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000B9")]
public class UIChatEntry : MonoBehaviour
{
	[Token(Token = "0x40003AC")]
	[FieldOffset(Offset = "0x20")]
	public GameObject RemoteChatPanel;

	[Token(Token = "0x40003AD")]
	[FieldOffset(Offset = "0x28")]
	public Text RemoteUser;

	[Token(Token = "0x40003AE")]
	[FieldOffset(Offset = "0x30")]
	public Text RemoteMessage;

	[Token(Token = "0x40003AF")]
	[FieldOffset(Offset = "0x38")]
	public GameObject LocalChatPanel;

	[Token(Token = "0x40003B0")]
	[FieldOffset(Offset = "0x40")]
	public Text LocalUser;

	[Token(Token = "0x40003B1")]
	[FieldOffset(Offset = "0x48")]
	public Text LocalMessage;

	[Token(Token = "0x60004EF")]
	[Address(RVA = "0x1C4CE30", Offset = "0x1C48E30", Length = "0xA4")]
	public void SetLocalEntry(string DisplayName, string Message)
	{
		Text localUser = LocalUser;
		nint num = (nint)localUser;
		// not recovered: Indirect call: [v10 @ X8_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		GameObject gameObject = LocalUser.gameObject;
		gameObject.SetActive(value: true);
		LocalChatPanel.SetActive(value: true);
		Text localMessage = LocalMessage;
		nint num2 = (nint)localMessage;
		// not recovered: Indirect call: [v48 @ X8_v3 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		GameObject gameObject2 = LocalMessage.gameObject;
		gameObject2.SetActive(value: true);
	}

	[Token(Token = "0x60004F0")]
	[Address(RVA = "0x1C4CED4", Offset = "0x1C48ED4", Length = "0xA4")]
	public void SetRemoteEntry(string DisplayName, string Message)
	{
		Text remoteUser = RemoteUser;
		nint num = (nint)remoteUser;
		// not recovered: Indirect call: [v10 @ X8_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		GameObject gameObject = RemoteUser.gameObject;
		gameObject.SetActive(value: true);
		RemoteChatPanel.SetActive(value: true);
		Text remoteMessage = RemoteMessage;
		nint num2 = (nint)remoteMessage;
		// not recovered: Indirect call: [v48 @ X8_v3 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		GameObject gameObject2 = RemoteMessage.gameObject;
		gameObject2.SetActive(value: true);
	}

	[Token(Token = "0x60004F1")]
	[Address(RVA = "0x1C4CF78", Offset = "0x1C48F78", Length = "0x8")]
	public UIChatEntry()
	{
	}
}
