using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000A3")]
public class UILobbiesMenu : SampleMenuWithFriends
{
	[CompilerGenerated]
	[Token(Token = "0x20000A4")]
	private sealed class _003C_003Ec__DisplayClass42_0
	{
		[Token(Token = "0x40002FD")]
		[FieldOffset(Offset = "0x10")]
		public ProductUserId MemberId;

		[Token(Token = "0x6000420")]
		[Address(RVA = "0x1C3FBA8", Offset = "0x1C3BBA8", Length = "0x8")]
		public _003C_003Ec__DisplayClass42_0()
		{
		}

		[Token(Token = "0x6000421")]
		[Address(RVA = "0x1C3FBB0", Offset = "0x1C3BBB0", Length = "0x20")]
		internal bool _003COnMemberUpdate_003Eb__0(UIMemberEntry entry)
		{
			if ((object)entry != null)
			{
				return entry.ProductUserId == MemberId;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}

		[Token(Token = "0x6000422")]
		[Address(RVA = "0x1C3FBD0", Offset = "0x1C3BBD0", Length = "0x20")]
		internal bool _003COnMemberUpdate_003Eb__1(LobbyMember member)
		{
			if (member != null)
			{
				return member.ProductId == MemberId;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x20000A5")]
	private sealed class _003C_003Ec__DisplayClass49_0
	{
		[Token(Token = "0x40002FE")]
		[FieldOffset(Offset = "0x10")]
		public ProductUserId productUserId;

		[Token(Token = "0x6000423")]
		[Address(RVA = "0x1C3FBF0", Offset = "0x1C3BBF0", Length = "0x8")]
		public _003C_003Ec__DisplayClass49_0()
		{
		}

		[Token(Token = "0x6000424")]
		[Address(RVA = "0x1C3FBF8", Offset = "0x1C3BBF8", Length = "0x214")]
		internal unsafe void _003CMuteButtonOnClick_003Eb__0(Result result)
		{
			Result result2 = default;
			bool flag = result2 == Result.Success;
			object obj = !flag;
			if (obj != null)
			{
				return;
			}
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag2 = instance == null;
			Handle handle2 = default;
			Handle handle = handle2;
			object obj2 = 66658304;
			object obj11 = default;
			NullReferenceException ex4 = default;
			NullReferenceException ex5;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v247 @ X0_v30+98]
				object obj4 = 0;
				ProductUserId productUserId = this.productUserId;
				// not recovered: Unmanaged memory load: [v110 @ X8_v17+10]
				bool flag3 = productUserId != (Handle)0;
				bool flag4 = !flag3;
				object obj5 = !flag4;
				if (obj5 != null)
				{
					return;
				}
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				bool flag5 = instance2 == null;
				nint num = unchecked((nint)null);
				handle = handle2;
				// not recovered: Unmanaged memory load: [v110 @ X8_v17+10]
				result2 = Result.Success;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [3CE23B0]
					object obj6 = 0;
					result2 = (Result)obj6;
					// not recovered: Method not found @207FFB0
					object obj7 = default;
					bool flag6 = obj7 == null;
					num = unchecked((nint)null);
					handle = handle2;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [v202 @ X0_v35+10]
						object obj8 = 0;
						// not recovered: Unmanaged memory load: [v202 @ X0_v35+10]
						bool flag7 = (nint)0 == 0;
						num = unchecked((nint)null);
						handle = handle2;
						if (!flag7)
						{
							// not recovered: Unmanaged memory load: [v213 @ X8_v20+80]
							bool flag8 = (nint)0 == 0;
							num = unchecked((nint)null);
							handle = handle2;
							if (!flag8)
							{
								// not recovered: Unmanaged memory load: [v213 @ X8_v20+80]
								List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)0).GetEnumerator();
								num = unchecked((nint)null);
								List<System.__Canon>.Enumerator enumerator2 = default;
								NullReferenceException ex = (NullReferenceException)(&enumerator2);
								List<System.__Canon>.Enumerator enumerator3 = default;
								List<System.__Canon>.Enumerator enumerator4;
								while (enumerator2.MoveNext())
								{
									if ((object)handle2 != null)
									{
										bool flag9 = (Handle)(nint)handle2.InnerHandle__BackingField != this.productUserId;
										bool flag10 = !flag9;
										object obj9 = !flag10;
										num = unchecked((nint)null);
										if (obj9 != null)
										{
											continue;
										}
										// not recovered: Unmanaged memory load: [v81 @ stack_-48 (Epic.OnlineServices.Handle)+20]
										object obj10 = 0;
										// not recovered: Unmanaged memory load: [v81 @ stack_-48 (Epic.OnlineServices.Handle)+20]
										bool flag11 = (nint)0 == 0;
										num = unchecked((nint)null);
										result2 = (Result)this.productUserId;
										if (!flag11)
										{
											// not recovered: Unmanaged memory load: [v335 @ X8_v25+12]
											ex = (NullReferenceException)((nint)0 ^ (nint)1);
											num = unchecked((nint)null);
											continue;
										}
									}
									else
									{
										NullReferenceException ex2 = new NullReferenceException();
										result2 = Result.Success;
									}
									NullReferenceException ex3 = new NullReferenceException();
									handle = null;
									enumerator2 = enumerator3;
									obj11 = 0;
									enumerator4 = enumerator3;
									ex4 = (NullReferenceException)(&enumerator2);
									goto IL_02f5;
								}
								// not recovered: Method not found @277284C
								handle = null;
								enumerator2 = enumerator3;
								obj11 = 0;
								enumerator4 = enumerator3;
								ex4 = (NullReferenceException)(&enumerator2);
								result2 = Result.Success;
								ex5 = (NullReferenceException)(&enumerator2);
								goto IL_0281;
							}
						}
					}
				}
			}
			goto IL_02f5;
			IL_0303:
			// not recovered: Method not found @186C100
			object obj12;
			OutOfMemoryException ex6;
			if (result2 == Result.InvalidCredentials)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				handle = (Handle)1;
				obj12 = obj11;
			}
			else
			{
				bool flag12 = result2 != Result.NoConnection;
				OutOfMemoryException ex7 = default;
				ex6 = ex7;
				if (flag12)
				{
					goto IL_047e;
				}
				// not recovered: Method not found @3AE3D70
				object obj13 = default;
				obj12 = obj13;
				// not recovered: Method not found @3AE3D80
				obj11 = obj13;
			}
			// not recovered: Method not found @277284C
			bool flag13 = obj12 == null;
			result2 = Result.Success;
			ex5 = ex4;
			if (flag13)
			{
				goto IL_0281;
			}
			OutOfMemoryException ex8 = new OutOfMemoryException();
			result2 = Result.Success;
			ex6 = ex8;
			goto IL_047e;
			IL_0281:
			bool flag14 = (object)handle == null;
			object obj14 = !flag14;
			if (obj14 == null)
			{
				return;
			}
			goto IL_0303;
			IL_02f5:
			ex5 = new NullReferenceException();
			goto IL_0303;
			IL_047e:
			// not recovered: Method not found @15D4A5C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x20000A6")]
	private sealed class _003C_003Ec__DisplayClass57_0
	{
		[Token(Token = "0x40002FF")]
		[FieldOffset(Offset = "0x10")]
		public FriendData friendData;

		[Token(Token = "0x6000425")]
		[Address(RVA = "0x1C3FE0C", Offset = "0x1C3BE0C", Length = "0x8")]
		public _003C_003Ec__DisplayClass57_0()
		{
		}

		[Token(Token = "0x6000426")]
		[Address(RVA = "0x1C3FE14", Offset = "0x1C3BE14", Length = "0x28")]
		internal bool _003CGetFriendInteractionState_003Eb__0(LobbyMember member)
		{
			if (member != null)
			{
				FriendData friendData = this.friendData;
				if (this.friendData != null)
				{
					return member.ProductId == friendData.UserProductUserId;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Header("Lobbies UI - Create Options")]
	[Token(Token = "0x40002D9")]
	[FieldOffset(Offset = "0x38")]
	public UIConsoleInputField BucketIdVal;

	[Token(Token = "0x40002DA")]
	[FieldOffset(Offset = "0x40")]
	public Dropdown MaxPlayersVal;

	[Token(Token = "0x40002DB")]
	[FieldOffset(Offset = "0x48")]
	public Dropdown LevelVal;

	[Token(Token = "0x40002DC")]
	[FieldOffset(Offset = "0x50")]
	public Dropdown PermissionVal;

	[Token(Token = "0x40002DD")]
	[FieldOffset(Offset = "0x58")]
	public Toggle AllowInvitesVal;

	[Token(Token = "0x40002DE")]
	[FieldOffset(Offset = "0x60")]
	public Toggle PresenceEnabledVal;

	[Token(Token = "0x40002DF")]
	[FieldOffset(Offset = "0x68")]
	public Toggle RTCVoiceRoomEnabledVal;

	[Token(Token = "0x40002E0")]
	[FieldOffset(Offset = "0x70")]
	public Toggle AntiCheatEnabledVal;

	[Token(Token = "0x40002E1")]
	[FieldOffset(Offset = "0x78")]
	public Button CreateLobbyButton;

	[Token(Token = "0x40002E2")]
	[FieldOffset(Offset = "0x80")]
	public Button LeaveLobbyButton;

	[Token(Token = "0x40002E3")]
	[FieldOffset(Offset = "0x88")]
	public Button ModifyLobbyButton;

	[Token(Token = "0x40002E4")]
	[FieldOffset(Offset = "0x90")]
	public Button AddMemberAttributeButton;

	[Token(Token = "0x40002E5")]
	[FieldOffset(Offset = "0x98")]
	public Button SearchLobbiesButton;

	[Header("Lobbies UI - Current Lobby")]
	[Token(Token = "0x40002E6")]
	[FieldOffset(Offset = "0xA0")]
	public GameObject CurrentLobbyPanel;

	[Token(Token = "0x40002E7")]
	[FieldOffset(Offset = "0xA8")]
	public Text LobbyIdVal;

	[Token(Token = "0x40002E8")]
	[FieldOffset(Offset = "0xB0")]
	public Text OwnerIdVal;

	[Header("Lobbies UI - Lobby Members")]
	[Token(Token = "0x40002E9")]
	[FieldOffset(Offset = "0xB8")]
	public GameObject UIMemberEntryPrefab;

	[Token(Token = "0x40002EA")]
	[FieldOffset(Offset = "0xC0")]
	public GameObject MemberContentParent;

	[Header("Lobbies UI - Search")]
	[Token(Token = "0x40002EB")]
	[FieldOffset(Offset = "0xC8")]
	public GameObject UILobbyEntryPrefab;

	[Token(Token = "0x40002EC")]
	[FieldOffset(Offset = "0xD0")]
	public GameObject SearchContentParent;

	[Token(Token = "0x40002ED")]
	[FieldOffset(Offset = "0xD8")]
	public GameObject LobbySearchUI;

	[Token(Token = "0x40002EE")]
	[FieldOffset(Offset = "0xE0")]
	public UIConsoleInputField SearchByBucketIdBox;

	[Token(Token = "0x40002EF")]
	[FieldOffset(Offset = "0xE8")]
	public UIConsoleInputField SearchByLevelBox;

	[Token(Token = "0x40002F0")]
	[FieldOffset(Offset = "0xF0")]
	public UIConsoleInputField SearchByLobbyIdBox;

	[Header("Lobbies UI - Invite PopUp")]
	[Token(Token = "0x40002F1")]
	[FieldOffset(Offset = "0xF8")]
	public GameObject UIInvitePanel;

	[Token(Token = "0x40002F2")]
	[FieldOffset(Offset = "0x100")]
	public Text InviteFromVal;

	[Token(Token = "0x40002F3")]
	[FieldOffset(Offset = "0x108")]
	public Text InviteLevelVal;

	[Token(Token = "0x40002F4")]
	[FieldOffset(Offset = "0x110")]
	public Toggle InvitePresence;

	[Token(Token = "0x40002F5")]
	[FieldOffset(Offset = "0x118")]
	private int lastMemberCount;

	[Token(Token = "0x40002F6")]
	[FieldOffset(Offset = "0x120")]
	private ProductUserId currentLobbyOwnerCache;

	[Token(Token = "0x40002F7")]
	[FieldOffset(Offset = "0x128")]
	private bool lastCurrentLobbyIsValid;

	[Token(Token = "0x40002F8")]
	[FieldOffset(Offset = "0x130")]
	private List<UIMemberEntry> UIMemberEntries;

	[Token(Token = "0x40002F9")]
	[FieldOffset(Offset = "0x138")]
	private EOSLobbyManager LobbyManager;

	[Token(Token = "0x40002FA")]
	[FieldOffset(Offset = "0x140")]
	private EOSFriendsManager FriendsManager;

	[Token(Token = "0x40002FB")]
	[FieldOffset(Offset = "0x148")]
	private EOSEACLobbyManager AntiCheatLobbyManager;

	[Token(Token = "0x40002FC")]
	private const bool ONANDROIDPLATFORM = true;

	[Token(Token = "0x60003FC")]
	[Address(RVA = "0x1C3BB0C", Offset = "0x1C37B0C", Length = "0x1E0")]
	protected override void OnEnable()
	{
		if (~(((SampleMenu)this).StartsHidden__BackingField ? 1u : 0u) == 0)
		{
			Hide();
		}
		GameObject gameObject = base.gameObject;
		if (!gameObject.activeSelf)
		{
			goto IL_02de;
		}
		// not recovered: Unmanaged memory load: [3CE4650]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v150 @ X8_v6+98]
		object a = 0;
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj3 = 0;
		object obj4 = default;
		Action b = new Action(this, (IntPtr)obj4);
		// not recovered: Unmanaged memory load: [3CE47A0]
		obj4 = 0;
		Delegate obj5 = Delegate.Combine((Delegate)a, b);
		object obj6;
		object obj7;
		Delegate obj8;
		if ((object)obj5 != null)
		{
			bool flag = obj5 != obj3;
			obj6 = 0;
			obj7 = 0;
			obj8 = obj5;
			if (!flag)
			{
				object obj9 = obj;
				// not recovered: Unmanaged memory load: [v203 @ X9_v17+98]
				object obj10 = 0;
				obj10 = obj5;
				if (obj5 == obj3)
				{
					goto IL_02ef;
				}
				obj6 = 0;
				obj7 = 0;
				obj8 = obj5;
			}
			goto IL_029a;
		}
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v201 @ X9_v14+98]
		object obj12 = 0;
		obj12 = 0;
		goto IL_02ef;
		IL_029a:
		throw new InvalidCastException();
		IL_033d:
		object obj14;
		object obj13 = obj14 + 8;
		// not recovered: Method not found @1833880
		goto IL_02de;
		IL_02ef:
		object obj15 = obj;
		// not recovered: Method not found @1833880
		object obj16 = obj;
		// not recovered: Unmanaged memory load: [v303 @ X8_v12+98]
		object obj17 = 0;
		object obj18 = default;
		Action b2 = new Action(this, (IntPtr)obj18);
		// not recovered: Unmanaged memory load: [3CE4798]
		obj18 = 0;
		// not recovered: Unmanaged memory load: [v305 @ X8_v13+8]
		Delegate obj19 = Delegate.Combine((Delegate)0, b2);
		bool flag2 = (object)obj19 == null;
		obj6 = 0;
		obj7 = 0;
		obj8 = obj19;
		object obj21;
		object obj22;
		Delegate obj23;
		if (!flag2)
		{
			bool flag3 = obj19 != obj3;
			obj6 = 0;
			obj7 = 0;
			obj8 = obj19;
			if (!flag3)
			{
				obj14 = obj + 152;
				object obj20 = obj14;
				bool flag4 = obj19 == obj3;
				obj6 = 0;
				obj7 = 0;
				obj8 = obj19;
				obj21 = 0;
				obj22 = 0;
				obj23 = obj19;
				if (flag4)
				{
					goto IL_033d;
				}
			}
			goto IL_029a;
		}
		obj14 = obj + 152;
		object obj24 = obj14;
		_ = 0;
		obj21 = obj6;
		obj22 = obj7;
		obj23 = obj8;
		goto IL_033d;
		IL_02de:
		UIInvitePanel.SetActive(value: false);
	}

	[Token(Token = "0x60003FD")]
	[Address(RVA = "0x1C3BCEC", Offset = "0x1C37CEC", Length = "0x198")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CE4650]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE47A0]
		object obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X8_v3+98]
		object source = 0;
		Action value = new Action(this, (IntPtr)obj3);
		Delegate obj5 = Delegate.Remove((Delegate)source, value);
		object obj6;
		object obj7;
		Delegate obj8;
		if ((object)obj5 != null)
		{
			bool flag = obj5 != obj2;
			obj6 = 0;
			obj7 = 0;
			obj8 = obj5;
			if (!flag)
			{
				object obj9 = obj;
				// not recovered: Unmanaged memory load: [v84 @ X9_v15+98]
				object obj10 = 0;
				obj10 = obj5;
				if (obj5 == obj2)
				{
					goto IL_0281;
				}
				obj6 = 0;
				obj7 = 0;
				obj8 = obj5;
			}
			goto IL_0200;
		}
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v82 @ X9_v12+98]
		object obj12 = 0;
		obj12 = 0;
		goto IL_0281;
		IL_0200:
		throw new InvalidCastException();
		IL_0281:
		object obj13 = obj;
		// not recovered: Unmanaged memory load: [3CE4798]
		object obj14 = 0;
		// not recovered: Method not found @1833880
		object obj15 = obj;
		// not recovered: Unmanaged memory load: [v196 @ X8_v7+98]
		object obj16 = 0;
		Action value2 = new Action(this, (IntPtr)obj14);
		// not recovered: Unmanaged memory load: [v198 @ X8_v8+8]
		Delegate obj17 = Delegate.Remove((Delegate)0, value2);
		bool flag2 = (object)obj17 == null;
		obj6 = 0;
		obj7 = 0;
		obj8 = obj17;
		object obj18;
		object obj20;
		object obj21;
		Delegate obj22;
		if (!flag2)
		{
			bool flag3 = obj17 != obj2;
			obj6 = 0;
			obj7 = 0;
			obj8 = obj17;
			if (!flag3)
			{
				obj18 = obj + 152;
				object obj19 = obj18;
				bool flag4 = obj17 == obj2;
				obj6 = 0;
				obj7 = 0;
				obj8 = obj17;
				obj20 = 0;
				obj21 = 0;
				obj22 = obj17;
				if (flag4)
				{
					goto IL_02cf;
				}
			}
			goto IL_0200;
		}
		obj18 = obj + 152;
		object obj23 = obj18;
		_ = 0;
		obj20 = obj6;
		obj21 = obj7;
		obj22 = obj8;
		goto IL_02cf;
		IL_02cf:
		object obj24 = obj18 + 8;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60003FE")]
	[Address(RVA = "0x1C3BE84", Offset = "0x1C37E84", Length = "0x284")]
	private void Start()
	{
		Button searchLobbiesButton = SearchLobbiesButton;
		// not recovered: Unmanaged memory load: [3CD6048]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE47B8]
		object obj2 = 0;
		UnityAction call = new UnityAction(this, (IntPtr)obj2);
		searchLobbiesButton.m_OnClick.AddListener(call);
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE23B0]
		object obj3 = 0;
		// not recovered: Method not found @207FFB0
		EOSLobbyManager lobbyManager = default;
		LobbyManager = lobbyManager;
		object obj4 = this + 312;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE4568]
		object obj5 = 0;
		// not recovered: Method not found @207FFB0
		EOSFriendsManager friendsManager = default;
		FriendsManager = friendsManager;
		object obj6 = this + 320;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance3 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE47A8]
		object obj7 = 0;
		// not recovered: Method not found @207FFB0
		EOSEACLobbyManager antiCheatLobbyManager = default;
		AntiCheatLobbyManager = antiCheatLobbyManager;
		object obj8 = this + 328;
		// not recovered: Method not found @1833880
		if (AntiCheatEnabledVal != null)
		{
			AntiCheatEnabledVal.isOn = false;
			bool interactable = AntiCheatLobbyManager.IsAntiCheatAvailable();
			AntiCheatEnabledVal.interactable = interactable;
		}
		// not recovered: Unmanaged memory load: [3CE23D0]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [3CE47B0]
		object obj10 = 0;
		EOSLobbyManager.OnMemberUpdateCallback callback = new EOSLobbyManager.OnMemberUpdateCallback(this, (IntPtr)obj10);
		LobbyManager.AddNotifyMemberUpdateReceived(callback);
		// not recovered: Unmanaged memory load: [3CD4DD0]
		object permission = 0;
		CurrentLobbyPanel.SetActive(value: false);
		bool flag = Permission.HasUserAuthorizedPermission((string)permission);
		bool flag2 = !flag;
		object obj11 = !flag2;
		if (obj11 == null)
		{
			Permission.RequestUserPermission((string)permission);
		}
		ClearSearchResults();
	}

	[Token(Token = "0x60003FF")]
	[Address(RVA = "0x1C3C43C", Offset = "0x1C3843C", Length = "0x1C")]
	private void DisableInterferingUIForFriendsTab()
	{
		LobbySearchUI.SetActive(value: false);
	}

	[Token(Token = "0x6000400")]
	[Address(RVA = "0x1C3C458", Offset = "0x1C38458", Length = "0x1C")]
	private void EnableInterferingUIForFriendsTab()
	{
		LobbySearchUI.SetActive(value: true);
	}

	[Token(Token = "0x6000401")]
	[Address(RVA = "0x1C3C474", Offset = "0x1C38474", Length = "0x160")]
	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (LobbyManager != null)
		{
			// not recovered: Unmanaged memory load: [3CE23D0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE47B0]
			object obj2 = 0;
			EOSLobbyManager.OnMemberUpdateCallback callback = new EOSLobbyManager.OnMemberUpdateCallback(this, (IntPtr)obj2);
			LobbyManager.RemoveNotifyMemberUpdate(callback);
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.RemoveManager<T>();
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		instance2.RemoveManager<T>();
		EOSManager.EOSSingleton instance3 = EOSManager.Instance;
		instance3.RemoveManager<T>();
		EOSManager.EOSSingleton instance4 = EOSManager.Instance;
		instance4.RemoveManager<T>();
	}

	[Token(Token = "0x6000402")]
	[Address(RVA = "0x1C3C5D4", Offset = "0x1C385D4", Length = "0x1C8")]
	private void OnMemberUpdate(string LobbyId, ProductUserId MemberId)
	{
		// not recovered: Unmanaged memory load: [3CE47D8]
		object obj = 0;
		_003C_003Ec__DisplayClass42_0 obj2 = new _003C_003Ec__DisplayClass42_0();
		object obj3 = obj2 + 16;
		obj3 = MemberId;
		// not recovered: Method not found @1833880
		EOSLobbyManager lobbyManager = LobbyManager;
		Lobby currentLobby = lobbyManager.CurrentLobby;
		bool flag = currentLobby.Id != LobbyId;
		bool flag2 = !flag;
		object obj4 = !flag2;
		if (obj4 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CE47E0]
		object obj5 = 0;
		object obj6 = default;
		Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj6);
		// not recovered: Unmanaged memory load: [3CE47E8]
		obj6 = 0;
		System.__Canon _Canon = ((List<System.__Canon>)(object)UIMemberEntries).Find(match);
		if ((UnityEngine.Object)(object)_Canon != null)
		{
			// not recovered: Unmanaged memory load: [3CE2430]
			object obj7 = 0;
			object obj8 = default;
			Predicate<System.__Canon> match2 = new Predicate<System.__Canon>(obj2, (IntPtr)obj8);
			// not recovered: Unmanaged memory load: [3CE47F0]
			obj8 = 0;
			System.__Canon _Canon2 = ((List<System.__Canon>)(object)currentLobby.Members).Find(match2);
			if (_Canon2 != null)
			{
				((UIMemberEntry)(object)_Canon).UpdateMemberData((LobbyMember)(object)_Canon2);
				((UIMemberEntry)(object)_Canon).UpdateUI();
			}
		}
	}

	[Token(Token = "0x6000403")]
	[Address(RVA = "0x1C3C79C", Offset = "0x1C3879C", Length = "0xBB8")]
	protected unsafe override void Update()
	{
		NullReferenceException ex = default;
		NullReferenceException ex2;
		Lobby currentLobby;
		Text inviteFromVal;
		string text5;
		OutOfMemoryException ex15;
		nint num;
		nint num2;
		if ((object)this != null)
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v539 @ X0_v20+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v361 @ X8_v13+10]
				bool flag = (Handle)0 == null;
				bool flag2 = !flag;
				object obj4 = !flag2;
				if (obj4 != null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [v361 @ X8_v13+10]
				bool flag3 = (nint)0 == 0;
				num = 0;
				num2 = unchecked((nint)null);
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [v361 @ X8_v13+10]
					if (!((ProductUserId)0).IsValid())
					{
						return;
					}
					EOSLobbyManager lobbyManager = LobbyManager;
					bool flag4 = LobbyManager == null;
					num = 0;
					num2 = unchecked((nint)null);
					if (!flag4)
					{
						if (~(lobbyManager._Dirty ? 1u : 0u) != 0)
						{
							return;
						}
						currentLobby = lobbyManager.CurrentLobby;
						bool flag5 = lobbyManager.CurrentLobby == null;
						num = 0;
						num2 = unchecked((nint)null);
						if (!flag5)
						{
							if (lobbyManager.CurrentLobby.IsValid())
							{
								Result result = default;
								object obj9;
								if (currentLobbyOwnerCache != currentLobby.LobbyOwner)
								{
									bool flag6 = (object)currentLobby.LobbyOwner == null;
									num = 0;
									num2 = (nint)currentLobby.LobbyOwner;
									if (flag6)
									{
										goto IL_14ab;
									}
									result = currentLobby.LobbyOwner.ToString(out var outBuffer);
									Text ownerIdVal = OwnerIdVal;
									if (result != Result.Success)
									{
										// not recovered: Unmanaged memory load: [3CD87B0]
										object obj5 = 0;
										string text = ((Enum)(&ex)).ToString();
										// not recovered: Unmanaged memory load: [3CE4838]
										object obj6 = 0;
										string text2 = (string)obj6 + text;
										bool flag7 = (object)OwnerIdVal == null;
										ex = (NullReferenceException)obj5;
										num = 0;
										num2 = (nint)text;
										if (flag7)
										{
											goto IL_14ab;
										}
										nint num3 = (nint)ownerIdVal;
										// not recovered: Unmanaged memory load: [v882 @ X8_v114 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
										num = 0;
										// not recovered: Indirect call: [v882 @ X8_v114 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
										object obj7 = 0;
										ex = (NullReferenceException)obj5;
									}
									else
									{
										string text3 = outBuffer;
										bool flag8 = (object)OwnerIdVal == null;
										num = 0;
										num2 = unchecked((nint)null);
										if (flag8)
										{
											goto IL_14ab;
										}
										nint num4 = (nint)ownerIdVal;
										// not recovered: Unmanaged memory load: [v889 @ X8_v107 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
										num = 0;
										// not recovered: Indirect call: [v889 @ X8_v107 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
										object obj7 = 1;
									}
									UIOnLobbyUpdated(Result.Success);
									num2 = (nint)currentLobby.LobbyOwner;
									object obj8 = this + 288;
									currentLobbyOwnerCache = currentLobby.LobbyOwner;
									// not recovered: Method not found @1833880
									obj9 = 1;
								}
								else
								{
									object obj7 = 0;
									num = 0;
									num2 = (nint)currentLobby.LobbyOwner;
									obj9 = 0;
								}
								List<LobbyMember> members = currentLobby.Members;
								if (currentLobby.Members != null)
								{
									if (lastMemberCount != members._size)
									{
										obj9 = 1;
									}
									bool flag9 = obj9 == null;
									ex2 = (NullReferenceException)result;
									if (flag9)
									{
										goto IL_18f0;
									}
									lastMemberCount = members._size;
									if ((object)MemberContentParent != null)
									{
										Transform transform = MemberContentParent.transform;
										bool flag10 = (object)transform == null;
										num2 = unchecked((nint)null);
										if (!flag10)
										{
											IEnumerator enumerator = transform.GetEnumerator();
											// not recovered: Unmanaged memory load: [3CD4D10]
											object obj10 = 0;
											// not recovered: Unmanaged memory load: [3CD4D20]
											object obj11 = 0;
											// not recovered: Unmanaged memory load: [3CD47C0]
											object obj12 = 0;
											object obj13 = 0;
											nint num5 = unchecked((nint)null);
											object obj18 = default;
											Component component = default;
											object obj26 = default;
											object obj34 = default;
											object obj35 = default;
											while (true)
											{
												if (enumerator == null)
												{
													goto IL_0dc8;
												}
												nint num6 = (nint)enumerator;
												// not recovered: Unmanaged memory load: [v1003 @ X8_v61 (Il2CppClass<System.Collections.IEnumerator>)+126]
												object obj14 = 0;
												// not recovered: Unmanaged memory load: [v1003 @ X8_v61 (Il2CppClass<System.Collections.IEnumerator>)+126]
												if ((nint)0 == 0)
												{
													goto IL_04ea;
												}
												// not recovered: Unmanaged memory load: [v1003 @ X8_v61 (Il2CppClass<System.Collections.IEnumerator>)+90]
												object obj15 = (nint)0 + (nint)8;
												while (true)
												{
													// not recovered: Unmanaged memory load: [v1127 @ X10_v43-8]
													if (0 == (nint)obj10)
													{
														break;
													}
													obj14--;
													obj15 += 16;
													if ((nint)obj14 != 1)
													{
														continue;
													}
													goto IL_04ea;
												}
												object obj16 = num6 + obj15;
												object obj17 = obj16 + 304;
												goto IL_15f7;
												IL_0de4:
												NullReferenceException ex3 = new NullReferenceException();
												ex = (NullReferenceException)(&obj18);
												ex2 = null;
												NullReferenceException ex4 = new NullReferenceException();
												NullReferenceException ex5 = new NullReferenceException();
												UnityEngine.Object obj19 = (UnityEngine.Object)num5;
												NullReferenceException ex6 = new NullReferenceException();
												NullReferenceException ex7 = new NullReferenceException();
												NullReferenceException ex8 = new NullReferenceException();
												num2 = (nint)obj19;
												IndexOutOfRangeException ex9 = new IndexOutOfRangeException();
												break;
												IL_05d3:
												// not recovered: Method not found @186D9C8
												num = 1;
												goto IL_1661;
												IL_1661:
												// not recovered: Unmanaged memory load: [v1517 @ X0_v164+8]
												num5 = 0;
												// not recovered: Indirect call: [v1517 @ X0_v164] (should have been resolved before IL gen)
												if ((object)component != null)
												{
													num5 = (nint)obj11;
													nint num7 = (nint)component;
													// not recovered: Unmanaged memory load: [v1608 @ X8_v90 (Il2CppClass<UnityEngine.Component>)+128]
													nint num8 = 0;
													// not recovered: Unmanaged memory load: [v1285 @ X1_v47 (Il2CppMethodInfo)+128]
													bool flag11 = num8 < 0;
													object obj20 = !flag11;
													object obj21 = ~obj20;
													if (obj21 == null)
													{
														// not recovered: Unmanaged memory load: [v1608 @ X8_v90 (Il2CppClass<UnityEngine.Component>)+A8]
														nint num9 = 0;
														// not recovered: Unmanaged memory load: [v1285 @ X1_v47 (Il2CppMethodInfo)+128]
														object obj22 = num9 + 0;
														// not recovered: Unmanaged memory load: [v1642 @ X8_v93-8]
														if (0 == num5)
														{
															GameObject obj23 = component.gameObject;
															bool flag12 = obj13 == null;
															object obj24 = !flag12;
															if (obj24 == null)
															{
																obj13 = 1;
															}
															UnityEngine.Object.Destroy(obj23);
															num5 = unchecked((nint)null);
															continue;
														}
													}
													InvalidCastException ex10 = new InvalidCastException();
													goto IL_0dc8;
												}
												goto IL_0de4;
												IL_16c8:
												ex = (NullReferenceException)(&obj18);
												ex2 = null;
												break;
												IL_04ea:
												// not recovered: Method not found @186D9C8
												num = 0;
												goto IL_15f7;
												IL_15f7:
												// not recovered: Unmanaged memory load: [v1176 @ X0_v107+8]
												num5 = 0;
												// not recovered: Indirect call: [v1176 @ X0_v107] (should have been resolved before IL gen)
												object obj25 = obj26 & 1;
												if (obj25 != null)
												{
													if (enumerator == null)
													{
														goto IL_0dd6;
													}
													nint num10 = (nint)enumerator;
													// not recovered: Unmanaged memory load: [v1295 @ X8_v87 (Il2CppClass<System.Collections.IEnumerator>)+126]
													object obj27 = 0;
													// not recovered: Unmanaged memory load: [v1295 @ X8_v87 (Il2CppClass<System.Collections.IEnumerator>)+126]
													if ((nint)0 == 0)
													{
														goto IL_05d3;
													}
													// not recovered: Unmanaged memory load: [v1295 @ X8_v87 (Il2CppClass<System.Collections.IEnumerator>)+90]
													object obj28 = (nint)0 + (nint)8;
													while (true)
													{
														// not recovered: Unmanaged memory load: [v1434 @ X10_v38-8]
														if (0 == (nint)obj10)
														{
															break;
														}
														obj27--;
														obj28 += 16;
														if ((nint)obj27 != 1)
														{
															continue;
														}
														goto IL_05d3;
													}
													object obj29 = obj28 + 1;
													object obj30 = num10 + obj29;
													object obj31 = obj30 + 304;
													goto IL_1661;
												}
												NullReferenceException ex11 = (NullReferenceException)(&obj18);
												// not recovered: Unmanaged memory load: [3CD4D08]
												object obj32 = 0;
												num2 = (nint)obj32;
												// not recovered: Method not found @1833984
												object obj33 = (object)(&obj34);
												obj33 = obj35;
												if (obj35 == null)
												{
													goto IL_16c8;
												}
												object obj36 = obj35;
												// not recovered: Unmanaged memory load: [v1445 @ X8_v83+126]
												object obj37 = 0;
												// not recovered: Unmanaged memory load: [v1445 @ X8_v83+126]
												if ((nint)0 == 0)
												{
													goto IL_0789;
												}
												// not recovered: Unmanaged memory load: [v1445 @ X8_v83+90]
												object obj38 = (nint)0 + (nint)8;
												while (true)
												{
													// not recovered: Unmanaged memory load: [v1629 @ X10_v31-8]
													if (0 == (nint)obj32)
													{
														break;
													}
													obj37--;
													obj38 += 16;
													if ((nint)obj37 != 1)
													{
														continue;
													}
													goto IL_0789;
												}
												object obj39 = obj36 + obj38;
												object obj40 = obj39 + 304;
												goto IL_16fe;
												IL_0dd6:
												NullReferenceException ex12 = new NullReferenceException();
												goto IL_0de4;
												IL_16fe:
												// not recovered: Unmanaged memory load: [v1649 @ X0_v158+8]
												num2 = 0;
												// not recovered: Indirect call: [v1649 @ X0_v158] (should have been resolved before IL gen)
												goto IL_16c8;
												IL_0789:
												// not recovered: Method not found @186D9C8
												num = 0;
												goto IL_16fe;
												IL_0dc8:
												NullReferenceException ex13 = new NullReferenceException();
												goto IL_0dd6;
											}
											OutOfMemoryException ex14 = new OutOfMemoryException();
											if (num2 == 2)
											{
												// not recovered: Method not found @3AE3D70
												// not recovered: Method not found @3AE3D80
												ex2 = (NullReferenceException)1;
											}
											else
											{
												bool flag13 = num2 != 1;
												ex15 = ex14;
												if (flag13)
												{
													goto IL_17c5;
												}
												// not recovered: Method not found @3AE3D70
												// not recovered: Method not found @3AE3D80
											}
											// not recovered: Method not found @15D4A5C
											object obj41 = default;
											object obj7 = obj41;
											Lobby lobby = default;
											currentLobby = lobby;
											goto IL_18f0;
										}
									}
								}
							}
							else
							{
								object obj7 = 0;
								num = 0;
								num2 = unchecked((nint)null);
								EOSLobbyManager lobbyManager2 = LobbyManager;
								if (LobbyManager != null)
								{
									if (lobbyManager2.CurrentInvite != null)
									{
										if ((object)UIInvitePanel != null)
										{
											UIInvitePanel.SetActive(value: true);
											EOSLobbyManager lobbyManager3 = LobbyManager;
											bool flag14 = LobbyManager == null;
											num = 0;
											num2 = 1;
											if (!flag14)
											{
												LobbyInvite currentInvite = lobbyManager3.CurrentInvite;
												bool flag15 = lobbyManager3.CurrentInvite == null;
												num = 0;
												num2 = 1;
												if (!flag15)
												{
													bool flag16 = (object)currentInvite.FriendId == null;
													num = 0;
													num2 = 1;
													if (!flag16)
													{
														Result result2 = currentInvite.FriendId.ToString(out var outBuffer2);
														inviteFromVal = InviteFromVal;
														if (result2 != Result.Success)
														{
															// not recovered: Unmanaged memory load: [3CD87B0]
															object obj42 = 0;
															string text4 = ((Enum)(&ex)).ToString();
															// not recovered: Unmanaged memory load: [3CE4838]
															object obj43 = 0;
															text5 = (string)obj43 + text4;
															bool flag17 = (object)InviteFromVal == null;
															object obj44 = !flag17;
															ex = (NullReferenceException)obj42;
															if (obj44 != null)
															{
																goto IL_124d;
															}
															ex = (NullReferenceException)obj42;
															num = 0;
															num2 = (nint)text4;
														}
														else
														{
															bool flag18 = obj7 == null;
															object obj45 = !flag18;
															if (obj45 == null)
															{
															}
															text5 = outBuffer2;
															bool flag19 = (object)InviteFromVal == null;
															num = 0;
															num2 = unchecked((nint)null);
															if (!flag19)
															{
																goto IL_124d;
															}
														}
													}
												}
											}
										}
									}
									else if ((object)UIInvitePanel != null)
									{
										UIInvitePanel.SetActive(value: false);
										num = 0;
										goto IL_17fe;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_14ab;
		IL_14c7:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex16 = default;
		ex15 = ex16;
		goto IL_17c5;
		IL_124d:
		nint num11 = (nint)inviteFromVal;
		// not recovered: Unmanaged memory load: [v1046 @ X8_v25 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
		num = 0;
		// not recovered: Indirect call: [v1046 @ X8_v25 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		EOSLobbyManager lobbyManager4 = LobbyManager;
		bool flag20 = LobbyManager == null;
		num2 = (nint)text5;
		if (!flag20)
		{
			LobbyInvite currentInvite2 = lobbyManager4.CurrentInvite;
			bool flag21 = lobbyManager4.CurrentInvite == null;
			num2 = (nint)text5;
			if (!flag21)
			{
				Lobby lobby2 = currentInvite2.Lobby;
				bool flag22 = currentInvite2.Lobby == null;
				num2 = (nint)text5;
				if (!flag22)
				{
					bool flag23 = lobby2.Attributes == null;
					num2 = (nint)text5;
					if (!flag23)
					{
						Text inviteLevelVal = InviteLevelVal;
						System.__Canon _Canon = ((List<System.__Canon>)(object)lobby2.Attributes)[0];
						bool flag24 = _Canon == null;
						num = 0;
						num2 = unchecked((nint)null);
						if (!flag24)
						{
							bool flag25 = (object)InviteLevelVal == null;
							num = 0;
							num2 = unchecked((nint)null);
							if (!flag25)
							{
								nint num12 = (nint)inviteLevelVal;
								// not recovered: Unmanaged memory load: [v842 @ X8_v29 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
								num = 0;
								// not recovered: Indirect call: [v842 @ X8_v29 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
								goto IL_17fe;
							}
						}
					}
				}
			}
		}
		goto IL_14ab;
		IL_17c5:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_17fe:
		bool flag26 = currentLobby.IsValid();
		if (lastCurrentLobbyIsValid != flag26)
		{
			bool flag27 = currentLobby.IsValid();
			lastCurrentLobbyIsValid = flag27;
			if (currentLobby.IsValid())
			{
				UIOnLobbyUpdated(Result.Success);
			}
			else
			{
				UIOnLeaveLobby(Result.Success);
				object obj46 = this + 288;
				lastMemberCount = 0;
				currentLobbyOwnerCache = null;
				// not recovered: Method not found @1833880
			}
			bool active = currentLobby.IsValid();
			bool flag28 = (object)CurrentLobbyPanel == null;
			num2 = unchecked((nint)null);
			if (!flag28)
			{
				CurrentLobbyPanel.SetActive(active);
				return;
			}
			goto IL_14ab;
		}
		return;
		IL_14ab:
		NullReferenceException ex17 = new NullReferenceException();
		goto IL_14b9;
		IL_14b9:
		NullReferenceException ex18 = new NullReferenceException();
		goto IL_14c7;
		IL_18f0:
		if (UIMemberEntries == null)
		{
			goto IL_14ab;
		}
		List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)UIMemberEntries).GetEnumerator();
		List<System.__Canon>.Enumerator enumerator3 = default;
		List<System.__Canon>.Enumerator enumerator5 = default;
		List<System.__Canon>.Enumerator enumerator4;
		while (enumerator3.MoveNext())
		{
			bool flag29 = ex2 == null;
			enumerator4 = enumerator5;
			ex = (NullReferenceException)(&enumerator3);
			num2 = unchecked((nint)null);
			if (!flag29)
			{
				((UIMemberEntry)(object)ex2).UpdateUI();
				continue;
			}
			goto IL_14b9;
		}
		// not recovered: Method not found @277284C
		enumerator4 = enumerator5;
		ex = (NullReferenceException)(&enumerator3);
		num2 = unchecked((nint)null);
		ex18 = (NullReferenceException)(&enumerator3);
		goto IL_14c7;
	}

	[Token(Token = "0x6000404")]
	[Address(RVA = "0x1C3DC10", Offset = "0x1C39C10", Length = "0x4B0")]
	public void CreateNewLobbyButtonOnClick()
	{
		UIConsoleInputField bucketIdVal = BucketIdVal;
		Lobby lobby;
		if ((object)BucketIdVal != null)
		{
			InputField inputField = bucketIdVal.InputField;
			if ((object)bucketIdVal.InputField != null)
			{
				string text = inputField.m_Text;
				if (inputField.m_Text != null)
				{
					if (text._stringLength == 0)
					{
						// not recovered: Unmanaged memory load: [3CE4878]
						object message = 0;
						Debug.LogError(message);
						return;
					}
					// not recovered: Unmanaged memory load: [3CE2A90]
					object obj = 0;
					lobby = new Lobby();
					UIConsoleInputField bucketIdVal2 = BucketIdVal;
					if ((object)BucketIdVal != null)
					{
						InputField inputField2 = bucketIdVal2.InputField;
						if ((object)bucketIdVal2.InputField != null && lobby != null)
						{
							object obj2 = lobby + 48;
							obj2 = inputField2.m_Text;
							// not recovered: Method not found @1833880
							if ((object)MaxPlayersVal != null)
							{
								List<Dropdown.OptionData> options = MaxPlayersVal.options;
								Dropdown maxPlayersVal = MaxPlayersVal;
								if ((object)MaxPlayersVal != null && options != null)
								{
									System.__Canon _Canon = ((List<System.__Canon>)(object)options)[maxPlayersVal.m_Value];
									if (_Canon != null)
									{
										// not recovered: Unmanaged memory load: [3CE23E8]
										object obj3 = 0;
										// not recovered: Unmanaged memory load: [v152 @ X0_v17 (System.__Canon)+10]
										int maxNumLobbyMembers = int.Parse((string)0);
										lobby.MaxNumLobbyMembers = (uint)maxNumLobbyMembers;
										LobbyAttribute lobbyAttribute = new LobbyAttribute();
										if (lobbyAttribute != null)
										{
											// not recovered: Unmanaged memory load: [3CE4890]
											object obj4 = 0;
											object obj5 = lobbyAttribute + 24;
											obj5 = obj4;
											// not recovered: Method not found @1833880
											if ((object)LevelVal != null)
											{
												List<Dropdown.OptionData> options2 = LevelVal.options;
												Dropdown levelVal = LevelVal;
												if ((object)LevelVal != null && options2 != null)
												{
													System.__Canon _Canon2 = ((List<System.__Canon>)(object)options2)[levelVal.m_Value];
													if (_Canon2 != null)
													{
														object obj6 = lobbyAttribute + 72;
														// not recovered: Unmanaged memory load: [v156 @ X0_v27 (System.__Canon)+10]
														obj6 = 0;
														// not recovered: Method not found @1833880
														// not recovered: Unmanaged memory load: [A1C7C0]
														_ = 0;
														List<System.__Canon> attributes = (List<System.__Canon>)(object)lobby.Attributes;
														if (lobby.Attributes != null)
														{
															// not recovered: Unmanaged memory load: [3CE2A20]
															object obj7 = 0;
															System.__Canon[] items = attributes._items;
															object obj8 = obj7;
															int version = attributes._version + 1;
															attributes._version = version;
															if (attributes._items != null)
															{
																bool flag = attributes._size < items.Length;
																object obj9 = !flag;
																if (obj9 == null)
																{
																	int size = attributes._size + 1;
																	attributes._size = size;
																	bool flag2 = attributes._size < items.Length;
																	object obj10 = !flag2;
																	if (obj10 != null)
																	{
																		goto IL_09ed;
																	}
																	object obj11 = attributes._items + attributes._size;
																	object obj12 = obj11 + 32;
																	obj12 = lobbyAttribute;
																	// not recovered: Method not found @1833880
																	object obj13 = 0;
																}
																else
																{
																	// not recovered: Unmanaged memory load: [v93 @ X9_v3+38]
																	object obj14 = 0;
																	// not recovered: Unmanaged memory load: [v382 @ X8_v50+58]
																	object obj13 = 0;
																	((List<System.__Canon>)(object)lobby.Attributes).AddWithResize((System.__Canon)(object)lobbyAttribute);
																}
																LobbyAttribute lobbyAttribute2 = new LobbyAttribute();
																if (lobbyAttribute2 != null)
																{
																	// not recovered: Unmanaged memory load: [3CE24D0]
																	object obj15 = 0;
																	object obj16 = lobbyAttribute2 + 24;
																	obj16 = obj15;
																	// not recovered: Method not found @1833880
																	Toggle antiCheatEnabledVal = AntiCheatEnabledVal;
																	if ((object)AntiCheatEnabledVal != null)
																	{
																		bool? flag3 = antiCheatEnabledVal.m_IsOn;
																		lobbyAttribute2.Visibility = LobbyAttributeVisibility.Public;
																		lobbyAttribute2.AsBool = (bool?)(object)0;
																		List<System.__Canon> attributes2 = (List<System.__Canon>)(object)lobby.Attributes;
																		if (lobby.Attributes != null)
																		{
																			System.__Canon[] items2 = attributes2._items;
																			int version2 = attributes2._version + 1;
																			attributes2._version = version2;
																			if (attributes2._items != null)
																			{
																				bool flag4 = attributes2._size < items2.Length;
																				object obj17 = !flag4;
																				if (obj17 == null)
																				{
																					int size2 = attributes2._size + 1;
																					attributes2._size = size2;
																					bool flag5 = attributes2._size < items2.Length;
																					object obj18 = !flag5;
																					if (obj18 != null)
																					{
																						goto IL_09ed;
																					}
																					object obj19 = attributes2._items + attributes2._size;
																					object obj20 = obj19 + 32;
																					obj20 = lobbyAttribute2;
																					// not recovered: Method not found @1833880
																				}
																				else
																				{
																					((List<System.__Canon>)(object)lobby.Attributes).AddWithResize((System.__Canon)(object)lobbyAttribute2);
																				}
																				if ((object)PermissionVal != null)
																				{
																					List<Dropdown.OptionData> options3 = PermissionVal.options;
																					Dropdown permissionVal = PermissionVal;
																					if ((object)PermissionVal != null && options3 != null)
																					{
																						System.__Canon _Canon3 = ((List<System.__Canon>)(object)options3)[permissionVal.m_Value];
																						if (_Canon3 != null)
																						{
																							lobby.LobbyPermissionLevel = LobbyPermissionLevel.Publicadvertised;
																							// not recovered: Unmanaged memory load: [v163 @ X0_v42 (System.__Canon)+10]
																							if ((nint)0 != 0)
																							{
																								// not recovered: Unmanaged memory load: [3CE4888]
																								object value = 0;
																								// not recovered: Unmanaged memory load: [v163 @ X0_v42 (System.__Canon)+10]
																								LobbyPermissionLevel lobbyPermissionLevel;
																								if (((string)0).Equals((string)value, StringComparison.OrdinalIgnoreCase))
																								{
																									lobbyPermissionLevel = LobbyPermissionLevel.Joinviapresence;
																								}
																								else
																								{
																									// not recovered: Unmanaged memory load: [3CE4880]
																									object value2 = 0;
																									// not recovered: Unmanaged memory load: [v163 @ X0_v42 (System.__Canon)+10]
																									if (!((string)0).Equals((string)value2, StringComparison.OrdinalIgnoreCase))
																									{
																										goto IL_0a2f;
																									}
																									lobbyPermissionLevel = LobbyPermissionLevel.Inviteonly;
																								}
																								lobby.LobbyPermissionLevel = lobbyPermissionLevel;
																								goto IL_0a2f;
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_09df;
		IL_0a2f:
		Toggle allowInvitesVal = AllowInvitesVal;
		if ((object)AllowInvitesVal != null)
		{
			lobby.AllowInvites = allowInvitesVal.m_IsOn;
			Toggle presenceEnabledVal = PresenceEnabledVal;
			if ((object)PresenceEnabledVal != null)
			{
				lobby.PresenceEnabled = presenceEnabledVal.m_IsOn;
				Toggle rTCVoiceRoomEnabledVal = RTCVoiceRoomEnabledVal;
				if ((object)RTCVoiceRoomEnabledVal != null)
				{
					// not recovered: Unmanaged memory load: [3CE2CE8]
					object obj21 = 0;
					// not recovered: Unmanaged memory load: [3CE4870]
					object obj22 = 0;
					lobby.RTCRoomEnabled = rTCVoiceRoomEnabledVal.m_IsOn;
					EOSLobbyManager.OnLobbyCallback createLobbyCompleted = new EOSLobbyManager.OnLobbyCallback(this, (IntPtr)obj22);
					if (LobbyManager != null)
					{
						LobbyManager.CreateLobby(lobby, createLobbyCompleted);
						EventSystem current = EventSystem.current;
						if ((object)ModifyLobbyButton != null)
						{
							GameObject selectedGameObject = ModifyLobbyButton.gameObject;
							if ((object)current != null)
							{
								current.SetSelectedGameObject(selectedGameObject);
								return;
							}
						}
					}
				}
			}
		}
		goto IL_09df;
		IL_09df:
		NullReferenceException ex = new NullReferenceException();
		goto IL_09ed;
		IL_09ed:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000405")]
	[Address(RVA = "0x1C3E0C0", Offset = "0x1C3A0C0", Length = "0x3E0")]
	public void ModifyLobbyButtonOnClick()
	{
		EOSLobbyManager lobbyManager = LobbyManager;
		Lobby lobby;
		if (LobbyManager != null)
		{
			Lobby currentLobby = lobbyManager.CurrentLobby;
			if (lobbyManager.CurrentLobby == null || !lobbyManager.CurrentLobby.IsValid())
			{
				// not recovered: Unmanaged memory load: [3CE48A0]
				object message = 0;
				Debug.LogError(message);
				return;
			}
			// not recovered: Unmanaged memory load: [3CE2A90]
			object obj = 0;
			lobby = new Lobby();
			UIConsoleInputField bucketIdVal = BucketIdVal;
			if ((object)BucketIdVal != null)
			{
				InputField inputField = bucketIdVal.InputField;
				if ((object)bucketIdVal.InputField != null && lobby != null)
				{
					object obj2 = lobby + 48;
					obj2 = inputField.m_Text;
					// not recovered: Method not found @1833880
					if (string.IsNullOrEmpty((string)obj2))
					{
						// not recovered: Unmanaged memory load: [3CE48A8]
						object obj3 = 0;
						// not recovered: Unmanaged memory load: [3CE4898]
						object obj4 = 0;
						string message2 = (string)obj3 + currentLobby.BucketId + (string)obj4;
						Debug.Log(message2);
						obj2 = currentLobby.BucketId;
						// not recovered: Method not found @1833880
					}
					if ((object)MaxPlayersVal != null)
					{
						List<Dropdown.OptionData> options = MaxPlayersVal.options;
						Dropdown maxPlayersVal = MaxPlayersVal;
						if ((object)MaxPlayersVal != null && options != null)
						{
							System.__Canon _Canon = ((List<System.__Canon>)(object)options)[maxPlayersVal.m_Value];
							if (_Canon != null)
							{
								// not recovered: Unmanaged memory load: [v130 @ X0_v22 (System.__Canon)+10]
								int maxNumLobbyMembers = int.Parse((string)0);
								// not recovered: Unmanaged memory load: [3CE23E8]
								object obj5 = 0;
								lobby.MaxNumLobbyMembers = (uint)maxNumLobbyMembers;
								LobbyAttribute lobbyAttribute = new LobbyAttribute();
								if (lobbyAttribute != null)
								{
									// not recovered: Unmanaged memory load: [3CE4890]
									object obj6 = 0;
									object obj7 = lobbyAttribute + 24;
									obj7 = obj6;
									// not recovered: Method not found @1833880
									if ((object)LevelVal != null)
									{
										List<Dropdown.OptionData> options2 = LevelVal.options;
										Dropdown levelVal = LevelVal;
										if ((object)LevelVal != null && options2 != null)
										{
											System.__Canon _Canon2 = ((List<System.__Canon>)(object)options2)[levelVal.m_Value];
											if (_Canon2 != null)
											{
												object obj8 = lobbyAttribute + 72;
												// not recovered: Unmanaged memory load: [v134 @ X0_v32 (System.__Canon)+10]
												obj8 = 0;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [A1C7C0]
												_ = 0;
												List<System.__Canon> attributes = (List<System.__Canon>)(object)lobby.Attributes;
												if (lobby.Attributes != null)
												{
													System.__Canon[] items = attributes._items;
													int version = attributes._version + 1;
													attributes._version = version;
													if (attributes._items != null)
													{
														bool flag = attributes._size < items.Length;
														object obj9 = !flag;
														if (obj9 == null)
														{
															int size = attributes._size + 1;
															attributes._size = size;
															bool flag2 = attributes._size < items.Length;
															object obj10 = !flag2;
															if (obj10 != null)
															{
																goto IL_0742;
															}
															object obj11 = attributes._items + attributes._size;
															object obj12 = obj11 + 32;
															obj12 = lobbyAttribute;
															// not recovered: Method not found @1833880
														}
														else
														{
															((List<System.__Canon>)(object)lobby.Attributes).AddWithResize((System.__Canon)(object)lobbyAttribute);
														}
														if ((object)PermissionVal != null)
														{
															List<Dropdown.OptionData> options3 = PermissionVal.options;
															Dropdown permissionVal = PermissionVal;
															if ((object)PermissionVal != null && options3 != null)
															{
																System.__Canon _Canon3 = ((List<System.__Canon>)(object)options3)[permissionVal.m_Value];
																if (_Canon3 != null)
																{
																	lobby.LobbyPermissionLevel = LobbyPermissionLevel.Publicadvertised;
																	// not recovered: Unmanaged memory load: [v138 @ X0_v39 (System.__Canon)+10]
																	if ((nint)0 != 0)
																	{
																		// not recovered: Unmanaged memory load: [3CE48B0]
																		object value = 0;
																		// not recovered: Unmanaged memory load: [v138 @ X0_v39 (System.__Canon)+10]
																		LobbyPermissionLevel lobbyPermissionLevel;
																		if (((string)0).Equals((string)value, StringComparison.OrdinalIgnoreCase))
																		{
																			lobbyPermissionLevel = LobbyPermissionLevel.Joinviapresence;
																		}
																		else
																		{
																			// not recovered: Unmanaged memory load: [3CE4880]
																			object value2 = 0;
																			// not recovered: Unmanaged memory load: [v138 @ X0_v39 (System.__Canon)+10]
																			if (!((string)0).Equals((string)value2, StringComparison.OrdinalIgnoreCase))
																			{
																				goto IL_0784;
																			}
																			lobbyPermissionLevel = LobbyPermissionLevel.Inviteonly;
																		}
																		lobby.LobbyPermissionLevel = lobbyPermissionLevel;
																		goto IL_0784;
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_0734;
		IL_0734:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0742;
		IL_0742:
		throw new IndexOutOfRangeException();
		IL_0784:
		Toggle allowInvitesVal = AllowInvitesVal;
		if ((object)AllowInvitesVal != null)
		{
			// not recovered: Unmanaged memory load: [3CE2CE8]
			object obj13 = 0;
			lobby.AllowInvites = allowInvitesVal.m_IsOn;
			object obj14 = default;
			EOSLobbyManager.OnLobbyCallback modififyLobbyCompleted = new EOSLobbyManager.OnLobbyCallback(this, (IntPtr)obj14);
			// not recovered: Unmanaged memory load: [3CE4870]
			obj14 = 0;
			if (LobbyManager != null)
			{
				LobbyManager.ModifyLobby(lobby, modififyLobbyCompleted);
				return;
			}
		}
		goto IL_0734;
	}

	[Token(Token = "0x6000406")]
	[Address(RVA = "0x1C3E4A0", Offset = "0x1C3A4A0", Length = "0x90")]
	public void LeaveLobbyButtonOnClick()
	{
		// not recovered: Unmanaged memory load: [3CE2CE8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE48B8]
		object obj2 = 0;
		EOSLobbyManager.OnLobbyCallback leaveLobbyCompleted = new EOSLobbyManager.OnLobbyCallback(this, (IntPtr)obj2);
		LobbyManager.LeaveLobby(leaveLobbyCompleted);
	}

	[Token(Token = "0x6000407")]
	[Address(RVA = "0x1C3E530", Offset = "0x1C3A530", Length = "0xC0")]
	public void AddMemberAttributeOnClick()
	{
		// not recovered: Unmanaged memory load: [3CE23E8]
		object obj = 0;
		LobbyAttribute lobbyAttribute = new LobbyAttribute();
		// not recovered: Unmanaged memory load: [3CE48C0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE48C8]
		object obj3 = 0;
		object obj4 = lobbyAttribute + 24;
		obj4 = obj2;
		// not recovered: Method not found @1833880
		object obj5 = lobbyAttribute + 72;
		obj5 = obj3;
		// not recovered: Unmanaged memory load: [A1C7C0]
		_ = 0;
		// not recovered: Method not found @1833880
		LobbyManager.SetMemberAttribute(lobbyAttribute);
	}

	[Token(Token = "0x6000408")]
	[Address(RVA = "0x1C3E5F0", Offset = "0x1C3A5F0", Length = "0xAC")]
	public void JoinButtonOnClick(Lobby lobbyRef, LobbyDetails lobbyDetailsRef)
	{
		// not recovered: Unmanaged memory load: [3CE2CE8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4870]
		object obj2 = 0;
		EOSLobbyManager.OnLobbyCallback joinLobbyCompleted = new EOSLobbyManager.OnLobbyCallback(this, (IntPtr)obj2);
		LobbyManager.JoinLobby(lobbyRef.Id, lobbyDetailsRef, presenceEnabled: true, joinLobbyCompleted);
	}

	[Token(Token = "0x6000409")]
	[Address(RVA = "0x1C3E69C", Offset = "0x1C3A69C", Length = "0xE4")]
	public void MuteButtonOnClick(ProductUserId productUserId)
	{
		// not recovered: Unmanaged memory load: [3CE48D0]
		object obj = 0;
		_003C_003Ec__DisplayClass49_0 obj2 = new _003C_003Ec__DisplayClass49_0();
		// not recovered: Unmanaged memory load: [3CE2CE8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE48D8]
		object obj4 = 0;
		object obj5 = obj2 + 16;
		obj5 = productUserId;
		// not recovered: Method not found @1833880
		EOSLobbyManager.OnLobbyCallback toggleMuteCompleted = new EOSLobbyManager.OnLobbyCallback(obj2, (IntPtr)obj4);
		LobbyManager.ToggleMute((ProductUserId)obj5, toggleMuteCompleted);
	}

	[Token(Token = "0x600040A")]
	[Address(RVA = "0x1C3E780", Offset = "0x1C3A780", Length = "0x1C")]
	public void KickButtonOnClick(ProductUserId productUserId)
	{
		LobbyManager.KickMember(productUserId, null);
	}

	[Token(Token = "0x600040B")]
	[Address(RVA = "0x1C3E79C", Offset = "0x1C3A79C", Length = "0x1C")]
	public void PromoteButtonOnClick(ProductUserId productUserId)
	{
		LobbyManager.PromoteMember(productUserId, null);
	}

	[Token(Token = "0x600040C")]
	[Address(RVA = "0x1C3E7B8", Offset = "0x1C3A7B8", Length = "0x1C")]
	public void EnablePressToTalkToggleOnClick(ProductUserId productUserId)
	{
		LobbyManager.EnablePressToTalk(productUserId, null);
	}

	[Token(Token = "0x600040D")]
	[Address(RVA = "0x1C3E7D4", Offset = "0x1C3A7D4", Length = "0xA4")]
	public void AcceptInviteButtonOnClick()
	{
		Toggle invitePresence = InvitePresence;
		// not recovered: Unmanaged memory load: [3CE2CE8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4870]
		object obj2 = 0;
		EOSLobbyManager.OnLobbyCallback acceptLobbyInviteCompleted = new EOSLobbyManager.OnLobbyCallback(this, (IntPtr)obj2);
		bool flag = !invitePresence.m_IsOn;
		bool enablePresence = !flag;
		LobbyManager.AcceptCurrentLobbyInvite(enablePresence, acceptLobbyInviteCompleted);
	}

	[Token(Token = "0x600040E")]
	[Address(RVA = "0x1C3E878", Offset = "0x1C3A878", Length = "0x18")]
	public void DeclineInviteButtonOnClick()
	{
		LobbyManager.DeclineLobbyInvite();
	}

	[Token(Token = "0x600040F")]
	[Address(RVA = "0x1C3E890", Offset = "0x1C3A890", Length = "0x14")]
	public override void OnFriendInteractButtonClicked(FriendData friendData)
	{
		LobbyInviteButtonOnClick(friendData.UserId);
	}

	[Token(Token = "0x6000410")]
	[Address(RVA = "0x1C3E9F4", Offset = "0x1C3A9F4", Length = "0x40")]
	public override string GetFriendInteractButtonText()
	{
		// not recovered: Unmanaged memory load: [3CE4618]
		return (string)0;
	}

	[Token(Token = "0x6000411")]
	[Address(RVA = "0x1C3EA34", Offset = "0x1C3AA34", Length = "0x130")]
	public override FriendInteractionState GetFriendInteractionState(FriendData friendData)
	{
		// not recovered: Unmanaged memory load: [3CE48F0]
		object obj = 0;
		_003C_003Ec__DisplayClass57_0 obj2 = new _003C_003Ec__DisplayClass57_0();
		if (obj2 != null)
		{
			object obj3 = obj2 + 16;
			obj3 = friendData;
			// not recovered: Method not found @1833880
			if (obj3 != null)
			{
				if (!((FriendData)obj3).IsFriend())
				{
					goto IL_01d3;
				}
				if (obj3 != null)
				{
					if (!((FriendData)obj3).IsOnline() || !IsCurrentLobbyValid())
					{
						goto IL_01d3;
					}
					EOSLobbyManager lobbyManager = LobbyManager;
					if (LobbyManager != null)
					{
						Lobby currentLobby = lobbyManager.CurrentLobby;
						if (lobbyManager.CurrentLobby != null)
						{
							// not recovered: Unmanaged memory load: [3CE2430]
							object obj4 = 0;
							object obj5 = default;
							Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj5);
							// not recovered: Unmanaged memory load: [3CE48F8]
							obj5 = 0;
							if (currentLobby.Members != null)
							{
								System.__Canon _Canon = ((List<System.__Canon>)(object)currentLobby.Members).Find(match);
								bool flag = _Canon == null;
								return (FriendInteractionState)((flag ? 1u : 0u) << 1);
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (FriendInteractionState)ex;
		IL_01d3:
		return FriendInteractionState.Disabled;
	}

	[Token(Token = "0x6000412")]
	[Address(RVA = "0x1C3E8A4", Offset = "0x1C3A8A4", Length = "0x150")]
	public void LobbyInviteButtonOnClick(EpicAccountId userId)
	{
		bool cachedFriends = FriendsManager.GetCachedFriends(out var Friends);
		object message;
		if (((Dictionary<System.__Canon, System.__Canon>)(object)Friends).TryGetValue((System.__Canon)(object)userId, out System.__Canon _))
		{
			// not recovered: Unmanaged memory load: [v52 @ stack_-30_v3 (System.__Canon)+20]
			bool flag = (Handle)0 == null;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [v52 @ stack_-30_v3 (System.__Canon)+20]
				if (((ProductUserId)0).IsValid())
				{
					EOSLobbyManager lobbyManager = LobbyManager;
					// not recovered: Unmanaged memory load: [v52 @ stack_-30_v3 (System.__Canon)+20]
					lobbyManager.SendInvite((ProductUserId)0);
					return;
				}
			}
			// not recovered: Unmanaged memory load: [3CE48E8]
			message = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE48E0]
			message = 0;
		}
		Debug.LogError(message);
	}

	[Token(Token = "0x6000413")]
	[Address(RVA = "0x1C3EB64", Offset = "0x1C3AB64", Length = "0x24")]
	public bool IsCurrentLobbyValid()
	{
		EOSLobbyManager lobbyManager = LobbyManager;
		if (LobbyManager != null && lobbyManager.CurrentLobby != null)
		{
			return lobbyManager.CurrentLobby.IsValid();
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000414")]
	[Address(RVA = "0x1C3D354", Offset = "0x1C39354", Length = "0x39C")]
	private unsafe void UIOnLobbyUpdated(Result result)
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		GameObject gameObject2;
		bool flag12;
		IndexOutOfRangeException ex = default;
		nint num3;
		Result result2 = default;
		if (result2 != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			object obj3 = default;
			result2 = (Result)(int)(&obj3);
			if (!flag)
			{
				object obj4 = default;
				bool flag2 = obj4 == null;
				Result result3 = (Result)(int)(&obj3);
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v184 @ X8_v33 (Il2CppClass<System.Object[]>)+40]
					result3 = Result.Success;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					// not recovered: Unmanaged memory load: [v184 @ X8_v33 (Il2CppClass<System.Object[]>)+40]
					result2 = Result.Success;
					if (flag3)
					{
						goto IL_0629;
					}
				}
				bool flag4 = array.Length == 0;
				result2 = result3;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CE4840]
					object format = 0;
					object obj5 = array + 32;
					obj5 = obj4;
					// not recovered: Method not found @1833880
					Debug.LogErrorFormat((string)format, array);
					return;
				}
				goto IL_061b;
			}
		}
		else
		{
			EOSLobbyManager lobbyManager = LobbyManager;
			if (LobbyManager != null)
			{
				Lobby currentLobby = lobbyManager.CurrentLobby;
				if (lobbyManager.CurrentLobby != null)
				{
					if (lobbyManager.CurrentLobby.IsValid())
					{
						bool flag5 = string.IsNullOrEmpty(currentLobby.Id);
						bool flag6 = !flag5;
						object obj6 = !flag6;
						result2 = Result.Success;
						if (obj6 == null)
						{
							Text lobbyIdVal = LobbyIdVal;
							bool flag7 = (object)LobbyIdVal == null;
							result2 = Result.Success;
							if (flag7)
							{
								goto IL_060d;
							}
							nint num2 = (nint)lobbyIdVal;
							result2 = (Result)currentLobby.Id;
							// not recovered: Unmanaged memory load: [v224 @ X8_v29 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
							num3 = 0;
							// not recovered: Indirect call: [v224 @ X8_v29 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
						}
						if ((object)CreateLobbyButton != null)
						{
							GameObject gameObject = CreateLobbyButton.gameObject;
							bool flag8 = (object)gameObject == null;
							result2 = Result.Success;
							if (!flag8)
							{
								gameObject.SetActive(value: false);
								EOSManager.EOSSingleton instance = EOSManager.Instance;
								bool flag9 = instance == null;
								num3 = unchecked((nint)null);
								result2 = Result.Success;
								if (!flag9)
								{
									// not recovered: Unmanaged memory load: [3CD8890]
									object obj7 = 0;
									object obj8 = obj7;
									// not recovered: Unmanaged memory load: [v310 @ X0_v34+98]
									object obj9 = 0;
									Lobby currentLobby2 = lobbyManager.CurrentLobby;
									// not recovered: Unmanaged memory load: [v312 @ X8_v20+10]
									if (currentLobby2.IsOwner((ProductUserId)0))
									{
										// not recovered: Unmanaged memory load: [3CE4848]
										object message = 0;
										Debug.Log(message);
										bool flag10 = (object)ModifyLobbyButton == null;
										num3 = unchecked((nint)null);
										result2 = Result.Success;
										if (!flag10)
										{
											gameObject2 = ModifyLobbyButton.gameObject;
											bool flag11 = (object)gameObject2 == null;
											num3 = unchecked((nint)null);
											result2 = Result.Success;
											if (!flag11)
											{
												flag12 = true;
												goto IL_06a8;
											}
										}
									}
									else
									{
										// not recovered: Unmanaged memory load: [3CE4858]
										object message2 = 0;
										Debug.Log(message2);
										bool flag13 = (object)ModifyLobbyButton == null;
										num3 = unchecked((nint)null);
										result2 = Result.Success;
										if (!flag13)
										{
											gameObject2 = ModifyLobbyButton.gameObject;
											bool flag14 = (object)gameObject2 == null;
											num3 = unchecked((nint)null);
											result2 = Result.Success;
											if (!flag14)
											{
												flag12 = false;
												goto IL_06a8;
											}
										}
									}
								}
							}
						}
					}
					else
					{
						// not recovered: Unknown call target operand: "SzArrayNew"
						object[] array2 = default;
						bool flag15 = array2 == null;
						result2 = Result.NoConnection;
						if (!flag15)
						{
							bool flag16 = currentLobby.Id == null;
							Result result4 = Result.NoConnection;
							if (!flag16)
							{
								nint num4 = (nint)array2;
								// not recovered: Unmanaged memory load: [v185 @ X8_v12 (Il2CppClass<System.Object[]>)+40]
								result4 = Result.Success;
								// not recovered: Method not found @1833984
								bool flag17 = ex == null;
								// not recovered: Unmanaged memory load: [v185 @ X8_v12 (Il2CppClass<System.Object[]>)+40]
								result2 = Result.Success;
								if (flag17)
								{
									goto IL_0629;
								}
							}
							bool flag18 = array2.Length == 0;
							result2 = result4;
							if (!flag18)
							{
								object obj10 = array2 + 32;
								obj10 = currentLobby.Id;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CE4850]
								object format2 = 0;
								Debug.LogErrorFormat((string)format2, array2);
								return;
							}
							goto IL_061b;
						}
					}
				}
			}
		}
		goto IL_060d;
		IL_0629:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_061b:
		ex = new IndexOutOfRangeException();
		goto IL_0629;
		IL_06a8:
		gameObject2.SetActive(flag12);
		bool flag19 = (object)LeaveLobbyButton == null;
		num3 = unchecked((nint)null);
		result2 = (flag12 ? Result.NoConnection : Result.Success);
		if (!flag19)
		{
			GameObject gameObject3 = LeaveLobbyButton.gameObject;
			bool flag20 = (object)gameObject3 == null;
			num3 = unchecked((nint)null);
			result2 = Result.Success;
			if (!flag20)
			{
				gameObject3.SetActive(value: true);
				bool flag21 = (object)AddMemberAttributeButton == null;
				num3 = unchecked((nint)null);
				result2 = Result.NoConnection;
				if (!flag21)
				{
					GameObject gameObject4 = AddMemberAttributeButton.gameObject;
					bool flag22 = (object)gameObject4 == null;
					num3 = unchecked((nint)null);
					result2 = Result.Success;
					if (!flag22)
					{
						gameObject4.SetActive(value: true);
						nint num5 = (nint)this;
						// not recovered: Unmanaged memory load: [v258 @ X8_v23 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.UILobbiesMenu>)+218]
						object obj11 = 0;
						// not recovered: Unmanaged memory load: [v258 @ X8_v23 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.UILobbiesMenu>)+210]
						object obj12 = 0;
						// not recovered: Indirect jump: v227 @ X3_v1 (should have been resolved before IL gen)
					}
				}
			}
		}
		goto IL_060d;
		IL_060d:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_061b;
	}

	[Token(Token = "0x6000415")]
	[Address(RVA = "0x1C3D6F0", Offset = "0x1C396F0", Length = "0x520")]
	private unsafe void UIOnLeaveLobby(Result result)
	{
		Result result2;
		object obj19;
		OutOfMemoryException ex4;
		object obj31;
		IndexOutOfRangeException ex = default;
		nint num3;
		if (result != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			result2 = result;
			Result result3 = (Result)(int)(&result2);
			if (!flag)
			{
				object obj3 = default;
				bool flag2 = obj3 == null;
				Result result4 = (Result)(int)(&result2);
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v263 @ X8_v51 (Il2CppClass<System.Object[]>)+40]
					result4 = Result.Success;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					result2 = result;
					// not recovered: Unmanaged memory load: [v263 @ X8_v51 (Il2CppClass<System.Object[]>)+40]
					result3 = Result.Success;
					if (flag3)
					{
						goto IL_0837;
					}
				}
				bool flag4 = array.Length == 0;
				result2 = result;
				result3 = result4;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CE4860]
					object format = 0;
					object obj4 = array + 32;
					obj4 = obj3;
					// not recovered: Method not found @1833880
					Debug.LogErrorFormat((string)format, array);
					return;
				}
				goto IL_0829;
			}
		}
		else
		{
			Text lobbyIdVal = LobbyIdVal;
			bool flag5 = (object)LobbyIdVal == null;
			Result result3 = result;
			if (!flag5)
			{
				// not recovered: Unmanaged memory load: [3CE4868]
				object obj5 = 0;
				nint num2 = (nint)lobbyIdVal;
				result3 = (Result)obj5;
				// not recovered: Unmanaged memory load: [v68 @ X8_v20 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
				num3 = 0;
				// not recovered: Indirect call: [v68 @ X8_v20 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
				Text ownerIdVal = OwnerIdVal;
				if ((object)OwnerIdVal != null)
				{
					nint num4 = (nint)ownerIdVal;
					// not recovered: Unmanaged memory load: [v182 @ X8_v21 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
					num3 = 0;
					// not recovered: Indirect call: [v182 @ X8_v21 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
					object obj6 = this + 288;
					currentLobbyOwnerCache = null;
					// not recovered: Method not found @1833880
					bool flag6 = (object)CreateLobbyButton == null;
					result3 = Result.Success;
					if (!flag6)
					{
						GameObject gameObject = CreateLobbyButton.gameObject;
						bool flag7 = (object)gameObject == null;
						result3 = Result.Success;
						if (!flag7)
						{
							gameObject.SetActive(value: true);
							bool flag8 = (object)ModifyLobbyButton == null;
							num3 = unchecked((nint)null);
							result3 = Result.NoConnection;
							if (!flag8)
							{
								GameObject gameObject2 = ModifyLobbyButton.gameObject;
								bool flag9 = (object)gameObject2 == null;
								num3 = unchecked((nint)null);
								result3 = Result.Success;
								if (!flag9)
								{
									gameObject2.SetActive(value: false);
									bool flag10 = (object)LeaveLobbyButton == null;
									num3 = unchecked((nint)null);
									result3 = Result.Success;
									if (!flag10)
									{
										GameObject gameObject3 = LeaveLobbyButton.gameObject;
										bool flag11 = (object)gameObject3 == null;
										num3 = unchecked((nint)null);
										result3 = Result.Success;
										if (!flag11)
										{
											gameObject3.SetActive(value: false);
											bool flag12 = (object)AddMemberAttributeButton == null;
											num3 = unchecked((nint)null);
											result3 = Result.Success;
											if (!flag12)
											{
												GameObject gameObject4 = AddMemberAttributeButton.gameObject;
												bool flag13 = (object)gameObject4 == null;
												num3 = unchecked((nint)null);
												result3 = Result.Success;
												if (!flag13)
												{
													gameObject4.SetActive(value: false);
													EventSystem current = EventSystem.current;
													bool flag14 = (object)CreateLobbyButton == null;
													num3 = unchecked((nint)null);
													result3 = Result.Success;
													if (!flag14)
													{
														GameObject gameObject5 = CreateLobbyButton.gameObject;
														bool flag15 = (object)current == null;
														num3 = unchecked((nint)null);
														result3 = Result.Success;
														if (!flag15)
														{
															current.SetSelectedGameObject(gameObject5);
															bool flag16 = (object)MemberContentParent == null;
															num3 = unchecked((nint)null);
															result3 = (Result)gameObject5;
															if (!flag16)
															{
																Transform transform = MemberContentParent.transform;
																bool flag17 = (object)transform == null;
																num3 = unchecked((nint)null);
																result3 = Result.Success;
																if (!flag17)
																{
																	IEnumerator enumerator = transform.GetEnumerator();
																	// not recovered: Unmanaged memory load: [3CD4D10]
																	object obj7 = 0;
																	// not recovered: Unmanaged memory load: [3CD4D20]
																	object obj8 = 0;
																	num3 = unchecked((nint)null);
																	object obj9 = 0;
																	result3 = Result.Success;
																	Component component = default;
																	object obj21 = default;
																	object obj22 = default;
																	object obj24 = default;
																	object obj20;
																	while (true)
																	{
																		if (enumerator == null)
																		{
																			goto IL_07d3;
																		}
																		nint num5 = (nint)enumerator;
																		// not recovered: Unmanaged memory load: [v646 @ X8_v31 (Il2CppClass<System.Collections.IEnumerator>)+126]
																		object obj10 = 0;
																		// not recovered: Unmanaged memory load: [v646 @ X8_v31 (Il2CppClass<System.Collections.IEnumerator>)+126]
																		if ((nint)0 == 0)
																		{
																			goto IL_05be;
																		}
																		// not recovered: Unmanaged memory load: [v646 @ X8_v31 (Il2CppClass<System.Collections.IEnumerator>)+90]
																		object obj11 = (nint)0 + (nint)8;
																		while (true)
																		{
																			// not recovered: Unmanaged memory load: [v742 @ X10_v29-8]
																			if (0 == (nint)obj7)
																			{
																				break;
																			}
																			obj10--;
																			obj11 += 16;
																			if ((nint)obj10 != 1)
																			{
																				continue;
																			}
																			goto IL_05be;
																		}
																		object obj12 = num5 + obj11;
																		object obj13 = obj12 + 304;
																		goto IL_0a64;
																		IL_0aeb:
																		// not recovered: Unmanaged memory load: [v835 @ X0_v70+8]
																		result3 = Result.Success;
																		// not recovered: Indirect call: [v835 @ X0_v70] (should have been resolved before IL gen)
																		if ((object)component != null)
																		{
																			result3 = (Result)obj8;
																			nint num6 = (nint)component;
																			// not recovered: Unmanaged memory load: [v838 @ X8_v37 (Il2CppClass<UnityEngine.Component>)+128]
																			nint num7 = 0;
																			// not recovered: Unmanaged memory load: [v256 @ X1_v8 (Epic.OnlineServices.Result)+128]
																			bool flag18 = num7 < 0;
																			object obj14 = !flag18;
																			object obj15 = ~obj14;
																			if (obj15 == null)
																			{
																				// not recovered: Unmanaged memory load: [v838 @ X8_v37 (Il2CppClass<UnityEngine.Component>)+A8]
																				nint num8 = 0;
																				// not recovered: Unmanaged memory load: [v256 @ X1_v8 (Epic.OnlineServices.Result)+128]
																				object obj16 = num8 + 0;
																				// not recovered: Unmanaged memory load: [v850 @ X8_v40-8]
																				if ((nint)0 == (nint)result3)
																				{
																					GameObject obj17 = component.gameObject;
																					bool flag19 = obj9 == null;
																					object obj18 = !flag19;
																					if (obj18 == null)
																					{
																						obj9 = 1;
																					}
																					UnityEngine.Object.Destroy(obj17);
																					result3 = Result.Success;
																					continue;
																				}
																			}
																			InvalidCastException ex2 = new InvalidCastException();
																			goto IL_07d3;
																		}
																		goto IL_07ef;
																		IL_07ef:
																		NullReferenceException ex3 = new NullReferenceException();
																		obj19 = 0;
																		ex4 = null;
																		obj20 = (object)(&obj21);
																		result2 = (Result)(int)(&obj22);
																		goto IL_081b;
																		IL_07e1:
																		NullReferenceException ex5 = new NullReferenceException();
																		goto IL_07ef;
																		IL_07d3:
																		NullReferenceException ex6 = new NullReferenceException();
																		goto IL_07e1;
																		IL_05be:
																		// not recovered: Method not found @186D9C8
																		num3 = unchecked((nint)null);
																		goto IL_0a64;
																		IL_0a64:
																		// not recovered: Unmanaged memory load: [v772 @ X0_v67+8]
																		result3 = Result.Success;
																		// not recovered: Indirect call: [v772 @ X0_v67] (should have been resolved before IL gen)
																		object obj23 = obj24 & 1;
																		bool flag20 = obj23 == null;
																		obj19 = 0;
																		ex4 = null;
																		obj20 = (object)(&obj21);
																		result2 = (Result)(int)(&obj22);
																		if (flag20)
																		{
																			break;
																		}
																		if (enumerator == null)
																		{
																			goto IL_07e1;
																		}
																		nint num9 = (nint)enumerator;
																		// not recovered: Unmanaged memory load: [v776 @ X8_v34 (Il2CppClass<System.Collections.IEnumerator>)+126]
																		object obj25 = 0;
																		// not recovered: Unmanaged memory load: [v776 @ X8_v34 (Il2CppClass<System.Collections.IEnumerator>)+126]
																		if ((nint)0 == 0)
																		{
																			goto IL_06a3;
																		}
																		// not recovered: Unmanaged memory load: [v776 @ X8_v34 (Il2CppClass<System.Collections.IEnumerator>)+90]
																		object obj26 = (nint)0 + (nint)8;
																		while (true)
																		{
																			// not recovered: Unmanaged memory load: [v819 @ X10_v24-8]
																			if (0 == (nint)obj7)
																			{
																				break;
																			}
																			obj25--;
																			obj26 += 16;
																			if ((nint)obj25 != 1)
																			{
																				continue;
																			}
																			goto IL_06a3;
																		}
																		object obj27 = obj26 + 1;
																		object obj28 = num9 + obj27;
																		object obj29 = obj28 + 304;
																		goto IL_0aeb;
																		IL_06a3:
																		// not recovered: Method not found @186D9C8
																		num3 = 1;
																		goto IL_0aeb;
																	}
																	// not recovered: Unmanaged memory load: [3CD4D08]
																	object obj30 = 0;
																	obj31 = obj30;
																	// not recovered: Method not found @1833984
																	object obj32 = default;
																	obj20 = obj32;
																	if (obj32 == null)
																	{
																		goto IL_0b79;
																	}
																	object obj33 = obj32;
																	// not recovered: Unmanaged memory load: [v503 @ X8_v11+126]
																	object obj34 = 0;
																	// not recovered: Unmanaged memory load: [v503 @ X8_v11+126]
																	if ((nint)0 == 0)
																	{
																		goto IL_0992;
																	}
																	// not recovered: Unmanaged memory load: [v503 @ X8_v11+90]
																	object obj35 = (nint)0 + (nint)8;
																	while (true)
																	{
																		// not recovered: Unmanaged memory load: [v570 @ X10_v9-8]
																		if (0 == (nint)obj30)
																		{
																			break;
																		}
																		obj34--;
																		obj35 += 16;
																		if ((nint)obj34 != 1)
																		{
																			continue;
																		}
																		goto IL_0992;
																	}
																	object obj36 = obj33 + obj35;
																	object obj37 = obj36 + 304;
																	goto IL_0bc5;
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_081b;
		IL_0837:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex7 = new ArgumentNullException();
		obj31 = 0;
		ArgumentNullException ex8 = ex7;
		goto IL_0b56;
		IL_0bc5:
		// not recovered: Unmanaged memory load: [v586 @ X0_v17+8]
		obj31 = 0;
		// not recovered: Indirect call: [v586 @ X0_v17] (should have been resolved before IL gen)
		goto IL_0b79;
		IL_0b79:
		bool flag21 = ex4 == null;
		object obj38 = !flag21;
		if (obj38 == null)
		{
			bool flag22 = obj19 == null;
			object obj39 = !flag22;
			OutOfMemoryException ex9 = ex4;
			if (obj39 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex9 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		ArgumentNullException ex10 = default;
		ex8 = ex10;
		goto IL_0b56;
		IL_0b56:
		// not recovered: Method not found @15D4910
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0829:
		ex = new IndexOutOfRangeException();
		goto IL_0837;
		IL_081b:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_0829;
		IL_0992:
		// not recovered: Method not found @186D9C8
		num3 = unchecked((nint)null);
		goto IL_0bc5;
	}

	[Token(Token = "0x6000416")]
	[Address(RVA = "0x1C3EB88", Offset = "0x1C3AB88", Length = "0xC8")]
	public void SearchByLevelAttributeEndEdit(string searchAttributeValue)
	{
		// not recovered: Unmanaged memory load: [3CE4900]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4908]
		object obj2 = 0;
		string attributeValue = searchAttributeValue.ToUpper();
		EOSLobbyManager.OnLobbySearchCallback searchCompleted = new EOSLobbyManager.OnLobbySearchCallback(this, (IntPtr)obj2);
		// not recovered: Unmanaged memory load: [3CE4890]
		object attributeKey = 0;
		LobbyManager.SearchByAttribute((string)attributeKey, attributeValue, searchCompleted);
	}

	[Token(Token = "0x6000417")]
	[Address(RVA = "0x1C3EC50", Offset = "0x1C3AC50", Length = "0xB0")]
	public void SearchByBucketAttributeEndEdit(string searchAttributeValue)
	{
		// not recovered: Unmanaged memory load: [3CE4900]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4908]
		object obj2 = 0;
		EOSLobbyManager.OnLobbySearchCallback searchCompleted = new EOSLobbyManager.OnLobbySearchCallback(this, (IntPtr)obj2);
		// not recovered: Unmanaged memory load: [3CD9990]
		object attributeKey = 0;
		LobbyManager.SearchByAttribute((string)attributeKey, searchAttributeValue, searchCompleted);
	}

	[Token(Token = "0x6000418")]
	[Address(RVA = "0x1C3ED00", Offset = "0x1C3AD00", Length = "0x98")]
	public void SearchByLobbyIdEndEdit(string searchString)
	{
		// not recovered: Unmanaged memory load: [3CE4900]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4908]
		object obj2 = 0;
		EOSLobbyManager.OnLobbySearchCallback searchCompleted = new EOSLobbyManager.OnLobbySearchCallback(this, (IntPtr)obj2);
		LobbyManager.SearchByLobbyId(searchString, searchCompleted);
	}

	[Token(Token = "0x6000419")]
	[Address(RVA = "0x1C3ED98", Offset = "0x1C3AD98", Length = "0xA80")]
	public unsafe void UIUpateSearchResults(Result result)
	{
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = default;
		object obj = (object)(&enumerator);
		_ = 0;
		// not recovered: Unmanaged memory load: [3CD4D60]
		object obj2 = 0;
		AttributeDataValue attributeDataValue;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator5;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator6 = default;
		Result result3 = default;
		Result result4;
		NullReferenceException ex = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator7;
		Result result5;
		NullReferenceException ex4;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator11 = default;
		Result result6;
		Result result7 = default;
		Result result8;
		object obj17 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator14 = default;
		object obj37 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator10 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2;
		Result result2;
		object obj4;
		nint num3 = default;
		if (result != Result.Success)
		{
			if (result == Result.NotFound || result == Result.InvalidParameters)
			{
				// not recovered: Unmanaged memory load: [3CE4948]
				object obj3 = 0;
				obj4 = obj3;
				Debug.Log(obj3);
				// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
				bool flag = num != 0;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				result2 = Result.Success;
				if (!flag)
				{
					ClearSearchResults();
					return;
				}
				goto IL_17d6;
			}
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj5 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj6 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag2 = array == null;
			attributeDataValue = (AttributeDataValue)0;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			LobbyDetailsCopyAttributeByKeyOptions lobbyDetailsCopyAttributeByKeyOptions = (LobbyDetailsCopyAttributeByKeyOptions)0;
			LobbyDetailsCopyAttributeByKeyOptions lobbyDetailsCopyAttributeByKeyOptions2 = (LobbyDetailsCopyAttributeByKeyOptions)0;
			Utf8String utf8String = null;
			enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator5 = enumerator6;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			result3 = result;
			result2 = (Result)(int)(&result3);
			result4 = result;
			Handle handle = (Handle)66658304;
			if (!flag2)
			{
				bool flag3 = ex == null;
				result2 = (Result)(int)(&result3);
				NullReferenceException ex2 = ex;
				if (!flag3)
				{
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v1231 @ X8_v134 (Il2CppClass<System.Object[]>)+40]
					result2 = Result.Success;
					// not recovered: Method not found @1833984
					bool flag4 = ex2 == null;
					enumerator7 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					lobbyDetailsCopyAttributeByKeyOptions = (LobbyDetailsCopyAttributeByKeyOptions)0;
					lobbyDetailsCopyAttributeByKeyOptions2 = (LobbyDetailsCopyAttributeByKeyOptions)0;
					utf8String = null;
					enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					result3 = result;
					// not recovered: Unmanaged memory load: [v1231 @ X8_v134 (Il2CppClass<System.Object[]>)+40]
					result5 = Result.Success;
					NullReferenceException ex3 = ex2;
					ex4 = ex;
					handle = (Handle)66658304;
					if (flag4)
					{
						goto IL_1438;
					}
				}
				bool flag5 = array.Length == 0;
				attributeDataValue = (AttributeDataValue)0;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				lobbyDetailsCopyAttributeByKeyOptions = (LobbyDetailsCopyAttributeByKeyOptions)0;
				lobbyDetailsCopyAttributeByKeyOptions2 = (LobbyDetailsCopyAttributeByKeyOptions)0;
				utf8String = null;
				enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				enumerator5 = enumerator6;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				result3 = result;
				obj4 = ex2;
				result4 = (Result)ex;
				handle = (Handle)66658304;
				if (!flag5)
				{
					object obj7 = array + 32;
					obj7 = ex;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE4950]
					object obj8 = 0;
					Debug.LogErrorFormat((string)obj8, array);
					num3 = unchecked((nint)null);
					enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					result2 = (Result)array;
					obj4 = obj8;
					goto IL_117d;
				}
				goto IL_1315;
			}
		}
		else
		{
			ClearSearchResults();
			EOSLobbyManager lobbyManager = LobbyManager;
			bool flag6 = LobbyManager == null;
			attributeDataValue = (AttributeDataValue)0;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			LobbyDetailsCopyAttributeByKeyOptions lobbyDetailsCopyAttributeByKeyOptions = (LobbyDetailsCopyAttributeByKeyOptions)0;
			LobbyDetailsCopyAttributeByKeyOptions lobbyDetailsCopyAttributeByKeyOptions2 = (LobbyDetailsCopyAttributeByKeyOptions)0;
			Utf8String utf8String = null;
			enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator5 = enumerator6;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			result2 = result;
			ex = (NullReferenceException)(object)this;
			result4 = result;
			Handle handle = (Handle)66658304;
			if (!flag6)
			{
				bool flag7 = lobbyManager.SearchResults == null;
				attributeDataValue = (AttributeDataValue)0;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				lobbyDetailsCopyAttributeByKeyOptions = (LobbyDetailsCopyAttributeByKeyOptions)0;
				lobbyDetailsCopyAttributeByKeyOptions2 = (LobbyDetailsCopyAttributeByKeyOptions)0;
				utf8String = null;
				enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				enumerator5 = enumerator6;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				result2 = result;
				ex = (NullReferenceException)(object)lobbyManager.SearchResults;
				result4 = result;
				handle = (Handle)66658304;
				if (!flag7)
				{
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator8 = ((Dictionary<System.__Canon, System.__Canon>)(object)lobbyManager.SearchResults).GetEnumerator();
					// not recovered: Unmanaged memory load: [3CE4928]
					object message = 0;
					// not recovered: Unmanaged memory load: [3CE4940]
					object message2 = 0;
					// not recovered: Unmanaged memory load: [3CE4930]
					object message3 = 0;
					object obj9 = (nint)(&enumerator3) | (nint)8;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator9 = default;
					Epic.OnlineServices.Lobby.Attribute? attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)((nint)(&enumerator9) | (nint)7);
					attributeDataValue = (AttributeDataValue)0;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					lobbyDetailsCopyAttributeByKeyOptions = (LobbyDetailsCopyAttributeByKeyOptions)0;
					lobbyDetailsCopyAttributeByKeyOptions2 = (LobbyDetailsCopyAttributeByKeyOptions)0;
					utf8String = null;
					enumerator10 = enumerator6;
					enumerator2 = enumerator11;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator12 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					object obj10 = 0;
					object obj11 = 0;
					Epic.OnlineServices.Lobby.Attribute? attribute2 = attribute;
					result6 = result;
					handle = (Handle)66658304;
					Handle handle2 = default;
					NullReferenceException ex5 = default;
					UnityEngine.Object obj22 = default;
					object obj24 = default;
					object obj26 = default;
					object obj32 = default;
					Epic.OnlineServices.Lobby.Attribute? attribute3 = default;
					Handle handle3 = default;
					while (enumerator4.MoveNext())
					{
						Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator13;
						if (enumerator6 != (Dictionary<System.__Canon, System.__Canon>.Enumerator)(object)0)
						{
							if (handle2 == null)
							{
								bool flag8 = obj11 == null;
								object obj12 = !flag8;
								if (obj12 == null)
								{
									object obj13 = obj2;
									// not recovered: Unmanaged memory load: [v1511 @ X0_v176+DC]
									attribute2 = (Epic.OnlineServices.Lobby.Attribute?)(object)0;
									obj11 = 1;
								}
								Debug.LogError(message2);
								num3 = unchecked((nint)null);
								enumerator13 = enumerator6;
								handle = handle2;
								continue;
							}
							// not recovered: Unmanaged memory load: [v678 @ stack_-1E8_v12 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+10]
							if (string.IsNullOrEmpty((string)0))
							{
								bool flag9 = obj11 == null;
								object obj14 = !flag9;
								if (obj14 == null)
								{
									object obj15 = obj2;
									// not recovered: Unmanaged memory load: [v1547 @ X0_v171+DC]
									attribute2 = (Epic.OnlineServices.Lobby.Attribute?)(object)0;
									obj11 = 1;
								}
								Debug.LogWarning(message3);
								num3 = unchecked((nint)null);
								enumerator13 = enumerator6;
								handle = handle2;
								continue;
							}
							// not recovered: Unmanaged memory load: [v678 @ stack_-1E8_v12 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+18]
							if ((Handle)0 == null)
							{
								// not recovered: Unmanaged memory load: [3CD4F58]
								object obj16 = 0;
								// not recovered: Unknown call target operand: "SzArrayNew"
								bool flag10 = result7 == Result.Success;
								result2 = Result.NoConnection;
								obj4 = result7;
								handle = handle2;
								if (!flag10)
								{
									// not recovered: Unmanaged memory load: [v678 @ stack_-1E8_v12 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+10]
									handle = (Handle)0;
									// not recovered: Unmanaged memory load: [v678 @ stack_-1E8_v12 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+10]
									bool flag11 = (nint)0 == 0;
									result8 = Result.NoConnection;
									obj4 = result7;
									if (!flag11)
									{
										int value__ = ((Result*)(int)result7)->value__;
										// not recovered: Unmanaged memory load: [v1146 @ X8_v118 (System.Int32)+40]
										result8 = Result.Success;
										// not recovered: Method not found @1833984
										bool flag12 = ex5 == null;
										obj4 = ex5;
										num3 = unchecked((nint)null);
										obj17 = 0;
										enumerator4 = enumerator11;
										enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
										result3 = (Result)(int)(&enumerator4);
										enumerator13 = enumerator6;
										// not recovered: Unmanaged memory load: [v1146 @ X8_v118 (System.Int32)+40]
										result2 = Result.Success;
										result4 = result7;
										if (flag12)
										{
											goto IL_12bd;
										}
									}
									// not recovered: Unmanaged memory load: [v1565 @ X0_v154 (Epic.OnlineServices.Result)+18]
									if ((nint)0 != 0)
									{
										object obj18 = result7 + 32;
										obj18 = handle;
										// not recovered: Method not found @1833880
										bool flag13 = obj11 == null;
										object obj19 = !flag13;
										if (obj19 == null)
										{
											obj11 = 1;
										}
										// not recovered: Unmanaged memory load: [3CE4938]
										attribute2 = (Epic.OnlineServices.Lobby.Attribute?)(object)0;
										Debug.LogWarningFormat((string)attribute2, (object[])result7);
										num3 = unchecked((nint)null);
										enumerator13 = enumerator6;
										result6 = result7;
										continue;
									}
									goto IL_11ad;
								}
								goto IL_1207;
							}
							bool flag14 = (object)SearchContentParent == null;
							enumerator7 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)attributeDataValue;
							num3 = unchecked((nint)null);
							obj17 = 0;
							enumerator4 = enumerator11;
							enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							result3 = (Result)(int)(&enumerator4);
							enumerator13 = enumerator6;
							result2 = Result.Success;
							obj4 = SearchContentParent;
							ex4 = (NullReferenceException)result6;
							handle = handle2;
							if (flag14)
							{
								goto IL_14e5;
							}
							ex4 = (NullReferenceException)(object)UILobbyEntryPrefab;
							Transform transform = SearchContentParent.transform;
							bool flag15 = 1 == 0;
							object obj20 = !flag15;
							if (obj20 == null)
							{
							}
							// not recovered: Unmanaged memory load: [3CD5EF8]
							object obj21 = 0;
							num3 = (nint)obj21;
							// not recovered: Method not found @1F3AE00
							bool flag16 = obj4 == null;
							enumerator7 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)attributeDataValue;
							obj17 = 0;
							enumerator4 = enumerator11;
							enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							result3 = (Result)(int)(&enumerator4);
							Transform transform2 = transform;
							enumerator13 = enumerator6;
							result2 = (Result)transform;
							handle = handle2;
							if (flag16)
							{
								goto IL_14a0;
							}
							// not recovered: Unmanaged memory load: [3CE4918]
							attribute2 = (Epic.OnlineServices.Lobby.Attribute?)(object)0;
							// not recovered: Method not found @1E8AD04
							bool flag17 = obj22 != null;
							bool flag18 = !flag17;
							num3 = unchecked((nint)null);
							transform2 = transform;
							enumerator13 = enumerator6;
							result6 = (Result)obj22;
							handle = handle2;
							if (flag18)
							{
								continue;
							}
							bool flag19 = (object)obj22 == null;
							enumerator7 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)attributeDataValue;
							num3 = unchecked((nint)null);
							obj17 = 0;
							enumerator4 = enumerator11;
							enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							result3 = (Result)(int)(&enumerator4);
							transform2 = transform;
							enumerator13 = enumerator6;
							result2 = Result.Success;
							obj4 = flag17;
							ex4 = (NullReferenceException)(object)obj22;
							handle = handle2;
							if (flag19)
							{
								goto IL_152a;
							}
							transform2 = (Transform)(obj22 + 72);
							// not recovered: Unmanaged memory load: [v678 @ stack_-1E8_v12 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+28]
							transform2 = (Transform)0;
							// not recovered: Method not found @1833880
							bool flag20 = string.IsNullOrEmpty((string)(object)transform2);
							bool flag21 = !flag20;
							nint num4 = unchecked((nint)null);
							if (!flag21)
							{
								// not recovered: Unmanaged memory load: [v678 @ stack_-1E8_v12 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+18]
								bool flag22 = (nint)0 == 0;
								enumerator7 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)attributeDataValue;
								num3 = unchecked((nint)null);
								obj17 = 0;
								enumerator4 = enumerator11;
								enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								result3 = (Result)(int)(&enumerator4);
								enumerator13 = enumerator6;
								result2 = Result.Success;
								// not recovered: Unmanaged memory load: [v678 @ stack_-1E8_v12 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+18]
								obj4 = 0;
								ex4 = (NullReferenceException)(object)obj22;
								handle = handle2;
								if (flag22)
								{
									goto IL_15b4;
								}
								// not recovered: Unmanaged memory load: [v678 @ stack_-1E8_v12 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+18]
								if (((ProductUserId)0).ToString(out utf8String) != Result.Success)
								{
									// not recovered: Unmanaged memory load: [3CD87B0]
									object obj23 = 0;
									string text = ((Enum)(&obj24)).ToString();
									// not recovered: Unmanaged memory load: [3CE4838]
									object obj25 = 0;
									string text2 = (string)obj25 + text;
									transform2 = (Transform)(object)text2;
									// not recovered: Method not found @1833880
									obj24 = obj23;
									num4 = unchecked((nint)null);
								}
								else
								{
									bool flag23 = obj26 == null;
									object obj27 = !flag23;
									Utf8String utf8String2 = utf8String;
									if (obj27 == null)
									{
										obj26 = 1;
										utf8String2 = utf8String;
									}
									string text3 = utf8String2;
									transform2 = (Transform)(object)text3;
									// not recovered: Method not found @1833880
									num4 = unchecked((nint)null);
								}
							}
							// not recovered: Unmanaged memory load: [v678 @ stack_-1E8_v12 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+38]
							_ = 0;
							object obj28 = obj22 + 96;
							obj28 = enumerator6;
							// not recovered: Unmanaged memory load: [v678 @ stack_-1E8_v12 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+38]
							nint num5 = 0;
							// not recovered: Unmanaged memory load: [v678 @ stack_-1E8_v12 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+40]
							object obj29 = num5 - 0;
							// not recovered: Method not found @1833880
							object obj30 = obj22 + 104;
							obj30 = handle2;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CE4910]
							object obj31 = 0;
							Action<System.__Canon, System.__Canon> action = new Action<System.__Canon, System.__Canon>(this, (IntPtr)obj32);
							// not recovered: Unmanaged memory load: [3CE4920]
							obj32 = 0;
							nint num6 = (nint)obj32;
							object obj33 = obj22 + 64;
							obj33 = action;
							// not recovered: Method not found @1833880
							object obj34 = enumerator12 & 1;
							bool flag24 = obj34 == null;
							object obj35 = !flag24;
							if (obj35 == null)
							{
								bool flag25 = obj10 == null;
								object obj36 = !flag25;
								if (obj36 == null)
								{
									obj10 = 1;
								}
								EventSystem current = EventSystem.current;
								if (!(current != null))
								{
									num3 = unchecked((nint)null);
									enumerator13 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
									goto IL_19ce;
								}
								EventSystem current2 = EventSystem.current;
								// not recovered: Unmanaged memory load: [v1671 @ X0_v71 (UnityEngine.Object)+38]
								bool flag26 = (nint)0 == 0;
								obj37 = 0;
								num3 = unchecked((nint)null);
								obj17 = 0;
								enumerator4 = enumerator11;
								enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								result3 = (Result)(int)(&enumerator4);
								enumerator13 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)current2;
								result2 = Result.Success;
								// not recovered: Unmanaged memory load: [v1671 @ X0_v71 (UnityEngine.Object)+38]
								obj4 = 0;
								result6 = (Result)obj22;
								handle = handle2;
								if (flag26)
								{
									goto IL_164e;
								}
								// not recovered: Unmanaged memory load: [v1671 @ X0_v71 (UnityEngine.Object)+38]
								GameObject gameObject = ((Component)0).gameObject;
								bool flag27 = (object)current2 == null;
								enumerator7 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)attributeDataValue;
								obj37 = 0;
								num3 = unchecked((nint)null);
								obj17 = 0;
								enumerator4 = enumerator11;
								enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								result3 = (Result)(int)(&enumerator4);
								enumerator13 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)current2;
								result2 = (Result)gameObject;
								obj4 = gameObject;
								ex4 = (NullReferenceException)(object)obj22;
								handle = handle2;
								if (flag27)
								{
									goto IL_15f9;
								}
								current2.SetSelectedGameObject(gameObject);
								num6 = 0;
							}
							num3 = num6;
							enumerator13 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)1;
							goto IL_19ce;
						}
						bool flag28 = obj11 == null;
						object obj38 = !flag28;
						if (obj38 == null)
						{
							object obj39 = obj2;
							// not recovered: Unmanaged memory load: [v1460 @ X0_v57+DC]
							attribute2 = (Epic.OnlineServices.Lobby.Attribute?)(object)0;
							obj11 = 1;
						}
						Debug.LogError(message);
						enumerator13 = enumerator6;
						continue;
						IL_19ce:
						bool flag29 = obj26 == null;
						object obj40 = !flag29;
						if (obj40 == null)
						{
							obj26 = 1;
						}
						// not recovered: Unmanaged memory load: [3CE4890]
						object obj41 = 0;
						Utf8String utf8String3 = (string)obj41;
						// not recovered: Method not found @1833880
						bool flag30 = (object)handle2 == null;
						enumerator7 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)attributeDataValue;
						lobbyDetailsCopyAttributeByKeyOptions = lobbyDetailsCopyAttributeByKeyOptions2;
						obj37 = 0;
						obj17 = 0;
						enumerator4 = enumerator11;
						enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						result3 = (Result)(int)(&enumerator4);
						result2 = (Result)utf8String3;
						ex4 = (NullReferenceException)(object)obj22;
						handle = handle2;
						if (flag30)
						{
							goto IL_156f;
						}
						if (((LobbyDetails)handle2).CopyAttributeByKey(ref lobbyDetailsCopyAttributeByKeyOptions, out Epic.OnlineServices.Lobby.Attribute? outAttribute) != Result.Success)
						{
							// not recovered: Unmanaged memory load: [3CD87B0]
							object obj42 = 0;
							string text4 = ((Enum)(&obj24)).ToString();
							// not recovered: Unmanaged memory load: [3CE4838]
							attribute2 = (Epic.OnlineServices.Lobby.Attribute?)(object)0;
							string text5 = (string)attribute2 + text4;
							object obj43 = obj22 + 88;
							obj43 = text5;
							// not recovered: Method not found @1833880
							obj24 = obj42;
							num3 = unchecked((nint)null);
							handle = handle2;
							goto IL_0def;
						}
						bool flag31 = (Epic.OnlineServices.Lobby.Attribute)outAttribute == (Epic.OnlineServices.Lobby.Attribute)(object)0;
						num3 = (nint)(&outAttribute);
						attribute2 = outAttribute;
						handle = handle2;
						Utf8String utf8String4;
						if (!flag31)
						{
							object obj44 = (nint)(&attribute3) | (nint)9;
							// not recovered: Method not found @3AE3D60
							bool flag32 = (object)handle3 == null;
							num3 = 71;
							attribute2 = (Epic.OnlineServices.Lobby.Attribute?)(object)9;
							handle = handle3;
							if (!flag32)
							{
								// not recovered: Unmanaged memory load: [v1127 @ X9_v32+10]
								enumerator10 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								// not recovered: Unmanaged memory load: [v1127 @ X9_v32+20]
								enumerator14 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								// not recovered: Unmanaged memory load: [v1127 @ X9_v32+30]
								attribute2 = (Epic.OnlineServices.Lobby.Attribute?)(object)0;
								utf8String4 = attributeDataValue.AsUtf8;
								attributeDataValue = (AttributeDataValue)obj9;
								num3 = 71;
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)obj9;
								handle = handle3;
								goto IL_19f6;
							}
						}
						utf8String4 = null;
						goto IL_19f6;
						IL_0def:
						((UISearchEntry)obj22).UpdateUI();
						lobbyDetailsCopyAttributeByKeyOptions = lobbyDetailsCopyAttributeByKeyOptions2;
						obj37 = 0;
						enumerator12 = enumerator13;
						result6 = (Result)obj22;
						continue;
						IL_19f6:
						string text6 = utf8String4;
						object obj45 = obj22 + 88;
						obj45 = text6;
						// not recovered: Method not found @1833880
						goto IL_0def;
					}
					// not recovered: Method not found @27AFA94
					obj17 = 0;
					enumerator4 = enumerator11;
					enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					result3 = (Result)(int)(&enumerator4);
					result2 = Result.Success;
					obj4 = (object)(&enumerator4);
					goto IL_110d;
				}
			}
		}
		goto IL_1278;
		IL_117d:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num7 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		if (num7 == 0)
		{
			return;
		}
		goto IL_17d6;
		IL_14e5:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num8 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		if (num8 == 0)
		{
			NullReferenceException ex6 = new NullReferenceException();
			obj4 = ex6;
			goto IL_152a;
		}
		goto IL_17d6;
		IL_1315:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num9 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator15;
		object obj46;
		IntPtr intPtr;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator16;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator17;
		object obj47;
		if (num9 == 0)
		{
			IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
			enumerator7 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)attributeDataValue;
			enumerator15 = enumerator14;
			obj46 = obj37;
			intPtr = num3;
			enumerator16 = enumerator10;
			enumerator17 = enumerator2;
			result5 = result2;
			obj47 = ex7;
			ex4 = (NullReferenceException)result4;
			goto IL_139a;
		}
		goto IL_17d6;
		IL_1438:
		// not recovered: Method not found @1833D8C
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num10 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		bool flag33 = num10 != 0;
		result2 = result5;
		if (!flag33)
		{
			ArgumentNullException ex8 = new ArgumentNullException();
			enumerator5 = enumerator5;
			result2 = Result.Success;
			obj4 = ex8;
			goto IL_14a0;
		}
		goto IL_17d6;
		IL_152a:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num11 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		if (num11 == 0)
		{
			NullReferenceException ex9 = new NullReferenceException();
			obj4 = ex9;
			goto IL_156f;
		}
		goto IL_17d6;
		IL_139a:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num12 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		bool flag34 = num12 != 0;
		enumerator14 = enumerator15;
		obj37 = obj46;
		num3 = intPtr;
		enumerator10 = enumerator16;
		enumerator2 = enumerator17;
		result2 = result5;
		obj4 = obj47;
		if (!flag34)
		{
			// not recovered: Method not found @186C100
			enumerator14 = enumerator15;
			obj37 = obj46;
			num3 = intPtr;
			enumerator10 = enumerator16;
			enumerator2 = enumerator17;
			goto IL_1438;
		}
		goto IL_17d6;
		IL_1a28:
		// not recovered: Method not found @15D4A28
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num13 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		if (num13 == 0)
		{
			// not recovered: Method not found @1924FDC
		}
		goto IL_17d6;
		IL_1278:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num14 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		bool flag35 = num14 != 0;
		obj4 = ex;
		if (!flag35)
		{
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_12bd;
		}
		goto IL_17d6;
		IL_164e:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num15 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		if (num15 == 0)
		{
			NullReferenceException ex10 = new NullReferenceException();
			object obj48;
			if (result2 == Result.InvalidCredentials)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)1;
				obj48 = obj17;
			}
			else
			{
				bool flag36 = result2 != Result.NoConnection;
				NullReferenceException ex11 = ex10;
				if (flag36)
				{
					goto IL_1a28;
				}
				// not recovered: Method not found @3AE3D70
				object obj49 = default;
				obj48 = obj49;
				// not recovered: Method not found @3AE3D80
				obj17 = obj49;
			}
			// not recovered: Method not found @27AFA94
			bool flag37 = obj48 == null;
			result2 = Result.Success;
			obj4 = result3;
			if (flag37)
			{
				goto IL_110d;
			}
			// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
			nint num16 = 0;
			// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
			bool flag38 = num16 != 0;
			result2 = Result.Success;
			obj4 = result3;
			if (!flag38)
			{
				OutOfMemoryException ex12 = new OutOfMemoryException();
				result2 = Result.Success;
				NullReferenceException ex11 = (NullReferenceException)(object)ex12;
				goto IL_1a28;
			}
		}
		goto IL_17d6;
		IL_17d6:
		// not recovered: Method not found @3AE3E30
		// not recovered: Method not found @15D4904
		return;
		IL_11ad:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num17 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		bool flag39 = num17 != 0;
		num3 = unchecked((nint)null);
		result2 = result8;
		if (!flag39)
		{
			IndexOutOfRangeException ex13 = new IndexOutOfRangeException();
			result2 = result8;
			obj4 = ex13;
			goto IL_1207;
		}
		goto IL_17d6;
		IL_110d:
		bool flag40 = enumerator5 == (Dictionary<System.__Canon, System.__Canon>.Enumerator)(object)0;
		object obj50 = !flag40;
		enumerator7 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)attributeDataValue;
		enumerator15 = enumerator14;
		obj46 = obj37;
		intPtr = num3;
		enumerator16 = enumerator10;
		enumerator17 = enumerator2;
		result5 = result2;
		obj47 = obj4;
		ex4 = (NullReferenceException)result6;
		if (obj50 == null)
		{
			goto IL_117d;
		}
		goto IL_139a;
		IL_15f9:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num18 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		if (num18 == 0)
		{
			NullReferenceException ex14 = new NullReferenceException();
			attributeDataValue = (AttributeDataValue)enumerator7;
			obj4 = ex14;
			result6 = (Result)ex4;
			goto IL_164e;
		}
		goto IL_17d6;
		IL_12bd:
		// not recovered: Method not found @1833D8C
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num19 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		if (num19 == 0)
		{
			ArgumentNullException ex15 = new ArgumentNullException();
			result2 = Result.Success;
			obj4 = ex15;
			goto IL_1315;
		}
		goto IL_17d6;
		IL_15b4:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num20 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		if (num20 == 0)
		{
			NullReferenceException ex16 = new NullReferenceException();
			obj4 = ex16;
			goto IL_15f9;
		}
		goto IL_17d6;
		IL_14a0:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num21 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		if (num21 == 0)
		{
			NullReferenceException ex17 = new NullReferenceException();
			obj4 = ex17;
			goto IL_14e5;
		}
		goto IL_17d6;
		IL_156f:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num22 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		if (num22 == 0)
		{
			NullReferenceException ex18 = new NullReferenceException();
			obj4 = ex18;
			goto IL_15b4;
		}
		goto IL_17d6;
		IL_1207:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num23 = 0;
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		bool flag41 = num23 != 0;
		num3 = unchecked((nint)null);
		if (!flag41)
		{
			ex = new NullReferenceException();
			num3 = unchecked((nint)null);
			obj17 = 0;
			enumerator4 = enumerator11;
			enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			result3 = (Result)(int)(&enumerator4);
			result4 = result7;
			goto IL_1278;
		}
		goto IL_17d6;
	}

	[Token(Token = "0x600041A")]
	[Address(RVA = "0x1C3F818", Offset = "0x1C3B818", Length = "0x80")]
	protected override void ShowInternal()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE23B0]
		object obj = 0;
		// not recovered: Method not found @207FFB0
		EOSLobbyManager eOSLobbyManager = default;
		eOSLobbyManager.OnLoggedIn();
	}

	[Token(Token = "0x600041B")]
	[Address(RVA = "0x1C3F898", Offset = "0x1C3B898", Length = "0x14")]
	protected override void HideInternal()
	{
		if (LobbyManager != null)
		{
			LobbyManager.OnLoggedOut();
		}
	}

	[Token(Token = "0x600041C")]
	[Address(RVA = "0x1C3C108", Offset = "0x1C38108", Length = "0x334")]
	private unsafe void ClearSearchResults()
	{
		object obj17 = default;
		OutOfMemoryException ex3 = default;
		nint num = default;
		object obj18;
		object obj5 = default;
		if ((object)SearchContentParent != null)
		{
			Transform transform = SearchContentParent.transform;
			bool flag = (object)transform == null;
			num = unchecked((nint)null);
			if (!flag)
			{
				IEnumerator enumerator = transform.GetEnumerator();
				bool flag2 = enumerator == null;
				UnityEngine.Object obj = null;
				if (flag2)
				{
					goto IL_0460;
				}
				// not recovered: Unmanaged memory load: [3CD4D10]
				object obj2 = 0;
				// not recovered: Unmanaged memory load: [3CD4D20]
				object obj3 = 0;
				object obj4 = obj5;
				object obj6 = 0;
				IEnumerator enumerator2 = enumerator;
				bool flag4 = default;
				UnityEngine.Object obj14 = default;
				object obj19 = default;
				object obj21 = default;
				object obj23 = default;
				while (true)
				{
					nint num2 = (nint)enumerator2;
					// not recovered: Unmanaged memory load: [v285 @ X8_v23 (Il2CppClass<System.Collections.IEnumerator>)+126]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [v285 @ X8_v23 (Il2CppClass<System.Collections.IEnumerator>)+126]
					if ((nint)0 == 0)
					{
						goto IL_0136;
					}
					// not recovered: Unmanaged memory load: [v285 @ X8_v23 (Il2CppClass<System.Collections.IEnumerator>)+90]
					object obj8 = (nint)0 + (nint)8;
					bool flag3 = flag4;
					object obj10;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v451 @ X10_v28-8]
						object obj9 = 0 - obj2;
						// not recovered: Unmanaged memory load: [v451 @ X10_v28-8]
						if (0 == (nint)obj2)
						{
							break;
						}
						obj7--;
						obj9 = obj7 - 1;
						bool flag5 = obj9 == null;
						obj10 = obj8 + 16;
						flag4 = (nint)obj7 != 1;
						flag3 = flag4;
						obj8 = obj10;
						if (flag4)
						{
							continue;
						}
						goto IL_0136;
					}
					object obj11 = num2 + obj8;
					object obj12 = obj11 + 304;
					obj5 = obj4;
					flag4 = flag3;
					obj10 = obj8;
					goto IL_0728;
					IL_0398:
					bool flag6 = obj6 == null;
					object obj13 = !flag6;
					if (obj13 == null)
					{
						obj6 = 1;
					}
					bool flag7 = obj14 != null;
					bool flag8 = !flag7;
					obj = null;
					if (!flag8)
					{
						bool flag9 = (object)obj14 == null;
						obj5 = 0;
						num = unchecked((nint)null);
						if (flag9)
						{
							goto IL_048f;
						}
						GameObject obj15 = ((Component)obj14).gameObject;
						UnityEngine.Object.Destroy(obj15);
						obj = null;
					}
					bool flag10 = enumerator == null;
					object obj16 = !flag10;
					obj5 = 0;
					obj4 = 0;
					enumerator2 = enumerator;
					if (obj16 != null)
					{
						continue;
					}
					goto IL_0460;
					IL_0481:
					NullReferenceException ex = new NullReferenceException();
					goto IL_048f;
					IL_048f:
					NullReferenceException ex2 = new NullReferenceException();
					obj17 = 0;
					ex3 = null;
					obj18 = (object)(&obj19);
					object obj20 = (object)(&obj21);
					goto IL_04bb;
					IL_0136:
					// not recovered: Method not found @186D9C8
					obj5 = 0;
					goto IL_0728;
					IL_0728:
					// not recovered: Unmanaged memory load: [v472 @ X0_v43+8]
					num = 0;
					// not recovered: Indirect call: [v472 @ X0_v43] (should have been resolved before IL gen)
					object obj22 = obj23 & 1;
					bool flag11 = obj22 == null;
					obj17 = 0;
					ex3 = null;
					obj18 = (object)(&obj19);
					obj20 = (object)(&obj21);
					if (flag11)
					{
						break;
					}
					if (enumerator == null)
					{
						goto IL_0481;
					}
					nint num3 = (nint)enumerator;
					// not recovered: Unmanaged memory load: [v571 @ X8_v26 (Il2CppClass<System.Collections.IEnumerator>)+126]
					object obj24 = 0;
					// not recovered: Unmanaged memory load: [v571 @ X8_v26 (Il2CppClass<System.Collections.IEnumerator>)+126]
					if ((nint)0 == 0)
					{
						goto IL_0273;
					}
					// not recovered: Unmanaged memory load: [v571 @ X8_v26 (Il2CppClass<System.Collections.IEnumerator>)+90]
					object obj25 = (nint)0 + (nint)8;
					bool flag12 = flag4;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v643 @ X10_v23-8]
						object obj9 = 0 - obj2;
						// not recovered: Unmanaged memory load: [v643 @ X10_v23-8]
						if (0 == (nint)obj2)
						{
							break;
						}
						obj24--;
						obj9 = obj24 - 1;
						bool flag5 = obj9 == null;
						obj10 = obj25 + 16;
						flag4 = (nint)obj24 != 1;
						flag12 = flag4;
						obj25 = obj10;
						if (flag4)
						{
							continue;
						}
						goto IL_0273;
					}
					object obj26 = obj25 + 1;
					object obj27 = num3 + obj26;
					object obj28 = obj27 + 304;
					flag4 = flag12;
					obj10 = obj25;
					goto IL_07cb;
					IL_0273:
					// not recovered: Method not found @186D9C8
					obj5 = 1;
					goto IL_07cb;
					IL_07cb:
					// not recovered: Indirect call: [v670 @ X0_v46] (should have been resolved before IL gen)
					if ((object)obj14 == null)
					{
						goto IL_0398;
					}
					obj = (UnityEngine.Object)obj3;
					nint num4 = (nint)obj14;
					// not recovered: Unmanaged memory load: [v333 @ X8_v32 (Il2CppClass<UnityEngine.Object>)+128]
					obj10 = 0;
					// not recovered: Unmanaged memory load: [v333 @ X8_v32 (Il2CppClass<UnityEngine.Object>)+128]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [v326 @ X1_v12 (UnityEngine.Object)+128]
					bool flag13 = num5 < 0;
					object obj29 = !flag13;
					object obj30 = ~obj29;
					if (obj30 == null)
					{
						// not recovered: Unmanaged memory load: [v333 @ X8_v32 (Il2CppClass<UnityEngine.Object>)+A8]
						nint num6 = 0;
						// not recovered: Unmanaged memory load: [v326 @ X1_v12 (UnityEngine.Object)+128]
						object obj31 = num6 + 0;
						// not recovered: Unmanaged memory load: [v681 @ X8_v34-8]
						object obj9 = 0 - obj;
						bool flag5 = obj9 == null;
						// not recovered: Unmanaged memory load: [v681 @ X8_v34-8]
						flag4 = 0 != (nint)obj;
						if (!flag4)
						{
							goto IL_0398;
						}
					}
					InvalidCastException ex4 = new InvalidCastException();
					num = (nint)obj;
					goto IL_0481;
				}
				goto IL_0559;
			}
		}
		goto IL_04bb;
		IL_0460:
		throw new NullReferenceException();
		IL_04bb:
		NullReferenceException ex5 = new NullReferenceException();
		NullReferenceException ex6;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj17 = 1;
		}
		else
		{
			bool flag14 = num != 1;
			ex6 = ex5;
			if (flag14)
			{
				goto IL_085f;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj32 = default;
			ex3 = (OutOfMemoryException)obj32;
		}
		goto IL_0559;
		IL_0882:
		bool flag15 = ex3 == null;
		object obj33 = !flag15;
		if (obj33 == null)
		{
			bool flag16 = obj17 == null;
			object obj34 = !flag16;
			OutOfMemoryException ex7 = ex3;
			if (obj34 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex7 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex8 = default;
		ex6 = ex8;
		goto IL_085f;
		IL_08ce:
		// not recovered: Unmanaged memory load: [v630 @ X0_v17+8]
		num = 0;
		// not recovered: Indirect call: [v630 @ X0_v17] (should have been resolved before IL gen)
		goto IL_0882;
		IL_085f:
		// not recovered: Method not found @15D4910
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0559:
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj35 = 0;
		num = (nint)obj35;
		// not recovered: Method not found @1833984
		object obj36 = default;
		obj18 = obj36;
		if (obj36 == null)
		{
			goto IL_0882;
		}
		object obj37 = obj36;
		// not recovered: Unmanaged memory load: [v476 @ X8_v10+126]
		object obj38 = 0;
		// not recovered: Unmanaged memory load: [v476 @ X8_v10+126]
		if ((nint)0 == 0)
		{
			goto IL_0634;
		}
		// not recovered: Unmanaged memory load: [v476 @ X8_v10+90]
		object obj39 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v585 @ X10_v8-8]
			if (0 == (nint)obj35)
			{
				break;
			}
			obj38--;
			obj39 += 16;
			if ((nint)obj38 != 1)
			{
				continue;
			}
			goto IL_0634;
		}
		object obj40 = obj37 + obj39;
		object obj41 = obj40 + 304;
		goto IL_08ce;
		IL_0634:
		// not recovered: Method not found @186D9C8
		obj5 = 0;
		goto IL_08ce;
	}

	[Token(Token = "0x600041D")]
	[Address(RVA = "0x1C3F8AC", Offset = "0x1C3B8AC", Length = "0x38")]
	public void ToggleDeafenSelf()
	{
		EOSLobbyManager lobbyManager = LobbyManager;
		Lobby currentLobby = lobbyManager.CurrentLobby;
		bool shouldBeDefeaned;
		if (lobbyManager.CurrentLobby != null)
		{
			bool flag = !currentLobby.IsLocalUserDeafened;
			shouldBeDefeaned = flag;
		}
		else
		{
			shouldBeDefeaned = true;
		}
		lobbyManager.SetLocalMemberDeafen(shouldBeDefeaned, null);
	}

	[Token(Token = "0x600041E")]
	[Address(RVA = "0x1C3F8E4", Offset = "0x1C3B8E4", Length = "0x228")]
	public void OnSearchLobbiesButtonClick()
	{
		UIConsoleInputField searchByBucketIdBox = SearchByBucketIdBox;
		InputField inputField = searchByBucketIdBox.InputField;
		UIConsoleInputField searchByLevelBox = SearchByLevelBox;
		InputField inputField2 = searchByLevelBox.InputField;
		UIConsoleInputField searchByLobbyIdBox = SearchByLobbyIdBox;
		InputField inputField3 = searchByLobbyIdBox.InputField;
		if (string.IsNullOrEmpty(inputField3.m_Text))
		{
			object attributeKey;
			string attributeValue;
			EOSLobbyManager.OnLobbySearchCallback searchCompleted;
			EOSLobbyManager lobbyManager;
			if (string.IsNullOrEmpty(inputField2.m_Text))
			{
				if (string.IsNullOrEmpty(inputField.m_Text))
				{
					// not recovered: Unmanaged memory load: [3CE4958]
					object message = 0;
					Debug.LogWarning(message);
					return;
				}
				// not recovered: Unmanaged memory load: [3CE4900]
				object obj = 0;
				object obj2 = default;
				EOSLobbyManager.OnLobbySearchCallback onLobbySearchCallback = new EOSLobbyManager.OnLobbySearchCallback(this, (IntPtr)obj2);
				// not recovered: Unmanaged memory load: [3CE4908]
				obj2 = 0;
				// not recovered: Unmanaged memory load: [3CD9990]
				attributeKey = 0;
				attributeValue = inputField.m_Text;
				searchCompleted = onLobbySearchCallback;
				lobbyManager = LobbyManager;
			}
			else
			{
				string text = inputField2.m_Text.ToUpper();
				// not recovered: Unmanaged memory load: [3CE4900]
				object obj3 = 0;
				object obj4 = default;
				EOSLobbyManager.OnLobbySearchCallback onLobbySearchCallback2 = new EOSLobbyManager.OnLobbySearchCallback(this, (IntPtr)obj4);
				// not recovered: Unmanaged memory load: [3CE4908]
				obj4 = 0;
				// not recovered: Unmanaged memory load: [3CE4890]
				attributeKey = 0;
				attributeValue = text;
				searchCompleted = onLobbySearchCallback2;
				lobbyManager = LobbyManager;
			}
			lobbyManager.SearchByAttribute((string)attributeKey, attributeValue, searchCompleted);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE4900]
			object obj5 = 0;
			object obj6 = default;
			EOSLobbyManager.OnLobbySearchCallback searchCompleted2 = new EOSLobbyManager.OnLobbySearchCallback(this, (IntPtr)obj6);
			// not recovered: Unmanaged memory load: [3CE4908]
			obj6 = 0;
			LobbyManager.SearchByLobbyId(inputField3.m_Text, searchCompleted2);
		}
	}

	[Token(Token = "0x600041F")]
	[Address(RVA = "0x1C3FB0C", Offset = "0x1C3BB0C", Length = "0x9C")]
	public UILobbiesMenu()
	{
		// not recovered: Unmanaged memory load: [3CE4960]
		object obj = 0;
		List<System.__Canon> uIMemberEntries = new List<System.__Canon>();
		object obj2 = this + 304;
		UIMemberEntries = (List<UIMemberEntry>)(object)uIMemberEntries;
		// not recovered: Method not found @1833880
		base.IsDirty__BackingField = true;
		((MonoBehaviour)this)._002Ector();
		((SampleMenu)this).RequiresAuthentication__BackingField = true;
	}
}
