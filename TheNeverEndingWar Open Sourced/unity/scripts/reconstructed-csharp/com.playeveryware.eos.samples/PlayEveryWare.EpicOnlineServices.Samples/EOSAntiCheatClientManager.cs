using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.AntiCheatClient;
using Epic.OnlineServices.AntiCheatCommon;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Platform;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000012")]
public class EOSAntiCheatClientManager : IEOSSubManager, IConnectInterfaceEventListener, IEOSOnConnectLogin, IEOSOnConnectLogout, IAuthInterfaceEventListener, IEOSOnAuthLogin, IEOSOnAuthLogout
{
	[Token(Token = "0x2000013")]
	public delegate void OnAntiCheatClientCallback(Result result);

	[Token(Token = "0x4000036")]
	[FieldOffset(Offset = "0x10")]
	private AntiCheatClientInterface AntiCheatHandle;

	[Token(Token = "0x4000037")]
	[FieldOffset(Offset = "0x18")]
	private ConnectInterface ConnectHandle;

	[Token(Token = "0x4000038")]
	public const bool PeerToPeerMode = true;

	[Token(Token = "0x4000039")]
	[FieldOffset(Offset = "0x20")]
	private Epic.OnlineServices.Connect.IdToken? LocalUserIdToken;

	[Token(Token = "0x400003A")]
	[FieldOffset(Offset = "0x38")]
	private bool SessionActive;

	[Token(Token = "0x400003B")]
	[FieldOffset(Offset = "0x40")]
	private List<ProductUserId> RegisteredPeerList;

	[Token(Token = "0x400003C")]
	[FieldOffset(Offset = "0x48")]
	private Dictionary<ProductUserId, int> RegisteredPeerMapping;

	[Token(Token = "0x400003D")]
	[FieldOffset(Offset = "0x50")]
	private List<OnClientIntegrityViolatedCallback> ClientIntegrityViolatedCallbacks;

	[Token(Token = "0x400003E")]
	[FieldOffset(Offset = "0x58")]
	private List<OnMessageToPeerCallback> MessageToPeerCallbacks;

	[Token(Token = "0x400003F")]
	[FieldOffset(Offset = "0x60")]
	private List<OnPeerAuthStatusChangedCallback> PeerAuthStatusChangedCallbacks;

	[Token(Token = "0x4000040")]
	[FieldOffset(Offset = "0x68")]
	private List<OnPeerActionRequiredCallback> PeerActionRequiredCallbacks;

