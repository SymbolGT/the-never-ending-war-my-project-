using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.CustomInvites;
using Epic.OnlineServices.Platform;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000015")]
public class EOSCustomInvitesManager : IEOSSubManager
{
	[Token(Token = "0x4000045")]
	[FieldOffset(Offset = "0x10")]
	private CustomInvitesInterface CustomInvitesHandle;

	[Token(Token = "0x4000046")]
	[FieldOffset(Offset = "0x18")]
	private List<Action<CustomInviteData>> CustomInviteReceivedCallbacks;

	[Token(Token = "0x4000047")]
	[FieldOffset(Offset = "0x20")]
	private List<Action<CustomInviteData>> CustomInviteAcceptedCallbacks;

	[Token(Token = "0x4000048")]
	[FieldOffset(Offset = "0x28")]
	private List<Action<CustomInviteData>> CustomInviteRejectedCallbacks;

	[Token(Token = "0x4000049")]
	[FieldOffset(Offset = "0x30")]
	private Dictionary<Utf8String, CustomInviteData> PendingInvites;

	[Token(Token = "0x6000069")]
	[Address(RVA = "0x1BF2784", Offset = "0x1BEE784", Length = "0x30C")]
	public EOSCustomInvitesManager()
	{
		// not recovered: Unmanaged memory load: [3CE2228]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE2238]
		object obj2 = 0;
		base._002Ector();
		List<System.__Canon> list = new List<System.__Canon>();
		object obj3 = this + 24;
		obj3 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj4 = this + 32;
		obj4 = list2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj5 = this + 40;
		obj5 = list3;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj6 = this + 48;
		obj6 = dictionary;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v196 @ X0_v31+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [3CE2268]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [3CE2250]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v166 @ X8_v8+38]
		CustomInvitesInterface customInvitesInterface = ((PlatformInterface)0).GetCustomInvitesInterface();
		object obj12 = this + 16;
		obj12 = customInvitesInterface;
		// not recovered: Method not found @1833880
		OnCustomInviteReceivedCallback notificationFn = new OnCustomInviteReceivedCallback(this, (IntPtr)obj11);
		// not recovered: Unmanaged memory load: [3CE2260]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [3CE2248]
		object obj14 = 0;
		AddNotifyCustomInviteReceivedOptions options = default;
		ulong num = ((CustomInvitesInterface)obj12).AddNotifyCustomInviteReceived(ref options, (object)null, notificationFn);
		OnCustomInviteAcceptedCallback notificationFn2 = new OnCustomInviteAcceptedCallback(this, (IntPtr)obj14);
		// not recovered: Unmanaged memory load: [3CE2270]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [3CE2258]
		object obj16 = 0;
		AddNotifyCustomInviteAcceptedOptions options2 = default;
		ulong num2 = CustomInvitesHandle.AddNotifyCustomInviteAccepted(ref options2, null, notificationFn2);
		OnCustomInviteRejectedCallback notificationFn3 = new OnCustomInviteRejectedCallback(this, (IntPtr)obj16);
		AddNotifyCustomInviteRejectedOptions options3 = default;
		ulong num3 = CustomInvitesHandle.AddNotifyCustomInviteRejected(ref options3, null, notificationFn3);
	}

	[Token(Token = "0x600006A")]
	[Address(RVA = "0x1BF2A90", Offset = "0x1BEEA90", Length = "0x358")]
	private unsafe void FinalizeInvite(Utf8String InviteId)
	{
		bool flag = PendingInvites == null;
		System.__Canon _Canon = null;
		System.__Canon _Canon2 = (System.__Canon)(object)InviteId;
		System.__Canon value;
		IndexOutOfRangeException ex = default;
		System.__Canon _Canon4;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CE2280]
			object obj = 0;
			if (((Dictionary<System.__Canon, System.__Canon>)(object)PendingInvites).TryGetValue((System.__Canon)(object)InviteId, out value))
			{
				bool flag2 = value == null;
				_Canon = null;
				_Canon2 = (System.__Canon)(object)InviteId;
				nint num = (nint)(&value);
				if (!flag2)
				{
					System.__Canon _Canon3 = default;
					object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _Canon3, 16));
					// not recovered: Method not found @1833880
					bool flag3 = value == null;
					_Canon = null;
					// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+10]
					_Canon2 = (System.__Canon)0;
					num = (nint)(&value);
					if (!flag3)
					{
						// not recovered: Method not found @1833880
						bool flag4 = value == null;
						_Canon = null;
						// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+20]
						_Canon2 = (System.__Canon)0;
						num = (nint)(&value);
						if (!flag4)
						{
							// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+28]
							_Canon2 = (System.__Canon)0;
							object obj3 = (nint)(&_Canon3) | (nint)8;
							// not recovered: Method not found @1833880
							bool flag5 = (object)CustomInvitesHandle == null;
							// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+10]
							_Canon4 = (System.__Canon)0;
							// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+20]
							_Canon = (System.__Canon)0;
							num = (nint)(&value);
							if (!flag5)
							{
								FinalizeInviteOptions options = default;
								Result result = CustomInvitesHandle.FinalizeInvite(ref options);
								// not recovered: Unmanaged memory load: [3CD4F58]
								object obj4 = 0;
								if (result != Result.Success)
								{
									// not recovered: Unknown call target operand: "SzArrayNew"
									object[] array = default;
									bool flag6 = array == null;
									// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+10]
									_Canon4 = (System.__Canon)0;
									// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+20]
									_Canon = (System.__Canon)0;
									_Canon2 = (System.__Canon)2;
									num = unchecked((nint)null);
									if (flag6)
									{
										goto IL_07ec;
									}
									bool flag7 = (object)InviteId == null;
									System.__Canon _Canon5 = (System.__Canon)2;
									if (!flag7)
									{
										nint num2 = (nint)array;
										// not recovered: Unmanaged memory load: [v252 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
										_Canon5 = (System.__Canon)0;
										// not recovered: Method not found @1833984
										bool flag8 = ex == null;
										// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+10]
										_Canon4 = (System.__Canon)0;
										// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+20]
										_Canon = (System.__Canon)0;
										// not recovered: Unmanaged memory load: [v252 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
										_Canon2 = (System.__Canon)0;
										num = unchecked((nint)null);
										if (flag8)
										{
											goto IL_0808;
										}
									}
									bool flag9 = array.Length == 0;
									// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+10]
									_Canon4 = (System.__Canon)0;
									// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+20]
									_Canon = (System.__Canon)0;
									_Canon2 = _Canon5;
									num = unchecked((nint)null);
									if (!flag9)
									{
										object obj5 = array + 32;
										obj5 = InviteId;
										// not recovered: Method not found @1833880
										object obj6 = default;
										string text = ((Enum)(&obj6)).ToString();
										bool flag10 = text == null;
										System.__Canon _Canon6 = null;
										if (!flag10)
										{
											nint num3 = (nint)array;
											// not recovered: Unmanaged memory load: [v253 @ X8_v47 (Il2CppClass<System.Object[]>)+40]
											_Canon6 = (System.__Canon)0;
											// not recovered: Method not found @1833984
											bool flag11 = ex == null;
											// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+10]
											_Canon4 = (System.__Canon)0;
											// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+20]
											_Canon = (System.__Canon)0;
											// not recovered: Unmanaged memory load: [v253 @ X8_v47 (Il2CppClass<System.Object[]>)+40]
											_Canon2 = (System.__Canon)0;
											num = unchecked((nint)null);
											if (flag11)
											{
												goto IL_0808;
											}
										}
										object obj7 = array.Length & 0xFFFFFFFEL;
										bool flag12 = obj7 == null;
										// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+10]
										_Canon4 = (System.__Canon)0;
										// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+20]
										_Canon = (System.__Canon)0;
										_Canon2 = _Canon6;
										num = unchecked((nint)null);
										if (!flag12)
										{
											object obj8 = array + 40;
											obj8 = text;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CE2290]
											object format = 0;
											Debug.LogErrorFormat((string)format, array);
											_Canon2 = (System.__Canon)(object)array;
											num = unchecked((nint)null);
											goto IL_074e;
										}
									}
								}
								else
								{
									// not recovered: Unknown call target operand: "SzArrayNew"
									object[] array2 = default;
									bool flag13 = array2 == null;
									// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+10]
									_Canon4 = (System.__Canon)0;
									// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+20]
									_Canon = (System.__Canon)0;
									_Canon2 = (System.__Canon)1;
									num = unchecked((nint)null);
									if (flag13)
									{
										goto IL_07ec;
									}
									bool flag14 = (object)InviteId == null;
									System.__Canon _Canon7 = (System.__Canon)1;
									if (!flag14)
									{
										nint num4 = (nint)array2;
										// not recovered: Unmanaged memory load: [v255 @ X8_v34 (Il2CppClass<System.Object[]>)+40]
										_Canon7 = (System.__Canon)0;
										// not recovered: Method not found @1833984
										bool flag15 = ex == null;
										// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+10]
										_Canon4 = (System.__Canon)0;
										// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+20]
										_Canon = (System.__Canon)0;
										// not recovered: Unmanaged memory load: [v255 @ X8_v34 (Il2CppClass<System.Object[]>)+40]
										_Canon2 = (System.__Canon)0;
										num = unchecked((nint)null);
										if (flag15)
										{
											goto IL_0808;
										}
									}
									bool flag16 = array2.Length == 0;
									// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+10]
									_Canon4 = (System.__Canon)0;
									// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+20]
									_Canon = (System.__Canon)0;
									_Canon2 = _Canon7;
									num = unchecked((nint)null);
									if (!flag16)
									{
										object obj9 = array2 + 32;
										obj9 = InviteId;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [3CE2298]
										object format2 = 0;
										Debug.LogFormat((string)format2, array2);
										_Canon2 = (System.__Canon)(object)array2;
										num = unchecked((nint)null);
										goto IL_074e;
									}
								}
								goto IL_07fa;
							}
						}
					}
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj10 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object[] array3 = default;
				bool flag17 = array3 == null;
				_Canon = null;
				_Canon2 = (System.__Canon)1;
				nint num = (nint)(&value);
				if (!flag17)
				{
					bool flag18 = (object)InviteId == null;
					System.__Canon _Canon8 = (System.__Canon)1;
					if (!flag18)
					{
						nint num5 = (nint)array3;
						// not recovered: Unmanaged memory load: [v254 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
						_Canon8 = (System.__Canon)0;
						// not recovered: Method not found @1833984
						bool flag19 = ex == null;
						_Canon = null;
						// not recovered: Unmanaged memory load: [v254 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
						_Canon2 = (System.__Canon)0;
						num = (nint)(&value);
						if (flag19)
						{
							goto IL_0808;
						}
					}
					bool flag20 = array3.Length == 0;
					_Canon = null;
					_Canon2 = _Canon8;
					num = (nint)(&value);
					if (!flag20)
					{
						object obj11 = array3 + 32;
						obj11 = InviteId;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE2288]
						object format3 = 0;
						Debug.LogErrorFormat((string)format3, array3);
						return;
					}
					goto IL_07fa;
				}
			}
		}
		goto IL_07ec;
		IL_07fa:
		ex = new IndexOutOfRangeException();
		goto IL_0808;
		IL_074e:
		bool flag21 = value == null;
		// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+10]
		_Canon4 = (System.__Canon)0;
		// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+20]
		_Canon = (System.__Canon)0;
		if (!flag21)
		{
			bool flag22 = PendingInvites == null;
			// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+10]
			_Canon4 = (System.__Canon)0;
			// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+20]
			_Canon = (System.__Canon)0;
			if (!flag22)
			{
				Dictionary<Utf8String, CustomInviteData> pendingInvites = PendingInvites;
				// not recovered: Unmanaged memory load: [v53 @ stack_-28_v5 (System.__Canon)+10]
				bool flag23 = ((Dictionary<System.__Canon, System.__Canon>)(object)pendingInvites).Remove((System.__Canon)0);
				return;
			}
		}
		goto IL_07ec;
		IL_07ec:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_07fa;
		IL_0808:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x600006B")]
	[Address(RVA = "0x1BF2DE8", Offset = "0x1BEEDE8", Length = "0x2A0")]
	private unsafe void OnCustomInviteReceived(ref OnCustomInviteReceivedCallbackInfo data)
	{
		bool flag = PendingInvites == null;
		IntPtr intPtr = default;
		System.__Canon _Canon = (System.__Canon)(nint)intPtr;
		System.__Canon _Canon2 = (System.__Canon)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data);
		object obj9 = default;
		object obj10 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		if (!flag)
		{
			if (((Dictionary<System.__Canon, System.__Canon>)(object)PendingInvites).ContainsKey((System.__Canon)(object)data.CustomInviteId__BackingField))
			{
				// not recovered: Unmanaged memory load: [3CE22B8]
				object format = 0;
				string message = string.Format((string)format, data.CustomInviteId__BackingField);
				Debug.Log(message);
				return;
			}
			// not recovered: Unmanaged memory load: [3CE22C0]
			object format2 = 0;
			string message2 = string.Format((string)format2, data.CustomInviteId__BackingField);
			Debug.Log(message2);
			// not recovered: Unmanaged memory load: [3CE22A0]
			object obj = 0;
			object obj2 = new object();
			bool flag2 = obj2 == null;
			_Canon = null;
			_Canon2 = null;
			if (!flag2)
			{
				object obj3 = obj2 + 16;
				obj3 = data.CustomInviteId__BackingField;
				// not recovered: Method not found @1833880
				object obj4 = obj2 + 24;
				obj4 = data.Payload__BackingField;
				// not recovered: Method not found @1833880
				object obj5 = obj2 + 32;
				obj5 = data.TargetUserId__BackingField;
				// not recovered: Method not found @1833880
				_Canon2 = (System.__Canon)(object)data.LocalUserId__BackingField;
				object obj6 = obj2 + 40;
				obj6 = data.LocalUserId__BackingField;
				// not recovered: Method not found @1833880
				bool flag3 = PendingInvites == null;
				_Canon = null;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CE22A8]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [v64 @ X0_v30 (System.Object)+10]
					_Canon2 = (System.__Canon)0;
					Dictionary<Utf8String, CustomInviteData> pendingInvites = PendingInvites;
					// not recovered: Unmanaged memory load: [v64 @ X0_v30 (System.Object)+10]
					((Dictionary<System.__Canon, System.__Canon>)(object)pendingInvites).Add((System.__Canon)0, (System.__Canon)obj2);
					bool flag4 = CustomInviteReceivedCallbacks == null;
					_Canon = (System.__Canon)obj2;
					if (!flag4)
					{
						List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)CustomInviteReceivedCallbacks).GetEnumerator();
						_Canon = (System.__Canon)obj2;
						List<System.__Canon>.Enumerator enumerator2 = default;
						while (enumerator2.MoveNext())
						{
							object obj8 = 0;
						}
						// not recovered: Method not found @277284C
						obj9 = 0;
						obj10 = 0;
						ex = (NullReferenceException)(&enumerator2);
						_Canon2 = null;
						ex2 = (NullReferenceException)(&enumerator2);
						goto IL_029d;
					}
				}
			}
		}
		ex2 = new NullReferenceException();
		goto IL_02d4;
		IL_029d:
		bool flag5 = obj9 == null;
		object obj11 = !flag5;
		if (obj11 == null)
		{
			return;
		}
		goto IL_02d4;
		IL_02d4:
		// not recovered: Method not found @186C100
		object obj12;
		OutOfMemoryException ex3;
		if ((nint)_Canon2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj9 = 1;
			obj12 = obj10;
		}
		else
		{
			bool flag6 = (nint)_Canon2 != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag6)
			{
				goto IL_0432;
			}
			// not recovered: Method not found @3AE3D70
			object obj13 = default;
			obj12 = obj13;
			// not recovered: Method not found @3AE3D80
			obj10 = obj13;
		}
		// not recovered: Method not found @277284C
		bool flag7 = obj12 == null;
		_Canon2 = null;
		ex2 = ex;
		if (flag7)
		{
			goto IL_029d;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		_Canon2 = null;
		ex3 = ex5;
		goto IL_0432;
		IL_0432:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x600006C")]
	[Address(RVA = "0x1BF3088", Offset = "0x1BEF088", Length = "0xB4")]
	public void AddNotifyCustomInviteReceived(Action<CustomInviteData> Callback)
	{
		List<System.__Canon> customInviteReceivedCallbacks = (List<System.__Canon>)(object)CustomInviteReceivedCallbacks;
		if (CustomInviteReceivedCallbacks != null)
		{
			System.__Canon[] items = customInviteReceivedCallbacks._items;
			int version = customInviteReceivedCallbacks._version + 1;
			customInviteReceivedCallbacks._version = version;
			if (customInviteReceivedCallbacks._items != null)
			{
				bool flag = customInviteReceivedCallbacks._size < items.Length;
				object obj = !flag;
				if (obj == null)
				{
					int size = customInviteReceivedCallbacks._size + 1;
					customInviteReceivedCallbacks._size = size;
					bool flag2 = customInviteReceivedCallbacks._size < items.Length;
					object obj2 = !flag2;
					if (obj2 == null)
					{
						object obj3 = customInviteReceivedCallbacks._items + customInviteReceivedCallbacks._size;
						object obj4 = obj3 + 32;
						obj4 = Callback;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_0129;
				}
				((List<System.__Canon>)(object)CustomInviteReceivedCallbacks).AddWithResize((System.__Canon)(object)Callback);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0129;
		IL_0129:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600006D")]
	[Address(RVA = "0x1BF313C", Offset = "0x1BEF13C", Length = "0x58")]
	public void RemoveNotifyCustomInviteReceived(Action<CustomInviteData> Callback)
	{
		bool flag = ((List<System.__Canon>)(object)CustomInviteReceivedCallbacks).Remove((System.__Canon)(object)Callback);
	}

	[Token(Token = "0x600006E")]
	[Address(RVA = "0x1BF3194", Offset = "0x1BEF194", Length = "0x264")]
	private unsafe void OnCustomInviteAccepted(ref OnCustomInviteAcceptedCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CE22E0]
		object message = 0;
		Debug.Log(message);
		bool flag = PendingInvites == null;
		System.__Canon value = null;
		System.__Canon _Canon = null;
		NullReferenceException ex2;
		Utf8String utf8String;
		IndexOutOfRangeException ex3 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CE2280]
			object obj = 0;
			_Canon = (System.__Canon)(object)data.CustomInviteId__BackingField;
			if (((Dictionary<System.__Canon, System.__Canon>)(object)PendingInvites).TryGetValue((System.__Canon)(object)data.CustomInviteId__BackingField, out value))
			{
				bool flag2 = CustomInviteAcceptedCallbacks == null;
				nint num = (nint)(&value);
				if (!flag2)
				{
					List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)CustomInviteAcceptedCallbacks).GetEnumerator();
					num = (nint)(&value);
					List<System.__Canon>.Enumerator enumerator2 = default;
					while (enumerator2.MoveNext())
					{
						object obj2 = 0;
					}
					// not recovered: Method not found @277284C
					object obj3 = 0;
					object obj4 = 0;
					NullReferenceException ex = (NullReferenceException)(&enumerator2);
					_Canon = null;
					ex2 = (NullReferenceException)(&enumerator2);
					object obj5 = 3;
					utf8String = (Utf8String)66658304;
					bool flag3 = obj3 == null;
					object obj6 = !flag3;
					if (obj6 == null)
					{
						if ((nint)obj5 != 3)
						{
							bool flag4 = obj5 == null;
							object obj7 = !flag4;
							if (obj7 != null)
							{
								return;
							}
						}
						goto IL_02dc;
					}
					goto IL_0308;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj8 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object[] array = default;
				bool flag5 = array == null;
				nint num = (nint)(&value);
				_Canon = (System.__Canon)1;
				if (!flag5)
				{
					utf8String = data.CustomInviteId__BackingField;
					bool flag6 = (object)data.CustomInviteId__BackingField == null;
					System.__Canon _Canon2 = (System.__Canon)1;
					if (!flag6)
					{
						nint num2 = (nint)array;
						// not recovered: Unmanaged memory load: [v208 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
						_Canon2 = (System.__Canon)0;
						// not recovered: Method not found @1833984
						bool flag7 = ex3 == null;
						num = (nint)(&value);
						// not recovered: Unmanaged memory load: [v208 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
						_Canon = (System.__Canon)0;
						if (flag7)
						{
							goto IL_0325;
						}
					}
					bool flag8 = array.Length == 0;
					num = (nint)(&value);
					_Canon = _Canon2;
					if (!flag8)
					{
						object obj9 = array + 32;
						obj9 = utf8String;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE22D8]
						object format = 0;
						Debug.LogErrorFormat((string)format, array);
						num = unchecked((nint)null);
						goto IL_02dc;
					}
					goto IL_0317;
				}
			}
		}
		ex2 = new NullReferenceException();
		utf8String = (Utf8String)66658304;
		goto IL_0308;
		IL_02dc:
		FinalizeInvite(data.CustomInviteId__BackingField);
		return;
		IL_0308:
		// not recovered: Method not found @186C100
		goto IL_0317;
		IL_0325:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex4 = new ArgumentNullException();
		System.__Canon _Canon3 = null;
		ArgumentNullException ex5 = ex4;
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0317:
		ex3 = new IndexOutOfRangeException();
		goto IL_0325;
	}

	[Token(Token = "0x600006F")]
	[Address(RVA = "0x1BF33F8", Offset = "0x1BEF3F8", Length = "0xB4")]
	public void AddNotifyCustomInviteAccepted(Action<CustomInviteData> Callback)
	{
		List<System.__Canon> customInviteAcceptedCallbacks = (List<System.__Canon>)(object)CustomInviteAcceptedCallbacks;
		if (CustomInviteAcceptedCallbacks != null)
		{
			System.__Canon[] items = customInviteAcceptedCallbacks._items;
			int version = customInviteAcceptedCallbacks._version + 1;
			customInviteAcceptedCallbacks._version = version;
			if (customInviteAcceptedCallbacks._items != null)
			{
				bool flag = customInviteAcceptedCallbacks._size < items.Length;
				object obj = !flag;
				if (obj == null)
				{
					int size = customInviteAcceptedCallbacks._size + 1;
					customInviteAcceptedCallbacks._size = size;
					bool flag2 = customInviteAcceptedCallbacks._size < items.Length;
					object obj2 = !flag2;
					if (obj2 == null)
					{
						object obj3 = customInviteAcceptedCallbacks._items + customInviteAcceptedCallbacks._size;
						object obj4 = obj3 + 32;
						obj4 = Callback;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_0129;
				}
				((List<System.__Canon>)(object)CustomInviteAcceptedCallbacks).AddWithResize((System.__Canon)(object)Callback);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0129;
		IL_0129:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000070")]
	[Address(RVA = "0x1BF34AC", Offset = "0x1BEF4AC", Length = "0x58")]
	public void RemoveNotifyCustomInviteAccepted(Action<CustomInviteData> Callback)
	{
		bool flag = ((List<System.__Canon>)(object)CustomInviteAcceptedCallbacks).Remove((System.__Canon)(object)Callback);
	}

	[Token(Token = "0x6000071")]
	[Address(RVA = "0x1BF3504", Offset = "0x1BEF504", Length = "0x264")]
	private unsafe void OnCustomInviteRejected(ref CustomInviteRejectedCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CE22F0]
		object message = 0;
		Debug.Log(message);
		bool flag = PendingInvites == null;
		System.__Canon value = null;
		System.__Canon _Canon = null;
		NullReferenceException ex2;
		Utf8String utf8String;
		IndexOutOfRangeException ex3 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CE2280]
			object obj = 0;
			_Canon = (System.__Canon)(object)data.CustomInviteId__BackingField;
			if (((Dictionary<System.__Canon, System.__Canon>)(object)PendingInvites).TryGetValue((System.__Canon)(object)data.CustomInviteId__BackingField, out value))
			{
				bool flag2 = CustomInviteRejectedCallbacks == null;
				nint num = (nint)(&value);
				if (!flag2)
				{
					List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)CustomInviteRejectedCallbacks).GetEnumerator();
					num = (nint)(&value);
					List<System.__Canon>.Enumerator enumerator2 = default;
					while (enumerator2.MoveNext())
					{
						object obj2 = 0;
					}
					// not recovered: Method not found @277284C
					object obj3 = 0;
					object obj4 = 0;
					NullReferenceException ex = (NullReferenceException)(&enumerator2);
					_Canon = null;
					ex2 = (NullReferenceException)(&enumerator2);
					object obj5 = 3;
					utf8String = (Utf8String)66658304;
					bool flag3 = obj3 == null;
					object obj6 = !flag3;
					if (obj6 == null)
					{
						if ((nint)obj5 != 3)
						{
							bool flag4 = obj5 == null;
							object obj7 = !flag4;
							if (obj7 != null)
							{
								return;
							}
						}
						goto IL_02dc;
					}
					goto IL_0308;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj8 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object[] array = default;
				bool flag5 = array == null;
				nint num = (nint)(&value);
				_Canon = (System.__Canon)1;
				if (!flag5)
				{
					utf8String = data.CustomInviteId__BackingField;
					bool flag6 = (object)data.CustomInviteId__BackingField == null;
					System.__Canon _Canon2 = (System.__Canon)1;
					if (!flag6)
					{
						nint num2 = (nint)array;
						// not recovered: Unmanaged memory load: [v208 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
						_Canon2 = (System.__Canon)0;
						// not recovered: Method not found @1833984
						bool flag7 = ex3 == null;
						num = (nint)(&value);
						// not recovered: Unmanaged memory load: [v208 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
						_Canon = (System.__Canon)0;
						if (flag7)
						{
							goto IL_0325;
						}
					}
					bool flag8 = array.Length == 0;
					num = (nint)(&value);
					_Canon = _Canon2;
					if (!flag8)
					{
						object obj9 = array + 32;
						obj9 = utf8String;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE22E8]
						object format = 0;
						Debug.LogErrorFormat((string)format, array);
						num = unchecked((nint)null);
						goto IL_02dc;
					}
					goto IL_0317;
				}
			}
		}
		ex2 = new NullReferenceException();
		utf8String = (Utf8String)66658304;
		goto IL_0308;
		IL_02dc:
		FinalizeInvite(data.CustomInviteId__BackingField);
		return;
		IL_0308:
		// not recovered: Method not found @186C100
		goto IL_0317;
		IL_0325:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex4 = new ArgumentNullException();
		System.__Canon _Canon3 = null;
		ArgumentNullException ex5 = ex4;
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0317:
		ex3 = new IndexOutOfRangeException();
		goto IL_0325;
	}

	[Token(Token = "0x6000072")]
	[Address(RVA = "0x1BF3768", Offset = "0x1BEF768", Length = "0xB4")]
	public void AddNotifyCustomInviteRejected(Action<CustomInviteData> Callback)
	{
		List<System.__Canon> customInviteRejectedCallbacks = (List<System.__Canon>)(object)CustomInviteRejectedCallbacks;
		if (CustomInviteRejectedCallbacks != null)
		{
			System.__Canon[] items = customInviteRejectedCallbacks._items;
			int version = customInviteRejectedCallbacks._version + 1;
			customInviteRejectedCallbacks._version = version;
			if (customInviteRejectedCallbacks._items != null)
			{
				bool flag = customInviteRejectedCallbacks._size < items.Length;
				object obj = !flag;
				if (obj == null)
				{
					int size = customInviteRejectedCallbacks._size + 1;
					customInviteRejectedCallbacks._size = size;
					bool flag2 = customInviteRejectedCallbacks._size < items.Length;
					object obj2 = !flag2;
					if (obj2 == null)
					{
						object obj3 = customInviteRejectedCallbacks._items + customInviteRejectedCallbacks._size;
						object obj4 = obj3 + 32;
						obj4 = Callback;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_0129;
				}
				((List<System.__Canon>)(object)CustomInviteRejectedCallbacks).AddWithResize((System.__Canon)(object)Callback);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0129;
		IL_0129:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000073")]
	[Address(RVA = "0x1BF381C", Offset = "0x1BEF81C", Length = "0x58")]
	public void RemoveNotifyCustomInviteRejected(Action<CustomInviteData> Callback)
	{
		bool flag = ((List<System.__Canon>)(object)CustomInviteRejectedCallbacks).Remove((System.__Canon)(object)Callback);
	}

	[Token(Token = "0x6000074")]
	[Address(RVA = "0x1BF3874", Offset = "0x1BEF874", Length = "0x1B4")]
	public unsafe void AcceptInvite(Utf8String InviteId)
	{
		bool flag = PendingInvites == null;
		System.__Canon _Canon = (System.__Canon)(object)InviteId;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CE2280]
			object obj = 0;
			if (((Dictionary<System.__Canon, System.__Canon>)(object)PendingInvites).TryGetValue((System.__Canon)(object)InviteId, out System.__Canon value))
			{
				bool flag2 = value == null;
				object obj2 = 0;
				_Canon = (System.__Canon)(object)InviteId;
				nint num = (nint)(&value);
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [v46 @ stack_-28_v5 (System.__Canon)+10]
					_Canon = (System.__Canon)0;
					object obj4 = default;
					object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 24));
					// not recovered: Method not found @1833880
					bool flag3 = value == null;
					obj2 = 0;
					num = (nint)(&value);
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [v46 @ stack_-28_v5 (System.__Canon)+18]
						_Canon = (System.__Canon)0;
						object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 32));
						// not recovered: Method not found @1833880
						bool flag4 = value == null;
						obj2 = 0;
						num = (nint)(&value);
						if (!flag4)
						{
							// not recovered: Unmanaged memory load: [v46 @ stack_-28_v5 (System.__Canon)+20]
							_Canon = (System.__Canon)0;
							object obj6 = (nint)(&obj4) | (nint)8;
							// not recovered: Method not found @1833880
							bool flag5 = value == null;
							obj2 = 0;
							num = (nint)(&value);
							if (!flag5)
							{
								object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 16));
								// not recovered: Method not found @1833880
								OnCustomInviteAcceptedCallbackInfo data = default;
								OnCustomInviteAccepted(ref data);
								return;
							}
						}
					}
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj8 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object[] array = default;
				bool flag6 = array == null;
				_Canon = (System.__Canon)1;
				nint num = (nint)(&value);
				if (!flag6)
				{
					bool flag7 = (object)InviteId == null;
					System.__Canon _Canon2 = (System.__Canon)1;
					if (!flag7)
					{
						nint num2 = (nint)array;
						// not recovered: Unmanaged memory load: [v146 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
						_Canon2 = (System.__Canon)0;
						// not recovered: Method not found @1833984
						bool flag8 = ex == null;
						// not recovered: Unmanaged memory load: [v146 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
						_Canon = (System.__Canon)0;
						num = (nint)(&value);
						if (flag8)
						{
							goto IL_0305;
						}
					}
					bool flag9 = array.Length == 0;
					_Canon = _Canon2;
					num = (nint)(&value);
					if (!flag9)
					{
						object obj9 = array + 32;
						obj9 = InviteId;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE22F8]
						object format = 0;
						Debug.LogErrorFormat((string)format, array);
						return;
					}
					goto IL_02f7;
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_02f7;
		IL_0305:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_02f7:
		ex = new IndexOutOfRangeException();
		goto IL_0305;
	}

	[Token(Token = "0x6000075")]
	[Address(RVA = "0x1BF3A28", Offset = "0x1BEFA28", Length = "0x1B4")]
	public unsafe void RejectInvite(Utf8String InviteId)
	{
		bool flag = PendingInvites == null;
		System.__Canon _Canon = (System.__Canon)(object)InviteId;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CE2280]
			object obj = 0;
			if (((Dictionary<System.__Canon, System.__Canon>)(object)PendingInvites).TryGetValue((System.__Canon)(object)InviteId, out System.__Canon value))
			{
				bool flag2 = value == null;
				object obj2 = 0;
				_Canon = (System.__Canon)(object)InviteId;
				nint num = (nint)(&value);
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [v46 @ stack_-28_v5 (System.__Canon)+10]
					_Canon = (System.__Canon)0;
					object obj4 = default;
					object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 24));
					// not recovered: Method not found @1833880
					bool flag3 = value == null;
					obj2 = 0;
					num = (nint)(&value);
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [v46 @ stack_-28_v5 (System.__Canon)+18]
						_Canon = (System.__Canon)0;
						object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 32));
						// not recovered: Method not found @1833880
						bool flag4 = value == null;
						obj2 = 0;
						num = (nint)(&value);
						if (!flag4)
						{
							// not recovered: Unmanaged memory load: [v46 @ stack_-28_v5 (System.__Canon)+20]
							_Canon = (System.__Canon)0;
							object obj6 = (nint)(&obj4) | (nint)8;
							// not recovered: Method not found @1833880
							bool flag5 = value == null;
							obj2 = 0;
							num = (nint)(&value);
							if (!flag5)
							{
								object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 16));
								// not recovered: Method not found @1833880
								CustomInviteRejectedCallbackInfo data = default;
								OnCustomInviteRejected(ref data);
								return;
							}
						}
					}
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj8 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object[] array = default;
				bool flag6 = array == null;
				_Canon = (System.__Canon)1;
				nint num = (nint)(&value);
				if (!flag6)
				{
					bool flag7 = (object)InviteId == null;
					System.__Canon _Canon2 = (System.__Canon)1;
					if (!flag7)
					{
						nint num2 = (nint)array;
						// not recovered: Unmanaged memory load: [v146 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
						_Canon2 = (System.__Canon)0;
						// not recovered: Method not found @1833984
						bool flag8 = ex == null;
						// not recovered: Unmanaged memory load: [v146 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
						_Canon = (System.__Canon)0;
						num = (nint)(&value);
						if (flag8)
						{
							goto IL_0305;
						}
					}
					bool flag9 = array.Length == 0;
					_Canon = _Canon2;
					num = (nint)(&value);
					if (!flag9)
					{
						object obj9 = array + 32;
						obj9 = InviteId;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE2300]
						object format = 0;
						Debug.LogErrorFormat((string)format, array);
						return;
					}
					goto IL_02f7;
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_02f7;
		IL_0305:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_02f7:
		ex = new IndexOutOfRangeException();
		goto IL_0305;
	}

	[Token(Token = "0x6000076")]
	[Address(RVA = "0x1BF3BDC", Offset = "0x1BEFBDC", Length = "0x138")]
	public unsafe void DismissInvite(Utf8String InviteId)
	{
		bool flag = PendingInvites == null;
		System.__Canon _Canon = (System.__Canon)(object)InviteId;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CE2280]
			object obj = 0;
			if (((Dictionary<System.__Canon, System.__Canon>)(object)PendingInvites).TryGetValue((System.__Canon)(object)InviteId, out System.__Canon value))
			{
				bool flag2 = value == null;
				_Canon = (System.__Canon)(object)InviteId;
				nint num = (nint)(&value);
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [v46 @ stack_-28_v5 (System.__Canon)+10]
					FinalizeInvite((Utf8String)0);
					return;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj2 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object[] array = default;
				bool flag3 = array == null;
				_Canon = (System.__Canon)1;
				nint num = (nint)(&value);
				if (!flag3)
				{
					bool flag4 = (object)InviteId == null;
					System.__Canon _Canon2 = (System.__Canon)1;
					if (!flag4)
					{
						nint num2 = (nint)array;
						// not recovered: Unmanaged memory load: [v98 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
						_Canon2 = (System.__Canon)0;
						// not recovered: Method not found @1833984
						bool flag5 = ex == null;
						// not recovered: Unmanaged memory load: [v98 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
						_Canon = (System.__Canon)0;
						num = (nint)(&value);
						if (flag5)
						{
							goto IL_01e5;
						}
					}
					bool flag6 = array.Length == 0;
					_Canon = _Canon2;
					num = (nint)(&value);
					if (!flag6)
					{
						object obj3 = array + 32;
						obj3 = InviteId;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE2308]
						object format = 0;
						Debug.LogErrorFormat((string)format, array);
						return;
					}
					goto IL_01d7;
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_01d7;
		IL_01e5:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_01d7:
		ex = new IndexOutOfRangeException();
		goto IL_01e5;
	}

	[Token(Token = "0x6000077")]
	[Address(RVA = "0x1BF3D14", Offset = "0x1BEFD14", Length = "0x228")]
	public unsafe void SetPayload(Utf8String InvitePayload)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		if (instance != null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v71 @ X0_v13+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v77 @ X8_v9+10]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v77 @ X8_v9+10]
				if (((ProductUserId)0).IsValid())
				{
					// not recovered: Method not found @1833880
					SetCustomInviteOptions setCustomInviteOptions = default;
					object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref setCustomInviteOptions, 8));
					// not recovered: Method not found @1833880
					SetCustomInviteOptions options = default;
					if (CustomInvitesHandle.SetCustomInvite(ref options) != Result.Success)
					{
						// not recovered: Unmanaged memory load: [3CE2328]
						object message = 0;
						Debug.LogError(message);
						return;
					}
					string value = InvitePayload;
					object message2;
					if (string.IsNullOrEmpty(value))
					{
						// not recovered: Unmanaged memory load: [3CE2310]
						message2 = 0;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CE2318]
						message2 = 0;
					}
					Debug.Log(message2);
					return;
				}
			}
		}
		// not recovered: Unmanaged memory load: [3CE2320]
		object message3 = 0;
		Debug.LogError(message3);
	}

	[Token(Token = "0x6000078")]
	[Address(RVA = "0x1BF3F3C", Offset = "0x1BEFF3C", Length = "0x78")]
	public void ClearPayload()
	{
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v41 @ X8_v5+98]
		object obj3 = 0;
		Utf8String payload = (string)obj3;
		SetPayload(payload);
	}

	[Token(Token = "0x6000079")]
	[Address(RVA = "0x1BF3FB4", Offset = "0x1BEFFB4", Length = "0x170")]
	public unsafe Result DisableRequestToJoin()
	{
		IndexOutOfRangeException ex = default;
		if ((object)CustomInvitesHandle != null)
		{
			DisableRequestToJoinOptions options = default;
			Result result = CustomInvitesHandle.DisableRequestToJoin(ref options);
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
				object obj3 = 0;
				object obj4 = default;
				nint num = (nint)(&obj4);
				if (flag)
				{
					goto IL_01b8;
				}
				object obj5 = default;
				bool flag2 = obj5 == null;
				nint num2 = (nint)(&obj4);
				if (!flag2)
				{
					nint num3 = (nint)array;
					// not recovered: Unmanaged memory load: [v115 @ X8_v15 (Il2CppClass<System.Object[]>)+40]
					num2 = 0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					obj3 = 0;
					// not recovered: Unmanaged memory load: [v115 @ X8_v15 (Il2CppClass<System.Object[]>)+40]
					num = 0;
					if (flag3)
					{
						goto IL_01d4;
					}
				}
				bool flag4 = array.Length == 0;
				obj3 = 0;
				num = num2;
				if (flag4)
				{
					goto IL_01c6;
				}
				// not recovered: Unmanaged memory load: [3CE2330]
				object format = 0;
				object obj6 = array + 32;
				obj6 = obj5;
				// not recovered: Method not found @1833880
				Debug.LogErrorFormat((string)format, array);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CE2338]
				object message = 0;
				Debug.Log(message);
			}
			return result;
		}
		goto IL_01b8;
		IL_01b8:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_01c6;
		IL_01d4:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		return (Result)ex3;
		IL_01c6:
		ex = new IndexOutOfRangeException();
		goto IL_01d4;
	}

	[Token(Token = "0x600007A")]
	[Address(RVA = "0x1BF4124", Offset = "0x1BF0124", Length = "0x2E0")]
	public unsafe void SendInvite(ProductUserId RecipientId, OnSendCustomInviteCallback Callback = null)
	{
		if ((object)RecipientId != null)
		{
			bool flag = RecipientId.IsValid();
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [3CE2360]
				object message = 0;
				Debug.LogError(message);
			}
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v89 @ X0_v15+98]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v101 @ X8_v10+10]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v101 @ X8_v10+10]
					if (((ProductUserId)0).IsValid())
					{
						if (flag)
						{
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CE2350]
							object obj5 = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							object obj6 = default;
							if (obj6 != null)
							{
								object obj7 = obj6 + 32;
								obj7 = RecipientId;
								// not recovered: Method not found @1833880
								SendCustomInviteOptions sendCustomInviteOptions = default;
								object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sendCustomInviteOptions, 8));
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CE2348]
								object obj9 = 0;
								object obj10 = default;
								OnSendCustomInviteCallback completionDelegate = new OnSendCustomInviteCallback(this, (IntPtr)obj10);
								// not recovered: Unmanaged memory load: [3CE2340]
								obj10 = 0;
								if ((object)CustomInvitesHandle != null)
								{
									SendCustomInviteOptions options = default;
									CustomInvitesHandle.SendCustomInvite(ref options, Callback, completionDelegate);
									return;
								}
							}
							goto IL_02cb;
						}
					}
					else
					{
						if (flag)
						{
						}
						// not recovered: Unmanaged memory load: [3CE2358]
						object message2 = 0;
						Debug.LogError(message2);
					}
					if (Callback == null)
					{
						return;
					}
					object obj12 = default;
					object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj12, 16));
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2350]
					object obj13 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					object obj14 = default;
					if (obj14 != null)
					{
						object obj15 = obj14 + 32;
						obj15 = RecipientId;
						// not recovered: Method not found @1833880
						object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj12, 24));
						// not recovered: Method not found @1833880
						// not recovered: Indirect call: Callback.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
						return;
					}
				}
			}
		}
		goto IL_02cb;
		IL_02cb:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600007B")]
	[Address(RVA = "0x1BF4404", Offset = "0x1BF0404", Length = "0xF4")]
	private void OnSendCustomInvite(ref SendCustomInviteCallbackInfo data)
	{
		while (data.ResultCode__BackingField.IsOperationComplete())
		{
			object message;
			if (data.ResultCode__BackingField == Result.Success)
			{
				// not recovered: Unmanaged memory load: [3CE2368]
				message = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CE2370]
				message = 0;
			}
			Debug.Log(message);
			object obj = data.ClientData__BackingField;
			if (data.ClientData__BackingField != null)
			{
				// not recovered: Unmanaged memory load: [3CE2348]
				object obj2 = 0;
				if (obj != obj2)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v111 @ X8_v8 (System.Object)+40]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v111 @ X8_v8 (System.Object)+28]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v111 @ X8_v8 (System.Object)+18]
				object obj5 = 0;
				// not recovered: Indirect jump: v124 @ X3_v1 (should have been resolved before IL gen)
				continue;
			}
			break;
		}
	}
}
