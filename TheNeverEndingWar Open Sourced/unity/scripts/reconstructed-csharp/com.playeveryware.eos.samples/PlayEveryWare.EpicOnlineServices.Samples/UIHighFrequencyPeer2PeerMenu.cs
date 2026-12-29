using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Presence;
using PlayEveryWare.EpicOnlineServices.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000B7")]
public class UIHighFrequencyPeer2PeerMenu : SampleMenuWithFriends
{
	[Header("Peer 2 Peer UI")]
	[Token(Token = "0x400039C")]
	[FieldOffset(Offset = "0x38")]
	public GameObject ChatWindow;

	[Token(Token = "0x400039D")]
	[FieldOffset(Offset = "0x40")]
	public Button CloseChatButton;

	[Token(Token = "0x400039E")]
	[FieldOffset(Offset = "0x48")]
	public Text NATTypeText;

	[Token(Token = "0x400039F")]
	[FieldOffset(Offset = "0x50")]
	public Text CurrentChatUserText;

	[Token(Token = "0x40003A0")]
	[FieldOffset(Offset = "0x58")]
	public GameObject ChatEntriesContentParent;

	[Token(Token = "0x40003A1")]
	[FieldOffset(Offset = "0x60")]
	public GameObject ChatEntryPrefab;

	[Token(Token = "0x40003A2")]
	[FieldOffset(Offset = "0x68")]
	public UIConsoleInputField ChatMessageInput;

	[Token(Token = "0x40003A3")]
	[FieldOffset(Offset = "0x70")]
	public UIConsoleInputField ProductUserIdInput;

	[Token(Token = "0x40003A4")]
	[FieldOffset(Offset = "0x78")]
	public UIPeer2PeerParticleController ParticleManager;

	[Token(Token = "0x40003A5")]
	[FieldOffset(Offset = "0x80")]
	private EOSHighFrequencyPeer2PeerManager Peer2PeerManager;

	[Token(Token = "0x40003A6")]
	[FieldOffset(Offset = "0x88")]
	private EOSFriendsManager FriendsManager;

	[Token(Token = "0x40003A7")]
	[FieldOffset(Offset = "0x90")]
	private string currentChatDisplayName;

	[Token(Token = "0x40003A8")]
	[FieldOffset(Offset = "0x98")]
	private ProductUserId currentChatProductUserId;

	[Token(Token = "0x40003A9")]
	[FieldOffset(Offset = "0xA0")]
	private Camera uiCamera;

