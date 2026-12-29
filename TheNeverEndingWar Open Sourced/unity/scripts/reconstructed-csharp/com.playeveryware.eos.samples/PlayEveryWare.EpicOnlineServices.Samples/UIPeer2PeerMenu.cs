using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.Presence;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000BB")]
public class UIPeer2PeerMenu : SampleMenuWithFriends
{
	[Header("Peer 2 Peer UI")]
	[Token(Token = "0x40003BA")]
	[FieldOffset(Offset = "0x38")]
	public GameObject ChatWindow;

	[Token(Token = "0x40003BB")]
	[FieldOffset(Offset = "0x40")]
	public Button CloseChatButton;

	[Token(Token = "0x40003BC")]
	[FieldOffset(Offset = "0x48")]
	public Text NATTypeText;

	[Token(Token = "0x40003BD")]
	[FieldOffset(Offset = "0x50")]
	public Text CurrentChatUserText;

	[Token(Token = "0x40003BE")]
	[FieldOffset(Offset = "0x58")]
	public GameObject ChatEntriesContentParent;

	[Token(Token = "0x40003BF")]
	[FieldOffset(Offset = "0x60")]
	public GameObject ChatEntryPrefab;

	[Token(Token = "0x40003C0")]
	[FieldOffset(Offset = "0x68")]
	public UIConsoleInputField ChatMessageInput;

	[Token(Token = "0x40003C1")]
	[FieldOffset(Offset = "0x70")]
	public UIConsoleInputField ProductUserIdInput;

	[Token(Token = "0x40003C2")]
	[FieldOffset(Offset = "0x78")]
	public UIPeer2PeerParticleController ParticleManager;

	[Token(Token = "0x40003C3")]
	[FieldOffset(Offset = "0x80")]
	private EOSPeer2PeerManager Peer2PeerManager;

	[Token(Token = "0x40003C4")]
	[FieldOffset(Offset = "0x88")]
	private EOSFriendsManager FriendsManager;

	[Token(Token = "0x40003C5")]
	[FieldOffset(Offset = "0x90")]
	private string currentChatDisplayName;

	[Token(Token = "0x40003C6")]
	[FieldOffset(Offset = "0x98")]
	private ProductUserId currentChatProductUserId;

