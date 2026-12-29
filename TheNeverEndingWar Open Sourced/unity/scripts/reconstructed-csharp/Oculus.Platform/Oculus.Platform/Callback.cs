using System;
using System.Collections.Generic;

namespace Oculus.Platform;

[Token(Token = "0x2000016")]
public static class Callback
{
	[Token(Token = "0x2000017")]
	private class RequestCallback
	{
		[Token(Token = "0x4000019")]
		[FieldOffset(Offset = "0x10")]
		private Message.Callback messageCallback;

		[Token(Token = "0x6000060")]
		[Address(RVA = "0x2F633B8", Offset = "0x2F5F3B8", Length = "0x8")]
		public RequestCallback()
		{
		}

		[Token(Token = "0x6000061")]
		[Address(RVA = "0x2F63214", Offset = "0x2F5F214", Length = "0x30")]
		public RequestCallback(Message.Callback callback)
		{
			object obj = this + 16;
			obj = callback;
			// not recovered: Method not found @1833880
		}

		[Token(Token = "0x6000062")]
		[Address(RVA = "0x2F633C0", Offset = "0x2F5F3C0", Length = "0x1C")]
		public virtual void HandleMessage(Message msg)
		{
			Message.Callback callback = messageCallback;
			if (messageCallback != null)
			{
				IntPtr method_code = ((Delegate)callback).method_code;
				IntPtr method = ((Delegate)callback).method;
				IntPtr invoke_impl = ((Delegate)callback).invoke_impl;
				// not recovered: Indirect jump: v5 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
			}
		}
	}

	[Token(Token = "0x2000018")]
	private sealed class RequestCallback<T> : RequestCallback
	{
		[Token(Token = "0x400001A")]
		[FieldOffset(Offset = "0x0")]
		private Message<T>.Callback callback;

		[Token(Token = "0x6000063")]
		[Address(RVA = "0x22F65F0", Offset = "0x22F25F0", Length = "0x30")]
		public RequestCallback(Message<T>.Callback callback)
		{
			object obj = this + 24;
			obj = callback;
			// not recovered: Method not found @1833880
		}

		[Token(Token = "0x6000064")]
		[Address(RVA = "0x22F654C", Offset = "0x22F254C", Length = "0xA4")]
		public override void HandleMessage(Message msg)
		{
			if (this.callback != null)
			{
				nint num = 0;
				Message<System.__Canon> message = new Message<System.__Canon>(msg.requestID, msg.sessionID, msg.cookie, msg.data, msg.status);
				nint num2 = 0;
				Message<T>.Callback callback = this.callback;
				// not recovered: Indirect jump: v77.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
			}
		}
	}

	[Token(Token = "0x4000017")]
	private static Dictionary<ulong, Request> requestIDsToRequests;

