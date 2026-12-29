using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.Platform;
using PlayEveryWare.EpicOnlineServices.Utility;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000035")]
public class EOSPeer2PeerManager : IEOSSubManager
{
	[Token(Token = "0x2000036")]
	private enum PeerConnectionAppState
	{
		[Token(Token = "0x40000FE")]
		NotConnected,
		[Token(Token = "0x40000FF")]
		IceConnected,
		[Token(Token = "0x4000100")]
		HandshakePending,
		[Token(Token = "0x4000101")]
		FullyConnected
	}

	[Token(Token = "0x40000F1")]
	[FieldOffset(Offset = "0x10")]
	private P2PInterface P2PHandle;

	[Token(Token = "0x40000F2")]
	[FieldOffset(Offset = "0x18")]
	private ulong ConnectionNotificationId;

	[Token(Token = "0x40000F3")]
	[FieldOffset(Offset = "0x20")]
	private ulong ConnectionEstablishedNotificationId;

	[Token(Token = "0x40000F4")]
	[FieldOffset(Offset = "0x28")]
	private ulong ConnectionInterruptedNotificationId;

	[Token(Token = "0x40000F5")]
	[FieldOffset(Offset = "0x30")]
	private Dictionary<ProductUserId, ChatWithFriendData> ChatDataCache;

	[Token(Token = "0x40000F6")]
	[FieldOffset(Offset = "0x38")]
	private bool ChatDataCacheDirty;

	[Token(Token = "0x40000F7")]
	[FieldOffset(Offset = "0x40")]
	public UIPeer2PeerParticleController ParticleController;

	[Token(Token = "0x40000F8")]
	[FieldOffset(Offset = "0x48")]
	public Transform parent;

	[Token(Token = "0x40000F9")]
	[FieldOffset(Offset = "0x50")]
	private Dictionary<ProductUserId, PeerConnectionAppState> connectionStates;

	[Token(Token = "0x40000FA")]
	[FieldOffset(Offset = "0x58")]
	private string Request;

	[Token(Token = "0x40000FB")]
	[FieldOffset(Offset = "0x60")]
	private string Acknowledgement;

	[Token(Token = "0x40000FC")]
	[FieldOffset(Offset = "0x68")]
	private string Ping;