	[Token(Token = "0x6000046")]
	[Address(RVA = "0x1BF0488", Offset = "0x1BEC488", Length = "0x5E4")]
	public unsafe EOSAntiCheatClientManager()
	{
		if (EOSManager.Instance != null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v272 @ X0_v13+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v192 @ X8_v9+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v192 @ X8_v9+38]
				AntiCheatClientInterface antiCheatClientInterface = ((PlatformInterface)0).GetAntiCheatClientInterface();
				object obj4 = this + 16;
				obj4 = antiCheatClientInterface;
				// not recovered: Method not found @1833880
				if (EOSManager.Instance != null)
				{
					object obj5 = obj;
					// not recovered: Unmanaged memory load: [v380 @ X0_v23+98]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [v193 @ X8_v13+38]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [3CD8930]
						object obj7 = 0;
						// not recovered: Unmanaged memory load: [v193 @ X8_v13+38]
						ConnectInterface connectInterface = ((PlatformInterface)0).GetConnectInterface();
						object obj8 = this + 24;
						obj8 = connectInterface;
						// not recovered: Method not found @1833880
						List<System.__Canon> list = new List<System.__Canon>();
						object obj9 = this + 64;
						obj9 = list;
						// not recovered: Method not found @1833880
						List<System.__Canon> list2 = (List<System.__Canon>)obj9;
						if (obj9 != null)
						{
							// not recovered: Unmanaged memory load: [3CD8940]
							object obj10 = 0;
							System.__Canon[] items = list2._items;
							object obj11 = obj10;
							list2._version++;
							if (list2._items != null)
							{
								if ((object)(list2._size >= items.Length) == null)
								{
									list2._size++;
									if ((object)(list2._size >= items.Length) != null)
									{
										goto IL_05e8;
									}
									object obj12 = (object)(list2._items + list2._size) + 32;
									obj12 = 0;
									// not recovered: Method not found @1833880
								}
								else
								{
									// not recovered: Unmanaged memory load: [v160 @ X9_v5+38]
									object obj13 = 0;
									((List<System.__Canon>)obj9).AddWithResize((System.__Canon)null);
								}
								// not recovered: Unmanaged memory load: [3CE2090]
								object obj14 = 0;
								// not recovered: Unmanaged memory load: [3CE20F0]
								object obj15 = 0;
								// not recovered: Unmanaged memory load: [3CE20E0]
								object obj16 = 0;
								// not recovered: Unmanaged memory load: [3CE20E8]
								object obj17 = 0;
								// not recovered: Unmanaged memory load: [3CE20D8]
								object obj18 = 0;
								Dictionary<System.__Canon, int> dictionary = new Dictionary<System.__Canon, int>();
								object obj19 = this + 72;
								obj19 = dictionary;
								// not recovered: Method not found @1833880
								List<System.__Canon> list3 = new List<System.__Canon>();
								object obj20 = this + 80;
								obj20 = list3;
								// not recovered: Method not found @1833880
								List<System.__Canon> list4 = new List<System.__Canon>();
								object obj21 = this + 88;
								obj21 = list4;
								// not recovered: Method not found @1833880
								List<System.__Canon> list5 = new List<System.__Canon>();
								object obj22 = this + 96;
								obj22 = list5;
								// not recovered: Method not found @1833880
								List<System.__Canon> list6 = new List<System.__Canon>();
								object obj23 = this + 104;
								obj23 = list6;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v497 @ X21_v11-58]
								if ((object)((Handle)0 == null) != null)
								{
									return;
								}
								// not recovered: Unmanaged memory load: [3CE20F8]
								object obj24 = 0;
								object obj25 = default;
								OnClientIntegrityViolatedCallback notificationFn = new OnClientIntegrityViolatedCallback(this, (IntPtr)obj25);
								// not recovered: Unmanaged memory load: [3CE2098]
								obj25 = 0;
								if ((object)AntiCheatHandle != null)
								{
									AddNotifyClientIntegrityViolatedOptions options = default;
									ulong num = AntiCheatHandle.AddNotifyClientIntegrityViolated(ref options, null, notificationFn);
									// not recovered: Unmanaged memory load: [3CE2100]
									object obj26 = 0;
									object obj27 = default;
									OnMessageToPeerCallback notificationFn2 = new OnMessageToPeerCallback(this, (IntPtr)obj27);
									// not recovered: Unmanaged memory load: [3CE20A0]
									obj27 = 0;
									if ((object)AntiCheatHandle != null)
									{
										AddNotifyMessageToPeerOptions options2 = default;
										ulong num2 = AntiCheatHandle.AddNotifyMessageToPeer(ref options2, null, notificationFn2);
										// not recovered: Unmanaged memory load: [3CE2110]
										object obj28 = 0;
										object obj29 = default;
										OnPeerAuthStatusChangedCallback notificationFn3 = new OnPeerAuthStatusChangedCallback(this, (IntPtr)obj29);
										// not recovered: Unmanaged memory load: [3CE20B0]
										obj29 = 0;
										if ((object)AntiCheatHandle != null)
										{
											AddNotifyPeerAuthStatusChangedOptions options3 = default;
											ulong num3 = AntiCheatHandle.AddNotifyPeerAuthStatusChanged(ref options3, null, notificationFn3);
											// not recovered: Unmanaged memory load: [3CE2108]
											object obj30 = 0;
											object obj31 = default;
											OnPeerActionRequiredCallback notificationFn4 = new OnPeerActionRequiredCallback(this, (IntPtr)obj31);
											// not recovered: Unmanaged memory load: [3CE20A8]
											obj31 = 0;
											if ((object)AntiCheatHandle != null)
											{
												AddNotifyPeerActionRequiredOptions options4 = default;
												ulong num4 = AntiCheatHandle.AddNotifyPeerActionRequired(ref options4, null, notificationFn4);
												if (EOSManager.Instance != null)
												{
													object obj32 = obj;
													// not recovered: Unmanaged memory load: [v569 @ X0_v82+98]
													object obj33 = 0;
													// not recovered: Unmanaged memory load: [v520 @ X8_v38+10]
													if ((Handle)0 != null)
													{
														GetLocalIdToken();
														object obj34 = default;
														VerifyIdToken((Epic.OnlineServices.Connect.IdToken?)(object)(&obj34));
													}
													return;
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
		NullReferenceException ex = new NullReferenceException();
		goto IL_05e8;
		IL_05e8:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000047")]
	[Address(RVA = "0x1BF0CC0", Offset = "0x1BECCC0", Length = "0x10")]
	public bool IsAntiCheatAvailable()
	{
		return AntiCheatHandle != null;
	}

	[Token(Token = "0x6000048")]
	[Address(RVA = "0x1BF0CD0", Offset = "0x1BECCD0", Length = "0x38")]
	public unsafe void OnConnectLogin(Epic.OnlineServices.Connect.LoginCallbackInfo loginCallbackInfo)
	{
		GetLocalIdToken();
		object obj = default;
		VerifyIdToken((Epic.OnlineServices.Connect.IdToken?)(object)(&obj));
	}

	[Token(Token = "0x6000049")]
	[Address(RVA = "0x1BF0D08", Offset = "0x1BECD08", Length = "0x38")]
	public unsafe void OnAuthLogin(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo)
	{
		GetLocalIdToken();
		object obj = default;
		VerifyIdToken((Epic.OnlineServices.Connect.IdToken?)(object)(&obj));
	}

	[Token(Token = "0x600004A")]
	[Address(RVA = "0x1BF0D40", Offset = "0x1BECD40", Length = "0xC")]
	public void OnConnectLogout(Epic.OnlineServices.Connect.LogoutCallbackInfo logoutCallbackInfo)
	{
		LocalUserIdToken = (Epic.OnlineServices.Connect.IdToken?)(object)0;
		_ = 0;
		_ = 0;
	}

	[Token(Token = "0x600004B")]
	[Address(RVA = "0x1BF0D4C", Offset = "0x1BECD4C", Length = "0xC")]
	public void OnAuthLogout(Epic.OnlineServices.Auth.LogoutCallbackInfo logoutCallbackInfo)
	{
		LocalUserIdToken = (Epic.OnlineServices.Connect.IdToken?)(object)0;
		_ = 0;
		_ = 0;
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x1BF0D58", Offset = "0x1BECD58", Length = "0x24C")]
	private unsafe void OnClientIntegrityViolated(ref OnClientIntegrityViolatedCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE2138]
		Utf8String utf8String = (Utf8String)0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Method not found @1833988
		object[] array = default;
		bool flag = array == null;
		AntiCheatClientViolationType antiCheatClientViolationType = default;
		object[] array2 = (object[])(&antiCheatClientViolationType);
		object obj2 = 66658304;
		if (flag)
		{
			goto IL_02dc;
		}
		object[] array3 = default;
		bool flag2 = array3 == null;
		array2 = (object[])(&antiCheatClientViolationType);
		IndexOutOfRangeException ex = default;
		object[] array4;
		if (!flag2)
		{
			nint num = (nint)array;
			// not recovered: Unmanaged memory load: [v101 @ X8_v22 (Il2CppClass<System.Object[]>)+40]
			array2 = (object[])0;
			// not recovered: Method not found @1833984
			bool flag3 = ex == null;
			// not recovered: Unmanaged memory load: [v101 @ X8_v22 (Il2CppClass<System.Object[]>)+40]
			array4 = (object[])0;
			utf8String = (Utf8String)(object)array3;
			obj2 = 66658304;
			if (flag3)
			{
				goto IL_0300;
			}
		}
		bool flag4 = array.Length == 0;
		utf8String = (Utf8String)(object)array3;
		obj2 = 66658304;
		object obj7 = default;
		object obj8 = default;
		ArgumentNullException ex2;
		object obj9;
		if (!flag4)
		{
			object obj3 = array + 32;
			obj3 = array3;
			// not recovered: Method not found @1833880
			utf8String = data.ViolationMessage__BackingField;
			bool flag5 = (object)data.ViolationMessage__BackingField == null;
			array2 = array3;
			if (!flag5)
			{
				nint num2 = (nint)array;
				// not recovered: Unmanaged memory load: [v146 @ X8_v21 (Il2CppClass<System.Object[]>)+40]
				array2 = (object[])0;
				// not recovered: Method not found @1833984
				bool flag6 = ex == null;
				// not recovered: Unmanaged memory load: [v146 @ X8_v21 (Il2CppClass<System.Object[]>)+40]
				array4 = (object[])0;
				obj2 = 66658304;
				if (flag6)
				{
					goto IL_0300;
				}
			}
			object obj4 = array.Length & 0xFFFFFFFEL;
			bool flag7 = obj4 == null;
			obj2 = 66658304;
			if (!flag7)
			{
				// not recovered: Unmanaged memory load: [3CE2140]
				obj2 = 0;
				object obj5 = array + 40;
				obj5 = utf8String;
				// not recovered: Method not found @1833880
				Debug.LogErrorFormat((string)obj2, array);
				bool flag8 = ClientIntegrityViolatedCallbacks == null;
				nint num3 = unchecked((nint)null);
				array2 = array;
				if (!flag8)
				{
					List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)ClientIntegrityViolatedCallbacks).GetEnumerator();
					num3 = unchecked((nint)null);
					List<System.__Canon>.Enumerator enumerator2 = default;
					while (enumerator2.MoveNext())
					{
						object obj6 = 0;
					}
					// not recovered: Method not found @277284C
					obj7 = 0;
					obj8 = 0;
					antiCheatClientViolationType = (AntiCheatClientViolationType)(int)(&enumerator2);
					obj9 = 0;
					ex2 = (ArgumentNullException)(&enumerator2);
					goto IL_02b3;
				}
				goto IL_02dc;
			}
		}
		goto IL_02ea;
		IL_04a6:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_02ea:
		ex = new IndexOutOfRangeException();
		array4 = array2;
		goto IL_0300;
		IL_02dc:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_02ea;
		IL_0300:
		// not recovered: Method not found @1833D8C
		ex2 = new ArgumentNullException();
		antiCheatClientViolationType = data.ViolationType__BackingField;
		obj9 = 0;
		goto IL_032e;
		IL_032e:
		// not recovered: Method not found @186C100
		object obj10;
		OutOfMemoryException ex4;
		if ((nint)obj9 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj7 = 1;
			obj10 = obj8;
		}
		else
		{
			bool flag9 = (nint)obj9 != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag9)
			{
				goto IL_04a6;
			}
			// not recovered: Method not found @3AE3D70
			object obj11 = default;
			obj10 = obj11;
			// not recovered: Method not found @3AE3D80
			obj8 = obj11;
		}
		// not recovered: Method not found @277284C
		bool flag10 = obj10 == null;
		obj9 = 0;
		ex2 = (ArgumentNullException)antiCheatClientViolationType;
		if (flag10)
		{
			goto IL_02b3;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		obj9 = 0;
		ex4 = ex6;
		goto IL_04a6;
		IL_02b3:
		bool flag11 = obj7 == null;
		object obj12 = !flag11;
		if (obj12 == null)
		{
			return;
		}
		goto IL_032e;
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x1BF0FA4", Offset = "0x1BECFA4", Length = "0xB4")]
	public void AddNotifyClientIntegrityViolated(OnClientIntegrityViolatedCallback Callback)
	{
		List<System.__Canon> clientIntegrityViolatedCallbacks = (List<System.__Canon>)(object)ClientIntegrityViolatedCallbacks;
		if (ClientIntegrityViolatedCallbacks != null)
		{
			System.__Canon[] items = clientIntegrityViolatedCallbacks._items;
			int version = clientIntegrityViolatedCallbacks._version + 1;
			clientIntegrityViolatedCallbacks._version = version;
			if (clientIntegrityViolatedCallbacks._items != null)
			{
				bool flag = clientIntegrityViolatedCallbacks._size < items.Length;
				object obj = !flag;
				if (obj == null)
				{
					int size = clientIntegrityViolatedCallbacks._size + 1;
					clientIntegrityViolatedCallbacks._size = size;
					bool flag2 = clientIntegrityViolatedCallbacks._size < items.Length;
					object obj2 = !flag2;
					if (obj2 == null)
					{
						object obj3 = clientIntegrityViolatedCallbacks._items + clientIntegrityViolatedCallbacks._size;
						object obj4 = obj3 + 32;
						obj4 = Callback;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_0129;
				}
				((List<System.__Canon>)(object)ClientIntegrityViolatedCallbacks).AddWithResize((System.__Canon)(object)Callback);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0129;
		IL_0129:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x1BF1058", Offset = "0x1BED058", Length = "0x58")]
	public void RemoveNotifyClientIntegrityViolated(OnClientIntegrityViolatedCallback Callback)
	{
		bool flag = ((List<System.__Canon>)(object)ClientIntegrityViolatedCallbacks).Remove((System.__Canon)(object)Callback);
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0x1BF10B0", Offset = "0x1BED0B0", Length = "0x178")]
	private unsafe void OnMessageToPeer(ref OnMessageToClientCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CE2158]
		object message = 0;
		Debug.Log(message);
		object obj2 = default;
		object obj3 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		object obj4;
		if (MessageToPeerCallbacks != null)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)MessageToPeerCallbacks).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator2 = default;
			while (enumerator2.MoveNext())
			{
				object obj = 0;
			}
			// not recovered: Method not found @277284C
			obj2 = 0;
			obj3 = 0;
			ex = (NullReferenceException)(&enumerator2);
			obj4 = 0;
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_0099;
		}
		ex2 = new NullReferenceException();
		obj4 = 0;
		goto IL_00d9;
		IL_0099:
		bool flag = obj2 == null;
		object obj5 = !flag;
		if (obj5 == null)
		{
			return;
		}
		goto IL_00d9;
		IL_0224:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_00d9:
		// not recovered: Method not found @186C100
		object obj6;
		OutOfMemoryException ex3;
		if ((nint)obj4 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
			obj6 = obj3;
		}
		else
		{
			bool flag2 = (nint)obj4 != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag2)
			{
				goto IL_0224;
			}
			// not recovered: Method not found @3AE3D70
			object obj7 = default;
			obj6 = obj7;
			// not recovered: Method not found @3AE3D80
			obj3 = obj7;
		}
		// not recovered: Method not found @277284C
		bool flag3 = obj6 == null;
		obj4 = 0;
		ex2 = ex;
		if (flag3)
		{
			goto IL_0099;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		obj4 = 0;
		ex3 = ex5;
		goto IL_0224;
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0x1BF1228", Offset = "0x1BED228", Length = "0xB4")]
	public void AddNotifyToMessageToPeer(OnMessageToPeerCallback Callback)
	{
		List<System.__Canon> messageToPeerCallbacks = (List<System.__Canon>)(object)MessageToPeerCallbacks;
		if (MessageToPeerCallbacks != null)
		{
			System.__Canon[] items = messageToPeerCallbacks._items;
			int version = messageToPeerCallbacks._version + 1;
			messageToPeerCallbacks._version = version;
			if (messageToPeerCallbacks._items != null)
			{
				bool flag = messageToPeerCallbacks._size < items.Length;
				object obj = !flag;
				if (obj == null)
				{
					int size = messageToPeerCallbacks._size + 1;
					messageToPeerCallbacks._size = size;
					bool flag2 = messageToPeerCallbacks._size < items.Length;
					object obj2 = !flag2;
					if (obj2 == null)
					{
						object obj3 = messageToPeerCallbacks._items + messageToPeerCallbacks._size;
						object obj4 = obj3 + 32;
						obj4 = Callback;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_0129;
				}
				((List<System.__Canon>)(object)MessageToPeerCallbacks).AddWithResize((System.__Canon)(object)Callback);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0129;
		IL_0129:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0x1BF12DC", Offset = "0x1BED2DC", Length = "0x58")]
	public void RemoveNotifyMessageToPeer(OnMessageToPeerCallback Callback)
	{
		bool flag = ((List<System.__Canon>)(object)MessageToPeerCallbacks).Remove((System.__Canon)(object)Callback);
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0x1BF1334", Offset = "0x1BED334", Length = "0x168")]
	public unsafe void ReceiveMessageFromPeer(IntPtr PeerHandle, ArraySegment<byte> Data)
	{
		object obj2 = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
		// not recovered: Method not found @1833880
		bool flag = (object)AntiCheatHandle == null;
		object obj3 = 0;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			ReceiveMessageFromPeerOptions options = default;
			if (AntiCheatHandle.ReceiveMessageFromPeer(ref options) == Result.Success)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj5 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag2 = array == null;
			ArraySegment<byte> arraySegment = (ArraySegment<byte>)0;
			object obj6 = default;
			obj3 = (object)(&obj6);
			if (!flag2)
			{
				object obj7 = default;
				bool flag3 = obj7 == null;
				object obj8 = (object)(&obj6);
				if (!flag3)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v142 @ X8_v14 (Il2CppClass<System.Object[]>)+40]
					obj8 = 0;
					// not recovered: Method not found @1833984
					bool flag4 = ex == null;
					arraySegment = (ArraySegment<byte>)0;
					// not recovered: Unmanaged memory load: [v142 @ X8_v14 (Il2CppClass<System.Object[]>)+40]
					obj3 = 0;
					if (flag4)
					{
						goto IL_01ad;
					}
				}
				bool flag5 = array.Length == 0;
				arraySegment = (ArraySegment<byte>)0;
				obj3 = obj8;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [3CE2170]
					object format = 0;
					object obj9 = array + 32;
					obj9 = obj7;
					// not recovered: Method not found @1833880
					Debug.LogErrorFormat((string)format, array);
					return;
				}
				goto IL_019f;
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_019f;
		IL_019f:
		ex = new IndexOutOfRangeException();
		goto IL_01ad;
		IL_01ad:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0x1BF149C", Offset = "0x1BED49C", Length = "0x27C")]
	private unsafe void OnPeerAuthStatusChanged(ref OnClientAuthStatusChangedCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		IntPtr intPtr = default;
		int num = intPtr.ToInt32();
		// not recovered: Unmanaged memory load: [3CD4FE0]
		object obj2 = 0;
		// not recovered: Method not found @1833988
		object[] array = default;
		bool flag = array == null;
		int num2 = default;
		object[] array2 = (object[])(&num2);
		if (flag)
		{
			goto IL_02cc;
		}
		object obj3 = default;
		bool flag2 = obj3 == null;
		array2 = (object[])(&num2);
		IndexOutOfRangeException ex = default;
		object[] array3;
		if (!flag2)
		{
			nint num3 = (nint)array;
			// not recovered: Unmanaged memory load: [v110 @ X8_v26 (Il2CppClass<System.Object[]>)+40]
			array2 = (object[])0;
			// not recovered: Method not found @1833984
			bool flag3 = ex == null;
			// not recovered: Unmanaged memory load: [v110 @ X8_v26 (Il2CppClass<System.Object[]>)+40]
			array3 = (object[])0;
			if (flag3)
			{
				goto IL_02f0;
			}
		}
		object obj10 = default;
		object obj11 = default;
		ArgumentNullException ex2;
		object obj12;
		if (array.Length != 0)
		{
			// not recovered: Unmanaged memory load: [3CE2178]
			object obj4 = 0;
			object obj5 = array + 32;
			obj5 = obj3;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1833988
			object obj6 = default;
			bool flag4 = obj6 == null;
			AntiCheatCommonClientAuthStatus antiCheatCommonClientAuthStatus = default;
			array2 = (object[])(&antiCheatCommonClientAuthStatus);
			if (!flag4)
			{
				nint num4 = (nint)array;
				// not recovered: Unmanaged memory load: [v160 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
				array2 = (object[])0;
				// not recovered: Method not found @1833984
				bool flag5 = ex == null;
				// not recovered: Unmanaged memory load: [v160 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
				array3 = (object[])0;
				if (flag5)
				{
					goto IL_02f0;
				}
			}
			object obj7 = array.Length & 0xFFFFFFFEL;
			if (obj7 != null)
			{
				// not recovered: Unmanaged memory load: [3CE2180]
				obj4 = 0;
				object obj8 = array + 40;
				obj8 = obj6;
				// not recovered: Method not found @1833880
				Debug.LogFormat((string)obj4, array);
				bool flag6 = PeerAuthStatusChangedCallbacks == null;
				nint num5 = unchecked((nint)null);
				array2 = array;
				if (!flag6)
				{
					List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)PeerAuthStatusChangedCallbacks).GetEnumerator();
					num5 = unchecked((nint)null);
					List<System.__Canon>.Enumerator enumerator2 = default;
					while (enumerator2.MoveNext())
					{
						object obj9 = 0;
					}
					// not recovered: Method not found @277284C
					obj10 = 0;
					obj11 = 0;
					num2 = (int)(&enumerator2);
					obj12 = 0;
					ex2 = (ArgumentNullException)(&enumerator2);
					goto IL_02a3;
				}
				goto IL_02cc;
			}
		}
		goto IL_02da;
		IL_0485:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_02da:
		ex = new IndexOutOfRangeException();
		array3 = array2;
		goto IL_02f0;
		IL_02cc:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_02da;
		IL_02f0:
		// not recovered: Method not found @1833D8C
		ex2 = new ArgumentNullException();
		num2 = num;
		obj12 = 0;
		goto IL_0319;
		IL_0319:
		// not recovered: Method not found @186C100
		object obj13;
		OutOfMemoryException ex4;
		if ((nint)obj12 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj10 = 1;
			obj13 = obj11;
		}
		else
		{
			bool flag7 = (nint)obj12 != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag7)
			{
				goto IL_0485;
			}
			// not recovered: Method not found @3AE3D70
			object obj14 = default;
			obj13 = obj14;
			// not recovered: Method not found @3AE3D80
			obj11 = obj14;
		}
		// not recovered: Method not found @277284C
		bool flag8 = obj13 == null;
		obj12 = 0;
		ex2 = (ArgumentNullException)num2;
		if (flag8)
		{
			goto IL_02a3;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		obj12 = 0;
		ex4 = ex6;
		goto IL_0485;
		IL_02a3:
		bool flag9 = obj10 == null;
		object obj15 = !flag9;
		if (obj15 == null)
		{
			return;
		}
		goto IL_0319;
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0x1BF1718", Offset = "0x1BED718", Length = "0xB4")]
	public void AddNotifyPeerAuthStatusChanged(OnPeerAuthStatusChangedCallback Callback)
	{
		List<System.__Canon> peerAuthStatusChangedCallbacks = (List<System.__Canon>)(object)PeerAuthStatusChangedCallbacks;
		if (PeerAuthStatusChangedCallbacks != null)
		{
			System.__Canon[] items = peerAuthStatusChangedCallbacks._items;
			int version = peerAuthStatusChangedCallbacks._version + 1;
			peerAuthStatusChangedCallbacks._version = version;
			if (peerAuthStatusChangedCallbacks._items != null)
			{
				bool flag = peerAuthStatusChangedCallbacks._size < items.Length;
				object obj = !flag;
				if (obj == null)
				{
					int size = peerAuthStatusChangedCallbacks._size + 1;
					peerAuthStatusChangedCallbacks._size = size;
					bool flag2 = peerAuthStatusChangedCallbacks._size < items.Length;
					object obj2 = !flag2;
					if (obj2 == null)
					{
						object obj3 = peerAuthStatusChangedCallbacks._items + peerAuthStatusChangedCallbacks._size;
						object obj4 = obj3 + 32;
						obj4 = Callback;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_0129;
				}
				((List<System.__Canon>)(object)PeerAuthStatusChangedCallbacks).AddWithResize((System.__Canon)(object)Callback);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0129;
		IL_0129:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0x1BF17CC", Offset = "0x1BED7CC", Length = "0x58")]
	public void RemoveNotifyPeerAuthStatusChanged(OnPeerAuthStatusChangedCallback Callback)
	{
		bool flag = ((List<System.__Canon>)(object)PeerAuthStatusChangedCallbacks).Remove((System.__Canon)(object)Callback);
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0x1BF1824", Offset = "0x1BED824", Length = "0x178")]
	private unsafe void OnPeerActionRequired(ref OnClientActionRequiredCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CE2198]
		object message = 0;
		Debug.Log(message);
		object obj2 = default;
		object obj3 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		object obj4;
		if (PeerActionRequiredCallbacks != null)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)PeerActionRequiredCallbacks).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator2 = default;
			while (enumerator2.MoveNext())
			{
				object obj = 0;
			}
			// not recovered: Method not found @277284C
			obj2 = 0;
			obj3 = 0;
			ex = (NullReferenceException)(&enumerator2);
			obj4 = 0;
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_0099;
		}
		ex2 = new NullReferenceException();
		obj4 = 0;
		goto IL_00d9;
		IL_0099:
		bool flag = obj2 == null;
		object obj5 = !flag;
		if (obj5 == null)
		{
			return;
		}
		goto IL_00d9;
		IL_0224:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_00d9:
		// not recovered: Method not found @186C100
		object obj6;
		OutOfMemoryException ex3;
		if ((nint)obj4 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
			obj6 = obj3;
		}
		else
		{
			bool flag2 = (nint)obj4 != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag2)
			{
				goto IL_0224;
			}
			// not recovered: Method not found @3AE3D70
			object obj7 = default;
			obj6 = obj7;
			// not recovered: Method not found @3AE3D80
			obj3 = obj7;
		}
		// not recovered: Method not found @277284C
		bool flag3 = obj6 == null;
		obj4 = 0;
		ex2 = ex;
		if (flag3)
		{
			goto IL_0099;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		obj4 = 0;
		ex3 = ex5;
		goto IL_0224;
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0x1BF199C", Offset = "0x1BED99C", Length = "0xB4")]
	public void AddNotifyPeerActionRequired(OnPeerActionRequiredCallback Callback)
	{
		List<System.__Canon> peerActionRequiredCallbacks = (List<System.__Canon>)(object)PeerActionRequiredCallbacks;
		if (PeerActionRequiredCallbacks != null)
		{
			System.__Canon[] items = peerActionRequiredCallbacks._items;
			int version = peerActionRequiredCallbacks._version + 1;
			peerActionRequiredCallbacks._version = version;
			if (peerActionRequiredCallbacks._items != null)
			{
				bool flag = peerActionRequiredCallbacks._size < items.Length;
				object obj = !flag;
				if (obj == null)
				{
					int size = peerActionRequiredCallbacks._size + 1;
					peerActionRequiredCallbacks._size = size;
					bool flag2 = peerActionRequiredCallbacks._size < items.Length;
					object obj2 = !flag2;
					if (obj2 == null)
					{
						object obj3 = peerActionRequiredCallbacks._items + peerActionRequiredCallbacks._size;
						object obj4 = obj3 + 32;
						obj4 = Callback;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_0129;
				}
				((List<System.__Canon>)(object)PeerActionRequiredCallbacks).AddWithResize((System.__Canon)(object)Callback);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0129;
		IL_0129:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0x1BF1A50", Offset = "0x1BEDA50", Length = "0x58")]
	public void RemoveNotifyPeerActionRequired(OnPeerActionRequiredCallback Callback)
	{
		bool flag = ((List<System.__Canon>)(object)PeerActionRequiredCallbacks).Remove((System.__Canon)(object)Callback);
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x1BF1AA8", Offset = "0x1BEDAA8", Length = "0x58")]
	public ProductUserId GetPeerId(IntPtr PeerHandle)
	{
		IntPtr intPtr = default;
		int num = intPtr.ToInt32();
		List<System.__Canon> registeredPeerList = (List<System.__Canon>)(object)RegisteredPeerList;
		if (RegisteredPeerList != null)
		{
			if (num < registeredPeerList._size)
			{
				return (ProductUserId)(object)((List<System.__Canon>)(object)RegisteredPeerList)[num];
			}
			return null;
		}
		return (ProductUserId)(object)new NullReferenceException();
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x1BF1B00", Offset = "0x1BEDB00", Length = "0x84")]
	public IntPtr GetPeerHandle(ProductUserId UserId)
	{
		if (RegisteredPeerMapping != null)
		{
			bool flag = ((Dictionary<System.__Canon, int>)(object)RegisteredPeerMapping).TryGetValue((System.__Canon)(object)UserId, out int value);
			IntPtr intPtr = new IntPtr(value);
			return (IntPtr)0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (IntPtr)ex;
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0x1BF1B84", Offset = "0x1BEDB84", Length = "0x24C")]
	public unsafe bool RegisterPeer(ProductUserId UserId)
	{
		if (IsRegisteredPeer(UserId))
		{
			// not recovered: Unmanaged memory load: [3CE21C0]
			object message = 0;
			Debug.LogWarning(message);
			goto IL_0326;
		}
		List<ProductUserId> registeredPeerList = RegisteredPeerList;
		bool flag = RegisteredPeerList == null;
		ProductUserId productUserId = UserId;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			IntPtr intPtr = new IntPtr(registeredPeerList._size);
			RegisterPeerOptions registerPeerOptions = default;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref registerPeerOptions, 40));
			// not recovered: Method not found @1833880
			bool flag2 = (object)AntiCheatHandle == null;
			object obj2 = 0;
			object obj3 = 60;
			RegisterPeerOptions registerPeerOptions2 = registerPeerOptions;
			nint num = unchecked((nint)null);
			productUserId = UserId;
			if (!flag2)
			{
				RegisterPeerOptions options = default;
				if (AntiCheatHandle.RegisterPeer(ref options) != Result.Success)
				{
					// not recovered: Unmanaged memory load: [3CD4F58]
					object obj4 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj5 = 0;
					// not recovered: Method not found @1833988
					object[] array = default;
					bool flag3 = array == null;
					obj2 = 0;
					obj3 = 60;
					registerPeerOptions2 = registerPeerOptions;
					num = unchecked((nint)null);
					productUserId = (ProductUserId)(&intPtr);
					if (!flag3)
					{
						object obj6 = default;
						bool flag4 = obj6 == null;
						ProductUserId productUserId2 = (ProductUserId)(&intPtr);
						if (!flag4)
						{
							nint num2 = (nint)array;
							// not recovered: Unmanaged memory load: [v236 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
							productUserId2 = (ProductUserId)0;
							// not recovered: Method not found @1833984
							bool flag5 = ex == null;
							obj2 = 0;
							obj3 = 60;
							registerPeerOptions2 = registerPeerOptions;
							num = unchecked((nint)null);
							// not recovered: Unmanaged memory load: [v236 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
							productUserId = (ProductUserId)0;
							if (flag5)
							{
								goto IL_0350;
							}
						}
						bool flag6 = array.Length == 0;
						obj2 = 0;
						obj3 = 60;
						registerPeerOptions2 = registerPeerOptions;
						num = unchecked((nint)null);
						productUserId = productUserId2;
						if (!flag6)
						{
							object obj7 = array + 32;
							obj7 = obj6;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CE21D0]
							object format = 0;
							Debug.LogFormat((string)format, array);
							return false;
						}
						goto IL_0342;
					}
				}
				else
				{
					bool flag7 = RegisteredPeerMapping == null;
					obj2 = 0;
					obj3 = 60;
					registerPeerOptions2 = registerPeerOptions;
					num = unchecked((nint)null);
					productUserId = (ProductUserId)(&options);
					if (!flag7)
					{
						((Dictionary<System.__Canon, int>)(object)RegisteredPeerMapping)[(System.__Canon)(object)UserId] = registeredPeerList._size;
						// not recovered: Unmanaged memory load: [3CE21C8]
						object message2 = 0;
						Debug.Log(message2);
						goto IL_0326;
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0342;
		IL_0326:
		return true;
		IL_0350:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		return (byte)(int)ex3 != 0;
		IL_0342:
		ex = new IndexOutOfRangeException();
		goto IL_0350;
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0x1BF1DD0", Offset = "0x1BEDDD0", Length = "0x58")]
	public bool IsRegisteredPeer(ProductUserId UserId)
	{
		if (RegisteredPeerMapping != null)
		{
			return ((Dictionary<System.__Canon, int>)(object)RegisteredPeerMapping).ContainsKey((System.__Canon)(object)UserId);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x1BF1E28", Offset = "0x1BEDE28", Length = "0x240")]
	public unsafe bool UnregisterPeer(ProductUserId UserId)
	{
		bool flag = RegisteredPeerMapping == null;
		int num = (int)UserId;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CE21B0]
			object obj = 0;
			if (!((Dictionary<System.__Canon, int>)(object)RegisteredPeerMapping).TryGetValue((System.__Canon)(object)UserId, out int value))
			{
				// not recovered: Unmanaged memory load: [3CE21F8]
				object message = 0;
				Debug.LogWarning(message);
				goto IL_02de;
			}
			IntPtr intPtr = new IntPtr(value);
			bool flag2 = (object)AntiCheatHandle == null;
			num = value;
			nint num2 = unchecked((nint)null);
			if (!flag2)
			{
				UnregisterPeerOptions options = default;
				if (AntiCheatHandle.UnregisterPeer(ref options) != Result.Success)
				{
					// not recovered: Unmanaged memory load: [3CD4F58]
					object obj2 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj3 = 0;
					// not recovered: Method not found @1833988
					object[] array = default;
					bool flag3 = array == null;
					UnregisterPeerOptions unregisterPeerOptions = default;
					num = (int)(&unregisterPeerOptions);
					num2 = unchecked((nint)null);
					if (!flag3)
					{
						object obj4 = default;
						bool flag4 = obj4 == null;
						int num3 = (int)(&unregisterPeerOptions);
						if (!flag4)
						{
							nint num4 = (nint)array;
							// not recovered: Unmanaged memory load: [v133 @ X8_v34 (Il2CppClass<System.Object[]>)+40]
							num3 = 0;
							// not recovered: Method not found @1833984
							bool flag5 = ex == null;
							// not recovered: Unmanaged memory load: [v133 @ X8_v34 (Il2CppClass<System.Object[]>)+40]
							num = 0;
							num2 = unchecked((nint)null);
							if (flag5)
							{
								goto IL_0308;
							}
						}
						bool flag6 = array.Length == 0;
						num = num3;
						num2 = unchecked((nint)null);
						if (!flag6)
						{
							object obj5 = array + 32;
							obj5 = obj4;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CE21E8]
							object format = 0;
							Debug.LogFormat((string)format, array);
							return false;
						}
						goto IL_02fa;
					}
				}
				else
				{
					bool flag7 = RegisteredPeerMapping == null;
					num = (int)(&options);
					num2 = unchecked((nint)null);
					if (!flag7)
					{
						// not recovered: Unmanaged memory load: [3CE21E0]
						object obj6 = 0;
						num2 = (nint)obj6;
						bool flag8 = ((Dictionary<System.__Canon, int>)(object)RegisteredPeerMapping).Remove((System.__Canon)(object)UserId);
						bool flag9 = RegisteredPeerList == null;
						num = (int)UserId;
						if (!flag9)
						{
							((List<System.__Canon>)(object)RegisteredPeerList)[value] = null;
							// not recovered: Unmanaged memory load: [3CE21F0]
							object message2 = 0;
							Debug.Log(message2);
							goto IL_02de;
						}
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_02fa;
		IL_02de:
		return true;
		IL_02fa:
		ex = new IndexOutOfRangeException();
		goto IL_0308;
		IL_0308:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		return (byte)(int)ex3 != 0;
	}

	[Token(Token = "0x600005E")]
	[Address(RVA = "0x1BF2068", Offset = "0x1BEE068", Length = "0x258")]
	public unsafe void BeginSession()
	{
		if (~(SessionActive ? 1u : 0u) == 0)
		{
			// not recovered: Unmanaged memory load: [3CD4F50]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v46 @ X19_v8+38]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v46 @ X19_v8+38]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			if (obj4 == null)
			{
				throw new ArgumentNullException();
			}
			object obj5 = obj3;
			// not recovered: Unmanaged memory load: [v77 @ X0_v43+98]
			object args = 0;
			// not recovered: Unmanaged memory load: [3CE2208]
			object format = 0;
			Debug.LogErrorFormat((string)format, (object[])args);
			return;
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		IndexOutOfRangeException ex = default;
		if (instance != null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v216 @ X0_v15+98]
			object obj8 = 0;
			// not recovered: Method not found @1833880
			bool flag2 = (object)AntiCheatHandle == null;
			// not recovered: Unmanaged memory load: [v218 @ X8_v13+10]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v218 @ X8_v13+10]
			nint num2 = 0;
			if (!flag2)
			{
				BeginSessionOptions options = default;
				if (AntiCheatHandle.BeginSession(ref options) == Result.Success)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj9 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj10 = 0;
				// not recovered: Method not found @1833988
				object[] array = default;
				bool flag3 = array == null;
				// not recovered: Unmanaged memory load: [v218 @ X8_v13+10]
				num = 0;
				object obj11 = 0;
				object obj12 = default;
				num2 = (nint)(&obj12);
				if (!flag3)
				{
					object obj13 = default;
					bool flag4 = obj13 == null;
					nint num3 = (nint)(&obj12);
					if (!flag4)
					{
						nint num4 = (nint)array;
						// not recovered: Unmanaged memory load: [v226 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
						num3 = 0;
						// not recovered: Method not found @1833984
						bool flag5 = ex == null;
						// not recovered: Unmanaged memory load: [v218 @ X8_v13+10]
						num = 0;
						obj11 = 0;
						// not recovered: Unmanaged memory load: [v226 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
						num2 = 0;
						if (flag5)
						{
							goto IL_028e;
						}
					}
					bool flag6 = array.Length == 0;
					// not recovered: Unmanaged memory load: [v218 @ X8_v13+10]
					num = 0;
					obj11 = 0;
					num2 = num3;
					if (!flag6)
					{
						object obj14 = array + 32;
						obj14 = obj13;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE2200]
						object format2 = 0;
						Debug.LogErrorFormat((string)format2, array);
						return;
					}
					goto IL_0280;
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0280;
		IL_028e:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0280:
		ex = new IndexOutOfRangeException();
		goto IL_028e;
	}

	[Token(Token = "0x600005F")]
	[Address(RVA = "0x1BF22C0", Offset = "0x1BEE2C0", Length = "0x1C4")]
	public unsafe void EndSession()
	{
		IndexOutOfRangeException ex = default;
		if (~(SessionActive ? 1u : 0u) == 0)
		{
			if ((object)AntiCheatHandle != null)
			{
				EndSessionOptions options = default;
				if (AntiCheatHandle.EndSession(ref options) == Result.Success)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj2 = 0;
				// not recovered: Method not found @1833988
				object[] array = default;
				bool flag = array == null;
				object obj3 = 0;
				object obj4 = default;
				nint num = (nint)(&obj4);
				if (!flag)
				{
					object obj5 = default;
					bool flag2 = obj5 == null;
					nint num2 = (nint)(&obj4);
					if (!flag2)
					{
						nint num3 = (nint)array;
						// not recovered: Unmanaged memory load: [v145 @ X8_v32 (Il2CppClass<System.Object[]>)+40]
						num2 = 0;
						// not recovered: Method not found @1833984
						bool flag3 = ex == null;
						obj3 = 0;
						// not recovered: Unmanaged memory load: [v145 @ X8_v32 (Il2CppClass<System.Object[]>)+40]
						num = 0;
						if (flag3)
						{
							goto IL_025d;
						}
					}
					bool flag4 = array.Length == 0;
					obj3 = 0;
					num = num2;
					if (!flag4)
					{
						object obj6 = array + 32;
						obj6 = obj5;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE2210]
						object format = 0;
						Debug.LogErrorFormat((string)format, array);
						return;
					}
					goto IL_024f;
				}
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_024f;
		}
		// not recovered: Unmanaged memory load: [3CD4F50]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v45 @ X19_v2+38]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v45 @ X19_v2+38]
		bool flag5 = (nint)0 == 0;
		object obj10 = !flag5;
		if (obj10 == null)
		{
			throw new ArgumentNullException();
		}
		object obj11 = obj9;
		// not recovered: Unmanaged memory load: [v100 @ X0_v4+98]
		object args = 0;
		// not recovered: Unmanaged memory load: [3CE2218]
		object format2 = 0;
		Debug.LogErrorFormat((string)format2, (object[])args);
		return;
		IL_025d:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_024f:
		ex = new IndexOutOfRangeException();
		goto IL_025d;
	}

	[Token(Token = "0x6000060")]
	[Address(RVA = "0x1BF2484", Offset = "0x1BEE484", Length = "0x8")]
	public bool IsSessionActive()
	{
		return SessionActive;
	}

	[Token(Token = "0x6000061")]
	[Address(RVA = "0x1BF0A6C", Offset = "0x1BECA6C", Length = "0x120")]
	private unsafe void GetLocalIdToken()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v86 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Method not found @1833880
		Epic.OnlineServices.Connect.CopyIdTokenOptions options = default;
		if (ConnectHandle.CopyIdToken(ref options, out *(Epic.OnlineServices.Connect.IdToken?*)(this + 32)) != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CE2118]
			object message = 0;
			Debug.LogError(message);
		}
	}

	[Token(Token = "0x6000062")]
	[Address(RVA = "0x1BF0B8C", Offset = "0x1BECB8C", Length = "0x134")]
	private unsafe void VerifyIdToken(Epic.OnlineServices.Connect.IdToken? Token)
	{
		if ((Epic.OnlineServices.Connect.IdToken)Token != (Epic.OnlineServices.Connect.IdToken)(object)0)
		{
			// not recovered: Unmanaged memory load: [3CE2128]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE2120]
			object obj2 = 0;
			Epic.OnlineServices.Connect.VerifyIdTokenOptions verifyIdTokenOptions = default;
			object obj3 = (nint)(&verifyIdTokenOptions) | (nint)8;
			// not recovered: Method not found @1833880
			Epic.OnlineServices.Connect.OnVerifyIdTokenCallback completionDelegate = new Epic.OnlineServices.Connect.OnVerifyIdTokenCallback(this, (IntPtr)obj2);
			Epic.OnlineServices.Connect.VerifyIdTokenOptions options = default;
			ConnectHandle.VerifyIdToken(ref options, null, completionDelegate);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2130]
			object message = 0;
			Debug.LogError(message);
		}
	}

	[Token(Token = "0x6000063")]
	[Address(RVA = "0x1BF248C", Offset = "0x1BEE48C", Length = "0x184")]
	private unsafe void OnVerifyIdTokenComplete(ref Epic.OnlineServices.Connect.VerifyIdTokenCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD87B0]
		object obj2 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Method not found @1833988
		Utf8String utf8String = default;
		bool flag = (object)utf8String == null;
		object obj3 = default;
		Utf8String utf8String2 = (Utf8String)(&obj3);
		object[] array = default;
		IndexOutOfRangeException ex = default;
		Utf8String utf8String3;
		if (!flag)
		{
			nint num = (nint)array;
			// not recovered: Unmanaged memory load: [v104 @ X8_v16 (Il2CppClass<System.Object[]>)+40]
			utf8String2 = (Utf8String)0;
			// not recovered: Method not found @1833984
			bool flag2 = ex == null;
			// not recovered: Unmanaged memory load: [v104 @ X8_v16 (Il2CppClass<System.Object[]>)+40]
			utf8String3 = (Utf8String)0;
			if (flag2)
			{
				goto IL_02e2;
			}
		}
		if (array.Length != 0)
		{
			object obj4 = array + 32;
			obj4 = utf8String;
			// not recovered: Method not found @1833880
			bool flag3 = (object)data.Platform__BackingField == null;
			utf8String2 = utf8String;
			if (!flag3)
			{
				nint num2 = (nint)array;
				// not recovered: Unmanaged memory load: [v195 @ X8_v15 (Il2CppClass<System.Object[]>)+40]
				utf8String2 = (Utf8String)0;
				// not recovered: Method not found @1833984
				bool flag4 = ex == null;
				// not recovered: Unmanaged memory load: [v195 @ X8_v15 (Il2CppClass<System.Object[]>)+40]
				utf8String3 = (Utf8String)0;
				if (flag4)
				{
					goto IL_02e2;
				}
			}
			object obj5 = array.Length & 0xFFFFFFFEL;
			if (obj5 != null)
			{
				object obj6 = array + 40;
				obj6 = data.Platform__BackingField;
				// not recovered: Method not found @1833880
				bool flag5 = (object)data.DeviceType__BackingField == null;
				utf8String2 = data.Platform__BackingField;
				if (!flag5)
				{
					nint num3 = (nint)array;
					// not recovered: Unmanaged memory load: [v196 @ X8_v14 (Il2CppClass<System.Object[]>)+40]
					utf8String2 = (Utf8String)0;
					// not recovered: Method not found @1833984
					bool flag6 = ex == null;
					// not recovered: Unmanaged memory load: [v196 @ X8_v14 (Il2CppClass<System.Object[]>)+40]
					utf8String3 = (Utf8String)0;
					if (flag6)
					{
						goto IL_02e2;
					}
				}
				bool flag7 = array.Length < 2;
				object obj7 = !flag7;
				object obj8 = array.Length - 2;
				bool flag8 = obj8 == null;
				object obj9 = ~obj7;
				object obj10 = obj9 | flag8;
				if (obj10 == null)
				{
					// not recovered: Unmanaged memory load: [3CE2220]
					object format = 0;
					object obj11 = array + 48;
					obj11 = data.DeviceType__BackingField;
					// not recovered: Method not found @1833880
					Debug.LogFormat((string)format, array);
					return;
				}
			}
		}
		ex = new IndexOutOfRangeException();
		utf8String3 = utf8String2;
		goto IL_02e2;
		IL_02e2:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex2 = new ArgumentNullException();
		throw new NullReferenceException();
	}
}
