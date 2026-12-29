using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.AntiCheatClient;
using Epic.OnlineServices.AntiCheatCommon;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.Logging;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000016")]
public class EOSEACLobbyManager : IEOSSubManager
{
	[Token(Token = "0x400004A")]
	[FieldOffset(Offset = "0x10")]
	private EOSLobbyManager LobbyManager;

	[Token(Token = "0x400004B")]
	[FieldOffset(Offset = "0x18")]
	private EOSAntiCheatClientManager AntiCheatManager;

	[Token(Token = "0x400004C")]
	[FieldOffset(Offset = "0x20")]
	private string CurrentLobbyId;

	[Token(Token = "0x400004D")]
	[FieldOffset(Offset = "0x28")]
	private HashSet<ProductUserId> CurrentLobbyPeers;

	[Token(Token = "0x400004E")]
	[FieldOffset(Offset = "0x30")]
	private Dictionary<ProductUserId, int> OutgoingMessageCounters;

	[Token(Token = "0x400004F")]
	[FieldOffset(Offset = "0x38")]
	private Dictionary<ProductUserId, int> IncomingMessageCounters;

	[Token(Token = "0x600007C")]
	[Address(RVA = "0x1BF44F8", Offset = "0x1BF04F8", Length = "0x418")]
	public EOSEACLobbyManager()
	{
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v5+98]
		object obj2 = 0;
		object obj3 = this + 32;
		obj3 = obj2;
		// not recovered: Method not found @1833880
		base._002Ector();
		EOSManager.Instance.SetLogLevel(LogCategory.AntiCheat, LogLevel.Verbose);
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE23B0]
		object obj4 = 0;
		// not recovered: Method not found @207FFB0
		object obj5 = this + 16;
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE23A8]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CE23C0]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [3CE2090]
		object obj9 = 0;
		// not recovered: Method not found @207FFB0
		object obj10 = this + 24;
		object obj11 = default;
		obj10 = obj11;
		// not recovered: Method not found @1833880
		HashSet<System.__Canon> hashSet = new HashSet<System.__Canon>();
		object obj12 = this + 40;
		obj12 = hashSet;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, int> dictionary = new Dictionary<System.__Canon, int>();
		object obj13 = this + 48;
		obj13 = dictionary;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, int> dictionary2 = new Dictionary<System.__Canon, int>();
		object obj14 = this + 56;
		obj14 = dictionary2;
		// not recovered: Method not found @1833880
		object obj15 = obj10;
		// not recovered: Unmanaged memory load: [v133 @ X8_v13+10]
		if ((Handle)0 != null)
		{
			// not recovered: Unmanaged memory load: [3CE23C8]
			object obj16 = 0;
			object obj17 = default;
			EOSLobbyManager.LobbyChangeEventHandler value = new EOSLobbyManager.LobbyChangeEventHandler(this, (IntPtr)obj17);
			// not recovered: Unmanaged memory load: [3CE2380]
			obj17 = 0;
			LobbyManager.LobbyChanged += value;
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj18 = 0;
			object obj19 = default;
			Action callback = new Action(this, (IntPtr)obj19);
			// not recovered: Unmanaged memory load: [3CE2388]
			obj19 = 0;
			LobbyManager.AddNotifyLobbyUpdate(callback);
			// not recovered: Unmanaged memory load: [3CE23D0]
			object obj20 = 0;
			object obj21 = default;
			EOSLobbyManager.OnMemberUpdateCallback callback2 = new EOSLobbyManager.OnMemberUpdateCallback(this, (IntPtr)obj21);
			// not recovered: Unmanaged memory load: [3CE2390]
			obj21 = 0;
			LobbyManager.AddNotifyMemberUpdateReceived(callback2);
			// not recovered: Unmanaged memory load: [3CE2100]
			object obj22 = 0;
			object obj23 = default;
			OnMessageToPeerCallback callback3 = new OnMessageToPeerCallback(this, (IntPtr)obj23);
			// not recovered: Unmanaged memory load: [3CE2398]
			obj23 = 0;
			AntiCheatManager.AddNotifyToMessageToPeer(callback3);
			// not recovered: Unmanaged memory load: [3CE2108]
			object obj24 = 0;
			object obj25 = default;
			OnPeerActionRequiredCallback callback4 = new OnPeerActionRequiredCallback(this, (IntPtr)obj25);
			// not recovered: Unmanaged memory load: [3CE23A0]
			obj25 = 0;
			AntiCheatManager.AddNotifyPeerActionRequired(callback4);
			// not recovered: Unmanaged memory load: [3CE20F8]
			object obj26 = 0;
			object obj27 = default;
			OnClientIntegrityViolatedCallback callback5 = new OnClientIntegrityViolatedCallback(this, (IntPtr)obj27);
			// not recovered: Unmanaged memory load: [3CE2378]
			obj27 = 0;
			AntiCheatManager.AddNotifyClientIntegrityViolated(callback5);
		}
	}

	[Token(Token = "0x600007D")]
	[Address(RVA = "0x1BF4B28", Offset = "0x1BF0B28", Length = "0x68")]
	private void OnClientIntegrityViolated(ref OnClientIntegrityViolatedCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CE23E0]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x600007E")]
	[Address(RVA = "0x1BF4B90", Offset = "0x1BF0B90", Length = "0x20")]
	public bool IsAntiCheatAvailable()
	{
		EOSAntiCheatClientManager antiCheatManager = AntiCheatManager;
		if (AntiCheatManager != null)
		{
			return antiCheatManager.AntiCheatHandle != null;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0x1BF4BB0", Offset = "0x1BF0BB0", Length = "0x3D4")]
	private unsafe void OnMessageToPeer(ref OnMessageToClientCallbackInfo data)
	{
		bool flag = AntiCheatManager == null;
		IntPtr intPtr = default;
		Array array = (Array)(nint)intPtr;
		Handle handle = (Handle)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data);
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			ProductUserId peerId = AntiCheatManager.GetPeerId(data.ClientHandle__BackingField);
			bool flag2 = peerId == null;
			bool flag3 = !flag2;
			object obj = !flag3;
			if (obj != null)
			{
				goto IL_06a7;
			}
			bool flag4 = (object)peerId == null;
			array = null;
			handle = null;
			if (!flag4)
			{
				if (!peerId.IsValid())
				{
					goto IL_06a7;
				}
				nint num = (nint)peerId;
				// not recovered: Unmanaged memory load: [v139 @ X8_v7 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+168]
				handle = (Handle)0;
				// not recovered: Indirect call: [v139 @ X8_v7 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
				string text = default;
				bool flag5 = text == null;
				array = null;
				if (!flag5)
				{
					string text2 = text.ToUpper();
					bool flag6 = OutgoingMessageCounters == null;
					array = null;
					handle = null;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [3CE21B0]
						object obj2 = 0;
						int num2 = (int)obj2;
						bool flag7 = ((Dictionary<System.__Canon, int>)(object)OutgoingMessageCounters).TryGetValue((System.__Canon)(object)peerId, out int value);
						ArraySegment<byte> arraySegment = data.MessageData__BackingField;
						int value2 = value + 1;
						bool flag8 = data.MessageData__BackingField == (ArraySegment<byte>)(object)0;
						array = (Array)(&value);
						handle = peerId;
						if (!flag8)
						{
							// not recovered: Unmanaged memory load: [3CD48C8]
							object obj3 = 0;
							// not recovered: Unmanaged memory load: [v101 @ X22_v6 (System.ArraySegment`1<System.Byte>)+18]
							object obj4 = (nint)0 + (nint)12;
							// not recovered: Unknown call target operand: "SzArrayNew"
							byte[] bytes = BitConverter.GetBytes(value2);
							Array array2 = default;
							Array.Copy(bytes, 0, array2, 0, 4);
							// not recovered: Unmanaged memory load: [data @ X1 (Epic.OnlineServices.AntiCheatCommon.OnMessageToClientCallbackInfo&)+1C]
							byte[] bytes2 = BitConverter.GetBytes(0);
							Array.Copy(bytes2, 0, array2, 4, 4);
							// not recovered: Unmanaged memory load: [data @ X1 (Epic.OnlineServices.AntiCheatCommon.OnMessageToClientCallbackInfo&)+18]
							byte[] bytes3 = BitConverter.GetBytes(0);
							Array.Copy(bytes3, 0, array2, 8, 4);
							Array array3 = (Array)data.MessageData__BackingField;
							bool flag9 = data.MessageData__BackingField == (ArraySegment<byte>)(object)0;
							object obj5 = 0;
							int num3 = 4;
							num2 = 8;
							array = array2;
							handle = null;
							if (!flag9)
							{
								// not recovered: Unmanaged memory load: [v125 @ X0_v34 (System.Array)+18]
								num3 = 0;
								ArraySegment<byte> arraySegment2 = data.MessageData__BackingField;
								// not recovered: Unmanaged memory load: [v125 @ X0_v34 (System.Array)+18]
								Array.Copy((Array)arraySegment2, 0, array2, 12, 0);
								// not recovered: Unmanaged memory load: [3CD4F58]
								object obj6 = 0;
								// not recovered: Unknown call target operand: "SzArrayNew"
								// not recovered: Unmanaged memory load: [3CD4FE0]
								object obj7 = 0;
								// not recovered: Method not found @1833988
								object[] array4 = default;
								bool flag10 = array4 == null;
								obj5 = 0;
								num2 = 12;
								array = array2;
								object obj8 = default;
								handle = (Handle)(&obj8);
								if (!flag10)
								{
									object obj9 = default;
									bool flag11 = obj9 == null;
									Handle handle2 = (Handle)(&obj8);
									if (!flag11)
									{
										nint num4 = (nint)array4;
										// not recovered: Unmanaged memory load: [v220 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
										handle2 = (Handle)0;
										// not recovered: Method not found @1833984
										bool flag12 = ex == null;
										obj5 = 0;
										num2 = 12;
										array = array2;
										// not recovered: Unmanaged memory load: [v220 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
										handle = (Handle)0;
										if (flag12)
										{
											goto IL_06e2;
										}
									}
									bool flag13 = array4.Length == 0;
									obj5 = 0;
									num2 = 12;
									array = array2;
									handle = handle2;
									if (!flag13)
									{
										object obj10 = array4 + 32;
										obj10 = obj9;
										// not recovered: Method not found @1833880
										// not recovered: Method not found @1833988
										object obj11 = default;
										bool flag14 = obj11 == null;
										object obj12 = default;
										Handle handle3 = (Handle)(&obj12);
										if (!flag14)
										{
											nint num5 = (nint)array4;
											// not recovered: Unmanaged memory load: [v221 @ X8_v35 (Il2CppClass<System.Object[]>)+40]
											handle3 = (Handle)0;
											// not recovered: Method not found @1833984
											bool flag15 = ex == null;
											obj5 = 0;
											num2 = 12;
											array = array2;
											// not recovered: Unmanaged memory load: [v221 @ X8_v35 (Il2CppClass<System.Object[]>)+40]
											handle = (Handle)0;
											if (flag15)
											{
												goto IL_06e2;
											}
										}
										object obj13 = array4.Length & 0xFFFFFFFEL;
										bool flag16 = obj13 == null;
										obj5 = 0;
										num2 = 12;
										array = array2;
										handle = handle3;
										if (!flag16)
										{
											object obj14 = array4 + 40;
											obj14 = obj11;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CE23F0]
											object format = 0;
											Debug.LogFormat((string)format, array4);
											string text3 = Convert.ToBase64String((byte[])array2);
											// not recovered: Unmanaged memory load: [3CE23E8]
											object obj15 = 0;
											LobbyAttribute lobbyAttribute = new LobbyAttribute();
											bool flag17 = lobbyAttribute == null;
											obj5 = 0;
											num2 = 12;
											array = null;
											handle = null;
											if (!flag17)
											{
												lobbyAttribute.Visibility = LobbyAttributeVisibility.Private;
												object obj16 = lobbyAttribute + 24;
												obj16 = text2;
												// not recovered: Method not found @1833880
												object obj17 = lobbyAttribute + 72;
												obj17 = text3;
												_ = 3;
												// not recovered: Method not found @1833880
												bool flag18 = LobbyManager == null;
												obj5 = 0;
												num2 = 12;
												array = null;
												handle = (Handle)(object)text3;
												if (!flag18)
												{
													LobbyManager.SetMemberAttribute(lobbyAttribute);
													return;
												}
											}
											goto IL_06c6;
										}
									}
									goto IL_06d4;
								}
							}
						}
					}
				}
			}
		}
		goto IL_06c6;
		IL_06e2:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_06c6:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_06d4;
		IL_06d4:
		ex = new IndexOutOfRangeException();
		goto IL_06e2;
		IL_06a7:
		// not recovered: Unmanaged memory load: [3CE23F8]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x6000080")]
	[Address(RVA = "0x1BF5484", Offset = "0x1BF1484", Length = "0x4FC")]
	private void OnMemberUpdated(string LobbyId, ProductUserId MemberId)
	{
		// not recovered: Unmanaged memory load: [3CE2420]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj2 + 16;
		obj3 = MemberId;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v358 @ X0_v14+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v229 @ X8_v8+10]
		if (!((ProductUserId)0).IsValid())
		{
			return;
		}
		EOSLobbyManager lobbyManager = LobbyManager;
		Lobby currentLobby = lobbyManager.CurrentLobby;
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		object obj7 = obj4;
		// not recovered: Unmanaged memory load: [v417 @ X0_v22+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v231 @ X8_v14+10]
		object obj9 = 0;
		object obj10 = obj9;
		// not recovered: Indirect call: [v232 @ X8_v15+160] (should have been resolved before IL gen)
		string text = default;
		string key = text.ToUpper();
		// not recovered: Unmanaged memory load: [3CE2430]
		object obj11 = 0;
		object obj12 = default;
		Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj12);
		// not recovered: Unmanaged memory load: [3CE2438]
		obj12 = 0;
		System.__Canon _Canon = ((List<System.__Canon>)(object)currentLobby.Members).Find(match);
		IntPtr peerHandle = AntiCheatManager.GetPeerHandle((ProductUserId)obj3);
		if (_Canon == null || peerHandle == (IntPtr)0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v200 @ X0_v29 (System.__Canon)+18]
		bool flag = ((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)key, out var value);
		if (value == null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v145 @ stack_-68_v4 (System.__Canon)+14]
		if ((nint)0 == 3)
		{
			// not recovered: Unmanaged memory load: [v145 @ stack_-68_v4 (System.__Canon)+48]
			byte[] array = Convert.FromBase64String((string)0);
			int num = BitConverter.ToInt32(array, 0);
			// not recovered: Unmanaged memory load: [3CE21B0]
			object obj13 = 0;
			if (!((Dictionary<System.__Canon, int>)(object)IncomingMessageCounters).TryGetValue((System.__Canon)obj3, out int value2) || value2 != num)
			{
				// not recovered: Unmanaged memory load: [v145 @ stack_-68_v4 (System.__Canon)+48]
				string text2 = ((string)0).Substring(1);
				int num2 = BitConverter.ToInt32(array, 4);
				int num3 = BitConverter.ToInt32(array, 8);
				// not recovered: Unmanaged memory load: [3CD48C8]
				object obj14 = 0;
				object obj15 = array.Length - 12;
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj16 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Unmanaged memory load: [3CD4FE0]
				object obj17 = 0;
				// not recovered: Method not found @1833988
				// not recovered: Method not found @15D4A90
				// not recovered: Method not found @15D4AC4
				// not recovered: Method not found @1833988
				// not recovered: Method not found @15D4A90
				// not recovered: Method not found @15D4AC4
				// not recovered: Method not found @1833988
				// not recovered: Method not found @15D4A90
				// not recovered: Method not found @15D4AC4
				// not recovered: Unmanaged memory load: [3CE2440]
				object format = 0;
				object[] args = default;
				Debug.LogFormat((string)format, args);
				// not recovered: Unmanaged memory load: [v455 @ X0_v48 (System.Array)+18]
				Array destinationArray = default;
				Array.Copy(array, 12, destinationArray, 0, 0);
				// not recovered: Method not found @2724860
				ArraySegment<byte> data = default;
				AntiCheatManager.ReceiveMessageFromPeer(peerHandle, data);
				((Dictionary<System.__Canon, int>)(object)IncomingMessageCounters)[(System.__Canon)obj3] = num;
			}
		}
	}

	[Token(Token = "0x6000081")]
	[Address(RVA = "0x1BF5988", Offset = "0x1BF1988", Length = "0x330")]
	private unsafe void OnPeerActionRequired(ref OnClientActionRequiredCallbackInfo data)
	{
		EOSLobbyManager lobbyManager = LobbyManager;
		bool flag = LobbyManager == null;
		ref OnClientActionRequiredCallbackInfo reference = ref data;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			bool flag2 = AntiCheatManager == null;
			reference = ref data;
			if (!flag2)
			{
				Lobby currentLobby = lobbyManager.CurrentLobby;
				ProductUserId peerId = AntiCheatManager.GetPeerId(data.ClientHandle__BackingField);
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				bool flag3 = instance == null;
				reference = ref *(OnClientActionRequiredCallbackInfo*)data.ClientHandle__BackingField;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CD8890]
					object obj = 0;
					object obj2 = obj;
					if (data.ClientAction__BackingField != AntiCheatCommonClientAction.RemovePlayer)
					{
						return;
					}
					bool flag4 = lobbyManager.CurrentLobby == null;
					reference = ref *(OnClientActionRequiredCallbackInfo*)data.ClientHandle__BackingField;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [v107 @ X0_v16+98]
						object obj3 = 0;
						// not recovered: Unmanaged memory load: [v296 @ X8_v13+10]
						if ((Handle)0 == currentLobby.LobbyOwner)
						{
							// not recovered: Unmanaged memory load: [3CD4F58]
							object obj4 = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							// not recovered: Unmanaged memory load: [3CE2448]
							object obj5 = 0;
							nint num = (nint)obj5;
							// not recovered: Method not found @1F2BC64
							object[] array = default;
							bool flag5 = array == null;
							reference = ref *(OnClientActionRequiredCallbackInfo*)3;
							if (flag5)
							{
								goto IL_05ea;
							}
							ref OnClientActionRequiredCallbackInfo reference2 = default;
							bool flag6 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) == null;
							ref OnClientActionRequiredCallbackInfo reference3 = ref *(OnClientActionRequiredCallbackInfo*)3;
							if (!flag6)
							{
								nint num2 = (nint)array;
								// not recovered: Unmanaged memory load: [v209 @ X8_v43 (Il2CppClass<System.Object[]>)+40]
								reference3 = ref *(OnClientActionRequiredCallbackInfo*)null;
								// not recovered: Method not found @1833984
								bool flag7 = ex == null;
								// not recovered: Unmanaged memory load: [v209 @ X8_v43 (Il2CppClass<System.Object[]>)+40]
								reference = ref *(OnClientActionRequiredCallbackInfo*)null;
								if (flag7)
								{
									goto IL_0606;
								}
							}
							bool flag8 = array.Length == 0;
							reference = ref reference3;
							if (!flag8)
							{
								object obj6 = array + 32;
								obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
								// not recovered: Method not found @1833880
								bool flag9 = (object)data.ActionReasonDetailsString__BackingField == null;
								ref OnClientActionRequiredCallbackInfo reference4 = ref reference2;
								if (!flag9)
								{
									nint num3 = (nint)array;
									// not recovered: Unmanaged memory load: [v210 @ X8_v42 (Il2CppClass<System.Object[]>)+40]
									reference4 = ref *(OnClientActionRequiredCallbackInfo*)null;
									// not recovered: Method not found @1833984
									bool flag10 = ex == null;
									// not recovered: Unmanaged memory load: [v210 @ X8_v42 (Il2CppClass<System.Object[]>)+40]
									reference = ref *(OnClientActionRequiredCallbackInfo*)null;
									if (flag10)
									{
										goto IL_0606;
									}
								}
								object obj7 = array.Length & 0xFFFFFFFEL;
								bool flag11 = obj7 == null;
								reference = ref reference4;
								if (!flag11)
								{
									object obj8 = array + 40;
									obj8 = data.ActionReasonDetailsString__BackingField;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [3CE2450]
									object format = 0;
									Debug.LogFormat((string)format, array);
									bool flag12 = LobbyManager == null;
									num = unchecked((nint)null);
									reference = ref *(OnClientActionRequiredCallbackInfo*)array;
									if (!flag12)
									{
										LobbyManager.KickMember(peerId, null);
										return;
									}
									goto IL_05ea;
								}
							}
						}
						else
						{
							if (!(peerId == currentLobby.LobbyOwner))
							{
								return;
							}
							// not recovered: Unmanaged memory load: [3CD4F58]
							object obj9 = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							// not recovered: Unmanaged memory load: [3CE2448]
							object obj10 = 0;
							nint num = (nint)obj10;
							// not recovered: Method not found @1F2BC64
							object[] array2 = default;
							bool flag13 = array2 == null;
							reference = ref *(OnClientActionRequiredCallbackInfo*)3;
							if (flag13)
							{
								goto IL_05ea;
							}
							ref OnClientActionRequiredCallbackInfo reference5 = default;
							bool flag14 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference5) == null;
							ref OnClientActionRequiredCallbackInfo reference6 = ref *(OnClientActionRequiredCallbackInfo*)3;
							if (!flag14)
							{
								nint num4 = (nint)array2;
								// not recovered: Unmanaged memory load: [v211 @ X8_v28 (Il2CppClass<System.Object[]>)+40]
								reference6 = ref *(OnClientActionRequiredCallbackInfo*)null;
								// not recovered: Method not found @1833984
								bool flag15 = ex == null;
								// not recovered: Unmanaged memory load: [v211 @ X8_v28 (Il2CppClass<System.Object[]>)+40]
								reference = ref *(OnClientActionRequiredCallbackInfo*)null;
								if (flag15)
								{
									goto IL_0606;
								}
							}
							bool flag16 = array2.Length == 0;
							reference = ref reference6;
							if (!flag16)
							{
								object obj11 = array2 + 32;
								obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference5);
								// not recovered: Method not found @1833880
								bool flag17 = (object)data.ActionReasonDetailsString__BackingField == null;
								ref OnClientActionRequiredCallbackInfo reference7 = ref reference5;
								if (!flag17)
								{
									nint num5 = (nint)array2;
									// not recovered: Unmanaged memory load: [v212 @ X8_v27 (Il2CppClass<System.Object[]>)+40]
									reference7 = ref *(OnClientActionRequiredCallbackInfo*)null;
									// not recovered: Method not found @1833984
									bool flag18 = ex == null;
									// not recovered: Unmanaged memory load: [v212 @ X8_v27 (Il2CppClass<System.Object[]>)+40]
									reference = ref *(OnClientActionRequiredCallbackInfo*)null;
									if (flag18)
									{
										goto IL_0606;
									}
								}
								object obj12 = array2.Length & 0xFFFFFFFEL;
								bool flag19 = obj12 == null;
								reference = ref reference7;
								if (!flag19)
								{
									object obj13 = array2 + 40;
									obj13 = data.ActionReasonDetailsString__BackingField;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [3CE2458]
									object format2 = 0;
									Debug.LogFormat((string)format2, array2);
									bool flag20 = LobbyManager == null;
									num = unchecked((nint)null);
									reference = ref *(OnClientActionRequiredCallbackInfo*)array2;
									if (!flag20)
									{
										LobbyManager.LeaveLobby(null);
										return;
									}
									goto IL_05ea;
								}
							}
						}
						goto IL_05f8;
					}
				}
			}
		}
		goto IL_05ea;
		IL_05f8:
		ex = new IndexOutOfRangeException();
		goto IL_0606;
		IL_0606:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_05ea:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_05f8;
	}

	[Token(Token = "0x6000082")]
	[Address(RVA = "0x1BF62C4", Offset = "0x1BF22C4", Length = "0x5D0")]
	private unsafe void OnLobbyUpdated()
	{
		EOSLobbyManager lobbyManager = LobbyManager;
		bool flag = LobbyManager == null;
		HashSet<System.__Canon> hashSet = null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		HashSet<System.__Canon> hashSet2 = (HashSet<System.__Canon>)66658304;
		object obj8 = default;
		object obj9;
		object obj10 = default;
		Handle handle;
		object obj14;
		object obj16;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj4;
		object obj7;
		nint num = default;
		object obj12;
		if (!flag)
		{
			Lobby currentLobby = lobbyManager.CurrentLobby;
			bool flag2 = lobbyManager.CurrentLobby == null;
			hashSet = null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			hashSet2 = (HashSet<System.__Canon>)66658304;
			if (!flag2)
			{
				bool flag3 = string.IsNullOrEmpty(currentLobby.Id);
				bool flag4 = !flag3;
				object obj = !flag4;
				if (obj != null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CE23C0]
				object obj2 = 0;
				HashSet<System.__Canon> hashSet3 = new HashSet<System.__Canon>();
				// not recovered: Unmanaged memory load: [3CE23B8]
				object obj3 = 0;
				num = (nint)obj3;
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				bool flag5 = instance == null;
				hashSet = null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				hashSet2 = hashSet3;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [3CD8890]
					obj4 = 0;
					object obj5 = obj4;
					bool flag6 = currentLobby.Members == null;
					hashSet = null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					hashSet2 = hashSet3;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [v150 @ X0_v91+98]
						object obj6 = 0;
						List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)currentLobby.Members).GetEnumerator();
						// not recovered: Unmanaged memory load: [3CE2498]
						obj4 = 0;
						// not recovered: Unmanaged memory load: [3CE24A0]
						obj7 = 0;
						List<System.__Canon>.Enumerator enumerator4;
						while (enumerator.MoveNext())
						{
							bool flag7 = obj8 == null;
							hashSet = null;
							obj9 = 0;
							obj10 = 0;
							enumerator = enumerator3;
							enumerator4 = enumerator3;
							enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
							handle = null;
							hashSet2 = hashSet3;
							if (flag7)
							{
								goto IL_0a96;
							}
							// not recovered: Unmanaged memory load: [v107 @ stack_-68_v11+10]
							nint num2 = 0;
							// not recovered: Unmanaged memory load: [v523 @ X8_v56+10]
							bool flag8 = (Handle)num2 == (Handle)0;
							bool flag9 = !flag8;
							object obj11 = !flag9;
							obj12 = 0;
							if (obj11 != null)
							{
								continue;
							}
							bool flag10 = hashSet3 == null;
							hashSet = null;
							obj12 = 0;
							obj9 = 0;
							obj10 = 0;
							enumerator = enumerator3;
							enumerator4 = enumerator3;
							enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
							// not recovered: Unmanaged memory load: [v523 @ X8_v56+10]
							handle = (Handle)0;
							hashSet2 = hashSet3;
							if (flag10)
							{
								goto IL_0ac0;
							}
							obj12 = obj4;
							// not recovered: Unmanaged memory load: [v107 @ stack_-68_v11+10]
							bool flag11 = hashSet3.Add((System.__Canon)0);
							bool flag12 = CurrentLobbyPeers == null;
							hashSet = null;
							obj9 = 0;
							obj10 = 0;
							enumerator = enumerator3;
							enumerator4 = enumerator3;
							enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
							// not recovered: Unmanaged memory load: [v107 @ stack_-68_v11+10]
							handle = (Handle)0;
							hashSet2 = hashSet3;
							if (flag12)
							{
								goto IL_0ace;
							}
							obj12 = obj7;
							HashSet<ProductUserId> currentLobbyPeers = CurrentLobbyPeers;
							// not recovered: Unmanaged memory load: [v107 @ stack_-68_v11+10]
							bool flag13 = ((HashSet<System.__Canon>)(object)currentLobbyPeers).Contains((System.__Canon)0);
							bool flag14 = !flag13;
							object obj13 = !flag14;
							if (obj13 != null)
							{
								continue;
							}
							bool flag15 = AntiCheatManager == null;
							hashSet = null;
							obj9 = 0;
							obj10 = 0;
							enumerator = enumerator3;
							enumerator4 = enumerator3;
							enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
							// not recovered: Unmanaged memory load: [v107 @ stack_-68_v11+10]
							num = 0;
							hashSet2 = hashSet3;
							if (flag15)
							{
								goto IL_0af2;
							}
							EOSAntiCheatClientManager antiCheatManager = AntiCheatManager;
							// not recovered: Unmanaged memory load: [v107 @ stack_-68_v11+10]
							if (!antiCheatManager.RegisterPeer((ProductUserId)0))
							{
								continue;
							}
							bool flag16 = CurrentLobbyPeers == null;
							hashSet = null;
							obj14 = 0;
							obj10 = 0;
							enumerator = enumerator3;
							enumerator4 = enumerator3;
							enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
							// not recovered: Unmanaged memory load: [v107 @ stack_-68_v11+10]
							num = 0;
							hashSet2 = hashSet3;
							if (!flag16)
							{
								obj12 = obj4;
								HashSet<ProductUserId> currentLobbyPeers2 = CurrentLobbyPeers;
								// not recovered: Unmanaged memory load: [v107 @ stack_-68_v11+10]
								bool flag17 = ((HashSet<System.__Canon>)(object)currentLobbyPeers2).Add((System.__Canon)0);
								continue;
							}
							goto IL_0b1e;
						}
						// not recovered: Method not found @277284C
						hashSet = null;
						obj14 = 0;
						obj10 = 0;
						enumerator = enumerator3;
						enumerator4 = enumerator3;
						enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
						num = unchecked((nint)null);
						object obj15 = (object)(&enumerator);
						obj16 = 5;
						hashSet2 = hashSet3;
						goto IL_1053;
					}
				}
			}
		}
		goto IL_0b08;
		IL_0af2:
		NullReferenceException ex = new NullReferenceException();
		obj8 = obj9;
		goto IL_0b08;
		IL_0ac0:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0ace;
		IL_1044:
		// not recovered: Method not found @15D4A5C
		goto IL_0d7e;
		IL_0ace:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0adc;
		IL_1053:
		bool flag18 = obj14 == null;
		object obj17 = !flag18;
		HashSet<System.__Canon> hashSet4 = default;
		bool flag22 = default;
		object obj24 = default;
		object obj21;
		if (obj17 == null)
		{
			object obj18 = obj16 - 5;
			if ((nint)obj16 != 5)
			{
				bool flag19 = obj16 == null;
				object obj19 = !flag19;
				if (obj19 != null)
				{
					return;
				}
			}
			// not recovered: Unmanaged memory load: [3CE2490]
			object obj20 = 0;
			obj12 = obj20;
			// not recovered: Method not found @1E70E28
			bool flag20 = hashSet4 == null;
			obj8 = obj14;
			num = (nint)hashSet2;
			if (flag20)
			{
				goto IL_0b08;
			}
			nint num3 = (nint)hashSet4;
			// not recovered: Unmanaged memory load: [3CD89B0]
			obj21 = 0;
			// not recovered: Unmanaged memory load: [v588 @ X8_v9 (Il2CppClass<System.Collections.Generic.HashSet`1<System.__Canon>>)+126]
			object obj22 = 0;
			// not recovered: Unmanaged memory load: [v588 @ X8_v9 (Il2CppClass<System.Collections.Generic.HashSet`1<System.__Canon>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_0646;
			}
			// not recovered: Unmanaged memory load: [v588 @ X8_v9 (Il2CppClass<System.Collections.Generic.HashSet`1<System.__Canon>>)+90]
			object obj23 = (nint)0 + (nint)8;
			bool flag21 = flag22;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v679 @ X10_v33-8]
				obj24 = 0;
				// not recovered: Unmanaged memory load: [v679 @ X10_v33-8]
				obj18 = 0 - obj21;
				// not recovered: Unmanaged memory load: [v679 @ X10_v33-8]
				if (0 == (nint)obj21)
				{
					break;
				}
				obj22--;
				obj18 = obj22 - 1;
				bool flag23 = obj18 == null;
				obj21 = obj23 + 16;
				flag22 = (nint)obj22 != 1;
				flag21 = flag22;
				obj23 = obj21;
				if (flag22)
				{
					continue;
				}
				goto IL_0646;
			}
			object obj25 = num3 + obj23;
			object obj26 = obj25 + 304;
			flag22 = flag21;
			obj21 = obj23;
			goto IL_0e70;
		}
		// not recovered: Method not found @186C100
		goto IL_0d70;
		IL_0646:
		// not recovered: Method not found @186D9C8
		obj12 = 0;
		goto IL_0e70;
		IL_0b08:
		NullReferenceException ex4 = new NullReferenceException();
		obj14 = obj8;
		goto IL_0b1e;
		IL_0a5e:
		NullReferenceException ex5 = new NullReferenceException();
		HashSet<System.__Canon> hashSet5 = default;
		hashSet = hashSet5;
		obj9 = 0;
		obj10 = 0;
		enumerator3 = (List<System.__Canon>.Enumerator)(&hashSet);
		System.__Canon _Canon;
		handle = (Handle)(object)_Canon;
		goto IL_0a96;
		IL_0a96:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0aa4;
		IL_0d7e:
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0d70:
		OutOfMemoryException ex7 = new OutOfMemoryException();
		// not recovered: Method not found @15D4AE8
		NullReferenceException ex8 = (NullReferenceException)(object)ex7;
		goto IL_0d7e;
		IL_1092:
		object obj27;
		obj12 = obj27;
		enumerator3 = (List<System.__Canon>.Enumerator)(&hashSet);
		goto IL_0d70;
		IL_10cb:
		// not recovered: Unmanaged memory load: [v1161 @ X0_v22+8]
		num = 0;
		// not recovered: Indirect call: [v1161 @ X0_v22] (should have been resolved before IL gen)
		goto IL_1092;
		IL_0d0a:
		// not recovered: Method not found @186D9C8
		obj27 = 0;
		goto IL_10cb;
		IL_0aa4:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_0ab2;
		IL_0b1e:
		NullReferenceException ex10 = new NullReferenceException();
		flag22 = num != 2;
		object obj28;
		if (!flag22)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj14 = 1;
			obj28 = obj10;
		}
		else
		{
			flag22 = num != 1;
			ex8 = ex10;
			if (flag22)
			{
				goto IL_1044;
			}
			// not recovered: Method not found @3AE3D70
			object obj29 = default;
			obj28 = obj29;
			// not recovered: Method not found @3AE3D80
			obj10 = obj29;
		}
		// not recovered: Method not found @277284C
		bool flag24 = obj28 == null;
		object obj30 = !flag24;
		if (obj30 == null)
		{
			num = unchecked((nint)null);
			object obj15 = enumerator3;
			obj16 = 0;
			goto IL_1053;
		}
		OutOfMemoryException ex11 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex8 = (NullReferenceException)(object)ex11;
		goto IL_1044;
		IL_0ab2:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_0ac0;
		IL_0adc:
		NullReferenceException ex13 = new NullReferenceException();
		num = (nint)handle;
		goto IL_0af2;
		IL_0e70:
		// not recovered: Unmanaged memory load: [v765 @ X0_v11+8]
		_Canon = (System.__Canon)0;
		// not recovered: Indirect call: [v765 @ X0_v11] (should have been resolved before IL gen)
		bool flag25 = hashSet5 == null;
		hashSet2 = hashSet4;
		if (flag25)
		{
			goto IL_0a5e;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj31 = 0;
		// not recovered: Unmanaged memory load: [3CD89B8]
		obj4 = 0;
		// not recovered: Unmanaged memory load: [3CE24A8]
		obj7 = 0;
		object obj32 = obj24;
		object obj33 = obj21;
		obj27 = obj12;
		HashSet<System.__Canon> hashSet6 = hashSet5;
		object obj39 = default;
		HashSet<System.__Canon> hashSet7 = default;
		while (true)
		{
			nint num4 = (nint)hashSet6;
			// not recovered: Unmanaged memory load: [v883 @ X8_v15 (Il2CppClass<System.Collections.Generic.HashSet`1<System.__Canon>>)+126]
			object obj34 = 0;
			// not recovered: Unmanaged memory load: [v883 @ X8_v15 (Il2CppClass<System.Collections.Generic.HashSet`1<System.__Canon>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_0776;
			}
			// not recovered: Unmanaged memory load: [v883 @ X8_v15 (Il2CppClass<System.Collections.Generic.HashSet`1<System.__Canon>>)+90]
			object obj35 = (nint)0 + (nint)8;
			bool flag26 = flag22;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v983 @ X10_v28-8]
				obj32 = 0;
				// not recovered: Unmanaged memory load: [v983 @ X10_v28-8]
				object obj18 = 0 - obj31;
				// not recovered: Unmanaged memory load: [v983 @ X10_v28-8]
				if (0 == (nint)obj31)
				{
					break;
				}
				obj34--;
				obj18 = obj34 - 1;
				bool flag23 = obj18 == null;
				obj33 = obj35 + 16;
				flag22 = (nint)obj34 != 1;
				flag26 = flag22;
				obj35 = obj33;
				if (flag22)
				{
					continue;
				}
				goto IL_0776;
			}
			object obj36 = num4 + obj35;
			object obj37 = obj36 + 304;
			flag22 = flag26;
			obj33 = obj35;
			goto IL_0eff;
			IL_0eff:
			// not recovered: Unmanaged memory load: [v1011 @ X0_v17+8]
			num = 0;
			// not recovered: Indirect call: [v1011 @ X0_v17] (should have been resolved before IL gen)
			object obj38 = obj39 & 1;
			if (obj38 == null)
			{
				break;
			}
			bool flag27 = hashSet5 == null;
			obj24 = obj32;
			hashSet = hashSet5;
			obj21 = obj33;
			obj12 = obj27;
			obj9 = 0;
			obj10 = 0;
			enumerator3 = (List<System.__Canon>.Enumerator)(&hashSet);
			// not recovered: Unmanaged memory load: [v1011 @ X0_v17+8]
			handle = (Handle)0;
			hashSet2 = hashSet5;
			if (flag27)
			{
				goto IL_0aa4;
			}
			nint num5 = (nint)hashSet5;
			// not recovered: Unmanaged memory load: [v1018 @ X8_v25 (Il2CppClass<System.Collections.Generic.HashSet`1<System.__Canon>>)+126]
			object obj40 = 0;
			// not recovered: Unmanaged memory load: [v1018 @ X8_v25 (Il2CppClass<System.Collections.Generic.HashSet`1<System.__Canon>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_08fd;
			}
			// not recovered: Unmanaged memory load: [v1018 @ X8_v25 (Il2CppClass<System.Collections.Generic.HashSet`1<System.__Canon>>)+90]
			object obj41 = (nint)0 + (nint)8;
			bool flag28 = flag22;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1109 @ X10_v23-8]
				obj32 = 0;
				// not recovered: Unmanaged memory load: [v1109 @ X10_v23-8]
				object obj18 = 0 - obj4;
				// not recovered: Unmanaged memory load: [v1109 @ X10_v23-8]
				if (0 == (nint)obj4)
				{
					break;
				}
				obj40--;
				obj18 = obj40 - 1;
				bool flag23 = obj18 == null;
				obj33 = obj41 + 16;
				flag22 = (nint)obj40 != 1;
				flag28 = flag22;
				obj41 = obj33;
				if (flag22)
				{
					continue;
				}
				goto IL_08fd;
			}
			object obj42 = num5 + obj41;
			object obj43 = obj42 + 304;
			flag22 = flag28;
			obj33 = obj41;
			obj12 = obj27;
			goto IL_0f94;
			IL_0f94:
			// not recovered: Unmanaged memory load: [v1153 @ X0_v28+8]
			handle = (Handle)0;
			// not recovered: Indirect call: [v1153 @ X0_v28] (should have been resolved before IL gen)
			bool flag29 = AntiCheatManager == null;
			obj24 = obj32;
			hashSet = hashSet5;
			obj21 = obj33;
			obj9 = 0;
			obj10 = 0;
			enumerator3 = (List<System.__Canon>.Enumerator)(&hashSet);
			hashSet2 = hashSet7;
			if (!flag29)
			{
				bool flag30 = AntiCheatManager.UnregisterPeer((ProductUserId)(object)hashSet7);
				bool flag31 = !flag30;
				_Canon = (System.__Canon)(object)hashSet7;
				if (!flag31)
				{
					bool flag32 = CurrentLobbyPeers == null;
					obj24 = obj32;
					hashSet = hashSet5;
					obj21 = obj33;
					obj9 = 0;
					obj10 = 0;
					enumerator3 = (List<System.__Canon>.Enumerator)(&hashSet);
					handle = (Handle)(object)hashSet7;
					hashSet2 = hashSet7;
					if (flag32)
					{
						goto IL_0adc;
					}
					obj12 = obj7;
					bool flag33 = ((HashSet<System.__Canon>)(object)CurrentLobbyPeers).Remove((System.__Canon)(object)hashSet7);
					_Canon = (System.__Canon)(object)hashSet7;
				}
				bool flag34 = hashSet5 == null;
				object obj44 = !flag34;
				obj24 = obj32;
				obj21 = obj33;
				hashSet2 = hashSet5;
				obj27 = obj12;
				hashSet6 = hashSet5;
				if (obj44 != null)
				{
					continue;
				}
				goto IL_0a5e;
			}
			goto IL_0ab2;
			IL_08fd:
			// not recovered: Method not found @186D9C8
			obj12 = 0;
			goto IL_0f94;
			IL_0776:
			// not recovered: Method not found @186D9C8
			obj27 = 0;
			goto IL_0eff;
		}
		object obj45 = (object)(&hashSet);
		object obj46 = obj45;
		if (obj45 == null)
		{
			goto IL_1092;
		}
		object obj47 = obj46;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj48 = 0;
		// not recovered: Unmanaged memory load: [v1023 @ X8_v21+126]
		object obj49 = 0;
		// not recovered: Unmanaged memory load: [v1023 @ X8_v21+126]
		if ((nint)0 == 0)
		{
			goto IL_0d0a;
		}
		// not recovered: Unmanaged memory load: [v1023 @ X8_v21+90]
		object obj50 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1130 @ X10_v17-8]
			if (0 == (nint)obj48)
			{
				break;
			}
			obj49--;
			obj50 += 16;
			if ((nint)obj49 != 1)
			{
				continue;
			}
			goto IL_0d0a;
		}
		object obj51 = obj47 + obj50;
		object obj52 = obj51 + 304;
		goto IL_10cb;
	}

	[Token(Token = "0x6000083")]
	[Address(RVA = "0x1BF68B4", Offset = "0x1BF28B4", Length = "0x2E8")]
	private unsafe void OnLobbyChanged(object sender, EOSLobbyManager.LobbyChangeEventArgs args)
	{
		Predicate<System.__Canon> predicate = (Predicate<System.__Canon>)(this + 32);
		// not recovered: Unmanaged memory load: [v177 @ X21_v7 (System.Predicate`1<System.__Canon>)-10]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v177 @ X21_v7 (System.Predicate`1<System.__Canon>)-10]
		bool flag = (nint)0 == 0;
		ProductUserId productUserId2 = default;
		ProductUserId productUserId = productUserId2;
		HashSet<System.__Canon>.Enumerator enumerator = (HashSet<System.__Canon>.Enumerator)0;
		object obj3 = default;
		object obj9 = default;
		NullReferenceException ex4 = default;
		object obj7 = default;
		NullReferenceException ex5;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v48 @ X8_v3+10]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v48 @ X8_v3+10]
			bool flag2 = (nint)0 == 0;
			productUserId = productUserId2;
			enumerator = (HashSet<System.__Canon>.Enumerator)0;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v48 @ X8_v3+10]
				obj3 = (nint)0 + (nint)16;
				bool flag3 = string.IsNullOrEmpty((string)obj3);
				bool flag4 = !flag3;
				object obj4 = obj3;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CE0FF0]
					object obj5 = 0;
					object obj6 = obj5;
					// not recovered: Unmanaged memory load: [v209 @ X8_v27+98]
					obj4 = 0;
				}
				predicate = (Predicate<System.__Canon>)obj4;
				// not recovered: Method not found @1833880
				if (!((string)(object)predicate != (string)(object)predicate))
				{
					return;
				}
				EOSAntiCheatClientManager antiCheatManager = AntiCheatManager;
				bool flag5 = AntiCheatManager == null;
				productUserId = productUserId2;
				enumerator = (HashSet<System.__Canon>.Enumerator)0;
				EOSLobbyManager.LobbyChangeEventArgs e = null;
				obj7 = predicate;
				if (!flag5)
				{
					if (~(antiCheatManager.SessionActive ? 1u : 0u) == 0)
					{
						AntiCheatManager.EndSession();
					}
					bool flag6 = CurrentLobbyPeers == null;
					productUserId = productUserId2;
					enumerator = (HashSet<System.__Canon>.Enumerator)0;
					e = null;
					obj7 = predicate;
					if (!flag6)
					{
						HashSet<System.__Canon>.Enumerator enumerator2 = ((HashSet<System.__Canon>)(object)CurrentLobbyPeers).GetEnumerator();
						// not recovered: Unmanaged memory load: [3CE24B0]
						predicate = (Predicate<System.__Canon>)0;
						// not recovered: Unmanaged memory load: [3CE24A8]
						object obj8 = 0;
						e = null;
						HashSet<System.__Canon>.Enumerator enumerator3 = default;
						NullReferenceException ex3;
						HashSet<System.__Canon>.Enumerator enumerator4;
						while (true)
						{
							obj7 = predicate;
							if (!enumerator.MoveNext())
							{
								break;
							}
							if (AntiCheatManager != null)
							{
								if (!AntiCheatManager.UnregisterPeer(productUserId2))
								{
									continue;
								}
								bool flag7 = CurrentLobbyPeers == null;
								obj7 = productUserId2;
								if (!flag7)
								{
									e = (EOSLobbyManager.LobbyChangeEventArgs)obj8;
									bool flag8 = ((HashSet<System.__Canon>)(object)CurrentLobbyPeers).Remove((System.__Canon)(object)productUserId2);
									continue;
								}
							}
							else
							{
								NullReferenceException ex = new NullReferenceException();
							}
							NullReferenceException ex2 = new NullReferenceException();
							productUserId = null;
							obj9 = 0;
							enumerator = enumerator3;
							ex3 = (NullReferenceException)(&enumerator);
							enumerator4 = enumerator3;
							ex4 = (NullReferenceException)(&enumerator);
							goto IL_04b1;
						}
						// not recovered: Method not found @2771C34
						productUserId = null;
						obj9 = 0;
						enumerator = enumerator3;
						ex3 = (NullReferenceException)(&enumerator);
						enumerator4 = enumerator3;
						ex4 = (NullReferenceException)(&enumerator);
						obj7 = null;
						ex5 = (NullReferenceException)(&enumerator);
						goto IL_028c;
					}
				}
			}
		}
		goto IL_04b1;
		IL_028c:
		bool flag9 = (object)productUserId == null;
		object obj10 = !flag9;
		if (obj10 == null)
		{
			OnLobbyUpdated();
			bool flag10 = string.IsNullOrEmpty((string)obj3);
			bool flag11 = !flag10;
			object obj11 = !flag11;
			if (obj11 != null)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CE24C8]
			obj3 = 0;
			object obj12 = obj3;
			// not recovered: Unmanaged memory load: [v402 @ X0_v28+98]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v404 @ X8_v13+8]
			predicate = (Predicate<System.__Canon>)0;
			// not recovered: Unmanaged memory load: [v404 @ X8_v13+8]
			bool flag12 = (nint)0 == 0;
			object obj14 = !flag12;
			obj7 = null;
			if (obj14 == null)
			{
				// not recovered: Unmanaged memory load: [3CE24B8]
				object obj15 = 0;
				object obj2 = obj13;
				object obj16 = default;
				Predicate<System.__Canon> predicate2 = new Predicate<System.__Canon>(obj13, (IntPtr)obj16);
				// not recovered: Unmanaged memory load: [3CE24C0]
				obj16 = 0;
				object obj17 = obj3;
				// not recovered: Unmanaged memory load: [v427 @ X8_v18+98]
				NullReferenceException ex3 = (NullReferenceException)0;
				// not recovered: Unmanaged memory load: [v427 @ X8_v18+98]
				object obj18 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				predicate = predicate2;
				EOSLobbyManager.LobbyChangeEventArgs e = (EOSLobbyManager.LobbyChangeEventArgs)obj16;
				obj7 = predicate2;
			}
			// not recovered: Unmanaged memory load: [v130 @ X22_v6 (System.Object)+78]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v130 @ X22_v6 (System.Object)+78]
				System.__Canon _Canon = ((List<System.__Canon>)0).Find(predicate);
				if (_Canon == null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [v306 @ X0_v31 (System.__Canon)+41]
				if ((nint)0 == 0)
				{
					return;
				}
				bool flag13 = AntiCheatManager == null;
				EOSLobbyManager.LobbyChangeEventArgs e = null;
				obj7 = predicate;
				if (!flag13)
				{
					AntiCheatManager.BeginSession();
					return;
				}
			}
			goto IL_04b1;
		}
		goto IL_04bf;
		IL_06dc:
		// not recovered: Method not found @15D4FDC
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_04bf:
		// not recovered: Method not found @186C100
		object obj19;
		OutOfMemoryException ex6;
		if ((nint)obj7 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			productUserId = (ProductUserId)1;
			obj19 = obj9;
		}
		else
		{
			bool flag14 = (nint)obj7 != 1;
			OutOfMemoryException ex7 = default;
			ex6 = ex7;
			if (flag14)
			{
				goto IL_06dc;
			}
			// not recovered: Method not found @3AE3D70
			object obj20 = default;
			obj19 = obj20;
			// not recovered: Method not found @3AE3D80
			obj9 = obj20;
		}
		// not recovered: Method not found @2771C34
		bool flag15 = obj19 == null;
		obj7 = null;
		ex5 = ex4;
		if (flag15)
		{
			goto IL_028c;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		obj7 = null;
		ex6 = ex8;
		goto IL_06dc;
		IL_04b1:
		ex5 = new NullReferenceException();
		goto IL_04bf;
	}
}