	[Token(Token = "0x600016E")]
	[Address(RVA = "0x1C0CEFC", Offset = "0x1C08EFC", Length = "0x1F0")]
	public EOSPeer2PeerManager()
	{
		// not recovered: Unmanaged memory load: [3CE3130]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE3140]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE3148]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE3150]
		object obj4 = 0;
		Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum> dictionary = new Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>();
		object obj5 = this + 80;
		obj5 = dictionary;
		// not recovered: Method not found @1833880
		object obj6 = this + 88;
		obj6 = obj2;
		// not recovered: Method not found @1833880
		object obj7 = this + 96;
		obj7 = obj3;
		// not recovered: Method not found @1833880
		object obj8 = this + 104;
		obj8 = obj4;
		// not recovered: Method not found @1833880
		base._002Ector();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj9 = 0;
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v135 @ X0_v25+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [3CE27E8]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v119 @ X8_v8+38]
		P2PInterface p2PInterface = ((PlatformInterface)0).GetP2PInterface();
		object obj13 = this + 16;
		obj13 = p2PInterface;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, ChatWithFriendData> dictionary2 = new Dictionary<System.__Canon, ChatWithFriendData>();
		object obj14 = this + 48;
		obj14 = dictionary2;
		// not recovered: Method not found @1833880
		_ = 1;
	}

	[Token(Token = "0x600016F")]
	[Address(RVA = "0x1C0D0EC", Offset = "0x1C090EC", Length = "0x28")]
	public unsafe bool GetChatDataCache(out Dictionary<ProductUserId, ChatWithFriendData> ChatDataCache)
	{
		ref Dictionary<ProductUserId, ChatWithFriendData> reference = ref *(Dictionary<ProductUserId, ChatWithFriendData>*)this.ChatDataCache;
		// not recovered: Method not found @1833880
		return ChatDataCacheDirty;
	}

	[Token(Token = "0x6000170")]
	[Address(RVA = "0x1C0D114", Offset = "0x1C09114", Length = "0x274")]
	public unsafe void Initialize()
	{
		SubscribeToConnectionRequest();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CE3168]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE3158]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v179 @ X0_v11+98]
		object obj5 = 0;
		// not recovered: Method not found @1833880
		OnPeerConnectionEstablishedCallback connectionEstablishedHandler = new OnPeerConnectionEstablishedCallback(this, (IntPtr)obj4);
		// not recovered: Unmanaged memory load: [3CE3170]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CE3160]
		object obj7 = 0;
		AddNotifyPeerConnectionEstablishedOptions options = default;
		ulong connectionEstablishedNotificationId = P2PHandle.AddNotifyPeerConnectionEstablished(ref options, null, connectionEstablishedHandler);
		ConnectionEstablishedNotificationId = connectionEstablishedNotificationId;
		// not recovered: Method not found @1833880
		object obj9 = default;
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 24));
		// not recovered: Method not found @1833880
		OnPeerConnectionInterruptedCallback connectionInterruptedHandler = new OnPeerConnectionInterruptedCallback(this, (IntPtr)obj7);
		// not recovered: Unmanaged memory load: [3CE3178]
		object message = 0;
		AddNotifyPeerConnectionInterruptedOptions options2 = default;
		ulong connectionInterruptedNotificationId = P2PHandle.AddNotifyPeerConnectionInterrupted(ref options2, null, connectionInterruptedHandler);
		ConnectionInterruptedNotificationId = connectionInterruptedNotificationId;
		Debug.Log(message);
	}

	[Token(Token = "0x6000171")]
	[Address(RVA = "0x1C0D5C0", Offset = "0x1C095C0", Length = "0xA0")]
	private void RefreshNATType()
	{
		// not recovered: Unmanaged memory load: [3CD9D60]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE3188]
		object obj2 = 0;
		OnQueryNATTypeCompleteCallback completionDelegate = new OnQueryNATTypeCompleteCallback(this, (IntPtr)obj2);
		QueryNATTypeOptions options = default;
		P2PHandle.QueryNATType(ref options, null, completionDelegate);
	}

	[Token(Token = "0x6000172")]
	[Address(RVA = "0x1C0D660", Offset = "0x1C09660", Length = "0x14C")]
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

	[Token(Token = "0x6000173")]
	[Address(RVA = "0x1C0D7AC", Offset = "0x1C097AC", Length = "0x18")]
	public void OnLoggedIn()
	{
		RefreshNATType();
		SubscribeToConnectionRequest();
	}

	[Token(Token = "0x6000174")]
	[Address(RVA = "0x1C0D7C4", Offset = "0x1C097C4", Length = "0x50")]
	public void OnLoggedOut()
	{
		UnsubscribeFromConnectionRequests();
		if (ConnectionEstablishedNotificationId != 0)
		{
			P2PHandle.RemoveNotifyPeerConnectionEstablished(ConnectionEstablishedNotificationId);
			ConnectionEstablishedNotificationId = 0uL;
		}
		if (ConnectionInterruptedNotificationId != 0)
		{
			P2PHandle.RemoveNotifyPeerConnectionInterrupted(ConnectionInterruptedNotificationId);
			ConnectionInterruptedNotificationId = 0uL;
		}
	}

	[Token(Token = "0x6000175")]
	[Address(RVA = "0x1C0D844", Offset = "0x1C09844", Length = "0x164")]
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

	[Token(Token = "0x6000176")]
	[Address(RVA = "0x1C0D9A8", Offset = "0x1C099A8", Length = "0x860")]
	public unsafe void SendMessage(ProductUserId friendId, messageData message)
	{
		bool flag = (object)friendId == null;
		SendPacketOptions sendPacketOptions = (SendPacketOptions)0;
		messageData messageData2 = message;
		string text = (string)(object)friendId;
		object message4;
		SocketId socketId = default;
		SendPacketOptions sendPacketOptions3 = default;
		SendPacketOptions sendPacketOptions5;
		SendPacketOptions sendPacketOptions2;
		if (!flag)
		{
			if (!friendId.IsValid())
			{
				// not recovered: Unmanaged memory load: [3CE2810]
				object message2 = 0;
				Debug.LogError(message2);
				return;
			}
			bool flag2 = connectionStates == null;
			sendPacketOptions = (SendPacketOptions)0;
			messageData2 = message;
			text = null;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CE3190]
				object obj = 0;
				nint num = (nint)obj;
				if (!((Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)connectionStates).TryGetValue((System.__Canon)(object)friendId, out Unity.IL2CPP.Metadata.__Il2CppInt32Enum value) || value != (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)3)
				{
					// not recovered: Unmanaged memory load: [3CE2860]
					object obj2 = 0;
					// not recovered: Method not found @1F2BB34
					// not recovered: Unmanaged memory load: [3CE3198]
					object obj3 = 0;
					// not recovered: Method not found @1833988
					// not recovered: Unmanaged memory load: [3CE31A0]
					object format = 0;
					object arg = default;
					object arg2 = default;
					string message3 = string.Format((string)format, arg, arg2);
					Debug.LogWarning(message3);
					return;
				}
				if (message.type != messageType.coordinatesMessage)
				{
					bool flag3 = message.type == messageType.textMessage;
					object obj4 = !flag3;
					if (obj4 != null)
					{
						// not recovered: Unmanaged memory load: [3CE31A8]
						message4 = 0;
						goto IL_0a90;
					}
					if (string.IsNullOrEmpty(message.textData))
					{
						// not recovered: Unmanaged memory load: [3CE2818]
						object message5 = 0;
						Debug.LogError(message5);
						return;
					}
					ChatEntry chatEntry = default;
					object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref chatEntry, 8));
					// not recovered: Method not found @1833880
					bool flag4 = ChatDataCache == null;
					sendPacketOptions = (SendPacketOptions)0;
					messageData2 = (messageData)(&value);
					text = message.textData;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [3CE27F8]
						object obj6 = 0;
						num = (nint)obj6;
						if (((Dictionary<System.__Canon, ChatWithFriendData>)(object)ChatDataCache).TryGetValue((System.__Canon)(object)friendId, out ChatWithFriendData value2))
						{
							bool flag5 = value2 == (ChatWithFriendData)(object)0;
							sendPacketOptions = (SendPacketOptions)0;
							messageData2 = (messageData)(&value2);
							text = (string)(object)friendId;
							if (!flag5)
							{
								// not recovered: Unmanaged memory load: [3CE2800]
								object obj7 = 0;
								num = (nint)obj7;
								((Queue<ChatEntry>)value2).Enqueue(chatEntry);
								goto IL_068e;
							}
						}
						else
						{
							ChatWithFriendData chatWithFriendData = new ChatWithFriendData(friendId);
							bool flag6 = chatWithFriendData == (ChatWithFriendData)(object)0;
							sendPacketOptions = (SendPacketOptions)0;
							messageData2 = (messageData)(&value2);
							text = (string)(object)friendId;
							if (!flag6)
							{
								// not recovered: Unmanaged memory load: [3CE2800]
								object obj8 = 0;
								num = (nint)obj8;
								((Queue<ChatEntry>)chatWithFriendData).Enqueue(chatEntry);
								bool flag7 = ChatDataCache == null;
								sendPacketOptions = (SendPacketOptions)0;
								messageData2 = (messageData)message.textData;
								text = (string)chatEntry;
								if (!flag7)
								{
									// not recovered: Unmanaged memory load: [3CE27F0]
									object obj9 = 0;
									object obj10 = obj9;
									((Dictionary<System.__Canon, ChatWithFriendData>)(object)ChatDataCache).Add((System.__Canon)(object)friendId, chatWithFriendData);
									num = unchecked((nint)null);
									goto IL_068e;
								}
							}
						}
					}
				}
				else
				{
					float num2 = (float)message + 16f;
					string text2 = ((float*)num2)->ToString();
					float num3 = (float)message + 20f;
					string text3 = ((float*)num3)->ToString();
					// not recovered: Unmanaged memory load: [3CE28A0]
					object obj11 = 0;
					// not recovered: Unmanaged memory load: [3CD8A50]
					object obj12 = 0;
					string text4 = (string)obj11 + text2 + (string)obj12 + text3;
					// not recovered: Unmanaged memory load: [3CE2820]
					text = (socketId.SocketName = (string)0);
					EOSManager.EOSSingleton instance = EOSManager.Instance;
					bool flag8 = instance == null;
					sendPacketOptions2 = (SendPacketOptions)0;
					sendPacketOptions = (SendPacketOptions)0;
					object obj10 = 0;
					num = (nint)text3;
					messageData2 = (messageData)0;
					if (!flag8)
					{
						// not recovered: Unmanaged memory load: [3CD8890]
						object obj13 = 0;
						object obj14 = obj13;
						// not recovered: Unmanaged memory load: [v895 @ X0_v58+98]
						object obj15 = 0;
						// not recovered: Method not found @1833880
						object obj16 = (nint)(&sendPacketOptions3) | (nint)8;
						// not recovered: Method not found @1833880
						object obj17 = default;
						SocketId? socketId2 = (SocketId)(&obj17);
						object obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sendPacketOptions3, 32));
						// not recovered: Method not found @1833880
						Encoding uTF = Encoding.UTF8;
						bool flag9 = uTF == null;
						SendPacketOptions sendPacketOptions4 = (SendPacketOptions)0;
						sendPacketOptions2 = (SendPacketOptions)0;
						sendPacketOptions = (SendPacketOptions)0;
						obj10 = 0;
						num = (nint)text3;
						messageData2 = (messageData)0;
						text = null;
						if (!flag9)
						{
							nint num4 = (nint)uTF;
							// not recovered: Indirect call: [v333 @ X8_v57 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
							// not recovered: Method not found @2724808
							object obj19 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sendPacketOptions3, 64));
							// not recovered: Method not found @1833880
							// not recovered: Method not found @3AE3D60
							bool flag10 = (object)P2PHandle == null;
							sendPacketOptions4 = (SendPacketOptions)0;
							sendPacketOptions2 = (SendPacketOptions)0;
							sendPacketOptions = (SendPacketOptions)0;
							obj10 = 0;
							num = (nint)text3;
							messageData2 = (messageData)96;
							text = (string)(&sendPacketOptions3);
							if (!flag10)
							{
								SendPacketOptions options = default;
								Result result = P2PHandle.SendPacket(ref options);
								bool flag11 = result == Result.Success;
								object obj20 = !flag11;
								sendPacketOptions4 = (SendPacketOptions)0;
								sendPacketOptions2 = (SendPacketOptions)0;
								sendPacketOptions = (SendPacketOptions)0;
								obj10 = 0;
								sendPacketOptions5 = (SendPacketOptions)0;
								num = (nint)text3;
								messageData2 = (messageData)0;
								if (obj20 == null)
								{
									return;
								}
								goto IL_0893;
							}
						}
					}
				}
			}
		}
		goto IL_09ee;
		IL_068e:
		ChatDataCacheDirty = true;
		// not recovered: Unmanaged memory load: [3CE2820]
		text = (socketId.SocketName = (string)0);
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		bool flag12 = instance2 == null;
		sendPacketOptions2 = (SendPacketOptions)0;
		sendPacketOptions = (SendPacketOptions)0;
		messageData2 = (messageData)0;
		if (!flag12)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj21 = 0;
			object obj22 = obj21;
			// not recovered: Unmanaged memory load: [v955 @ X0_v104+98]
			object obj23 = 0;
			// not recovered: Method not found @1833880
			object obj24 = (nint)(&sendPacketOptions3) | (nint)8;
			// not recovered: Method not found @1833880
			object obj25 = default;
			SocketId? socketId2 = (SocketId)(&obj25);
			object obj26 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sendPacketOptions3, 32));
			// not recovered: Method not found @1833880
			Encoding uTF2 = Encoding.UTF8;
			// not recovered: Unmanaged memory load: [3CE31B0]
			object obj27 = 0;
			text = message.textData;
			string text7 = (string)obj27 + message.textData;
			bool flag13 = uTF2 == null;
			SendPacketOptions sendPacketOptions4 = (SendPacketOptions)0;
			sendPacketOptions2 = (SendPacketOptions)0;
			sendPacketOptions = (SendPacketOptions)0;
			messageData2 = (messageData)0;
			if (!flag13)
			{
				nint num5 = (nint)uTF2;
				// not recovered: Indirect call: [v339 @ X8_v87 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
				// not recovered: Method not found @2724808
				object obj28 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sendPacketOptions3, 64));
				// not recovered: Method not found @1833880
				// not recovered: Method not found @3AE3D60
				bool flag14 = (object)P2PHandle == null;
				sendPacketOptions4 = (SendPacketOptions)0;
				sendPacketOptions2 = (SendPacketOptions)0;
				sendPacketOptions = (SendPacketOptions)0;
				messageData2 = (messageData)96;
				text = (string)(&sendPacketOptions3);
				if (!flag14)
				{
					SendPacketOptions options2 = default;
					Result result2 = P2PHandle.SendPacket(ref options2);
					bool flag15 = result2 == Result.Success;
					sendPacketOptions4 = (SendPacketOptions)0;
					sendPacketOptions2 = (SendPacketOptions)0;
					sendPacketOptions = (SendPacketOptions)0;
					sendPacketOptions5 = (SendPacketOptions)0;
					messageData2 = (messageData)0;
					if (!flag15)
					{
						goto IL_0893;
					}
					// not recovered: Unmanaged memory load: [3CE2828]
					message4 = 0;
					goto IL_0a90;
				}
			}
		}
		goto IL_09ee;
		IL_09fc:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0a0a;
		IL_0893:
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj29 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [3CD87B0]
		object obj30 = 0;
		// not recovered: Method not found @1833988
		object[] array = default;
		bool flag16 = array == null;
		text = (string)(&sendPacketOptions5);
		if (flag16)
		{
			goto IL_09ee;
		}
		object obj31 = default;
		bool flag17 = obj31 == null;
		string text8 = (string)(&sendPacketOptions5);
		if (!flag17)
		{
			nint num6 = (nint)array;
			// not recovered: Unmanaged memory load: [v482 @ X8_v39 (Il2CppClass<System.Object[]>)+40]
			text8 = (string)0;
			// not recovered: Method not found @1833984
			bool flag18 = ex == null;
			// not recovered: Unmanaged memory load: [v482 @ X8_v39 (Il2CppClass<System.Object[]>)+40]
			text = (string)0;
			if (flag18)
			{
				goto IL_0a0a;
			}
		}
		bool flag19 = array.Length == 0;
		text = text8;
		if (!flag19)
		{
			object obj32 = array + 32;
			obj32 = obj31;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE2808]
			object format2 = 0;
			Debug.LogErrorFormat((string)format2, array);
			return;
		}
		goto IL_09fc;
		IL_0a90:
		Debug.Log(message4);
		return;
		IL_09ee:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_09fc;
		IL_0a0a:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000177")]
	[Address(RVA = "0x1C0E208", Offset = "0x1C0A208", Length = "0x8F4")]
	public unsafe ProductUserId HandleReceivedMessages()
	{
		ProductUserId outPeerId = default;
		object obj = (object)(&outPeerId);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		obj = 0;
		bool flag = P2PHandle == null;
		bool flag2 = !flag;
		object obj2 = !flag2;
		ProductUserId result = null;
		object[] args;
		string format2;
		object obj33;
		object obj34;
		IndexOutOfRangeException ex = default;
		if (obj2 == null)
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag3 = instance == null;
			ReceivePacketOptions receivePacketOptions = (ReceivePacketOptions)0;
			StringSplitOptions stringSplitOptions = StringSplitOptions.None;
			Handle handle = null;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v604 @ X0_v19+98]
				object obj5 = 0;
				ReceivePacketOptions receivePacketOptions2 = default;
				object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref receivePacketOptions2, 8));
				// not recovered: Method not found @1833880
				receivePacketOptions2.RequestedChannel = (byte?)(object)0;
				_ = 4096;
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				bool flag4 = instance2 == null;
				receivePacketOptions = receivePacketOptions2;
				stringSplitOptions = StringSplitOptions.None;
				handle = null;
				if (!flag4)
				{
					object obj7 = obj3;
					// not recovered: Unmanaged memory load: [v662 @ X0_v27+98]
					object obj8 = 0;
					GetNextReceivedPacketSizeOptions getNextReceivedPacketSizeOptions = default;
					object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref getNextReceivedPacketSizeOptions, 8));
					// not recovered: Method not found @1833880
					getNextReceivedPacketSizeOptions.RequestedChannel = (byte?)(object)0;
					bool flag5 = (object)P2PHandle == null;
					receivePacketOptions = (ReceivePacketOptions)getNextReceivedPacketSizeOptions;
					stringSplitOptions = StringSplitOptions.None;
					handle = null;
					if (!flag5)
					{
						GetNextReceivedPacketSizeOptions options = default;
						Result nextReceivedPacketSize = P2PHandle.GetNextReceivedPacketSize(ref options, out var outPacketSizeBytes);
						if (outPacketSizeBytes == 0)
						{
							goto IL_094b;
						}
						// not recovered: Unmanaged memory load: [3CD48C8]
						object obj10 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						// not recovered: Method not found @2724808
						obj = 0;
						bool flag6 = (object)P2PHandle == null;
						string text = null;
						receivePacketOptions = (ReceivePacketOptions)0;
						stringSplitOptions = StringSplitOptions.None;
						Handle handle2 = default;
						handle = handle2;
						if (!flag6)
						{
							P2PInterface p2PHandle = P2PHandle;
							// not recovered: Unmanaged memory load: [v21 @ X23_v1+8]
							nint num = 0;
							// not recovered: Unmanaged memory load: [v21 @ X23_v1+10]
							ReceivePacketOptions options2 = default;
							SocketId outSocketId = default;
							Result result2 = p2PHandle.ReceivePacket(ref options2, ref outPeerId, ref outSocketId, out var outChannel, (ArraySegment<byte>)num, out *(uint*)null);
							bool flag7 = result2 == Result.Success;
							object obj11 = !flag7;
							result = null;
							if (obj11 != null)
							{
								goto IL_1068;
							}
							// not recovered: Unmanaged memory load: [3CD4F58]
							object obj12 = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							// not recovered: Unmanaged memory load: [3CE2860]
							object obj13 = 0;
							stringSplitOptions = (StringSplitOptions)obj13;
							// not recovered: Method not found @1F2BB34
							object[] array = default;
							bool flag8 = array == null;
							object obj15 = default;
							object obj14 = (object)(&obj15);
							object obj16 = (object)(&outChannel);
							text = (string)(&outSocketId);
							receivePacketOptions = (ReceivePacketOptions)0;
							handle = (Handle)3;
							if (!flag8)
							{
								object obj17 = default;
								bool flag9 = obj17 == null;
								Handle handle3 = (Handle)3;
								if (!flag9)
								{
									nint num2 = (nint)array;
									// not recovered: Unmanaged memory load: [v623 @ X8_v95 (Il2CppClass<System.Object[]>)+40]
									handle3 = (Handle)0;
									// not recovered: Method not found @1833984
									bool flag10 = ex == null;
									obj14 = (object)(&obj15);
									obj16 = (object)(&outChannel);
									text = (string)(&outSocketId);
									receivePacketOptions = (ReceivePacketOptions)0;
									// not recovered: Unmanaged memory load: [v623 @ X8_v95 (Il2CppClass<System.Object[]>)+40]
									handle = (Handle)0;
									if (flag10)
									{
										goto IL_0fdb;
									}
								}
								bool flag11 = array.Length == 0;
								obj14 = (object)(&obj15);
								obj16 = (object)(&outChannel);
								text = (string)(&outSocketId);
								receivePacketOptions = (ReceivePacketOptions)0;
								handle = handle3;
								if (!flag11)
								{
									object obj18 = array + 32;
									obj18 = obj17;
									// not recovered: Method not found @1833880
									string socketName = outSocketId.SocketName;
									string text2 = socketName.Redact();
									bool flag12 = text2 == null;
									Handle handle4 = (Handle)3;
									if (!flag12)
									{
										nint num3 = (nint)array;
										// not recovered: Unmanaged memory load: [v624 @ X8_v94 (Il2CppClass<System.Object[]>)+40]
										handle4 = (Handle)0;
										// not recovered: Method not found @1833984
										bool flag13 = ex == null;
										obj14 = (object)(&obj15);
										obj16 = (object)(&outChannel);
										text = (string)(&outSocketId);
										receivePacketOptions = (ReceivePacketOptions)0;
										stringSplitOptions = StringSplitOptions.None;
										// not recovered: Unmanaged memory load: [v624 @ X8_v94 (Il2CppClass<System.Object[]>)+40]
										handle = (Handle)0;
										if (flag13)
										{
											goto IL_0fdb;
										}
									}
									object obj19 = array.Length & 0xFFFFFFFEL;
									bool flag14 = obj19 == null;
									obj14 = (object)(&obj15);
									obj16 = (object)(&outChannel);
									text = (string)(&outSocketId);
									receivePacketOptions = (ReceivePacketOptions)0;
									stringSplitOptions = StringSplitOptions.None;
									handle = handle4;
									if (!flag14)
									{
										object obj20 = array + 40;
										obj20 = text2;
										// not recovered: Method not found @1833880
										Encoding uTF = Encoding.UTF8;
										bool flag15 = uTF == null;
										obj14 = (object)(&obj15);
										obj16 = (object)(&outChannel);
										text = (string)(&outSocketId);
										receivePacketOptions = (ReceivePacketOptions)0;
										stringSplitOptions = StringSplitOptions.None;
										handle = (Handle)(object)text2;
										if (!flag15)
										{
											nint num4 = (nint)uTF;
											// not recovered: Indirect call: [v779 @ X8_v38 (Il2CppClass<System.Text.Encoding>)+350] (should have been resolved before IL gen)
											string value = default;
											string text3 = value.Redact();
											bool flag16 = text3 == null;
											Handle handle5 = (Handle)3;
											if (!flag16)
											{
												nint num5 = (nint)array;
												// not recovered: Unmanaged memory load: [v625 @ X8_v93 (Il2CppClass<System.Object[]>)+40]
												handle5 = (Handle)0;
												// not recovered: Method not found @1833984
												bool flag17 = ex == null;
												obj14 = (object)(&obj15);
												obj16 = (object)(&outChannel);
												text = (string)(&outSocketId);
												receivePacketOptions = (ReceivePacketOptions)0;
												stringSplitOptions = StringSplitOptions.None;
												// not recovered: Unmanaged memory load: [v625 @ X8_v93 (Il2CppClass<System.Object[]>)+40]
												handle = (Handle)0;
												if (flag17)
												{
													goto IL_0fdb;
												}
											}
											bool flag18 = array.Length < 2;
											object obj21 = !flag18;
											object obj22 = array.Length - 2;
											bool flag19 = obj22 == null;
											object obj23 = ~obj21;
											object obj24 = obj23 | flag19;
											obj14 = (object)(&obj15);
											obj16 = (object)(&outChannel);
											text = (string)(&outSocketId);
											receivePacketOptions = (ReceivePacketOptions)0;
											stringSplitOptions = StringSplitOptions.None;
											handle = handle5;
											if (obj24 != null)
											{
												goto IL_0fcd;
											}
											object obj25 = array + 48;
											obj25 = text3;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CE2898]
											object format = 0;
											Debug.LogFormat((string)format, array);
											bool flag20 = obj == null;
											obj14 = (object)(&obj15);
											obj16 = (object)(&outChannel);
											text = (string)(&outSocketId);
											receivePacketOptions = (ReceivePacketOptions)0;
											stringSplitOptions = StringSplitOptions.None;
											handle = (Handle)(object)array;
											if (!flag20)
											{
												if (!((ProductUserId)obj).IsValid())
												{
													// not recovered: Unmanaged memory load: [3CD4F50]
													object obj26 = 0;
													object obj27 = obj26;
													// not recovered: Unmanaged memory load: [v810 @ X19_v9+38]
													object obj28 = 0;
													// not recovered: Unmanaged memory load: [v810 @ X19_v9+38]
													bool flag21 = (nint)0 == 0;
													object obj29 = !flag21;
													if (obj29 == null)
													{
														throw new ArgumentNullException();
													}
													object obj30 = obj28;
													// not recovered: Unmanaged memory load: [v829 @ X0_v75+98]
													object obj31 = 0;
													// not recovered: Unmanaged memory load: [3CE31E0]
													object obj32 = 0;
													args = (object[])obj31;
													format2 = (string)obj32;
													goto IL_10c7;
												}
												Encoding uTF2 = Encoding.UTF8;
												bool flag22 = uTF2 == null;
												obj14 = (object)(&obj15);
												obj16 = (object)(&outChannel);
												text = (string)(&outSocketId);
												receivePacketOptions = (ReceivePacketOptions)0;
												stringSplitOptions = StringSplitOptions.None;
												handle = null;
												if (!flag22)
												{
													nint num6 = (nint)uTF2;
													// not recovered: Indirect call: [v508 @ X8_v56 (Il2CppClass<System.Text.Encoding>)+350] (should have been resolved before IL gen)
													string text4 = default;
													if (text4 == Request)
													{
														SendHandshakeAck((ProductUserId)obj);
														bool flag23 = connectionStates == null;
														obj14 = (object)(&obj15);
														obj16 = (object)(&outChannel);
														text = (string)(&outSocketId);
														receivePacketOptions = (ReceivePacketOptions)0;
														stringSplitOptions = StringSplitOptions.None;
														handle = (Handle)obj;
														if (!flag23)
														{
															((Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)connectionStates)[(System.__Canon)obj] = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)3;
															// not recovered: Method not found @1F2BB34
															// not recovered: Unmanaged memory load: [3CE31E8]
															obj33 = 0;
															// not recovered: Unmanaged memory load: [3CE31C0]
															obj34 = 0;
															goto IL_1097;
														}
													}
													else if (text4 == Acknowledgement)
													{
														bool flag24 = connectionStates == null;
														obj14 = (object)(&obj15);
														obj16 = (object)(&outChannel);
														text = (string)(&outSocketId);
														receivePacketOptions = (ReceivePacketOptions)0;
														stringSplitOptions = StringSplitOptions.None;
														handle = (Handle)(object)Acknowledgement;
														if (!flag24)
														{
															((Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)connectionStates)[(System.__Canon)obj] = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)3;
															// not recovered: Method not found @1F2BB34
															// not recovered: Unmanaged memory load: [3CE31D0]
															obj33 = 0;
															// not recovered: Unmanaged memory load: [3CE31D8]
															obj34 = 0;
															goto IL_1097;
														}
													}
													else
													{
														bool flag25 = text4 == null;
														obj14 = (object)(&obj15);
														obj16 = (object)(&outChannel);
														text = (string)(&outSocketId);
														receivePacketOptions = (ReceivePacketOptions)0;
														stringSplitOptions = StringSplitOptions.None;
														handle = (Handle)(object)Acknowledgement;
														if (!flag25)
														{
															// not recovered: Unmanaged memory load: [3CE31B0]
															object value2 = 0;
															if (text4.StartsWith((string)value2))
															{
																string text5 = text4.Substring(1);
																ChatEntry chatEntry = default;
																object obj35 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref chatEntry, 8));
																// not recovered: Method not found @1833880
																bool flag26 = ChatDataCache == null;
																obj14 = (object)(&obj15);
																obj16 = (object)(&outChannel);
																text = (string)(&outSocketId);
																receivePacketOptions = (ReceivePacketOptions)0;
																stringSplitOptions = StringSplitOptions.None;
																handle = (Handle)(object)text5;
																if (!flag26)
																{
																	// not recovered: Unmanaged memory load: [3CE27F8]
																	object obj36 = 0;
																	text = (string)obj36;
																	if (((Dictionary<System.__Canon, ChatWithFriendData>)(object)ChatDataCache).TryGetValue((System.__Canon)obj, out ChatWithFriendData value3))
																	{
																		bool flag27 = value3 == (ChatWithFriendData)(object)0;
																		obj14 = (object)(&obj15);
																		obj16 = (object)(&outChannel);
																		receivePacketOptions = (ReceivePacketOptions)0;
																		stringSplitOptions = (StringSplitOptions)(int)(&value3);
																		handle = (Handle)obj;
																		if (!flag27)
																		{
																			((Queue<ChatEntry>)value3).Enqueue(chatEntry);
																			result = (ProductUserId)obj;
																			ChatDataCacheDirty = true;
																			goto IL_1068;
																		}
																	}
																	else
																	{
																		ChatWithFriendData chatWithFriendData = new ChatWithFriendData((ProductUserId)obj);
																		bool flag28 = chatWithFriendData == (ChatWithFriendData)(object)0;
																		obj14 = (object)(&obj15);
																		obj16 = (object)(&outChannel);
																		receivePacketOptions = (ReceivePacketOptions)0;
																		stringSplitOptions = (StringSplitOptions)(int)(&value3);
																		handle = (Handle)obj;
																		if (!flag28)
																		{
																			// not recovered: Unmanaged memory load: [3CE2800]
																			object obj37 = 0;
																			text = (string)obj37;
																			((Queue<ChatEntry>)chatWithFriendData).Enqueue(chatEntry);
																			bool flag29 = ChatDataCache == null;
																			obj14 = (object)(&obj15);
																			obj16 = (object)(&outChannel);
																			receivePacketOptions = (ReceivePacketOptions)0;
																			stringSplitOptions = (StringSplitOptions)text5;
																			handle = (Handle)chatEntry;
																			if (!flag29)
																			{
																				((Dictionary<System.__Canon, ChatWithFriendData>)(object)ChatDataCache).Add((System.__Canon)obj, chatWithFriendData);
																				goto IL_0efc;
																			}
																		}
																	}
																}
															}
															else
															{
																// not recovered: Unmanaged memory load: [3CE28A0]
																object value4 = 0;
																if (text4.StartsWith((string)value4))
																{
																	string text6 = text4.Substring(1);
																	bool flag30 = text6 == null;
																	obj14 = (object)(&obj15);
																	obj16 = (object)(&outChannel);
																	text = (string)(&outSocketId);
																	receivePacketOptions = (ReceivePacketOptions)0;
																	stringSplitOptions = StringSplitOptions.None;
																	handle = (Handle)1;
																	if (!flag30)
																	{
																		string[] array2 = text6.Split(',');
																		bool flag31 = array2 == null;
																		obj14 = (object)(&obj15);
																		obj16 = (object)(&outChannel);
																		text = null;
																		receivePacketOptions = (ReceivePacketOptions)0;
																		stringSplitOptions = StringSplitOptions.None;
																		handle = (Handle)44;
																		if (!flag31)
																		{
																			bool flag32 = array2.Length == 0;
																			obj14 = (object)(&obj15);
																			obj16 = (object)(&outChannel);
																			text = null;
																			receivePacketOptions = (ReceivePacketOptions)0;
																			stringSplitOptions = StringSplitOptions.None;
																			handle = (Handle)44;
																			if (!flag32)
																			{
																				int num7 = int.Parse(array2[0]);
																				object obj38 = array2.Length & 0xFFFFFFFEL;
																				bool flag33 = obj38 == null;
																				obj14 = (object)(&obj15);
																				obj16 = (object)(&outChannel);
																				text = null;
																				receivePacketOptions = (ReceivePacketOptions)0;
																				stringSplitOptions = StringSplitOptions.None;
																				handle = null;
																				if (!flag33)
																				{
																					int num8 = int.Parse(array2[1]);
																					int num9 = default;
																					string text7 = num9.ToString();
																					int num10 = default;
																					string text8 = num10.ToString();
																					// not recovered: Unmanaged memory load: [3CE31C8]
																					object obj39 = 0;
																					// not recovered: Unmanaged memory load: [3CD7AB8]
																					object obj40 = 0;
																					string message = (string)obj39 + text7 + (string)obj40 + text8;
																					Debug.Log(message);
																					bool flag34 = (object)ParticleController == null;
																					obj14 = (object)(&obj15);
																					obj16 = 0;
																					text = text8;
																					receivePacketOptions = (ReceivePacketOptions)0;
																					stringSplitOptions = (StringSplitOptions)obj40;
																					handle = null;
																					if (!flag34)
																					{
																						ParticleController.SpawnParticles(num9, num10);
																						goto IL_0efc;
																					}
																					goto IL_0fbf;
																				}
																			}
																			goto IL_0fcd;
																		}
																	}
																}
																else
																{
																	if (text4 == Ping)
																	{
																		// not recovered: Method not found @1F2BB34
																		// not recovered: Unmanaged memory load: [3CE31F8]
																		obj33 = 0;
																		// not recovered: Unmanaged memory load: [3CE31F0]
																		obj34 = 0;
																		goto IL_1097;
																	}
																	// not recovered: Unknown call target operand: "SzArrayNew"
																	// not recovered: Unmanaged memory load: [3CD87B0]
																	object obj41 = 0;
																	// not recovered: Method not found @1833988
																	object[] array3 = default;
																	bool flag35 = array3 == null;
																	obj14 = (object)(&obj15);
																	obj16 = (object)(&outChannel);
																	text = (string)(&outSocketId);
																	receivePacketOptions = (ReceivePacketOptions)0;
																	stringSplitOptions = StringSplitOptions.None;
																	object obj42 = default;
																	handle = (Handle)(&obj42);
																	if (!flag35)
																	{
																		// not recovered: Method not found @15D4A90
																		// not recovered: Method not found @15D4AC4
																		// not recovered: Unmanaged memory load: [3CE3200]
																		object obj43 = 0;
																		format2 = (string)obj43;
																		args = array3;
																		goto IL_10c7;
																	}
																}
															}
														}
													}
												}
											}
										}
										goto IL_0fbf;
									}
								}
								goto IL_0fcd;
							}
						}
					}
				}
			}
			goto IL_0fbf;
		}
		goto IL_1068;
		IL_0fbf:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0fcd;
		IL_0fdb:
		// not recovered: Method not found @1833D8C
		return (ProductUserId)(object)new ArgumentNullException();
		IL_1097:
		string text9 = default;
		string message2 = (string)obj33 + text9 + (string)obj34;
		Debug.Log(message2);
		goto IL_094b;
		IL_1068:
		return result;
		IL_0efc:
		result = (ProductUserId)obj;
		goto IL_1068;
		IL_094b:
		result = null;
		goto IL_1068;
		IL_0fcd:
		ex = new IndexOutOfRangeException();
		goto IL_0fdb;
		IL_10c7:
		Debug.LogErrorFormat(format2, args);
		goto IL_094b;
	}

	[Token(Token = "0x6000178")]
	[Address(RVA = "0x1C0D388", Offset = "0x1C09388", Length = "0x238")]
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
			// not recovered: Unmanaged memory load: [3CE3180]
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

	[Token(Token = "0x6000179")]
	[Address(RVA = "0x1C0D814", Offset = "0x1C09814", Length = "0x30")]
	private void UnsubscribeFromConnectionRequests()
	{
		if (ConnectionNotificationId != 0)
		{
			P2PHandle.RemoveNotifyPeerConnectionRequest(ConnectionNotificationId);
			ConnectionNotificationId = 0uL;
		}
	}

	[Token(Token = "0x600017A")]
	[Address(RVA = "0x1C0EB54", Offset = "0x1C0AB54", Length = "0x3F4")]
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
				goto IL_0480;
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
					SendHandshakeRequest(data.RemoteUserId__BackingField);
					bool flag7 = result == Result.Success;
					obj13 = 0;
					num = unchecked((nint)null);
					text2 = (string)(object)data.RemoteUserId__BackingField;
					obj3 = 0;
					// not recovered: Unmanaged memory load: [v572 @ X8_v20+10]
					socketId = (SocketId)0;
					ex = (ArgumentNullException)(object)this;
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
							goto IL_0480;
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
								goto IL_050a;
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
							goto IL_04cd;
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
					goto IL_0450;
				}
			}
			goto IL_0480;
		}
		// not recovered: Unmanaged memory load: [3CE28C8]
		object obj18 = 0;
		Debug.LogError(obj18);
		text2 = null;
		ex = (ArgumentNullException)obj18;
		goto IL_0450;
		IL_04cd:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		if (num3 == 0)
		{
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			goto IL_050a;
		}
		goto IL_0556;
		IL_0556:
		// not recovered: Method not found @3AE3E30
		return;
		IL_050a:
		// not recovered: Method not found @1833D8C
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		if (num4 == 0)
		{
			ex = new ArgumentNullException();
			text2 = null;
		}
		goto IL_0556;
		IL_0450:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		if (num5 == 0)
		{
			return;
		}
		goto IL_0556;
		IL_0480:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num6 = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		bool flag12 = num6 != 0;
		ex = (ArgumentNullException)(object)text;
		if (!flag12)
		{
			NullReferenceException ex3 = new NullReferenceException();
			ex = (ArgumentNullException)(object)ex3;
			goto IL_04cd;
		}
		goto IL_0556;
	}

	[Token(Token = "0x600017B")]
	[Address(RVA = "0x1C0EF48", Offset = "0x1C0AF48", Length = "0x88")]
	private void SendHandshakeRequest(ProductUserId remoteUserId)
	{
		// not recovered: Unmanaged memory load: [3CE3140]
		object rawMessage = 0;
		SendRaw(remoteUserId, (string)rawMessage);
		((Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)connectionStates)[(System.__Canon)(object)remoteUserId] = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)2;
	}

	[Token(Token = "0x600017C")]
	[Address(RVA = "0x1C0EAFC", Offset = "0x1C0AAFC", Length = "0x58")]
	private void SendHandshakeAck(ProductUserId remoteUserId)
	{
		// not recovered: Unmanaged memory load: [3CE3148]
		object rawMessage = 0;
		SendRaw(remoteUserId, (string)rawMessage);
	}

	[Token(Token = "0x600017D")]
	[Address(RVA = "0x1C0EFD0", Offset = "0x1C0AFD0", Length = "0x2B4")]
	private unsafe void SendRaw(ProductUserId remoteUserId, string rawMessage)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [3CE2820]
		object socketName = 0;
		SocketId socketId = default;
		socketId.SocketName = (string)socketName;
		_ = 0;
		_ = 0;
		_ = 0;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v197 @ X0_v13+98]
		object obj5 = 0;
		// not recovered: Method not found @1833880
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
		// not recovered: Method not found @1833880
		object obj7 = default;
		SocketId? socketId2 = (SocketId)(&obj7);
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
		// not recovered: Method not found @1833880
		Encoding uTF = Encoding.UTF8;
		nint num = (nint)uTF;
		// not recovered: Indirect call: [v180 @ X8_v12 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
		// not recovered: Method not found @2724808
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 64));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @3AE3D60
		SendPacketOptions options = default;
		if (P2PHandle.SendPacket(ref options) != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [3CE3208]
			object format = 0;
			// not recovered: Method not found @1833988
			object arg = default;
			string message = string.Format((string)format, arg);
			Debug.LogError(message);
		}
	}

	[Token(Token = "0x600017E")]
	[Address(RVA = "0x1C0F284", Offset = "0x1C0B284", Length = "0x1AC")]
	private void OnPeerConnectionEstablished(ref OnPeerConnectionEstablishedInfo info)
	{
		// not recovered: Unmanaged memory load: [3CE2448]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE3210]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE3218]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE3220]
		object format = 0;
		// not recovered: Method not found @1F2BC64
		// not recovered: Method not found @1833988
		// not recovered: Method not found @1833988
		object arg = default;
		object arg2 = default;
		object arg3 = default;
		string message = string.Format((string)format, arg, arg2, arg3);
		Debug.Log(message);
		bool flag = ((Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)connectionStates).ContainsKey((System.__Canon)(object)info.RemoteUserId__BackingField);
		bool flag2 = !flag;
		object obj4 = !flag2;
		if (obj4 == null)
		{
			((Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)connectionStates)[(System.__Canon)(object)info.RemoteUserId__BackingField] = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)1;
			SendHandshakeRequest(info.RemoteUserId__BackingField);
			((Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)connectionStates)[(System.__Canon)(object)info.RemoteUserId__BackingField] = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)2;
		}
	}

	[Token(Token = "0x600017F")]
	[Address(RVA = "0x1C0F430", Offset = "0x1C0B430", Length = "0x24C")]
	private void OnPeerConnectionInterrupted(ref OnPeerConnectionInterruptedInfo info)
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		IndexOutOfRangeException ex = default;
		bool flag = ex == null;
		SocketId socketId = (SocketId)0;
		IndexOutOfRangeException ex2 = (IndexOutOfRangeException)5;
		NullReferenceException ex5;
		if (!flag)
		{
			bool flag2 = ((Exception)ex)._message == null;
			socketId = (SocketId)0;
			ex2 = (IndexOutOfRangeException)5;
			IndexOutOfRangeException ex3 = ex;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CE3238]
				object obj2 = 0;
				// not recovered: Unmanaged memory load: [3CE2448]
				object obj3 = 0;
				object obj4 = ex + 32;
				obj4 = obj2;
				// not recovered: Method not found @1833880
				// not recovered: Method not found @1F2BC64
				// not recovered: Unmanaged memory load: [v148 @ X21_v6-8]
				object obj5 = 0 & 0xFFFFFFFEL;
				bool flag3 = obj5 == null;
				socketId = (SocketId)0;
				ex2 = (IndexOutOfRangeException)3;
				if (!flag3)
				{
					object obj6 = ex + 40;
					obj6 = ex3;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v212 @ X21_v8-10]
					bool flag4 = (nint)0 < (nint)2;
					object obj7 = !flag4;
					// not recovered: Unmanaged memory load: [v212 @ X21_v8-10]
					object obj8 = -2;
					bool flag5 = obj8 == null;
					object obj9 = ~obj7;
					object obj10 = obj9 | flag5;
					socketId = (SocketId)0;
					ex2 = ex3;
					IndexOutOfRangeException ex4 = default;
					ex3 = ex4;
					if (obj10 == null)
					{
						// not recovered: Unmanaged memory load: [3CE3240]
						object obj11 = 0;
						object obj12 = ex + 48;
						obj12 = obj11;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [info @ X1 (Epic.OnlineServices.P2P.OnPeerConnectionInterruptedInfo&)+19]
						socketId = (SocketId)0;
						// not recovered: Unmanaged memory load: [info @ X1 (Epic.OnlineServices.P2P.OnPeerConnectionInterruptedInfo&)+29]
						object obj13 = 0;
						string text;
						if ((SocketId)info.SocketId__BackingField != (SocketId)(object)0)
						{
							SocketId socketId2 = default;
							string socketName = socketId2.SocketName;
							object obj14 = default;
							obj13 = obj14;
							SocketId socketId3 = default;
							socketId = socketId3;
							text = socketName;
							ex3 = (IndexOutOfRangeException)(object)socketName;
						}
						else
						{
							text = null;
						}
						// not recovered: Unmanaged memory load: [v116 @ X0_v6 (System.IndexOutOfRangeException)+18]
						object obj15 = 0 & 0xFFFFFFFCL;
						bool flag6 = obj15 == null;
						ex2 = (IndexOutOfRangeException)(object)text;
						if (!flag6)
						{
							object obj16 = ex + 56;
							obj16 = text;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v206 @ X20_v6-20]
							bool flag7 = (nint)0 < (nint)4;
							object obj17 = !flag7;
							// not recovered: Unmanaged memory load: [v206 @ X20_v6-20]
							object obj18 = -4;
							bool flag8 = obj18 == null;
							object obj19 = ~obj17;
							object obj20 = obj19 | flag8;
							ex2 = (IndexOutOfRangeException)(object)text;
							if (obj20 == null)
							{
								// not recovered: Unmanaged memory load: [3CE3230]
								object obj21 = 0;
								object obj22 = ex + 64;
								obj22 = obj21;
								// not recovered: Method not found @1833880
								string text2 = string.Concat((string[])(object)ex);
								Debug.LogWarning(text2);
								// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
								nint num = 0;
								// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
								bool flag9 = num != 0;
								ex2 = null;
								ex5 = (NullReferenceException)(object)text2;
								if (!flag9)
								{
									return;
								}
								goto IL_03ea;
							}
						}
					}
				}
			}
			// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
			bool flag10 = num2 != 0;
			ex5 = (NullReferenceException)(object)ex3;
			if (flag10)
			{
				goto IL_03ea;
			}
			ex = new IndexOutOfRangeException();
		}
		// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
		bool flag11 = num3 != 0;
		ex5 = (NullReferenceException)(object)ex;
		if (!flag11)
		{
			ex5 = new NullReferenceException();
		}
		goto IL_03ea;
		IL_03ea:
		// not recovered: Method not found @3AE3E30
	}

	[Token(Token = "0x6000180")]
	[Address(RVA = "0x1C0F67C", Offset = "0x1C0B67C", Length = "0x74")]
	public void SendTrigger(ProductUserId peerId)
	{
		if (peerId.IsValid())
		{
			// not recovered: Unmanaged memory load: [3CE3150]
			object rawMessage = 0;
			SendRaw(peerId, (string)rawMessage);
		}
	}
}
