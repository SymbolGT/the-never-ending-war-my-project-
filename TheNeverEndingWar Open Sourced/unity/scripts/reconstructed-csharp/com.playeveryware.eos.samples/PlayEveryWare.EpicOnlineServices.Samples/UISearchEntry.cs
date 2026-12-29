using System;
using Epic.OnlineServices.Lobby;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000A9")]
public class UISearchEntry : MonoBehaviour
{
	[Token(Token = "0x4000314")]
	[FieldOffset(Offset = "0x20")]
	public Text OwnerNameTxt;

	[Token(Token = "0x4000315")]
	[FieldOffset(Offset = "0x28")]
	public Text MembersTxt;

	[Token(Token = "0x4000316")]
	[FieldOffset(Offset = "0x30")]
	public Text LevelTxt;

	[Token(Token = "0x4000317")]
	[FieldOffset(Offset = "0x38")]
	public Button JoinButton;

	[HideInInspector]
	[Token(Token = "0x4000318")]
	[FieldOffset(Offset = "0x40")]
	public Action<Lobby, LobbyDetails> JoinButtonOnClick;

	[HideInInspector]
	[Token(Token = "0x4000319")]
	[FieldOffset(Offset = "0x48")]
	public string OwnerName;

	[HideInInspector]
	[Token(Token = "0x400031A")]
	[FieldOffset(Offset = "0x50")]
	public int Members;

	[HideInInspector]
	[Token(Token = "0x400031B")]
	[FieldOffset(Offset = "0x54")]
	public int MaxMembers;

	[HideInInspector]
	[Token(Token = "0x400031C")]
	[FieldOffset(Offset = "0x58")]
	public string Level;

	[HideInInspector]
	[Token(Token = "0x400031D")]
	[FieldOffset(Offset = "0x60")]
	public Lobby LobbyRef;

	[HideInInspector]
	[Token(Token = "0x400031E")]
	[FieldOffset(Offset = "0x68")]
	public LobbyDetails LobbyDetailsRef;

	[Token(Token = "0x6000432")]
	[Address(RVA = "0x1C41084", Offset = "0x1C3D084", Length = "0x10C")]
	public void UpdateUI()
	{
		Text ownerNameTxt = OwnerNameTxt;
		nint num = (nint)ownerNameTxt;
		// not recovered: Unmanaged memory load: [3CE49E8]
		object format = 0;
		// not recovered: Indirect call: [v42 @ X8_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4FE0]
		object obj = 0;
		Text membersTxt = MembersTxt;
		// not recovered: Method not found @1833988
		// not recovered: Method not found @1833988
		object arg = default;
		object arg2 = default;
		string text = string.Format((string)format, arg, arg2);
		nint num2 = (nint)membersTxt;
		// not recovered: Indirect call: [v90 @ X8_v8 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		Text levelTxt = LevelTxt;
		nint num3 = (nint)levelTxt;
		// not recovered: Indirect call: [v91 @ X8_v9 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		JoinButton.enabled = true;
	}

	[Token(Token = "0x6000433")]
	[Address(RVA = "0x1C41190", Offset = "0x1C3D190", Length = "0x90")]
	public void SearchEntryJoinButtonOnClick()
	{
		Action<Lobby, LobbyDetails> joinButtonOnClick = JoinButtonOnClick;
		if (JoinButtonOnClick != null)
		{
			Lobby lobbyRef = LobbyRef;
			LobbyDetails lobbyDetailsRef = LobbyDetailsRef;
			IntPtr method_code = ((Delegate)joinButtonOnClick).method_code;
			IntPtr method = ((Delegate)joinButtonOnClick).method;
			IntPtr invoke_impl = ((Delegate)joinButtonOnClick).invoke_impl;
			// not recovered: Indirect jump: v45 @ X4_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE49F0]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x6000434")]
	[Address(RVA = "0x1C41220", Offset = "0x1C3D220", Length = "0x54")]
	public UISearchEntry()
	{
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v10 @ X8_v1+98]
		object obj3 = 0;
		object obj4 = this + 72;
		obj4 = obj3;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v29 @ X8_v3+98]
		object obj6 = 0;
		object obj7 = this + 88;
		obj7 = obj6;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