	[Token(Token = "0x60004D7")]
	[Address(RVA = "0x1C4BA40", Offset = "0x1C47A40", Length = "0x128")]
	private void Start()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE4FD0]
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
		// not recovered: Unmanaged memory load: [v75 @ X20_v4-8]
		object obj7 = (nint)0 + (nint)48;
		obj7 = ParticleManager;
		// not recovered: Method not found @1833880
		object obj8 = Peer2PeerManager + 64;
		obj8 = this;
		// not recovered: Method not found @1833880
		Transform transform = base.transform;
		object obj9 = Peer2PeerManager + 56;
		obj9 = transform;
		// not recovered: Method not found @1833880
		Camera main = Camera.main;
		object obj10 = this + 160;
		obj10 = main;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60004D8")]
	[Address(RVA = "0x1C4BB68", Offset = "0x1C47B68", Length = "0xB0")]
	protected override void OnDestroy()
	{
		base.OnDestroy();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.RemoveManager<T>();
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		instance2.RemoveManager<T>();
	}

	[Token(Token = "0x60004D9")]
	[Address(RVA = "0x1C4BC18", Offset = "0x1C47C18", Length = "0x4")]
	public void ChatMessageEndEdit(string arg0)
	{
		SendOnClick();
	}

	[Token(Token = "0x60004DA")]
	[Address(RVA = "0x1C4BDE0", Offset = "0x1C47DE0", Length = "0xC8")]
	public void ToggleHighFrequencySending()
	{
		EOSHighFrequencyPeer2PeerManager peer2PeerManager = Peer2PeerManager;
		if (Peer2PeerManager == null)
		{
			return;
		}
		if (~(peer2PeerManager.sendActive ? 1u : 0u) != 0)
		{
			bool flag = currentChatProductUserId == null;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj != null || !currentChatProductUserId.IsValid())
			{
				// not recovered: Unmanaged memory load: [3CE4FF8]
				object message = 0;
				Debug.LogWarning(message);
				return;
			}
			peer2PeerManager = Peer2PeerManager;
			bool flag3 = Peer2PeerManager == null;
			object obj2 = !flag3;
			if (obj2 == null)
			{
				throw new NullReferenceException();
			}
		}
		bool sendActive = (byte)((peer2PeerManager.sendActive ? 1u : 0u) ^ 1u) != 0;
		peer2PeerManager.sendActive = sendActive;
	}

	[Token(Token = "0x60004DB")]
	[Address(RVA = "0x1C4BEA8", Offset = "0x1C47EA8", Length = "0xCC")]
	protected override void Update()
	{
		base.Update();
		ProductUserId productUserId = Peer2PeerManager.HandleReceivedMessages();
		if (productUserId != null)
		{
			IncomingChat(productUserId);
		}
		if (Input.GetMouseButtonDown(0))
		{
			ParticlesOnClick();
		}
		EOSHighFrequencyPeer2PeerManager peer2PeerManager = Peer2PeerManager;
		if (~(peer2PeerManager.sendActive ? 1u : 0u) == 0)
		{
			peer2PeerManager.P2PUpdate();
		}
	}

	[Token(Token = "0x60004DC")]
	[Address(RVA = "0x1C4C2C4", Offset = "0x1C482C4", Length = "0x48")]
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

	[Token(Token = "0x60004DD")]
	[Address(RVA = "0x1C4C30C", Offset = "0x1C4830C", Length = "0x14")]
	public override void OnFriendInteractButtonClicked(FriendData friendData)
	{
		ChatButtonOnClick(friendData.UserId);
	}

	[Token(Token = "0x60004DE")]
	[Address(RVA = "0x1C4C4AC", Offset = "0x1C484AC", Length = "0x40")]
	public override string GetFriendInteractButtonText()
	{
		// not recovered: Unmanaged memory load: [3CE5020]
		return (string)0;
	}

	[Token(Token = "0x60004DF")]
	[Address(RVA = "0x1C4C4EC", Offset = "0x1C484EC", Length = "0x8")]
	public ProductUserId GetCurrentFriendId()
	{
		return currentChatProductUserId;
	}

	[Token(Token = "0x60004E0")]
	[Address(RVA = "0x1C4C320", Offset = "0x1C48320", Length = "0x18C")]
	public void ChatButtonOnClick(EpicAccountId userId)
	{
		bool cachedFriends = FriendsManager.GetCachedFriends(out var Friends);
		// not recovered: Unmanaged memory load: [3CE2508]
		object obj = 0;
		object message;
		if (((Dictionary<System.__Canon, System.__Canon>)(object)Friends).TryGetValue((System.__Canon)(object)userId, out System.__Canon _))
		{
			// not recovered: Unmanaged memory load: [v52 @ stack_-30_v3 (System.__Canon)+20]
			bool flag = (Handle)0 == null;
			bool flag2 = !flag;
			object obj2 = !flag2;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [v52 @ stack_-30_v3 (System.__Canon)+20]
				if (((ProductUserId)0).IsValid())
				{
					object obj3 = this + 144;
					// not recovered: Unmanaged memory load: [v52 @ stack_-30_v3 (System.__Canon)+28]
					obj3 = 0;
					// not recovered: Method not found @1833880
					object obj4 = this + 152;
					// not recovered: Unmanaged memory load: [v52 @ stack_-30_v3 (System.__Canon)+20]
					obj4 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v85 @ X20_v6-48]
					object obj5 = 0;
					object obj6 = obj5;
					// not recovered: Indirect call: [v158 @ X8_v23+5E0] (should have been resolved before IL gen)
					ForceInitialHFPacket();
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

	[Token(Token = "0x60004E1")]
	[Address(RVA = "0x1C4BF74", Offset = "0x1C47F74", Length = "0x268")]
	public unsafe void IncomingChat(ProductUserId productUserId)
	{
		bool flag = (object)productUserId == null;
		object obj2 = default;
		object obj = obj2;
		Dictionary<EpicAccountId, FriendData> Friends = null;
		Handle handle = productUserId;
		UIHighFrequencyPeer2PeerMenu uIHighFrequencyPeer2PeerMenu = this;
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
			Friends = null;
			nint num = unchecked((nint)null);
			handle = null;
			uIHighFrequencyPeer2PeerMenu = this;
			if (!flag2)
			{
				bool cachedFriends = FriendsManager.GetCachedFriends(out Friends);
				bool flag3 = Friends == null;
				obj = obj2;
				num = unchecked((nint)null);
				handle = (Handle)(&Friends);
				uIHighFrequencyPeer2PeerMenu = this;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CE24F8]
					object obj4 = 0;
					handle = (Handle)obj4;
					Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)Friends).Values;
					bool flag4 = values == null;
					obj = obj2;
					num = unchecked((nint)null);
					uIHighFrequencyPeer2PeerMenu = this;
					if (!flag4)
					{
						Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = values.GetEnumerator();
						num = unchecked((nint)null);
						Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = default;
						Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
						Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4;
						while (true)
						{
							if (enumerator2.MoveNext())
							{
								if (obj2 == null)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v80 @ stack_-58+20]
								bool flag5 = productUserId == (Handle)0;
								bool flag6 = !flag5;
								num = unchecked((nint)null);
								if (flag6)
								{
									continue;
								}
								// not recovered: Unmanaged memory load: [v80 @ stack_-58+18]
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
							enumerator2 = enumerator3;
							obj6 = 0;
							enumerator4 = enumerator3;
							ex = (NullReferenceException)(&enumerator2);
							handle = null;
							ex2 = (NullReferenceException)(&enumerator2);
							uIHighFrequencyPeer2PeerMenu = this;
							goto IL_01ff;
						}
						NullReferenceException ex3 = new NullReferenceException();
						obj = 0;
						enumerator2 = enumerator3;
						obj6 = 0;
						enumerator4 = enumerator3;
						ex = (NullReferenceException)(&enumerator2);
						handle = null;
						uIHighFrequencyPeer2PeerMenu = this;
					}
				}
			}
		}
		goto IL_0349;
		IL_01ff:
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
			// not recovered: Indirect call: [v134 @ X8_v11 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
			uIHighFrequencyPeer2PeerMenu = (UIHighFrequencyPeer2PeerMenu)(uIHighFrequencyPeer2PeerMenu + 144);
			object obj9 = default;
			uIHighFrequencyPeer2PeerMenu = (UIHighFrequencyPeer2PeerMenu)obj9;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v182 @ X19_v6 (PlayEveryWare.EpicOnlineServices.Samples.UIHighFrequencyPeer2PeerMenu)-40]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v182 @ X19_v6 (PlayEveryWare.EpicOnlineServices.Samples.UIHighFrequencyPeer2PeerMenu)-40]
			bool flag9 = (nint)0 == 0;
			handle = productUserId;
			if (!flag9)
			{
				object obj11 = obj10;
				// not recovered: Indirect call: [v246 @ X8_v12+5E0] (should have been resolved before IL gen)
				return;
			}
			goto IL_0349;
		}
		goto IL_0357;
		IL_0357:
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
			bool flag10 = (nint)handle != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag10)
			{
				goto IL_0512;
			}
			// not recovered: Method not found @3AE3D70
			object obj12 = default;
			obj5 = obj12;
			// not recovered: Method not found @3AE3D80
			obj6 = obj12;
		}
		// not recovered: Method not found @27B0764
		bool flag11 = obj5 == null;
		handle = null;
		ex2 = ex;
		if (flag11)
		{
			goto IL_01ff;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		ex4 = ex6;
		handle = null;
		goto IL_0512;
		IL_0349:
		ex2 = new NullReferenceException();
		goto IL_0357;
		IL_0512:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x60004E2")]
	[Address(RVA = "0x1C4C5A4", Offset = "0x1C485A4", Length = "0x114")]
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
			// not recovered: Unmanaged memory load: [v60 @ X19_v4-48]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Indirect jump: [v95 @ X8_v11+5E0] (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE5038]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x60004E3")]
	[Address(RVA = "0x1C4BC1C", Offset = "0x1C47C1C", Length = "0x1C4")]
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
				if (HasValidCurrentProductId())
				{
					object obj3 = default;
					string message2 = ((ValueType)(&obj3)).ToString();
					Peer2PeerManager.SendMessage(currentChatProductUserId, message2);
					UIConsoleInputField chatMessageInput3 = ChatMessageInput;
					// not recovered: Unmanaged memory load: [3CE0FF0]
					object obj4 = 0;
					object obj5 = obj4;
					// not recovered: Unmanaged memory load: [v211 @ X8_v17+98]
					object text = 0;
					chatMessageInput3.InputField.text = (string)text;
				}
				return;
			}
			// not recovered: Unmanaged memory load: [3CE4FE0]
			message = 0;
		}
		Debug.LogError(message);
	}

	[Token(Token = "0x60004E4")]
	[Address(RVA = "0x1C4C7AC", Offset = "0x1C487AC", Length = "0x2E4")]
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
			// not recovered: Unmanaged memory load: [3CE5058]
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
				// not recovered: Unmanaged memory load: [3CE5050]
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

	[Token(Token = "0x60004E5")]
	[Address(RVA = "0x1C4CA90", Offset = "0x1C48A90", Length = "0x178")]
	public void SetRefreshRate(string hz)
	{
		if (string.IsNullOrEmpty(hz))
		{
			// not recovered: Unmanaged memory load: [3CE5068]
			object message = 0;
			Debug.Log(message);
			return;
		}
		string message2;
		object obj4;
		if (int.TryParse(hz, out var result))
		{
			int num = (int)(result & 0x80000000L);
			bool flag = num == 0;
			object obj = !flag;
			if (obj == null)
			{
				EOSHighFrequencyPeer2PeerManager peer2PeerManager = Peer2PeerManager;
				peer2PeerManager.refreshRate = result;
				string text = result.ToString();
				// not recovered: Unmanaged memory load: [3CE5070]
				object obj2 = 0;
				// not recovered: Unmanaged memory load: [3CE5078]
				object obj3 = 0;
				message2 = (string)obj2 + text + (string)obj3;
				goto IL_0123;
			}
			// not recovered: Unmanaged memory load: [3CE5080]
			obj4 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE5060]
			obj4 = 0;
		}
		message2 = (string)obj4 + hz;
		goto IL_0123;
		IL_0123:
		Debug.Log(message2);
	}

	[Token(Token = "0x60004E6")]
	[Address(RVA = "0x1C4CC08", Offset = "0x1C48C08", Length = "0x194")]
	public unsafe void SetPacketSize(string mb)
	{
		if (string.IsNullOrEmpty(mb))
		{
			// not recovered: Unmanaged memory load: [3CE5068]
			object message = 0;
			Debug.Log(message);
			return;
		}
		string message2;
		object obj3;
		if (float.TryParse(mb, out var result))
		{
			if (!(result < 0f))
			{
				EOSHighFrequencyPeer2PeerManager peer2PeerManager = Peer2PeerManager;
				peer2PeerManager.packetSizeMB = result;
				Peer2PeerManager.updatePacketSize();
				float num = (float)Peer2PeerManager + 72f;
				string text = ((float*)num)->ToString();
				// not recovered: Unmanaged memory load: [3CE5088]
				object obj = 0;
				// not recovered: Unmanaged memory load: [3CE5090]
				object obj2 = 0;
				message2 = (string)obj + text + (string)obj2;
				goto IL_012c;
			}
			// not recovered: Unmanaged memory load: [3CE5080]
			obj3 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE5060]
			obj3 = 0;
		}
		message2 = (string)obj3 + mb;
		goto IL_012c;
		IL_012c:
		Debug.Log(message2);
	}

	[Token(Token = "0x60004E7")]
	[Address(RVA = "0x1C4CD9C", Offset = "0x1C48D9C", Length = "0x14")]
	protected override void HideInternal()
	{
		if (Peer2PeerManager != null)
		{
			Peer2PeerManager.OnLoggedOut();
		}
	}

	[Token(Token = "0x60004E8")]
	[Address(RVA = "0x1C4C1DC", Offset = "0x1C481DC", Length = "0xE8")]
	public void ParticlesOnClick()
	{
		if (HasValidCurrentProductId())
		{
			// not recovered: Unmanaged memory load: [3CE5008]
			object message = 0;
			Debug.Log(message);
			Vector3 mousePosition = Input.mousePosition;
			Vector3 vector2 = default;
			Vector3 vector = uiCamera.ScreenToViewportPoint(vector2);
			float y = default;
			string message2 = EOSHighFrequencyPeer2PeerManager.SerializeCoordinatePacket((float)vector2, y);
			Peer2PeerManager.SendMessage(currentChatProductUserId, message2);
		}
	}

	[Token(Token = "0x60004E9")]
	[Address(RVA = "0x1C4C6B8", Offset = "0x1C486B8", Length = "0xF4")]
	private bool HasValidCurrentProductId()
	{
		bool flag = currentChatProductUserId == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			if ((object)currentChatProductUserId == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			if (currentChatProductUserId.IsValid())
			{
				return true;
			}
		}
		// not recovered: Unmanaged memory load: [3CE5040]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE28B0]
		object obj3 = 0;
		string text = currentChatDisplayName.Redact();
		string message = (string)obj2 + text + (string)obj3;
		Debug.LogError(message);
		return false;
	}

	[Token(Token = "0x60004EA")]
	[Address(RVA = "0x1C4C4F4", Offset = "0x1C484F4", Length = "0xB0")]
	private void ForceInitialHFPacket()
	{
		if (HasValidCurrentProductId())
		{
			// not recovered: Unmanaged memory load: [3CE5030]
			object message = 0;
			Peer2PeerManager.SendMessage(currentChatProductUserId, (string)message);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE5028]
			object message2 = 0;
			Debug.LogWarning(message2);
		}
	}

	[Token(Token = "0x60004EB")]
	[Address(RVA = "0x1C4CDB0", Offset = "0x1C48DB0", Length = "0xC")]
	public UIHighFrequencyPeer2PeerMenu()
	{
	}
}
