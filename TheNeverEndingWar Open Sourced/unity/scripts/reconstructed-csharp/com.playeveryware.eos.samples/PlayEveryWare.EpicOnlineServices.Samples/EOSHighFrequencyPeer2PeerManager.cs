using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.Platform;
using PlayEveryWare.EpicOnlineServices.Utility;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200001D")]
public class EOSHighFrequencyPeer2PeerManager : IEOSSubManager
{
	[Token(Token = "0x400006F")]
	[FieldOffset(Offset = "0x10")]
	private P2PInterface P2PHandle;

	[Token(Token = "0x4000070")]
	[FieldOffset(Offset = "0x18")]
	private ulong ConnectionNotificationId;

	[Token(Token = "0x4000071")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<ProductUserId, ChatWithFriendData> ChatDataCache;

	[Token(Token = "0x4000072")]
	[FieldOffset(Offset = "0x28")]
	private bool ChatDataCacheDirty;

	[Token(Token = "0x4000073")]
	[FieldOffset(Offset = "0x30")]
	public UIPeer2PeerParticleController ParticleController;

	[Token(Token = "0x4000074")]
	[FieldOffset(Offset = "0x38")]
	public Transform parent;

	[Token(Token = "0x4000075")]
	[FieldOffset(Offset = "0x40")]
	public UIHighFrequencyPeer2PeerMenu owner;

	[Token(Token = "0x4000076")]
	[FieldOffset(Offset = "0x48")]
	public float packetSizeMB = 0.5f;

	[Token(Token = "0x4000077")]
	[FieldOffset(Offset = "0x4C")]
	public int refreshRate;

	[Token(Token = "0x4000078")]
	[FieldOffset(Offset = "0x50")]
	private float timer;

	[Token(Token = "0x4000079")]
	[FieldOffset(Offset = "0x54")]
	public bool sendActive;

	[Token(Token = "0x400007A")]
	[FieldOffset(Offset = "0x58")]
	private List<float> dataDump;

	[Token(Token = "0x400007B")]
	private const string CoordinateMessagePrefix = "m";

	[Token(Token = "0x60000B8")]
	[Address(RVA = "0x1BFBC3C", Offset = "0x1BF7C3C", Length = "0x130")]
	public EOSHighFrequencyPeer2PeerManager()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v82 @ X0_v11+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE27E8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v66 @ X8_v10+38]
		P2PInterface p2PInterface = ((PlatformInterface)0).GetP2PInterface();
		object obj5 = this + 16;
		obj5 = p2PInterface;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, ChatWithFriendData> dictionary = new Dictionary<System.__Canon, ChatWithFriendData>();
		object obj6 = this + 32;
		obj6 = dictionary;
		// not recovered: Method not found @1833880
		ChatDataCacheDirty = true;
		updatePacketSize();
	}

	[Token(Token = "0x60000B9")]
	[Address(RVA = "0x1BFBD6C", Offset = "0x1BF7D6C", Length = "0x13C")]
	public void updatePacketSize()
	{
		// not recovered: Unmanaged memory load: [3CD5AC8]
		object obj = 0;
		List<float> list = new List<float>();
		object obj2 = this + 88;
		obj2 = list;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v56 @ X20_v4-10]
		object obj3 = (nint)0 * (nint)1132462080;
		if ((nint)obj3 <= 0)
		{
			return;
		}
		float item = 0f;
		while (true)
		{
			List<float> list2 = (List<float>)obj2;
			if (obj2 != null)
			{
				// not recovered: Unmanaged memory load: [v120 @ X0_v8 (System.Collections.Generic.List`1<System.Single>)+10]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v120 @ X0_v8 (System.Collections.Generic.List`1<System.Single>)+1C]
				object obj5 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v120 @ X0_v8 (System.Collections.Generic.List`1<System.Single>)+10]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v120 @ X0_v8 (System.Collections.Generic.List`1<System.Single>)+18]
					nint num = 0;
					// not recovered: Unmanaged memory load: [v197 @ X8_v8+18]
					bool flag = num < 0;
					object obj6 = !flag;
					if (obj6 == null)
					{
						// not recovered: Unmanaged memory load: [v120 @ X0_v8 (System.Collections.Generic.List`1<System.Single>)+18]
						object obj7 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v120 @ X0_v8 (System.Collections.Generic.List`1<System.Single>)+18]
						nint num2 = 0;
						// not recovered: Unmanaged memory load: [v197 @ X8_v8+18]
						bool flag2 = num2 < 0;
						object obj8 = !flag2;
						if (obj8 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v120 @ X0_v8 (System.Collections.Generic.List`1<System.Single>)+10]
						nint num3 = 0;
						// not recovered: Unmanaged memory load: [v120 @ X0_v8 (System.Collections.Generic.List`1<System.Single>)+18]
						object obj9 = num3 + 0;
					}
					else
					{
						((List<float>)obj2).AddWithResize(item);
					}
					float num4 = packetSizeMB * 1.1324621E+09f;
					bool flag3 = num4 > 1f;
					item = 1f;
					if (!flag3)
					{
						return;
					}
					continue;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			break;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x1BFBEA8", Offset = "0x1BF7EA8", Length = "0x5C")]
	public void P2PUpdate()
	{
		float deltaTime = Time.deltaTime;
		int num = refreshRate;
		float num2 = timer + deltaTime;
		object obj = refreshRate + 1;
		bool flag = (nint)obj < 3;
		object obj2 = !flag;
		object obj3 = ~obj2;
		object obj4 = ~obj3;
		if (obj4 != null)
		{
			num = 0;
		}
		timer = num2;
		if (num2 > (float)num)
		{
			timer = 0f;
			SendMessageHF();
		}
	}

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x1BFBF04", Offset = "0x1BF7F04", Length = "0x48")]
	private void SendMessageHF()
	{
		UIHighFrequencyPeer2PeerMenu uIHighFrequencyPeer2PeerMenu = owner;
		List<float> list = dataDump;
		nint num = (nint)list;
		// not recovered: Indirect call: [v31 @ X9_v1 (Il2CppClass<System.Collections.Generic.List`1<System.Single>>)+160] (should have been resolved before IL gen)
		string message = default;
		SendMessage(uIHighFrequencyPeer2PeerMenu.currentChatProductUserId, message);
	}

	[Token(Token = "0x60000BC")]
	[Address(RVA = "0x1BFC424", Offset = "0x1BF8424", Length = "0x28")]
	public unsafe bool GetChatDataCache(out Dictionary<ProductUserId, ChatWithFriendData> ChatDataCache)
	{
		ref Dictionary<ProductUserId, ChatWithFriendData> reference = ref *(Dictionary<ProductUserId, ChatWithFriendData>*)this.ChatDataCache;
		// not recovered: Method not found @1833880
		return ChatDataCacheDirty;
	}

	[Token(Token = "0x60000BD")]
	[Address(RVA = "0x1BFC44C", Offset = "0x1BF844C", Length = "0xA0")]
	private void RefreshNATType()
	{
		// not recovered: Unmanaged memory load: [3CD9D60]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE2830]
		object obj2 = 0;
		OnQueryNATTypeCompleteCallback completionDelegate = new OnQueryNATTypeCompleteCallback(this, (IntPtr)obj2);
		QueryNATTypeOptions options = default;
		P2PHandle.QueryNATType(ref options, null, completionDelegate);
	}

	[Token(Token = "0x60000BE")]
	[Address(RVA = "0x1BFC4EC", Offset = "0x1BF84EC", Length = "0x14C")]
	public unsafe NATType GetNATType()
	{
		IndexOutOfRangeException ex = default;
		if ((object)P2PHandle != null)
		{
			GetNATTypeOptions options = default;
			Result nATType = P2PHandle.GetNATType(ref options, out var outNATType);
			if (nATType != Result.Success)
			{
				if (nATType != Result.NotFound)
				{
					// not recovered: Unmanaged memory load: [3CD4F58]
					object obj = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj2 = 0;
					// not recovered: Method not found @1833988
					object[] array = default;
					bool flag = array == null;
					object obj3 = 0;
					object obj4 = (object)(&outNATType);
					object obj5 = default;
					nint num = (nint)(&obj5);
					if (flag)
					{
						goto IL_01e4;
					}
					object obj6 = default;
					bool flag2 = obj6 == null;
					nint num2 = (nint)(&obj5);
					if (!flag2)
					{
						nint num3 = (nint)array;
						// not recovered: Unmanaged memory load: [v141 @ X8_v19 (Il2CppClass<System.Object[]>)+40]
						num2 = 0;
						// not recovered: Method not found @1833984
						bool flag3 = ex == null;
						obj3 = 0;
						obj4 = (object)(&outNATType);
						// not recovered: Unmanaged memory load: [v141 @ X8_v19 (Il2CppClass<System.Object[]>)+40]
						num = 0;
						if (flag3)
						{
							goto IL_0200;
						}
					}
					bool flag4 = array.Length == 0;
					obj3 = 0;
					obj4 = (object)(&outNATType);
					num = num2;
					if (flag4)
					{
						goto IL_01f2;
					}
					object obj7 = array + 32;
					obj7 = obj6;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2838]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
				}
				return NATType.Unknown;
			}
			return outNATType;
		}
		goto IL_01e4;
		IL_0200:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex2 = new ArgumentNullException();
		return (NATType)ex2;
		IL_01f2:
		ex = new IndexOutOfRangeException();
		goto IL_0200;
		IL_01e4:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_01f2;
	}

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0x1BFC638", Offset = "0x1BF8638", Length = "0x18")]
	public void OnLoggedIn()
	{
		RefreshNATType();
		SubscribeToConnectionRequest();
	}

	[Token(Token = "0x60000C0")]
	[Address(RVA = "0x1BFC888", Offset = "0x1BF8888", Length = "0x4")]
	public void OnLoggedOut()
	{
		UnsubscribeFromConnectionRequests();
	}

	[Token(Token = "0x60000C1")]
	[Address(RVA = "0x1BFC8BC", Offset = "0x1BF88BC", Length = "0x164")]
	private unsafe void OnRefreshNATTypeFinished(ref OnQueryNATTypeCompleteInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			object obj4;
			object obj5 = default;
			IndexOutOfRangeException ex = default;
			object obj6;
			if (array != null)
			{
				object obj3 = default;
				bool flag = obj3 == null;
				obj4 = (object)(&obj5);
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v119 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
					obj4 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v119 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					if (flag2)
					{
						goto IL_01a3;
					}
				}
				if (array.Length != 0)
				{
					object obj7 = array + 32;
					obj7 = obj3;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2858]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj4 = (object)(&obj5);
			}
			ex = new IndexOutOfRangeException();
			obj6 = obj4;
			goto IL_01a3;
		}
		// not recovered: Unmanaged memory load: [3CE2850]
		object message = 0;
		Debug.Log(message);
		return;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60000C2")]
	[Address(RVA = "0x1BFBF4C", Offset = "0x1BF7F4C", Length = "0x4D8")]
	public unsafe void SendMessage(ProductUserId friendId, string message)
	{
		bool flag = friendId == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			goto IL_00ab;
		}
		bool flag3 = (object)friendId == null;
		SendPacketOptions sendPacketOptions = (SendPacketOptions)0;
		string text = null;
		Handle handle = null;
		object message2;
		if (!flag3)
		{
			if (!friendId.IsValid())
			{
				goto IL_00ab;
			}
			if (string.IsNullOrEmpty(message))
			{
				// not recovered: Unmanaged memory load: [3CE2818]
				object obj2 = 0;
				message2 = obj2;
				goto IL_0680;
			}
			ChatEntry chatEntry = default;
			object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref chatEntry, 8));
			// not recovered: Method not found @1833880
			bool flag4 = ChatDataCache == null;
			sendPacketOptions = (SendPacketOptions)0;
			text = null;
			handle = (Handle)(object)message;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [3CE27F8]
				object obj4 = 0;
				nint num = (nint)obj4;
				if (((Dictionary<System.__Canon, ChatWithFriendData>)(object)ChatDataCache).TryGetValue((System.__Canon)(object)friendId, out ChatWithFriendData value))
				{
					bool flag5 = value == (ChatWithFriendData)(object)0;
					sendPacketOptions = (SendPacketOptions)0;
					text = (string)(&value);
					handle = friendId;
					if (!flag5)
					{
						// not recovered: Unmanaged memory load: [3CE2800]
						object obj5 = 0;
						num = (nint)obj5;
						((Queue<ChatEntry>)value).Enqueue(chatEntry);
						goto IL_0290;
					}
				}
				else
				{
					ChatWithFriendData chatWithFriendData = new ChatWithFriendData(friendId);
					bool flag6 = chatWithFriendData == (ChatWithFriendData)(object)0;
					sendPacketOptions = (SendPacketOptions)0;
					text = null;
					handle = friendId;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [3CE2800]
						object obj6 = 0;
						num = (nint)obj6;
						((Queue<ChatEntry>)chatWithFriendData).Enqueue(chatEntry);
						bool flag7 = ChatDataCache == null;
						sendPacketOptions = (SendPacketOptions)0;
						text = message;
						handle = (Handle)chatEntry;
						if (!flag7)
						{
							// not recovered: Unmanaged memory load: [3CE27F0]
							object obj7 = 0;
							((Dictionary<System.__Canon, ChatWithFriendData>)(object)ChatDataCache).Add((System.__Canon)(object)friendId, chatWithFriendData);
							num = unchecked((nint)null);
							goto IL_0290;
						}
					}
				}
			}
		}
		goto IL_0618;
		IL_0634:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0626:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0634;
		IL_00ab:
		// not recovered: Unmanaged memory load: [3CE2810]
		object obj8 = 0;
		message2 = obj8;
		goto IL_0680;
		IL_0680:
		Debug.LogError(message2);
		return;
		IL_0618:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0626;
		IL_0290:
		ChatDataCacheDirty = true;
		object obj10 = default;
		object obj9 = (object)(&obj10);
		// not recovered: Unmanaged memory load: [3CE2820]
		SocketId socketId = default;
		object obj11 = (socketId.SocketName = (string)0);
		_ = 0;
		_ = 0;
		_ = 0;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag8 = instance == null;
		SendPacketOptions sendPacketOptions2 = (SendPacketOptions)0;
		SendPacketOptions sendPacketOptions3 = (SendPacketOptions)0;
		sendPacketOptions = (SendPacketOptions)socketId;
		text = null;
		handle = (Handle)obj11;
		if (!flag8)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj12 = 0;
			object obj13 = obj12;
			// not recovered: Unmanaged memory load: [v521 @ X0_v35+98]
			object obj14 = 0;
			// not recovered: Method not found @1833880
			object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj10, 8));
			// not recovered: Method not found @1833880
			object obj16 = default;
			SocketId? socketId2 = (SocketId)(&obj16);
			object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj10, 32));
			// not recovered: Method not found @1833880
			Encoding uTF = Encoding.UTF8;
			bool flag9 = uTF == null;
			sendPacketOptions2 = (SendPacketOptions)0;
			sendPacketOptions3 = (SendPacketOptions)0;
			sendPacketOptions = (SendPacketOptions)0;
			text = null;
			handle = null;
			if (!flag9)
			{
				nint num2 = (nint)uTF;
				// not recovered: Indirect call: [v235 @ X8_v27 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
				// not recovered: Method not found @2724808
				object obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj10, 64));
				// not recovered: Method not found @1833880
				// not recovered: Method not found @3AE3D60
				bool flag10 = (object)P2PHandle == null;
				sendPacketOptions2 = (SendPacketOptions)0;
				sendPacketOptions3 = (SendPacketOptions)0;
				sendPacketOptions = (SendPacketOptions)0;
				text = (string)96;
				handle = (Handle)(&obj10);
				if (!flag10)
				{
					SendPacketOptions options = default;
					if (P2PHandle.SendPacket(ref options) == Result.Success)
					{
						// not recovered: Unmanaged memory load: [3CE2828]
						object message3 = 0;
						Debug.Log(message3);
						return;
					}
					// not recovered: Unmanaged memory load: [3CD4F58]
					object obj19 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj20 = 0;
					// not recovered: Method not found @1833988
					object[] array = default;
					bool flag11 = array == null;
					sendPacketOptions2 = (SendPacketOptions)0;
					sendPacketOptions3 = (SendPacketOptions)0;
					sendPacketOptions = (SendPacketOptions)0;
					text = null;
					SendPacketOptions sendPacketOptions4 = default;
					handle = (Handle)(&sendPacketOptions4);
					if (!flag11)
					{
						object obj21 = default;
						bool flag12 = obj21 == null;
						Handle handle2 = (Handle)(&sendPacketOptions4);
						if (!flag12)
						{
							nint num3 = (nint)array;
							// not recovered: Unmanaged memory load: [v363 @ X8_v41 (Il2CppClass<System.Object[]>)+40]
							handle2 = (Handle)0;
							// not recovered: Method not found @1833984
							bool flag13 = ex == null;
							sendPacketOptions2 = (SendPacketOptions)0;
							sendPacketOptions3 = (SendPacketOptions)0;
							sendPacketOptions = (SendPacketOptions)0;
							text = null;
							// not recovered: Unmanaged memory load: [v363 @ X8_v41 (Il2CppClass<System.Object[]>)+40]
							handle = (Handle)0;
							if (flag13)
							{
								goto IL_0634;
							}
						}
						bool flag14 = array.Length == 0;
						sendPacketOptions2 = (SendPacketOptions)0;
						sendPacketOptions3 = (SendPacketOptions)0;
						sendPacketOptions = (SendPacketOptions)0;
						text = null;
						handle = handle2;
						if (!flag14)
						{
							object obj22 = array + 32;
							obj22 = obj21;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CE2808]
							object format = 0;
							Debug.LogErrorFormat((string)format, array);
							return;
						}
						goto IL_0626;
					}
				}
			}
		}
		goto IL_0618;
	}

	[Token(Token = "0x60000C3")]
	[Address(RVA = "0x1BFCA20", Offset = "0x1BF8A20", Length = "0x6F4")]
	public unsafe ProductUserId HandleReceivedMessages()
	{
		bool flag = P2PHandle == null;
		bool flag2 = !flag;
		object obj = !flag2;
		ProductUserId result = null;
		ProductUserId outPeerId = default;
		object message2;
		IndexOutOfRangeException ex = default;
		if (obj == null)
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag3 = instance == null;
			ReceivePacketOptions receivePacketOptions = (ReceivePacketOptions)0;
			object obj2 = 0;
			Handle handle = null;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v522 @ X0_v19+98]
				object obj5 = 0;
				ReceivePacketOptions receivePacketOptions2 = default;
				object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref receivePacketOptions2, 8));
				// not recovered: Method not found @1833880
				receivePacketOptions2.RequestedChannel = (byte?)(object)0;
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				bool flag4 = instance2 == null;
				receivePacketOptions = receivePacketOptions2;
				obj2 = 0;
				handle = null;
				if (!flag4)
				{
					object obj7 = obj3;
					// not recovered: Unmanaged memory load: [v580 @ X0_v27+98]
					object obj8 = 0;
					GetNextReceivedPacketSizeOptions getNextReceivedPacketSizeOptions = default;
					object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref getNextReceivedPacketSizeOptions, 8));
					// not recovered: Method not found @1833880
					getNextReceivedPacketSizeOptions.RequestedChannel = (byte?)(object)0;
					bool flag5 = (object)P2PHandle == null;
					receivePacketOptions = (ReceivePacketOptions)getNextReceivedPacketSizeOptions;
					obj2 = 0;
					handle = null;
					if (!flag5)
					{
						GetNextReceivedPacketSizeOptions options = default;
						Result nextReceivedPacketSize = P2PHandle.GetNextReceivedPacketSize(ref options, out var _);
						// not recovered: Unmanaged memory load: [3CD48C8]
						object obj10 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						// not recovered: Method not found @2724808
						bool flag6 = (object)P2PHandle == null;
						object obj11 = 0;
						receivePacketOptions = (ReceivePacketOptions)0;
						obj2 = 0;
						Handle handle2 = default;
						handle = handle2;
						if (!flag6)
						{
							ReceivePacketOptions options2 = default;
							SocketId outSocketId = default;
							ArraySegment<byte> arraySegment = default;
							Result result2 = P2PHandle.ReceivePacket(ref options2, ref outPeerId, ref outSocketId, out var outChannel, arraySegment, out *(uint*)null);
							bool flag7 = result2 == Result.Success;
							object obj12 = !flag7;
							result = null;
							if (obj12 != null)
							{
								goto IL_0c8c;
							}
							// not recovered: Unmanaged memory load: [3CD4F58]
							object obj13 = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							// not recovered: Unmanaged memory load: [3CE2860]
							object obj14 = 0;
							obj2 = obj14;
							// not recovered: Method not found @1F2BB34
							object[] array = default;
							bool flag8 = array == null;
							object obj16 = default;
							object obj15 = (object)(&obj16);
							object obj17 = (object)(&outChannel);
							ref uint reference = ref *(uint*)null;
							ArraySegment<byte> arraySegment2 = arraySegment;
							obj11 = (object)(&outSocketId);
							receivePacketOptions = (ReceivePacketOptions)0;
							handle = (Handle)3;
							if (!flag8)
							{
								object obj18 = default;
								bool flag9 = obj18 == null;
								Handle handle3 = (Handle)3;
								if (!flag9)
								{
									nint num = (nint)array;
									// not recovered: Unmanaged memory load: [v541 @ X8_v71 (Il2CppClass<System.Object[]>)+40]
									handle3 = (Handle)0;
									// not recovered: Method not found @1833984
									bool flag10 = ex == null;
									obj15 = (object)(&obj16);
									obj17 = (object)(&outChannel);
									reference = ref *(uint*)null;
									arraySegment2 = arraySegment;
									obj11 = (object)(&outSocketId);
									receivePacketOptions = (ReceivePacketOptions)0;
									// not recovered: Unmanaged memory load: [v541 @ X8_v71 (Il2CppClass<System.Object[]>)+40]
									handle = (Handle)0;
									if (flag10)
									{
										goto IL_0c32;
									}
								}
								bool flag11 = array.Length == 0;
								obj15 = (object)(&obj16);
								obj17 = (object)(&outChannel);
								reference = ref *(uint*)null;
								arraySegment2 = arraySegment;
								obj11 = (object)(&outSocketId);
								receivePacketOptions = (ReceivePacketOptions)0;
								handle = handle3;
								if (!flag11)
								{
									object obj19 = array + 32;
									obj19 = obj18;
									// not recovered: Method not found @1833880
									string socketName = outSocketId.SocketName;
									string text = socketName.Redact();
									bool flag12 = text == null;
									Handle handle4 = (Handle)3;
									if (!flag12)
									{
										nint num2 = (nint)array;
										// not recovered: Unmanaged memory load: [v542 @ X8_v70 (Il2CppClass<System.Object[]>)+40]
										handle4 = (Handle)0;
										// not recovered: Method not found @1833984
										bool flag13 = ex == null;
										obj15 = (object)(&obj16);
										obj17 = (object)(&outChannel);
										reference = ref *(uint*)null;
										arraySegment2 = arraySegment;
										obj11 = (object)(&outSocketId);
										receivePacketOptions = (ReceivePacketOptions)0;
										obj2 = 0;
										// not recovered: Unmanaged memory load: [v542 @ X8_v70 (Il2CppClass<System.Object[]>)+40]
										handle = (Handle)0;
										if (flag13)
										{
											goto IL_0c32;
										}
									}
									object obj20 = array.Length & 0xFFFFFFFEL;
									bool flag14 = obj20 == null;
									obj15 = (object)(&obj16);
									obj17 = (object)(&outChannel);
									reference = ref *(uint*)null;
									arraySegment2 = arraySegment;
									obj11 = (object)(&outSocketId);
									receivePacketOptions = (ReceivePacketOptions)0;
									obj2 = 0;
									handle = handle4;
									if (!flag14)
									{
										object obj21 = array + 40;
										obj21 = text;
										// not recovered: Method not found @1833880
										Encoding uTF = Encoding.UTF8;
										bool flag15 = uTF == null;
										obj15 = (object)(&obj16);
										obj17 = (object)(&outChannel);
										reference = ref *(uint*)null;
										arraySegment2 = arraySegment;
										obj11 = (object)(&outSocketId);
										receivePacketOptions = (ReceivePacketOptions)0;
										obj2 = 0;
										handle = (Handle)(object)text;
										if (!flag15)
										{
											nint num3 = (nint)uTF;
											// not recovered: Indirect call: [v652 @ X8_v37 (Il2CppClass<System.Text.Encoding>)+350] (should have been resolved before IL gen)
											string value = default;
											string text2 = value.Redact();
											bool flag16 = text2 == null;
											Handle handle5 = (Handle)3;
											if (!flag16)
											{
												nint num4 = (nint)array;
												// not recovered: Unmanaged memory load: [v543 @ X8_v69 (Il2CppClass<System.Object[]>)+40]
												handle5 = (Handle)0;
												// not recovered: Method not found @1833984
												bool flag17 = ex == null;
												obj15 = (object)(&obj16);
												obj17 = (object)(&outChannel);
												reference = ref *(uint*)null;
												arraySegment2 = arraySegment;
												obj11 = (object)(&outSocketId);
												receivePacketOptions = (ReceivePacketOptions)0;
												obj2 = 0;
												// not recovered: Unmanaged memory load: [v543 @ X8_v69 (Il2CppClass<System.Object[]>)+40]
												handle = (Handle)0;
												if (flag17)
												{
													goto IL_0c32;
												}
											}
											bool flag18 = array.Length < 2;
											object obj22 = !flag18;
											object obj23 = array.Length - 2;
											bool flag19 = obj23 == null;
											object obj24 = ~obj22;
											object obj25 = obj24 | flag19;
											obj15 = (object)(&obj16);
											obj17 = (object)(&outChannel);
											reference = ref *(uint*)null;
											arraySegment2 = arraySegment;
											obj11 = (object)(&outSocketId);
											receivePacketOptions = (ReceivePacketOptions)0;
											obj2 = 0;
											handle = handle5;
											if (obj25 != null)
											{
												goto IL_0c24;
											}
											object obj26 = array + 48;
											obj26 = text2;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CE2898]
											object format = 0;
											Debug.LogFormat((string)format, array);
											bool flag20 = (object)outPeerId == null;
											obj15 = (object)(&obj16);
											obj17 = (object)(&outChannel);
											reference = ref *(uint*)null;
											arraySegment2 = arraySegment;
											obj11 = (object)(&outSocketId);
											receivePacketOptions = (ReceivePacketOptions)0;
											obj2 = 0;
											handle = (Handle)(object)array;
											if (!flag20)
											{
												if (!outPeerId.IsValid())
												{
													// not recovered: Method not found @1F2BB34
													// not recovered: Unmanaged memory load: [3CE2890]
													object obj27 = 0;
													// not recovered: Unmanaged memory load: [3CE28B0]
													object obj28 = 0;
													string text3 = default;
													string message = (string)obj27 + text3 + (string)obj28;
													Debug.LogError(message);
													goto IL_0813;
												}
												Encoding uTF2 = Encoding.UTF8;
												bool flag21 = uTF2 == null;
												obj15 = (object)(&obj16);
												obj17 = (object)(&outChannel);
												reference = ref *(uint*)null;
												arraySegment2 = arraySegment;
												obj11 = (object)(&outSocketId);
												receivePacketOptions = (ReceivePacketOptions)0;
												obj2 = 0;
												handle = null;
												if (!flag21)
												{
													nint num5 = (nint)uTF2;
													// not recovered: Indirect call: [v441 @ X8_v49 (Il2CppClass<System.Text.Encoding>)+350] (should have been resolved before IL gen)
													string text4 = default;
													if (string.IsNullOrEmpty(text4))
													{
														// not recovered: Unmanaged memory load: [3CE2878]
														message2 = 0;
														goto IL_0cbb;
													}
													if (TryDeserializeCoordinatePacket(text4, out var x, out var y))
													{
														// not recovered: Unknown call target operand: "SzArrayNew"
														object[] array2 = default;
														bool flag22 = array2 == null;
														obj15 = (object)(&obj16);
														obj17 = (object)(&outChannel);
														reference = ref *(uint*)null;
														arraySegment2 = arraySegment;
														obj11 = (object)(&outSocketId);
														receivePacketOptions = (ReceivePacketOptions)0;
														obj2 = (object)(&y);
														handle = (Handle)4;
														if (!flag22)
														{
															// not recovered: Unmanaged memory load: [3CE2870]
															object obj29 = 0;
															// not recovered: Method not found @15D4A90
															// not recovered: Method not found @15D4AC4
															// not recovered: Unmanaged memory load: [3CE28A8]
															object obj30 = 0;
															// not recovered: Method not found @15D4A90
															// not recovered: Method not found @15D4AC4
															// not recovered: Unmanaged memory load: [3CE28B8]
															object obj31 = 0;
															// not recovered: Method not found @1833988
															// not recovered: Method not found @15D4A90
															// not recovered: Method not found @15D4AC4
															// not recovered: Method not found @1833988
															// not recovered: Method not found @15D4A90
															// not recovered: Method not found @15D4AC4
															// not recovered: Unmanaged memory load: [3CE2868]
															object format2 = 0;
															string message3 = string.Format((string)format2, array2);
															Debug.Log(message3);
															if (!(owner != null))
															{
																goto IL_0beb;
															}
															UIHighFrequencyPeer2PeerMenu uIHighFrequencyPeer2PeerMenu = owner;
															bool flag23 = (object)owner == null;
															obj15 = (object)(&obj16);
															obj17 = (object)(&outChannel);
															reference = ref *(uint*)null;
															arraySegment2 = arraySegment;
															obj11 = (object)(&outSocketId);
															receivePacketOptions = (ReceivePacketOptions)y;
															obj2 = 0;
															handle = null;
															if (!flag23)
															{
																if (!(uIHighFrequencyPeer2PeerMenu.ParticleManager != null))
																{
																	goto IL_0beb;
																}
																UIHighFrequencyPeer2PeerMenu uIHighFrequencyPeer2PeerMenu2 = owner;
																bool flag24 = (object)owner == null;
																obj15 = (object)(&obj16);
																obj17 = (object)(&outChannel);
																reference = ref *(uint*)null;
																arraySegment2 = arraySegment;
																obj11 = (object)(&outSocketId);
																receivePacketOptions = (ReceivePacketOptions)y;
																obj2 = 0;
																handle = null;
																if (!flag24)
																{
																	bool flag25 = (object)uIHighFrequencyPeer2PeerMenu2.ParticleManager == null;
																	obj15 = (object)(&obj16);
																	obj17 = (object)(&outChannel);
																	reference = ref *(uint*)null;
																	arraySegment2 = arraySegment;
																	obj11 = (object)(&outSocketId);
																	receivePacketOptions = (ReceivePacketOptions)y;
																	obj2 = 0;
																	handle = null;
																	if (!flag25)
																	{
																		uIHighFrequencyPeer2PeerMenu2.ParticleManager.SpawnParticles(x, y);
																		goto IL_0c09;
																	}
																}
															}
														}
													}
													else
													{
														bool flag26 = text4 == null;
														obj15 = (object)(&obj16);
														obj17 = (object)(&outChannel);
														reference = ref *(uint*)null;
														arraySegment2 = arraySegment;
														obj11 = (object)(&outSocketId);
														receivePacketOptions = (ReceivePacketOptions)0;
														obj2 = (object)(&y);
														handle = (Handle)(&x);
														if (!flag26)
														{
															// not recovered: Unmanaged memory load: [3CE28A0]
															object value2 = 0;
															bool flag27 = text4.StartsWith((string)value2, StringComparison.Ordinal);
															bool flag28 = !flag27;
															result = null;
															if (flag28)
															{
																goto IL_0c8c;
															}
															// not recovered: Unmanaged memory load: [3CE2880]
															message2 = 0;
															goto IL_0cbb;
														}
													}
												}
											}
										}
										goto IL_0c16;
									}
								}
								goto IL_0c24;
							}
						}
					}
				}
			}
			goto IL_0c16;
		}
		goto IL_0c8c;
		IL_0c16:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0c24;
		IL_0beb:
		// not recovered: Unmanaged memory load: [3CE2888]
		object message4 = 0;
		Debug.LogWarning(message4);
		goto IL_0c09;
		IL_0c24:
		ex = new IndexOutOfRangeException();
		goto IL_0c32;
		IL_0c32:
		// not recovered: Method not found @1833D8C
		return (ProductUserId)(object)new ArgumentNullException();
		IL_0cbb:
		Debug.LogWarning(message2);
		goto IL_0813;
		IL_0c09:
		result = outPeerId;
		goto IL_0c8c;
		IL_0813:
		result = null;
		goto IL_0c8c;
		IL_0c8c:
		return result;
	}

	[Token(Token = "0x60000C4")]
	[Address(RVA = "0x1BFC650", Offset = "0x1BF8650", Length = "0x238")]
	private unsafe void SubscribeToConnectionRequest()
	{
		bool flag = ConnectionNotificationId == 0;
		object obj = !flag;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CE2820]
			object socketName = 0;
			SocketId socketId = default;
			socketId.SocketName = (string)socketName;
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v249 @ X0_v14+98]
			object obj4 = 0;
			// not recovered: Method not found @1833880
			object obj5 = default;
			SocketId? socketId2 = (SocketId)(&obj5);
			object obj7 = default;
			object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 24));
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8928]
			object obj8 = 0;
			object obj9 = default;
			OnIncomingConnectionRequestCallback connectionRequestHandler = new OnIncomingConnectionRequestCallback(this, (IntPtr)obj9);
			// not recovered: Unmanaged memory load: [3CE2840]
			obj9 = 0;
			AddNotifyPeerConnectionRequestOptions options = default;
			bool flag2 = (ConnectionNotificationId = P2PHandle.AddNotifyPeerConnectionRequest(ref options, null, connectionRequestHandler)) == 0;
			object obj10 = !flag2;
			if (obj10 == null)
			{
				// not recovered: Unmanaged memory load: [3CE2848]
				object message = 0;
				Debug.Log(message);
			}
		}
	}

	[Token(Token = "0x60000C5")]
	[Address(RVA = "0x1BFC88C", Offset = "0x1BF888C", Length = "0x30")]
	private void UnsubscribeFromConnectionRequests()
	{
		if (ConnectionNotificationId != 0)
		{
			P2PHandle.RemoveNotifyPeerConnectionRequest(ConnectionNotificationId);
			ConnectionNotificationId = 0uL;
		}
	}

	[Token(Token = "0x60000C6")]
	[Address(RVA = "0x1BFD258", Offset = "0x1BF9258", Length = "0x3E8")]
	private unsafe void OnIncomingConnectionRequest(ref OnIncomingConnectionRequestInfo data)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [data @ X1 (Epic.OnlineServices.P2P.OnIncomingConnectionRequestInfo&)+19]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [data @ X1 (Epic.OnlineServices.P2P.OnIncomingConnectionRequestInfo&)+29]
		SocketId socketId = (SocketId)0;
		// not recovered: Unmanaged memory load: [3CE2820]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [data @ X1 (Epic.OnlineServices.P2P.OnIncomingConnectionRequestInfo&)+38]
		_ = 0;
		string text;
		SocketId socketId2 = default;
		bool? flag2 = default;
		string text2;
		if ((SocketId)data.SocketId__BackingField != (SocketId)(object)0)
		{
			// not recovered: Unmanaged memory load: [v26 @ X24_v1+7]
			socketId = (SocketId)0;
			// not recovered: Unmanaged memory load: [v26 @ X24_v1+17]
			obj3 = 0;
			text = socketId2.SocketName;
			bool flag = text == null;
			text2 = null;
			if (flag)
			{
				goto IL_046a;
			}
			bool value = text.Equals((string)obj4);
			flag2 = value;
			SocketId? socketId3 = (SocketId?)(object)0;
			nint num = unchecked((nint)null);
		}
		else
		{
			SocketId? socketId3 = (SocketId?)flag2;
		}
		bool? flag3 = default;
		ArgumentNullException ex;
		if (flag3.Value)
		{
			bool flag4 = (SocketId)data.SocketId__BackingField == (SocketId)(object)0;
			object obj5 = !flag4;
			if (obj5 == null)
			{
			}
			text2 = (string)obj4;
			socketId2.SocketName = (string)obj4;
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag5 = instance == null;
			nint num = unchecked((nint)null);
			obj3 = 0;
			socketId = (SocketId)0;
			text = (string)(object)instance;
			if (!flag5)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v570 @ X0_v18+98]
				object obj8 = 0;
				// not recovered: Method not found @1833880
				object obj10 = default;
				object obj9 = (nint)(&obj10) | (nint)8;
				// not recovered: Method not found @1833880
				object obj11 = default;
				SocketId? socketId3 = (SocketId)(&obj11);
				object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj10, 32));
				// not recovered: Method not found @1833880
				bool flag6 = (object)P2PHandle == null;
				object obj13 = 0;
				num = unchecked((nint)null);
				text2 = null;
				obj3 = 0;
				// not recovered: Unmanaged memory load: [v572 @ X8_v20+10]
				socketId = (SocketId)0;
				text = (string)(object)P2PHandle;
				if (!flag6)
				{
					AcceptConnectionOptions options = default;
					Result result = P2PHandle.AcceptConnection(ref options);
					bool flag7 = result == Result.Success;
					obj13 = 0;
					num = unchecked((nint)null);
					text2 = (string)(&options);
					obj3 = 0;
					// not recovered: Unmanaged memory load: [v572 @ X8_v20+10]
					socketId = (SocketId)0;
					ex = (ArgumentNullException)result;
					if (!flag7)
					{
						// not recovered: Unmanaged memory load: [3CD4F58]
						object obj14 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						// not recovered: Unmanaged memory load: [3CD87B0]
						object obj15 = 0;
						// not recovered: Method not found @1833988
						object[] array = default;
						bool flag8 = array == null;
						obj13 = 0;
						num = unchecked((nint)null);
						text2 = (string)(&flag2);
						obj3 = 0;
						// not recovered: Unmanaged memory load: [v572 @ X8_v20+10]
						socketId = (SocketId)0;
						if (flag8)
						{
							goto IL_046a;
						}
						bool flag9 = text == null;
						string text3 = (string)(&flag2);
						ex = (ArgumentNullException)(object)text;
						if (!flag9)
						{
							nint num2 = (nint)array;
							// not recovered: Unmanaged memory load: [v551 @ X8_v34 (Il2CppClass<System.Object[]>)+40]
							text3 = (string)0;
							// not recovered: Method not found @1833984
							IndexOutOfRangeException ex2 = default;
							bool flag10 = ex2 == null;
							ex = (ArgumentNullException)(object)ex2;
							obj13 = 0;
							num = unchecked((nint)null);
							// not recovered: Unmanaged memory load: [v551 @ X8_v34 (Il2CppClass<System.Object[]>)+40]
							text2 = (string)0;
							obj3 = 0;
							// not recovered: Unmanaged memory load: [v572 @ X8_v20+10]
							socketId = (SocketId)0;
							if (flag10)
							{
								goto IL_04f4;
							}
						}
						bool flag11 = array.Length == 0;
						obj13 = 0;
						num = unchecked((nint)null);
						text2 = text3;
						obj3 = 0;
						// not recovered: Unmanaged memory load: [v572 @ X8_v20+10]
						socketId = (SocketId)0;
						if (flag11)
						{
							goto IL_04b7;
						}
						object obj16 = array + 32;
						obj16 = text;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE28C0]
						object obj17 = 0;
						Debug.LogErrorFormat((string)obj17, array);
						obj13 = 0;
						num = unchecked((nint)null);
						text2 = (string)(object)array;
						obj3 = 0;
						// not recovered: Unmanaged memory load: [v572 @ X8_v20+10]
						socketId = (SocketId)0;
						ex = (ArgumentNullException)obj17;
					}
					goto IL_043a;
				}
			}
			goto IL_046a;
		}
		// not recovered: Unmanaged memory load: [3CE28C8]
		object obj18 = 0;
		Debug.LogError(obj18);
		text2 = null;
		ex = (ArgumentNullException)obj18;
		goto IL_043a;
		IL_04b7:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		if (num3 == 0)
		{
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			goto IL_04f4;
		}
		goto IL_0540;
		IL_0540:
		// not recovered: Method not found @3AE3E30
		return;
		IL_04f4:
		// not recovered: Method not found @1833D8C
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		if (num4 == 0)
		{
			ex = new ArgumentNullException();
			text2 = null;
		}
		goto IL_0540;
		IL_043a:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		if (num5 == 0)
		{
			return;
		}
		goto IL_0540;
		IL_046a:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num6 = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		bool flag12 = num6 != 0;
		ex = (ArgumentNullException)(object)text;
		if (!flag12)
		{
			NullReferenceException ex3 = new NullReferenceException();
			ex = (ArgumentNullException)(object)ex3;
			goto IL_04b7;
		}
		goto IL_0540;
	}

	[Token(Token = "0x60000C7")]
	[Address(RVA = "0x1BFD640", Offset = "0x1BF9640", Length = "0xDC")]
	public static string SerializeCoordinatePacket(float x, float y)
	{
		// not recovered: Unmanaged memory load: [3CE28D0]
		object format = 0;
		// not recovered: Unmanaged memory load: [3CE28A0]
		object arg = 0;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		// not recovered: Unmanaged memory load: [3CE28B8]
		object obj = 0;
		// not recovered: Method not found @1833988
		// not recovered: Method not found @1833988
		object arg2 = default;
		object arg3 = default;
		return string.Format(invariantCulture, (string)format, arg, arg2, arg3);
	}

	[Token(Token = "0x60000C8")]
	[Address(RVA = "0x1BFD114", Offset = "0x1BF9114", Length = "0x144")]
	public static bool TryDeserializeCoordinatePacket(string packet, out float x, out float y)
	{
		x.m_value = 0f;
		y.m_value = 0f;
		bool flag = string.IsNullOrEmpty(packet);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			goto IL_01a6;
		}
		if (packet != null)
		{
			// not recovered: Unmanaged memory load: [3CE28A0]
			object value = 0;
			if (!packet.StartsWith((string)value, StringComparison.Ordinal))
			{
				goto IL_01a6;
			}
			string text = packet.Substring(1);
			if (text != null)
			{
				string[] array = text.Split(',');
				if (array != null)
				{
					if (array.Length == 2)
					{
						CultureInfo invariantCulture = CultureInfo.InvariantCulture;
						if (float.TryParse(array[0], NumberStyles.Float, invariantCulture, out x))
						{
							object obj2 = array.Length & 0xFFFFFFFEL;
							if (obj2 != null)
							{
								CultureInfo invariantCulture2 = CultureInfo.InvariantCulture;
								return float.TryParse(array[1], NumberStyles.Float, invariantCulture2, out y);
							}
							goto IL_01ba;
						}
					}
					goto IL_01a6;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01ba;
		IL_01a6:
		return false;
		IL_01ba:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}
}