	[Token(Token = "0x60004FA")]
	[Address(RVA = "0x1C4D5C8", Offset = "0x1C495C8", Length = "0x104")]
	private void Start()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE5048]
		object obj = 0;
		// not recovered: Method not found @207FFB0
		object obj2 = this + 128;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE4568]
		object obj4 = 0;
		// not recovered: Method not found @207FFB0
		object obj5 = this + 136;
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v72 @ X20_v4-8]
		object obj7 = (nint)0 + (nint)64;
		obj7 = ParticleManager;
		// not recovered: Method not found @1833880
		Transform transform = base.transform;
		object obj8 = Peer2PeerManager + 72;
		obj8 = transform;
		// not recovered: Method not found @1833880
		CloseChatOnClick();
	}

	[Token(Token = "0x60004FB")]
	[Address(RVA = "0x1C4DA6C", Offset = "0x1C49A6C", Length = "0xB0")]
	protected override void OnDestroy()
	{
		base.OnDestroy();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.RemoveManager<T>();
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		instance2.RemoveManager<T>();
	}

	[Token(Token = "0x60004FC")]
	[Address(RVA = "0x1C4DB1C", Offset = "0x1C49B1C", Length = "0x4")]
	public void ChatMessageEndEdit(string arg0)
	{
		SendOnClick();
	}

	[Token(Token = "0x60004FD")]
	[Address(RVA = "0x1C4DD08", Offset = "0x1C49D08", Length = "0x67C")]
	protected unsafe override void Update()
	{
		bool flag = (object)this == null;
		IntPtr intPtr = default;
		Handle handle = (Handle)(nint)intPtr;
		string text;
		if (!flag)
		{
			base.Update();
			bool flag2 = Peer2PeerManager == null;
			handle = null;
			if (!flag2)
			{
				ProductUserId productUserId = Peer2PeerManager.HandleReceivedMessages();
				if (productUserId != null)
				{
					IncomingChat(productUserId);
				}
				bool flag3 = currentChatProductUserId == null;
				bool flag4 = !flag3;
				object obj = !flag4;
				if (obj != null)
				{
					return;
				}
				bool flag5 = (object)currentChatProductUserId == null;
				text = null;
				handle = null;
				if (!flag5)
				{
					if (!currentChatProductUserId.IsValid())
					{
						return;
					}
					bool flag6 = Peer2PeerManager == null;
					text = null;
					handle = null;
					if (!flag6)
					{
						NATType nATType = Peer2PeerManager.GetNATType();
						Text nATTypeText;
						object obj2;
						if (nATType <= NATType.Open)
						{
							if (nATType != NATType.Unknown)
							{
								bool flag7 = nATType != NATType.Open;
								text = null;
								handle = null;
								if (flag7)
								{
									goto IL_0b92;
								}
								nATTypeText = NATTypeText;
								bool flag8 = (object)NATTypeText == null;
								text = null;
								handle = null;
								if (flag8)
								{
									goto IL_0a63;
								}
								// not recovered: Unmanaged memory load: [3CE50E0]
								obj2 = 0;
							}
							else
							{
								nATTypeText = NATTypeText;
								bool flag9 = (object)NATTypeText == null;
								text = null;
								handle = null;
								if (flag9)
								{
									goto IL_0a63;
								}
								// not recovered: Unmanaged memory load: [3CE50E8]
								obj2 = 0;
							}
						}
						else if (nATType != NATType.Strict)
						{
							bool flag10 = nATType != NATType.Moderate;
							text = null;
							handle = null;
							if (flag10)
							{
								goto IL_0b92;
							}
							nATTypeText = NATTypeText;
							bool flag11 = (object)NATTypeText == null;
							text = null;
							handle = null;
							if (flag11)
							{
								goto IL_0a63;
							}
							// not recovered: Unmanaged memory load: [3CE50F0]
							obj2 = 0;
						}
						else
						{
							nATTypeText = NATTypeText;
							bool flag12 = (object)NATTypeText == null;
							text = null;
							handle = null;
							if (flag12)
							{
								goto IL_0a63;
							}
							// not recovered: Unmanaged memory load: [3CE50F8]
							obj2 = 0;
						}
						nint num = (nint)nATTypeText;
						handle = (Handle)obj2;
						// not recovered: Unmanaged memory load: [v782 @ X9_v10 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
						text = (string)0;
						// not recovered: Indirect call: [v782 @ X9_v10 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
						goto IL_0b92;
					}
				}
			}
		}
		goto IL_0a63;
		IL_0723:
		// not recovered: Method not found @186D9C8
		text = null;
		goto IL_0d0f;
		IL_0d0f:
		// not recovered: Unmanaged memory load: [v1168 @ X0_v82+8]
		handle = (Handle)0;
		// not recovered: Indirect call: [v1168 @ X0_v82] (should have been resolved before IL gen)
		goto IL_0cd5;
		IL_0cd5:
		Queue<ChatEntry>.Enumerator enumerator = (Queue<ChatEntry>.Enumerator)0;
		object obj3 = default;
		Queue<ChatEntry>.Enumerator enumerator2 = (Queue<ChatEntry>.Enumerator)(&obj3);
		goto IL_0ab2;
		IL_0b92:
		if (Peer2PeerManager != null)
		{
			if (!Peer2PeerManager.GetChatDataCache(out var ChatDataCache))
			{
				return;
			}
			bool flag13 = (object)ChatEntriesContentParent == null;
			text = null;
			handle = (Handle)(&ChatDataCache);
			if (!flag13)
			{
				Transform transform = ChatEntriesContentParent.transform;
				bool flag14 = (object)transform == null;
				text = null;
				handle = null;
				if (!flag14)
				{
					IEnumerator enumerator3 = transform.GetEnumerator();
					// not recovered: Unmanaged memory load: [3CD4D10]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [3CD4D20]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [3CD47C0]
					object obj6 = 0;
					object obj7 = 0;
					text = null;
					handle = null;
					Component component = default;
					object obj18 = default;
					while (true)
					{
						if (enumerator3 == null)
						{
							goto IL_0a31;
						}
						nint num2 = (nint)enumerator3;
						// not recovered: Unmanaged memory load: [v857 @ X8_v22 (Il2CppClass<System.Collections.IEnumerator>)+126]
						object obj8 = 0;
						// not recovered: Unmanaged memory load: [v857 @ X8_v22 (Il2CppClass<System.Collections.IEnumerator>)+126]
						if ((nint)0 == 0)
						{
							goto IL_0488;
						}
						// not recovered: Unmanaged memory load: [v857 @ X8_v22 (Il2CppClass<System.Collections.IEnumerator>)+90]
						object obj9 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v960 @ X10_v32-8]
							if (0 == (nint)obj4)
							{
								break;
							}
							obj8--;
							obj9 += 16;
							if ((nint)obj8 != 1)
							{
								continue;
							}
							goto IL_0488;
						}
						object obj10 = num2 + obj9;
						object obj11 = obj10 + 304;
						goto IL_0c05;
						IL_0c6e:
						// not recovered: Unmanaged memory load: [v1094 @ X0_v88+8]
						handle = (Handle)0;
						// not recovered: Indirect call: [v1094 @ X0_v88] (should have been resolved before IL gen)
						if ((object)component != null)
						{
							handle = (Handle)obj5;
							nint num3 = (nint)component;
							// not recovered: Unmanaged memory load: [v1127 @ X8_v45 (Il2CppClass<UnityEngine.Component>)+128]
							nint num4 = 0;
							// not recovered: Unmanaged memory load: [v648 @ X1_v2 (Epic.OnlineServices.Handle)+128]
							bool flag15 = num4 < 0;
							object obj12 = !flag15;
							object obj13 = ~obj12;
							if (obj13 == null)
							{
								// not recovered: Unmanaged memory load: [v1127 @ X8_v45 (Il2CppClass<UnityEngine.Component>)+A8]
								nint num5 = 0;
								// not recovered: Unmanaged memory load: [v648 @ X1_v2 (Epic.OnlineServices.Handle)+128]
								object obj14 = num5 + 0;
								// not recovered: Unmanaged memory load: [v1161 @ X8_v48-8]
								if (0 == (nint)handle)
								{
									GameObject obj15 = component.gameObject;
									bool flag16 = obj7 == null;
									object obj16 = !flag16;
									if (obj16 == null)
									{
										obj7 = 1;
									}
									UnityEngine.Object.Destroy(obj15);
									handle = null;
									continue;
								}
							}
							InvalidCastException ex = new InvalidCastException();
							goto IL_0a31;
						}
						goto IL_0a4d;
						IL_0a4d:
						NullReferenceException ex2 = new NullReferenceException();
						enumerator2 = (Queue<ChatEntry>.Enumerator)(&obj3);
						goto IL_0a63;
						IL_0a3f:
						NullReferenceException ex3 = new NullReferenceException();
						goto IL_0a4d;
						IL_0a31:
						NullReferenceException ex4 = new NullReferenceException();
						goto IL_0a3f;
						IL_0488:
						// not recovered: Method not found @186D9C8
						text = null;
						goto IL_0c05;
						IL_0c05:
						// not recovered: Unmanaged memory load: [v999 @ X0_v57+8]
						handle = (Handle)0;
						// not recovered: Indirect call: [v999 @ X0_v57] (should have been resolved before IL gen)
						object obj17 = obj18 & 1;
						if (obj17 == null)
						{
							break;
						}
						if (enumerator3 == null)
						{
							goto IL_0a3f;
						}
						nint num6 = (nint)enumerator3;
						// not recovered: Unmanaged memory load: [v1004 @ X8_v42 (Il2CppClass<System.Collections.IEnumerator>)+126]
						object obj19 = 0;
						// not recovered: Unmanaged memory load: [v1004 @ X8_v42 (Il2CppClass<System.Collections.IEnumerator>)+126]
						if ((nint)0 == 0)
						{
							goto IL_056d;
						}
						// not recovered: Unmanaged memory load: [v1004 @ X8_v42 (Il2CppClass<System.Collections.IEnumerator>)+90]
						object obj20 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v1045 @ X10_v27-8]
							if (0 == (nint)obj4)
							{
								break;
							}
							obj19--;
							obj20 += 16;
							if ((nint)obj19 != 1)
							{
								continue;
							}
							goto IL_056d;
						}
						object obj21 = obj20 + 1;
						object obj22 = num6 + obj21;
						object obj23 = obj22 + 304;
						goto IL_0c6e;
						IL_056d:
						// not recovered: Method not found @186D9C8
						text = (string)1;
						goto IL_0c6e;
					}
					object obj24 = (object)(&obj3);
					// not recovered: Unmanaged memory load: [3CD4D08]
					object obj25 = 0;
					handle = (Handle)obj25;
					// not recovered: Method not found @1833984
					object obj27 = default;
					object obj26 = (object)(&obj27);
					object obj28 = default;
					obj26 = obj28;
					if (obj28 == null)
					{
						goto IL_0cd5;
					}
					object obj29 = obj28;
					// not recovered: Unmanaged memory load: [v1065 @ X8_v38+126]
					object obj30 = 0;
					// not recovered: Unmanaged memory load: [v1065 @ X8_v38+126]
					if ((nint)0 == 0)
					{
						goto IL_0723;
					}
					// not recovered: Unmanaged memory load: [v1065 @ X8_v38+90]
					object obj31 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1139 @ X10_v20-8]
						if (0 == (nint)obj25)
						{
							break;
						}
						obj30--;
						obj31 += 16;
						if ((nint)obj30 != 1)
						{
							continue;
						}
						goto IL_0723;
					}
					object obj32 = obj29 + obj31;
					object obj33 = obj32 + 304;
					goto IL_0d0f;
				}
			}
		}
		goto IL_0a63;
		IL_0a63:
		NullReferenceException ex5 = new NullReferenceException();
		enumerator = (Queue<ChatEntry>.Enumerator)0;
		NullReferenceException ex6 = new NullReferenceException();
		NullReferenceException ex7 = new NullReferenceException();
		NullReferenceException ex8 = new NullReferenceException();
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_0ab2;
		IL_0ab2:
		OutOfMemoryException ex10 = new OutOfMemoryException();
		// not recovered: Method not found @186C100
		if ((nint)handle == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
		}
		else
		{
			if ((nint)handle != 1)
			{
				// not recovered: Method not found @1604538
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
		}
		// not recovered: Method not found @1604538
	}

	[Token(Token = "0x60004FE")]
	[Address(RVA = "0x1C4E620", Offset = "0x1C4A620", Length = "0x48")]
	public override FriendInteractionState GetFriendInteractionState(FriendData friendData)
	{
		if (friendData != null)
		{
			if (friendData.IsFriend())
			{
				bool flag = friendData.IsOnline();
				bool flag2 = !flag;
				object obj = !flag2;
				object obj2 = ~obj;
				if (obj2 == null)
				{
					return FriendInteractionState.Enabled;
				}
				return FriendInteractionState.Hidden;
			}
			return FriendInteractionState.Hidden;
		}
		NullReferenceException ex = new NullReferenceException();
		return (FriendInteractionState)ex;
	}

	[Token(Token = "0x60004FF")]
	[Address(RVA = "0x1C4E668", Offset = "0x1C4A668", Length = "0x14")]
	public override void OnFriendInteractButtonClicked(FriendData friendData)
	{
		ChatButtonOnClick(friendData.UserId);
	}

	[Token(Token = "0x6000500")]
	[Address(RVA = "0x1C4E838", Offset = "0x1C4A838", Length = "0x40")]
	public override string GetFriendInteractButtonText()
	{
		// not recovered: Unmanaged memory load: [3CE5020]
		return (string)0;
	}

	[Token(Token = "0x6000501")]
	[Address(RVA = "0x1C4E67C", Offset = "0x1C4A67C", Length = "0x1BC")]
	public void ChatButtonOnClick(EpicAccountId userId)
	{
		bool cachedFriends = FriendsManager.GetCachedFriends(out var Friends);
		// not recovered: Unmanaged memory load: [3CE2508]
		object obj = 0;
		object message;
		if (((Dictionary<System.__Canon, System.__Canon>)(object)Friends).TryGetValue((System.__Canon)(object)userId, out System.__Canon _))
		{
			// not recovered: Unmanaged memory load: [v55 @ stack_-30_v3 (System.__Canon)+20]
			bool flag = (Handle)0 == null;
			bool flag2 = !flag;
			object obj2 = !flag2;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [v55 @ stack_-30_v3 (System.__Canon)+20]
				if (((ProductUserId)0).IsValid())
				{
					object obj3 = this + 144;
					// not recovered: Unmanaged memory load: [v55 @ stack_-30_v3 (System.__Canon)+28]
					obj3 = 0;
					// not recovered: Method not found @1833880
					object obj4 = this + 152;
					// not recovered: Unmanaged memory load: [v55 @ stack_-30_v3 (System.__Canon)+20]
					obj4 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v100 @ X20_v6-48]
					object obj5 = 0;
					object obj6 = obj5;
					// not recovered: Indirect call: [v98 @ X8_v23+5E0] (should have been resolved before IL gen)
					ChatWindow.SetActive(value: true);
					Peer2PeerManager.Initialize();
					Peer2PeerManager.SendTrigger((ProductUserId)obj4);
					return;
				}
			}
			// not recovered: Unmanaged memory load: [3CE5010]
			message = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE5018]
			message = 0;
		}
		Debug.LogError(message);
	}

	[Token(Token = "0x6000502")]
	[Address(RVA = "0x1C4E384", Offset = "0x1C4A384", Length = "0x29C")]
	public unsafe void IncomingChat(ProductUserId productUserId)
	{
		bool flag = (object)productUserId == null;
		object obj2 = default;
		object obj = obj2;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		Dictionary<EpicAccountId, FriendData> Friends = null;
		Handle handle = productUserId;
		object obj3 = 66658304;
		object obj5;
		object obj6 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		if (!flag)
		{
			if (!productUserId.IsValid())
			{
				// not recovered: Unmanaged memory load: [3CE5000]
				object message = 0;
				Debug.LogError(message);
				return;
			}
			obj3 = this + 152;
			if (!((Handle)obj3 == null))
			{
				return;
			}
			bool flag2 = FriendsManager == null;
			obj = obj2;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			Friends = null;
			nint num = unchecked((nint)null);
			handle = null;
			if (!flag2)
			{
				bool cachedFriends = FriendsManager.GetCachedFriends(out Friends);
				bool flag3 = Friends == null;
				obj = obj2;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
				num = unchecked((nint)null);
				handle = (Handle)(&Friends);
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CE24F8]
					object obj4 = 0;
					handle = (Handle)obj4;
					Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)Friends).Values;
					bool flag4 = values == null;
					obj = obj2;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
					num = unchecked((nint)null);
					if (!flag4)
					{
						Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = values.GetEnumerator();
						num = unchecked((nint)null);
						Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
						Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4;
						while (true)
						{
							if (enumerator.MoveNext())
							{
								if (obj2 == null)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v83 @ stack_-58+20]
								bool flag5 = productUserId == (Handle)0;
								bool flag6 = !flag5;
								num = unchecked((nint)null);
								if (flag6)
								{
									continue;
								}
								// not recovered: Unmanaged memory load: [v83 @ stack_-58+18]
								ChatButtonOnClick((EpicAccountId)0);
								obj5 = 3;
								num = unchecked((nint)null);
							}
							else
							{
								obj5 = 6;
							}
							// not recovered: Method not found @27B0764
							obj = 0;
							enumerator = enumerator3;
							obj6 = 0;
							enumerator4 = enumerator3;
							ex = (NullReferenceException)(&enumerator);
							handle = null;
							ex2 = (NullReferenceException)(&enumerator);
							goto IL_020e;
						}
						NullReferenceException ex3 = new NullReferenceException();
						obj = 0;
						enumerator = enumerator3;
						obj6 = 0;
						enumerator4 = enumerator3;
						ex = (NullReferenceException)(&enumerator);
						handle = null;
					}
				}
			}
		}
		goto IL_03d7;
		IL_020e:
		bool flag7 = obj == null;
		object obj7 = !flag7;
		if (obj7 == null)
		{
			if ((nint)obj5 != 6)
			{
				bool flag8 = obj5 == null;
				object obj8 = !flag8;
				if (obj8 != null)
				{
					return;
				}
			}
			nint num2 = (nint)productUserId;
			// not recovered: Indirect call: [v144 @ X8_v11 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
			object obj9 = this + 144;
			object obj10 = default;
			obj9 = obj10;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v80 @ X22_v13-40]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v80 @ X22_v13-40]
			bool flag9 = (nint)0 == 0;
			handle = productUserId;
			if (!flag9)
			{
				object obj12 = obj11;
				handle = (Handle)(object)currentChatDisplayName;
				// not recovered: Unmanaged memory load: [v145 @ X8_v12+5E8]
				nint num = 0;
				// not recovered: Indirect call: [v145 @ X8_v12+5E0] (should have been resolved before IL gen)
				if ((object)ChatWindow != null)
				{
					ChatWindow.SetActive(value: true);
					bool flag10 = Peer2PeerManager == null;
					num = unchecked((nint)null);
					handle = (Handle)1;
					if (!flag10)
					{
						Peer2PeerManager.SendTrigger(productUserId);
						return;
					}
				}
			}
			goto IL_03d7;
		}
		goto IL_03e5;
		IL_03e5:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex4;
		if ((nint)handle == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj5 = obj6;
			obj = 1;
		}
		else
		{
			bool flag11 = (nint)handle != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag11)
			{
				goto IL_059f;
			}
			// not recovered: Method not found @3AE3D70
			object obj13 = default;
			obj5 = obj13;
			// not recovered: Method not found @3AE3D80
			obj6 = obj13;
		}
		// not recovered: Method not found @27B0764
		bool flag12 = obj5 == null;
		handle = null;
		ex2 = ex;
		if (flag12)
		{
			goto IL_020e;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		ex4 = ex6;
		handle = null;
		goto IL_059f;
		IL_03d7:
		ex2 = new NullReferenceException();
		goto IL_03e5;
		IL_059f:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6000503")]
	[Address(RVA = "0x1C4D6CC", Offset = "0x1C496CC", Length = "0x3A0")]
	public unsafe void CloseChatOnClick()
	{
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X8_v3+98]
		object obj3 = 0;
		object obj4 = this + 144;
		obj4 = obj3;
		// not recovered: Method not found @1833880
		object obj5 = this + 152;
		obj5 = 0;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v60 @ X20_v3-48]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v60 @ X20_v3-48]
		bool flag = (nint)0 == 0;
		object obj7 = 0;
		object obj29;
		OutOfMemoryException ex4;
		object obj36 = default;
		NullReferenceException ex6;
		object obj35;
		if (!flag)
		{
			object obj8 = obj;
			object obj9 = obj6;
			// not recovered: Unmanaged memory load: [v70 @ X8_v9+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v71 @ X9_v5+5E8]
			object obj11 = 0;
			obj7 = obj10;
			// not recovered: Indirect call: [v71 @ X9_v5+5E0] (should have been resolved before IL gen)
			Text nATTypeText = NATTypeText;
			if ((object)NATTypeText != null)
			{
				object obj12 = obj;
				nint num = (nint)nATTypeText;
				// not recovered: Unmanaged memory load: [v161 @ X8_v12+98]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v141 @ X9_v6 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
				obj11 = 0;
				obj7 = obj13;
				// not recovered: Indirect call: [v141 @ X9_v6 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
				if ((object)ChatEntriesContentParent != null)
				{
					Transform transform = ChatEntriesContentParent.transform;
					bool flag2 = (object)transform == null;
					obj7 = 0;
					if (!flag2)
					{
						// not recovered: Unmanaged memory load: [3CD4D10]
						object obj14 = 0;
						// not recovered: Unmanaged memory load: [3CD4D20]
						object obj15 = 0;
						// not recovered: Unmanaged memory load: [3CD4D08]
						object obj16 = 0;
						IEnumerator enumerator = transform.GetEnumerator();
						object obj17 = 0;
						obj7 = 0;
						Component component = default;
						object obj28 = default;
						object obj37 = default;
						object obj40 = default;
						object obj41 = default;
						while (true)
						{
							if (enumerator == null)
							{
								goto IL_0407;
							}
							nint num2 = (nint)enumerator;
							// not recovered: Unmanaged memory load: [v327 @ X8_v31 (Il2CppClass<System.Collections.IEnumerator>)+126]
							object obj18 = 0;
							// not recovered: Unmanaged memory load: [v327 @ X8_v31 (Il2CppClass<System.Collections.IEnumerator>)+126]
							if ((nint)0 == 0)
							{
								goto IL_01ee;
							}
							// not recovered: Unmanaged memory load: [v327 @ X8_v31 (Il2CppClass<System.Collections.IEnumerator>)+90]
							object obj19 = (nint)0 + (nint)8;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v440 @ X10_v28-8]
								if (0 == (nint)obj14)
								{
									break;
								}
								obj18--;
								obj19 += 16;
								if ((nint)obj18 != 1)
								{
									continue;
								}
								goto IL_01ee;
							}
							object obj20 = num2 + obj19;
							object obj21 = obj20 + 304;
							goto IL_0759;
							IL_0415:
							NullReferenceException ex = new NullReferenceException();
							goto IL_0423;
							IL_02d7:
							// not recovered: Method not found @186D9C8
							obj11 = 1;
							goto IL_07d0;
							IL_07d0:
							// not recovered: Unmanaged memory load: [v683 @ X0_v54+8]
							obj7 = 0;
							// not recovered: Indirect call: [v683 @ X0_v54] (should have been resolved before IL gen)
							if ((object)component != null)
							{
								obj7 = obj15;
								nint num3 = (nint)component;
								// not recovered: Unmanaged memory load: [v707 @ X8_v37 (Il2CppClass<UnityEngine.Component>)+128]
								nint num4 = 0;
								// not recovered: Unmanaged memory load: [v274 @ X1_v3+128]
								bool flag3 = num4 < 0;
								object obj22 = !flag3;
								object obj23 = ~obj22;
								if (obj23 == null)
								{
									// not recovered: Unmanaged memory load: [v707 @ X8_v37 (Il2CppClass<UnityEngine.Component>)+A8]
									nint num5 = 0;
									// not recovered: Unmanaged memory load: [v274 @ X1_v3+128]
									object obj24 = num5 + 0;
									// not recovered: Unmanaged memory load: [v726 @ X8_v40-8]
									if (0 == (nint)obj7)
									{
										GameObject obj25 = component.gameObject;
										bool flag4 = obj17 == null;
										object obj26 = !flag4;
										if (obj26 == null)
										{
											obj17 = 1;
										}
										UnityEngine.Object.Destroy(obj25);
										obj7 = 0;
										continue;
									}
								}
								InvalidCastException ex2 = new InvalidCastException();
								goto IL_0407;
							}
							goto IL_0423;
							IL_0407:
							NullReferenceException ex3 = new NullReferenceException();
							goto IL_0415;
							IL_01ee:
							// not recovered: Method not found @186D9C8
							obj11 = 0;
							goto IL_0759;
							IL_0759:
							// not recovered: Unmanaged memory load: [v520 @ X0_v51+8]
							obj7 = 0;
							// not recovered: Indirect call: [v520 @ X0_v51] (should have been resolved before IL gen)
							object obj27 = obj28 & 1;
							bool flag5 = obj27 == null;
							obj29 = 0;
							ex4 = null;
							if (flag5)
							{
								goto IL_04d7;
							}
							if (enumerator == null)
							{
								goto IL_0415;
							}
							nint num6 = (nint)enumerator;
							// not recovered: Unmanaged memory load: [v563 @ X8_v34 (Il2CppClass<System.Collections.IEnumerator>)+126]
							object obj30 = 0;
							// not recovered: Unmanaged memory load: [v563 @ X8_v34 (Il2CppClass<System.Collections.IEnumerator>)+126]
							if ((nint)0 == 0)
							{
								goto IL_02d7;
							}
							// not recovered: Unmanaged memory load: [v563 @ X8_v34 (Il2CppClass<System.Collections.IEnumerator>)+90]
							object obj31 = (nint)0 + (nint)8;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v637 @ X10_v23-8]
								if (0 == (nint)obj14)
								{
									break;
								}
								obj30--;
								obj31 += 16;
								if ((nint)obj30 != 1)
								{
									continue;
								}
								goto IL_02d7;
							}
							object obj32 = obj31 + 1;
							object obj33 = num6 + obj32;
							object obj34 = obj33 + 304;
							goto IL_07d0;
							IL_0423:
							NullReferenceException ex5 = new NullReferenceException();
							if ((nint)obj7 == 2)
							{
								// not recovered: Method not found @3AE3D70
								// not recovered: Method not found @3AE3D80
								obj29 = 1;
								ex4 = null;
							}
							else
							{
								bool flag6 = (nint)obj7 != 1;
								obj35 = (object)(&obj36);
								ex6 = ex5;
								if (flag6)
								{
									break;
								}
								// not recovered: Method not found @3AE3D70
								// not recovered: Method not found @3AE3D80
								obj29 = 0;
								ex4 = (OutOfMemoryException)obj37;
							}
							goto IL_04d7;
							IL_04d7:
							object obj38 = (object)(&obj36);
							obj7 = obj16;
							// not recovered: Method not found @1833984
							object obj39 = (object)(&obj40);
							obj39 = obj41;
							if (obj41 == null)
							{
								goto IL_085e;
							}
							object obj42 = obj41;
							// not recovered: Unmanaged memory load: [v601 @ X8_v22+126]
							object obj43 = 0;
							// not recovered: Unmanaged memory load: [v601 @ X8_v22+126]
							if ((nint)0 == 0)
							{
								goto IL_05b2;
							}
							// not recovered: Unmanaged memory load: [v601 @ X8_v22+90]
							object obj44 = (nint)0 + (nint)8;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v696 @ X10_v12-8]
								if (0 == (nint)obj16)
								{
									break;
								}
								obj43--;
								obj44 += 16;
								if ((nint)obj43 != 1)
								{
									continue;
								}
								goto IL_05b2;
							}
							object obj45 = obj42 + obj44;
							object obj46 = obj45 + 304;
							goto IL_08b2;
							IL_08b2:
							// not recovered: Unmanaged memory load: [v722 @ X0_v33+8]
							obj7 = 0;
							// not recovered: Indirect call: [v722 @ X0_v33] (should have been resolved before IL gen)
							goto IL_085e;
							IL_05b2:
							// not recovered: Method not found @186D9C8
							obj11 = 0;
							goto IL_08b2;
						}
						goto IL_083b;
					}
				}
			}
		}
		goto IL_065a;
		IL_065a:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_0668;
		IL_083b:
		// not recovered: Method not found @15D4910
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0676:
		// not recovered: Method not found @186C100
		NullReferenceException ex8 = default;
		ex6 = ex8;
		goto IL_083b;
		IL_0668:
		OutOfMemoryException ex9 = new OutOfMemoryException();
		goto IL_0676;
		IL_085e:
		bool flag7 = ex4 == null;
		object obj47 = !flag7;
		obj35 = (object)(&obj36);
		if (obj47 != null)
		{
			goto IL_0668;
		}
		bool flag8 = obj29 == null;
		object obj48 = !flag8;
		obj35 = (object)(&obj36);
		ex9 = ex4;
		if (obj48 == null)
		{
			bool flag9 = (object)ChatWindow == null;
			obj35 = (object)(&obj36);
			if (!flag9)
			{
				ChatWindow.SetActive(value: false);
				return;
			}
			goto IL_065a;
		}
		goto IL_0676;
	}

	[Token(Token = "0x6000504")]
	[Address(RVA = "0x1C4E878", Offset = "0x1C4A878", Length = "0x138")]
	public void SetIdOnClick()
	{
		UIConsoleInputField productUserIdInput = ProductUserIdInput;
		InputField inputField = productUserIdInput.InputField;
		Utf8String productUserIdString = inputField.m_Text;
		ProductUserId productUserId = ProductUserId.FromString(productUserIdString);
		if (productUserId.IsValid())
		{
			object obj = this + 144;
			obj = inputField.m_Text;
			// not recovered: Method not found @1833880
			object obj2 = this + 152;
			obj2 = productUserId;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v49 @ X22_v4-48]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Indirect call: [v69 @ X8_v11+5E0] (should have been resolved before IL gen)
			ChatWindow.SetActive(value: true);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE5038]
			object message = 0;
			Debug.LogError(message);
		}
	}

	[Token(Token = "0x6000505")]
	[Address(RVA = "0x1C4DB20", Offset = "0x1C49B20", Length = "0x1E8")]
	public unsafe void SendOnClick()
	{
		object message;
		if (string.IsNullOrEmpty(currentChatDisplayName) && currentChatProductUserId == null)
		{
			// not recovered: Unmanaged memory load: [3CE4FE8]
			message = 0;
		}
		else
		{
			UIConsoleInputField chatMessageInput = ChatMessageInput;
			InputField inputField = chatMessageInput.InputField;
			if (!string.IsNullOrEmpty(inputField.m_Text))
			{
				UIConsoleInputField chatMessageInput2 = ChatMessageInput;
				InputField inputField2 = chatMessageInput2.InputField;
				object obj2 = default;
				object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
				// not recovered: Method not found @1833880
				bool flag = currentChatProductUserId == null;
				bool flag2 = !flag;
				object obj3 = !flag2;
				if (obj3 == null && currentChatProductUserId.IsValid())
				{
					object obj4 = default;
					Peer2PeerManager.SendMessage(currentChatProductUserId, (messageData)(&obj4));
					UIConsoleInputField chatMessageInput3 = ChatMessageInput;
					// not recovered: Unmanaged memory load: [3CE0FF0]
					object obj5 = 0;
					object obj6 = obj5;
					// not recovered: Unmanaged memory load: [v199 @ X8_v20+98]
					object text = 0;
					chatMessageInput3.InputField.text = (string)text;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE50B8]
					object message2 = 0;
					Debug.LogError(message2);
				}
				return;
			}
			// not recovered: Unmanaged memory load: [3CE4FE0]
			message = 0;
		}
		Debug.LogError(message);
	}

	[Token(Token = "0x6000506")]
	[Address(RVA = "0x1C4E9B0", Offset = "0x1C4A9B0", Length = "0x2E4")]
	protected unsafe override void ShowInternal()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE5048]
		object obj = 0;
		// not recovered: Method not found @207FFB0
		EOSPeer2PeerManager eOSPeer2PeerManager = default;
		eOSPeer2PeerManager.OnLoggedIn();
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		PresenceInterface eOSPresenceInterface = instance2.GetEOSPresenceInterface();
		EOSManager.EOSSingleton instance3 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v197 @ X0_v16+98]
		object obj4 = 0;
		// not recovered: Method not found @1833880
		CreatePresenceModificationOptions options = default;
		Result result = eOSPresenceInterface.CreatePresenceModification(ref options, out var outPresenceModificationHandle);
		bool flag = result == Result.Success;
		object obj5 = !flag;
		if (obj5 == null)
		{
			PresenceModificationSetStatusOptions options2 = default;
			Result result2 = outPresenceModificationHandle.SetStatus(ref options2);
			// not recovered: Unmanaged memory load: [3CE45A8]
			object obj6 = 0;
			Utf8String utf8String = (string)obj6;
			// not recovered: Method not found @1833880
			PresenceModificationSetJoinInfoOptions options3 = default;
			Result result3 = outPresenceModificationHandle.SetJoinInfo(ref options3);
			EOSManager.EOSSingleton instance4 = EOSManager.Instance;
			object obj7 = obj2;
			// not recovered: Unmanaged memory load: [v240 @ X0_v36+98]
			object obj8 = 0;
			// not recovered: Method not found @1833880
			SetPresenceOptions options4 = default;
			object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options4, 8));
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE5108]
			object obj10 = 0;
			object obj11 = obj10;
			// not recovered: Unmanaged memory load: [v256 @ X0_v42+98]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v258 @ X8_v23+8]
			SetPresenceCompleteCallback completionDelegate = (SetPresenceCompleteCallback)0;
			// not recovered: Unmanaged memory load: [v258 @ X8_v23+8]
			bool flag2 = (nint)0 == 0;
			object obj13 = !flag2;
			if (obj13 == null)
			{
				// not recovered: Unmanaged memory load: [3CE1878]
				object obj14 = 0;
				object obj15 = default;
				SetPresenceCompleteCallback setPresenceCompleteCallback = new SetPresenceCompleteCallback(obj12, (IntPtr)obj15);
				// not recovered: Unmanaged memory load: [3CE5100]
				obj15 = 0;
				object obj16 = obj10;
				// not recovered: Unmanaged memory load: [v282 @ X8_v27+98]
				object obj17 = 0;
				// not recovered: Unmanaged memory load: [v282 @ X8_v27+98]
				object obj18 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				completionDelegate = setPresenceCompleteCallback;
			}
			eOSPresenceInterface.SetPresence(ref options4, null, completionDelegate);
			outPresenceModificationHandle.Release();
		}
	}

	[Token(Token = "0x6000507")]
	[Address(RVA = "0x1C4EC94", Offset = "0x1C4AC94", Length = "0x24")]
	protected override void HideInternal()
	{
		if (Peer2PeerManager != null)
		{
			Peer2PeerManager.OnLoggedOut();
		}
		CloseChatOnClick();
	}

	[Token(Token = "0x6000508")]
	[Address(RVA = "0x1C4ECB8", Offset = "0x1C4ACB8", Length = "0x140")]
	public unsafe void ParticlesOnClick()
	{
		// not recovered: Unmanaged memory load: [3CE5110]
		object message = 0;
		Debug.Log(message);
		Vector3 mousePosition = Input.mousePosition;
		object obj2 = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
		// not recovered: Method not found @1833880
		bool flag = currentChatProductUserId == null;
		bool flag2 = !flag;
		object obj3 = !flag2;
		if (obj3 == null && currentChatProductUserId.IsValid())
		{
			object obj4 = default;
			Peer2PeerManager.SendMessage(currentChatProductUserId, (messageData)(&obj4));
			return;
		}
		// not recovered: Unmanaged memory load: [3CE50B8]
		object message2 = 0;
		Debug.LogError(message2);
	}

	[Token(Token = "0x6000509")]
	[Address(RVA = "0x1C4EDF8", Offset = "0x1C4ADF8", Length = "0xC")]
	public UIPeer2PeerMenu()
	{
	}
}