	[Token(Token = "0x4000018")]
	private static Dictionary<ulong, RequestCallback> notificationCallbacks;

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x2F62C44", Offset = "0x2F5EC44", Length = "0x88")]
	internal static void AddRequest(Request request)
	{
		// not recovered: Unmanaged memory load: [3CE5A58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		((Dictionary<ulong, System.__Canon>)obj3)[request.RequestID__BackingField] = (System.__Canon)(object)request;
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x2F62CCC", Offset = "0x2F5ECCC", Length = "0x280")]
	public unsafe static void RunCallbacks()
	{
		// not recovered: Unmanaged memory load: [3CE5A58]
		object obj = 0;
		int responseCount = PlatformClient.GetResponseCount();
		object obj2;
		object obj3;
		object obj6;
		bool flag3;
		if (responseCount >= 1)
		{
			obj2 = 0;
			while (true)
			{
				Message message = PlatformClient.PopResponse(yield: true);
				obj3 = obj;
				if (message == null)
				{
					break;
				}
				bool flag = obj2 == null;
				object obj4 = !flag;
				if (obj4 == null)
				{
					obj2 = 1;
				}
				HandleMessage(message);
				int responseCount2 = PlatformClient.GetResponseCount();
				if (responseCount2 > 0)
				{
					continue;
				}
				goto IL_0050;
			}
			bool flag2 = obj2 == null;
			object obj5 = !flag2;
			flag3 = false;
			obj6 = obj;
			if (obj5 != null)
			{
				goto IL_0492;
			}
		}
		else
		{
			obj3 = obj;
		}
		flag3 = false;
		obj2 = 1;
		obj6 = obj3;
		goto IL_0492;
		IL_0050:
		obj6 = obj;
		flag3 = false;
		goto IL_0492;
		IL_058d:
		// not recovered: Method not found @15D59B4
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0492:
		// not recovered: Unmanaged memory load: [v139 @ X0_v4+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v144 @ X8_v4+8]
		bool flag4 = (nint)0 == 0;
		System.__Canon value = null;
		ulong num2 = default;
		ulong num = num2;
		object obj13 = default;
		NullReferenceException ex3 = default;
		NullReferenceException ex4;
		if (!flag4)
		{
			// not recovered: Unmanaged memory load: [3CFD6D0]
			object obj8 = 0;
			flag3 = (byte)(int)obj8 != 0;
			// not recovered: Unmanaged memory load: [v144 @ X8_v4+8]
			Dictionary<ulong, System.__Canon>.KeyCollection keys = ((Dictionary<ulong, System.__Canon>)0).Keys;
			bool flag5 = keys == null;
			value = null;
			num = num2;
			if (!flag5)
			{
				// not recovered: Unmanaged memory load: [3CFD6C8]
				object obj9 = 0;
				Dictionary<ulong, System.__Canon>.KeyCollection.Enumerator enumerator = keys.GetEnumerator();
				value = null;
				nint num3 = (nint)num2;
				Dictionary<ulong, System.__Canon>.KeyCollection.Enumerator enumerator2 = default;
				Dictionary<ulong, System.__Canon>.KeyCollection.Enumerator enumerator3 = default;
				Dictionary<ulong, System.__Canon>.KeyCollection.Enumerator enumerator4;
				while (enumerator2.MoveNext())
				{
					while (true)
					{
						int messageCount = PlatformClient.GetMessageCount(num2);
						if (messageCount <= 0)
						{
							break;
						}
						Message message2 = PlatformClient.PopMessage(num2, yield: true);
						object obj10 = obj;
						bool flag6 = obj2 == null;
						object obj11 = !flag6;
						if (obj11 == null)
						{
							obj2 = 1;
						}
						// not recovered: Unmanaged memory load: [v472 @ X0_v47+98]
						num3 = 0;
						// not recovered: Unmanaged memory load: [v324 @ X8_v17 (Il2CppClass<System.__Canon>)+8]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v324 @ X8_v17 (Il2CppClass<System.__Canon>)+8]
							bool flag7 = ((Dictionary<ulong, System.__Canon>)0).TryGetValue(num2, out value);
							bool flag8 = !flag7;
							object obj12 = (object)(&value);
							if (flag8)
							{
								continue;
							}
							bool flag9 = value == null;
							obj12 = (object)(&value);
							flag3 = (byte)num2 != 0;
							if (!flag9)
							{
								num3 = (nint)value;
								// not recovered: Unmanaged memory load: [v324 @ X8_v17 (Il2CppClass<System.__Canon>)+178]
								obj12 = 0;
								// not recovered: Indirect call: [v324 @ X8_v17 (Il2CppClass<System.__Canon>)+170] (should have been resolved before IL gen)
								continue;
							}
						}
						else
						{
							NullReferenceException ex = new NullReferenceException();
							object obj12 = 0;
							flag3 = true;
						}
						NullReferenceException ex2 = new NullReferenceException();
						num = 0uL;
						enumerator2 = enumerator3;
						obj13 = 0;
						enumerator4 = enumerator3;
						ex3 = (NullReferenceException)(&enumerator2);
						goto IL_02e0;
					}
				}
				// not recovered: Method not found @27B03C4
				num = 0uL;
				enumerator2 = enumerator3;
				obj13 = 0;
				enumerator4 = enumerator3;
				ex3 = (NullReferenceException)(&enumerator2);
				flag3 = false;
				ex4 = (NullReferenceException)(&enumerator2);
				goto IL_025f;
			}
		}
		goto IL_02e0;
		IL_02ee:
		// not recovered: Method not found @186C100
		object obj14;
		OutOfMemoryException ex5;
		if ((flag3 ? 1 : 0) == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num = 1uL;
			obj14 = obj13;
		}
		else
		{
			bool flag10 = !flag3;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag10)
			{
				goto IL_058d;
			}
			// not recovered: Method not found @3AE3D70
			object obj15 = default;
			obj14 = obj15;
			// not recovered: Method not found @3AE3D80
			obj13 = obj15;
		}
		// not recovered: Method not found @27B03C4
		bool flag11 = obj14 == null;
		flag3 = false;
		ex4 = ex3;
		if (flag11)
		{
			goto IL_025f;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		flag3 = false;
		ex5 = ex7;
		goto IL_058d;
		IL_025f:
		bool flag12 = num == 0;
		object obj16 = !flag12;
		if (obj16 == null)
		{
			return;
		}
		goto IL_02ee;
		IL_02e0:
		ex4 = new NullReferenceException();
		goto IL_02ee;
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0x2F62F4C", Offset = "0x2F5EF4C", Length = "0x1B0")]
	internal unsafe static void HandleMessage(Message msg)
	{
		// not recovered: Unmanaged memory load: [3CE5A58]
		object obj = 0;
		object obj2 = obj;
		bool flag = msg == null;
		System.__Canon value = null;
		object obj5 = default;
		OutOfMemoryException ex = default;
		object obj6 = default;
		object obj7 = default;
		nint num = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v49 @ X0_v3+98]
			object obj3 = 0;
			bool flag2 = obj3 == null;
			value = null;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CFD6B0]
				object obj4 = 0;
				if (((Dictionary<ulong, System.__Canon>)obj3).TryGetValue(msg.requestID, out value))
				{
					bool flag3 = value == null;
					obj5 = 0;
					ex = null;
					Message message = default;
					obj6 = (object)(&message);
					object obj8 = default;
					obj7 = (object)(&obj8);
					object obj9 = (object)(&message);
					num = (nint)msg.requestID;
					object obj10 = (object)(&value);
					if (flag3)
					{
						goto IL_0243;
					}
					nint num2 = (nint)value;
					// not recovered: Unmanaged memory load: [v240 @ X8_v24 (Il2CppClass<System.__Canon>)+170]
					obj9 = 0;
					// not recovered: Unmanaged memory load: [v240 @ X8_v24 (Il2CppClass<System.__Canon>)+178]
					obj10 = 0;
					// not recovered: Indirect call: [v240 @ X8_v24 (Il2CppClass<System.__Canon>)+170] (should have been resolved before IL gen)
					obj5 = 0;
					ex = null;
					obj6 = (object)(&message);
					obj7 = (object)(&obj8);
					num = (nint)msg;
					goto IL_0329;
				}
				return;
			}
		}
		goto IL_0235;
		IL_0251:
		OutOfMemoryException ex2 = new OutOfMemoryException();
		goto IL_025f;
		IL_025f:
		// not recovered: Method not found @186C100
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj5 = 1;
		}
		else
		{
			if (num != 1)
			{
				// not recovered: Method not found @17E41A0
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj11 = default;
			ex = (OutOfMemoryException)obj11;
		}
		goto IL_0329;
		IL_0243:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0251;
		IL_0235:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0243;
		IL_0329:
		object obj12 = obj;
		bool flag4 = obj7 == null;
		object obj13 = !flag4;
		if (obj13 == null)
		{
			obj7 = 1;
			obj12 = obj;
		}
		object obj14 = obj6;
		if (obj6 != null)
		{
			// not recovered: Unmanaged memory load: [v112 @ X0_v6+98]
			object obj9 = 0;
			if (obj9 != null)
			{
				// not recovered: Unmanaged memory load: [3CFD6A8]
				obj9 = 0;
				object obj10 = obj9;
				object obj15 = obj9;
				// not recovered: Unmanaged memory load: [v117 @ X8_v9+10]
				bool flag5 = ((Dictionary<ulong, System.__Canon>)obj15).Remove(0uL);
				bool flag6 = ex == null;
				object obj16 = !flag6;
				// not recovered: Unmanaged memory load: [v117 @ X8_v9+10]
				num = 0;
				if (obj16 != null)
				{
					goto IL_0251;
				}
				bool flag7 = obj5 == null;
				object obj17 = !flag7;
				// not recovered: Unmanaged memory load: [v117 @ X8_v9+10]
				num = 0;
				ex2 = ex;
				if (obj17 == null)
				{
					return;
				}
				goto IL_025f;
			}
		}
		goto IL_0235;
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0x2F630FC", Offset = "0x2F5F0FC", Length = "0x118")]
	internal static void SetNotificationCallback(ulong sessionId, Message.Callback callback)
	{
		if (callback != null)
		{
			// not recovered: Unmanaged memory load: [3CE5A58]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [3CF73D0]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v59 @ X0_v16+98]
			object obj4 = 0;
			object obj5 = new object();
			object obj6 = obj5 + 16;
			obj6 = callback;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v61 @ X8_v7+8]
			((Dictionary<ulong, System.__Canon>)0)[sessionId] = (System.__Canon)obj5;
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4FE8]
		object obj7 = 0;
		string message = default;
		Exception ex = new Exception(message);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ArgumentNullException ex2 = new ArgumentNullException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x1E3E3CC", Offset = "0x1E3A3CC", Length = "0xF8")]
	internal static void SetNotificationCallback<T>(ulong sessionId, Message<T>.Callback callback)
	{
		if (callback != null)
		{
			// not recovered: Unmanaged memory load: [3CE5A58]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v57 @ X0_v13+98]
			object obj3 = 0;
			System.__Canon value = null;
			// not recovered: Method not found @22F65F0
			// not recovered: Unmanaged memory load: [v60 @ X8_v7+8]
			((Dictionary<ulong, System.__Canon>)0)[sessionId] = value;
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4FE8]
		object obj4 = 0;
		string message = default;
		Exception ex = new Exception(message);
		// not recovered: Method not found @18338E0
		ArgumentNullException ex2 = new ArgumentNullException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x600005E")]
	[Address(RVA = "0x2F63244", Offset = "0x2F5F244", Length = "0x7C")]
	internal static void OnApplicationQuit()
	{
		// not recovered: Unmanaged memory load: [3CE5A58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @26BF84C
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X8_v6+98]
		object obj5 = 0;
		// not recovered: Method not found @26BF84C
	}

	[Token(Token = "0x600005F")]
	[Address(RVA = "0x2F632C0", Offset = "0x2F5F2C0", Length = "0xF8")]
	static Callback()
	{
		// not recovered: Unmanaged memory load: [3CEB928]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE5A58]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CEB930]
		object obj3 = 0;
		Dictionary<ulong, System.__Canon> dictionary = new Dictionary<ulong, System.__Canon>();
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v62 @ X8_v3+98]
		object obj5 = 0;
		obj5 = dictionary;
		object obj6 = obj2;
		// not recovered: Method not found @1833880
		Dictionary<ulong, System.__Canon> dictionary2 = new Dictionary<ulong, System.__Canon>();
		object obj7 = obj2;
		// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
		object obj9 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}
}
