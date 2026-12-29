using Cpp2ILInjected;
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
	}

	[Token(Token = "0x60004F0")]
	[Address(RVA = "0x1C4CED4", Offset = "0x1C48ED4", Length = "0xA4")]
	public void SetRemoteEntry(string DisplayName, string Message)
	{
	}

	[Token(Token = "0x60004F1")]
	[Address(RVA = "0x1C4CF78", Offset = "0x1C48F78", Length = "0x8")]
	public UIChatEntry()
	{
	}
}
