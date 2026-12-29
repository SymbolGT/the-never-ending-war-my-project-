using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Ecom;
using Epic.OnlineServices.Friends;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.PlayerDataStorage;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.RTCAudio;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices;

[Token(Token = "0x2000002")]
public sealed class Helper
{
	[Token(Token = "0x2000003")]
	private struct Allocation
	{
		[Token(Token = "0x17000001")]
		[field: Token(Token = "0x4000007")]
		[field: Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int Size
		{
			[Token(Token = "0x600006B")]
			[Address(RVA = "0x1B2FB44", Offset = "0x1B2BB44", Length = "0x8")]
			get;
			[Token(Token = "0x600006C")]
			[Address(RVA = "0x1B2FB4C", Offset = "0x1B2BB4C", Length = "0x8")]
			private set;
		}

		[Token(Token = "0x17000002")]
		[field: Token(Token = "0x4000008")]
		[field: Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public unsafe object Cache
		{
			[Token(Token = "0x600006D")]
			[Address(RVA = "0x1B2FB54", Offset = "0x1B2BB54", Length = "0x8")]
			get;
			[CompilerGenerated]
			[Token(Token = "0x600006E")]
			[Address(RVA = "0x1B2FB5C", Offset = "0x1B2BB5C", Length = "0x8")]
			private set
			{
				object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				obj = value;
				// not recovered: Method not found @1833880
			}
		}

		[Token(Token = "0x17000003")]
		[field: Token(Token = "0x4000009")]
		[field: Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public bool? IsArrayItemAllocated
		{
			[Token(Token = "0x600006F")]
			[Address(RVA = "0x1B2FB64", Offset = "0x1B2BB64", Length = "0x8")]
			get;
			[Token(Token = "0x6000070")]
			[Address(RVA = "0x1B2FB6C", Offset = "0x1B2BB6C", Length = "0x8")]
			private set;
		}

		[Token(Token = "0x6000071")]
		[Address(RVA = "0x1B2EC0C", Offset = "0x1B2AC0C", Length = "0x30")]
		public unsafe Allocation(int size, object cache, bool? isArrayItemAllocated = null)
		{
			Size = size;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = cache;
			// not recovered: Method not found @1833880
			IsArrayItemAllocated = isArrayItemAllocated;
		}
	}

	[Token(Token = "0x2000004")]
	private struct PinnedBuffer
	{
		[Token(Token = "0x17000004")]
		[field: Token(Token = "0x400000A")]
		[field: Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public GCHandle Handle
		{
			[Token(Token = "0x6000072")]
			[Address(RVA = "0x1B2FB74", Offset = "0x1B2BB74", Length = "0x8")]
			get;
			[Token(Token = "0x6000073")]
			[Address(RVA = "0x1B2FB7C", Offset = "0x1B2BB7C", Length = "0x8")]
			private set;
		}

		[Token(Token = "0x17000005")]
		[field: Token(Token = "0x400000B")]
		[field: Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public int RefCount
		{
			[Token(Token = "0x6000074")]
			[Address(RVA = "0x1B2FB84", Offset = "0x1B2BB84", Length = "0x8")]
			get;
			[Token(Token = "0x6000075")]
			[Address(RVA = "0x1B2FB8C", Offset = "0x1B2BB8C", Length = "0x8")]
			set;
		}

		[Token(Token = "0x6000076")]
		[Address(RVA = "0x1B2F0EC", Offset = "0x1B2B0EC", Length = "0x10")]
		public PinnedBuffer(GCHandle handle)
		{
			Handle = handle;
			RefCount = 1;
		}
	}

	[Token(Token = "0x2000005")]
	private class DelegateHolder
	{
		[Token(Token = "0x17000006")]
		[field: Token(Token = "0x400000C")]
		[field: Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public List<Delegate> Delegates
		{
			[Token(Token = "0x6000077")]
			[Address(RVA = "0x1B2FB94", Offset = "0x1B2BB94", Length = "0x8")]
			get;
			[CompilerGenerated]
			[Token(Token = "0x6000078")]
			[Address(RVA = "0x1B2FB9C", Offset = "0x1B2BB9C", Length = "0x8")]
			private set
			{
				object obj = this + 16;
				obj = value;
				// not recovered: Method not found @1833880
			}
		}

		[Token(Token = "0x17000007")]
		[field: Token(Token = "0x400000D")]
		[field: Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public ulong? NotificationId
		{
			[Token(Token = "0x6000079")]
			[Address(RVA = "0x1B2FBA4", Offset = "0x1B2BBA4", Length = "0xC")]
			get;
			[Token(Token = "0x600007A")]
			[Address(RVA = "0x1B2FBB0", Offset = "0x1B2BBB0", Length = "0x8")]
			set;
		}

		[Token(Token = "0x600007B")]
		[Address(RVA = "0x1B2C184", Offset = "0x1B28184", Length = "0x184")]
		public DelegateHolder(params Delegate[] delegates)
		{
			// not recovered: Unmanaged memory load: [3CDBA20]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CDBA30]
			object obj2 = 0;
			List<System.__Canon> list = new List<System.__Canon>();
			object obj3 = this + 16;
			obj3 = list;
			// not recovered: Method not found @1833880
			base._002Ector();
			object obj4 = obj2;
			// not recovered: Unmanaged memory load: [v82 @ X0_v8+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v84 @ X8_v4+8]
			Func<System.__Canon, bool> predicate = (Func<System.__Canon, bool>)0;
			// not recovered: Unmanaged memory load: [v84 @ X8_v4+8]
			bool flag = (nint)0 == 0;
			object obj6 = !flag;
			if (obj6 == null)
			{
				// not recovered: Unmanaged memory load: [3CDBA40]
				object obj7 = 0;
				object obj8 = default;
				Func<System.__Canon, bool> func = new Func<System.__Canon, bool>(obj5, (IntPtr)obj8);
				// not recovered: Unmanaged memory load: [3CDBA50]
				obj8 = 0;
				object obj9 = obj2;
				// not recovered: Unmanaged memory load: [v121 @ X8_v11+98]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v121 @ X8_v11+98]
				object obj11 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				predicate = func;
			}
			IEnumerable<System.__Canon> collection = ((IEnumerable<System.__Canon>)(object)delegates).Where(predicate);
			((List<System.__Canon>)obj3).AddRange(collection);
		}
	}

	[Serializable]
	[CompilerGenerated]
	[Token(Token = "0x2000008")]
	private sealed class _003C_003Ec__3<TCallbackInfoInternal, TCallback, TCallbackInfo> where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct, ICallbackInfo
	{
		[Token(Token = "0x4000013")]
		public static readonly _003C_003Ec__3<TCallbackInfoInternal, TCallback, TCallbackInfo> _003C_003E9;

		[Token(Token = "0x4000014")]
		public static Func<Delegate, bool> _003C_003E9__3_0;

		[Token(Token = "0x6000083")]
		[Address(RVA = "0x21024D0", Offset = "0x20FE4D0", Length = "0x5C")]
		static _003C_003Ec__3()
		{
			ArgumentNullException ex = (ArgumentNullException)0;
			object obj = new object();
			nint num = 0;
			IntPtr intPtr = num;
			// not recovered: Unmanaged memory load: [v35 @ X8_v2 (Il2CppClass<Il2CppMethodRgctx<Epic.OnlineServices.Helper+<>c__3`3::.cctor>>)+98]
			object obj2 = 0;
			obj2 = obj;
			nint num2 = 0;
			IntPtr intPtr2 = num2;
			// not recovered: Method not found @1833880
		}

		[Token(Token = "0x6000084")]
		[Address(RVA = "0x2104338", Offset = "0x2100338", Length = "0x8")]
		public _003C_003Ec__3()
		{
		}

		[Token(Token = "0x6000085")]
		[Address(RVA = "0x210252C", Offset = "0x20FE52C", Length = "0x24")]
		internal bool _003CTryGetCallback_003Eb__3_0(Delegate d)
		{
			if ((object)d != null)
			{
				nint num = 0;
				// not recovered: Unmanaged memory load: [v2 @ X8_v1 (Il2CppMethodRgctx<Epic.OnlineServices.Helper+<>c__3`3::<TryGetCallback>b__3_0>)+18]
				object obj = 0 - d;
				return obj == null;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Serializable]
	[CompilerGenerated]
	[Token(Token = "0x2000009")]
	private sealed class _003C_003Ec__4<TCallbackInfoInternal, TCallback, TCallbackInfo> where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct, ICallbackInfo
	{
		[Token(Token = "0x4000015")]
		public static readonly _003C_003Ec__4<TCallbackInfoInternal, TCallback, TCallbackInfo> _003C_003E9;

		[Token(Token = "0x4000016")]
		public static Func<Delegate, bool> _003C_003E9__4_0;

		[Token(Token = "0x6000086")]
		[Address(RVA = "0x210443C", Offset = "0x210043C", Length = "0x5C")]
		static _003C_003Ec__4()
		{
			ArgumentNullException ex = (ArgumentNullException)0;
			object obj = new object();
			nint num = 0;
			IntPtr intPtr = num;
			// not recovered: Unmanaged memory load: [v35 @ X8_v2 (Il2CppClass<Il2CppMethodRgctx<Epic.OnlineServices.Helper+<>c__4`3::.cctor>>)+98]
			object obj2 = 0;
			obj2 = obj;
			nint num2 = 0;
			IntPtr intPtr2 = num2;
			// not recovered: Method not found @1833880
		}

		[Token(Token = "0x6000087")]
		[Address(RVA = "0x2108324", Offset = "0x2104324", Length = "0x8")]
		public _003C_003Ec__4()
		{
		}

		[Token(Token = "0x6000088")]
		[Address(RVA = "0x2104498", Offset = "0x2100498", Length = "0x24")]
		internal bool _003CTryGetAndRemoveCallback_003Eb__4_0(Delegate d)
		{
			if ((object)d != null)
			{
				nint num = 0;
				// not recovered: Unmanaged memory load: [v2 @ X8_v1 (Il2CppMethodRgctx<Epic.OnlineServices.Helper+<>c__4`3::<TryGetAndRemoveCallback>b__4_0>)+18]
				object obj = 0 - d;
				return obj == null;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Serializable]
	[CompilerGenerated]
	[Token(Token = "0x200000A")]
	private sealed class _003C_003Ec__5<TCallbackInfoInternal, TCallback, TCallbackInfo> where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct
	{
		[Token(Token = "0x4000017")]
		public static readonly _003C_003Ec__5<TCallbackInfoInternal, TCallback, TCallbackInfo> _003C_003E9;

		[Token(Token = "0x4000018")]
		public static Func<Delegate, bool> _003C_003E9__5_0;

		[Token(Token = "0x6000089")]
		[Address(RVA = "0x21084F4", Offset = "0x21044F4", Length = "0x5C")]
		static _003C_003Ec__5()
		{
			ArgumentNullException ex = (ArgumentNullException)0;
			object obj = new object();
			nint num = 0;
			IntPtr intPtr = num;
			// not recovered: Unmanaged memory load: [v35 @ X8_v2 (Il2CppClass<Il2CppMethodRgctx<Epic.OnlineServices.Helper+<>c__5`3::.cctor>>)+98]
			object obj2 = 0;
			obj2 = obj;
			nint num2 = 0;
			IntPtr intPtr2 = num2;
			// not recovered: Method not found @1833880
		}

		[Token(Token = "0x600008A")]
		[Address(RVA = "0x21087DC", Offset = "0x21047DC", Length = "0x8")]
		public _003C_003Ec__5()
		{
		}

		[Token(Token = "0x600008B")]
		[Address(RVA = "0x2108550", Offset = "0x2104550", Length = "0x24")]
		internal bool _003CTryGetStructCallback_003Eb__5_0(Delegate d)
		{
			if ((object)d != null)
			{
				nint num = 0;
				// not recovered: Unmanaged memory load: [v2 @ X8_v1 (Il2CppMethodRgctx<Epic.OnlineServices.Helper+<>c__5`3::<TryGetStructCallback>b__5_0>)+18]
				object obj = 0 - d;
				return obj == null;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Serializable]
	[CompilerGenerated]
	[Token(Token = "0x200000B")]
	private sealed class _003C_003Ec__8<TCallback> where TCallback : class
	{
		[Token(Token = "0x4000019")]
		public static readonly _003C_003Ec__8<TCallback> _003C_003E9;

		[Token(Token = "0x400001A")]
		public static Func<Delegate, bool> _003C_003E9__8_0;

		[Token(Token = "0x600008C")]
		[Address(RVA = "0x2108BBC", Offset = "0x2104BBC", Length = "0x5C")]
		static _003C_003Ec__8()
		{
			ArgumentNullException ex = (ArgumentNullException)0;
			object obj = new object();
			nint num = 0;
			IntPtr intPtr = num;
			// not recovered: Unmanaged memory load: [v35 @ X8_v2 (Il2CppClass<Il2CppMethodRgctx<Epic.OnlineServices.Helper+<>c__8`1::.cctor>>)+98]
			object obj2 = 0;
			obj2 = obj;
			nint num2 = 0;
			IntPtr intPtr2 = num2;
			// not recovered: Method not found @1833880
		}

		[Token(Token = "0x600008D")]
		[Address(RVA = "0x2108C18", Offset = "0x2104C18", Length = "0x8")]
		public _003C_003Ec__8()
		{
		}

		[Token(Token = "0x600008E")]
		[Address(RVA = "0x2108C20", Offset = "0x2104C20", Length = "0x24")]
		internal bool _003CTryGetStaticCallback_003Eb__8_0(Delegate d)
		{
			if ((object)d != null)
			{
				nint num = 0;
				// not recovered: Unmanaged memory load: [v2 @ X8_v1 (Il2CppMethodRgctx<Epic.OnlineServices.Helper+<>c__8`1::<TryGetStaticCallback>b__8_0>)+18]
				object obj = 0 - d;
				return obj == null;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Token(Token = "0x4000001")]
	private static Dictionary<ulong, Allocation> s_Allocations;

	[Token(Token = "0x4000002")]
	private static Dictionary<ulong, PinnedBuffer> s_PinnedBuffers;

	[Token(Token = "0x4000003")]
	private static Dictionary<IntPtr, DelegateHolder> s_Callbacks;

	[Token(Token = "0x4000004")]
	private static Dictionary<string, DelegateHolder> s_StaticCallbacks;

	[Token(Token = "0x4000005")]
	private static long s_LastClientDataId;

	[Token(Token = "0x4000006")]
	private static Dictionary<IntPtr, object> s_ClientDatas;

	[Token(Token = "0x6000001")]
	[Address(RVA = "0x1B2BE4C", Offset = "0x1B27E4C", Length = "0x1A8")]
	internal unsafe static void AddCallback(out IntPtr clientDataPointer, object clientData, params Delegate[] delegates)
	{
		// not recovered: Unmanaged memory load: [3CDBA00]
		object obj = 0;
		IntPtr value = AddClientData(clientData);
		clientDataPointer.m_value = (void*)value;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X8_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v65 @ X8_v5+10]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [3CDBA08]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v73 @ X8_v6+98]
		object obj6 = 0;
		DelegateHolder delegateHolder = new DelegateHolder(delegates);
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+10]
		bool flag = (nint)0 == 0;
		System.__Canon _Canon = null;
		Delegate[] array = delegates;
		object obj7 = 0;
		OutOfMemoryException ex = null;
		nint num;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CDBA10]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v77 @ X8_v7+10]
			((Dictionary<IntPtr, System.__Canon>)0).Add((nint)clientDataPointer.m_value, (System.__Canon)(object)delegateHolder);
			_Canon = (System.__Canon)(object)delegateHolder;
			num = (nint)clientDataPointer.m_value;
			obj7 = 0;
			ex = null;
			goto IL_0132;
		}
		goto IL_01f0;
		IL_01f0:
		NullReferenceException ex2 = new NullReferenceException();
		if ((nint)array == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num = (nint)array;
			obj7 = 1;
		}
		else
		{
			if ((nint)array != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num = (nint)array;
			object obj9 = default;
			ex = (OutOfMemoryException)obj9;
		}
		goto IL_0132;
		IL_0132:
		object obj10 = (object)(&lockTaken);
		bool flag2 = obj10 == null;
		array = (Delegate[])num;
		if (!flag2)
		{
			object obj12 = default;
			object obj11 = (object)(&obj12);
			Monitor.Exit(obj11);
			array = null;
		}
		bool flag3 = ex == null;
		object obj13 = !flag3;
		if (obj13 == null)
		{
			bool flag4 = obj7 == null;
			object obj14 = !flag4;
			OutOfMemoryException ex3 = ex;
			if (obj14 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex3 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		goto IL_01f0;
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x1B2C308", Offset = "0x1B28308", Length = "0x280")]
	internal unsafe static void AddCallback(IntPtr clientDataPointer, params Delegate[] delegates)
	{
		// not recovered: Unmanaged memory load: [3CDBA00]
		Func<System.__Canon, bool> func = (Func<System.__Canon, bool>)0;
		nint num = (nint)func;
		// not recovered: Unmanaged memory load: [v53 @ X0_v3 (Il2CppClass<System.Func`2<System.__Canon, System.Boolean>>)+98]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v55 @ X8_v4+10]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		nint num2 = (nint)func;
		// not recovered: Unmanaged memory load: [v72 @ X8_v5 (Il2CppClass<System.Func`2<System.__Canon, System.Boolean>>)+98]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [v73 @ X8_v6+10]
		bool flag = (nint)0 == 0;
		NullReferenceException ex = null;
		object obj3 = 0;
		object obj4 = (object)(&lockTaken);
		IEnumerable<System.__Canon> enumerable = (IEnumerable<System.__Canon>)(&lockTaken);
		System.__Canon value = null;
		object obj5 = 0;
		nint num3 = clientDataPointer;
		nint num4;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CDBA58]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v73 @ X8_v6+10]
			bool flag2 = ((Dictionary<IntPtr, System.__Canon>)0).TryGetValue(clientDataPointer, out value);
			bool flag3 = !flag2;
			ex = null;
			obj3 = 0;
			obj4 = (object)(&lockTaken);
			enumerable = (IEnumerable<System.__Canon>)(nint)clientDataPointer;
			obj5 = (object)(&value);
			num3 = clientDataPointer;
			if (!flag3)
			{
				bool flag4 = value == null;
				ex = null;
				obj3 = 0;
				obj4 = (object)(&lockTaken);
				num4 = clientDataPointer;
				obj5 = (object)(&value);
				num3 = clientDataPointer;
				if (flag4)
				{
					goto IL_0319;
				}
				// not recovered: Unmanaged memory load: [3CDBA68]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v123 @ stack_-48_v5 (System.__Canon)+10]
				num3 = 0;
				object obj9 = obj8;
				// not recovered: Unmanaged memory load: [v291 @ X0_v32+DC]
				obj4 = 0;
				// not recovered: Unmanaged memory load: [v291 @ X0_v32+98]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v293 @ X8_v22+8]
				func = (Func<System.__Canon, bool>)0;
				// not recovered: Unmanaged memory load: [v293 @ X8_v22+8]
				bool flag5 = (nint)0 == 0;
				object obj11 = !flag5;
				if (obj11 == null)
				{
					// not recovered: Unmanaged memory load: [3CDBA40]
					object obj12 = 0;
					object obj13 = default;
					Func<System.__Canon, bool> func2 = new Func<System.__Canon, bool>(obj10, (IntPtr)obj13);
					// not recovered: Unmanaged memory load: [3CDBA60]
					obj13 = 0;
					object obj14 = obj8;
					// not recovered: Unmanaged memory load: [v356 @ X8_v30+98]
					obj4 = 0;
					// not recovered: Unmanaged memory load: [v356 @ X8_v30+98]
					object obj15 = (nint)0 + (nint)8;
					// not recovered: Method not found @1833880
					obj7 = 0;
					func = func2;
				}
				// not recovered: Unmanaged memory load: [3CDBA38]
				object obj16 = 0;
				obj5 = obj16;
				IEnumerable<System.__Canon> enumerable2 = ((IEnumerable<System.__Canon>)(object)delegates).Where(func);
				bool flag6 = num3 == 0;
				ex = null;
				obj3 = 0;
				enumerable = enumerable2;
				if (flag6)
				{
					goto IL_032f;
				}
				// not recovered: Unmanaged memory load: [3CDBA48]
				object obj17 = 0;
				obj5 = obj17;
				((List<System.__Canon>)num3).AddRange(enumerable2);
				ex = null;
				obj3 = 0;
				enumerable = enumerable2;
			}
			goto IL_0245;
		}
		goto IL_02f4;
		IL_02f4:
		NullReferenceException ex2 = new NullReferenceException();
		num4 = (nint)enumerable;
		goto IL_030a;
		IL_0245:
		object obj18 = (object)(&lockTaken);
		if (obj18 != null)
		{
			object obj20 = default;
			object obj19 = (object)(&obj20);
			Monitor.Exit(obj19);
			enumerable = null;
		}
		bool flag7 = ex == null;
		object obj21 = !flag7;
		if (obj21 == null)
		{
			bool flag8 = obj3 == null;
			object obj22 = !flag8;
			num4 = (nint)enumerable;
			ex2 = ex;
			if (obj22 == null)
			{
				return;
			}
			goto IL_030a;
		}
		OutOfMemoryException ex3 = new OutOfMemoryException();
		goto IL_02f4;
		IL_032f:
		NullReferenceException ex4 = new NullReferenceException();
		if ((nint)enumerable == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = 1;
		}
		else
		{
			if ((nint)enumerable != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj23 = default;
			ex = (NullReferenceException)obj23;
		}
		goto IL_0245;
		IL_0319:
		NullReferenceException ex5 = new NullReferenceException();
		enumerable = (IEnumerable<System.__Canon>)num4;
		goto IL_032f;
		IL_030a:
		// not recovered: Method not found @186C100
		goto IL_0319;
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x1B2C588", Offset = "0x1B28588", Length = "0x164")]
	internal unsafe static void RemoveCallback(IntPtr clientDataPointer)
	{
		// not recovered: Unmanaged memory load: [3CDBA00]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v4+10]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X8_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v63 @ X8_v6+10]
		bool flag = (nint)0 == 0;
		NullReferenceException ex = null;
		object obj6 = 0;
		nint num = (nint)(&lockTaken);
		object obj7 = 0;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CDBA70]
			object obj8 = 0;
			obj7 = obj8;
			// not recovered: Unmanaged memory load: [v63 @ X8_v6+10]
			bool flag2 = ((Dictionary<IntPtr, System.__Canon>)0).Remove(clientDataPointer);
			ex = null;
			obj6 = 0;
			num = clientDataPointer;
			goto IL_0061;
		}
		goto IL_0115;
		IL_0115:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0123;
		IL_0061:
		object obj9 = (object)(&lockTaken);
		if (obj9 != null)
		{
			object obj11 = default;
			object obj10 = (object)(&obj11);
			Monitor.Exit(obj10);
			num = 0;
		}
		bool flag3 = ex == null;
		object obj12 = !flag3;
		if (obj12 == null)
		{
			bool flag4 = obj6 == null;
			object obj13 = !flag4;
			ex2 = ex;
			if (obj13 == null)
			{
				RemoveClientData(clientDataPointer);
				return;
			}
			goto IL_0123;
		}
		OutOfMemoryException ex3 = new OutOfMemoryException();
		goto IL_0115;
		IL_0123:
		// not recovered: Method not found @186C100
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = 1;
		}
		else
		{
			if (num != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj14 = default;
			ex = (NullReferenceException)obj14;
		}
		goto IL_0061;
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x1ECF138", Offset = "0x1ECB138", Length = "0x2B4")]
	internal unsafe static bool TryGetCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct, ICallbackInfo
	{
		object obj = 64352256 + 2040;
		Get<AudioBeforeRenderCallbackInfoInternal, AudioBeforeRenderCallbackInfo>(ref System.Runtime.CompilerServices.Unsafe.As<TCallbackInfoInternal, AudioBeforeRenderCallbackInfoInternal>(ref callbackInfoInternal), out System.Runtime.CompilerServices.Unsafe.As<TCallbackInfo, AudioBeforeRenderCallbackInfo>(ref callbackInfo), out var clientDataPointer);
		ref TCallback reference = ref *(TCallback*)null;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X8_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v73 @ X8_v5+10]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v83 @ X8_v6+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v84 @ X8_v7+10]
		object obj8;
		OutOfMemoryException ex;
		bool result;
		nint num;
		if ((nint)0 != 0)
		{
			object obj6 = 64409600 + 3160;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v84 @ X8_v7+10]
			bool flag = ((Dictionary<IntPtr, System.__Canon>)0).TryGetValue(clientDataPointer, out var value);
			bool flag2 = !flag;
			obj8 = 0;
			ex = null;
			num = clientDataPointer;
			object obj9 = (object)(&value);
			if (flag2)
			{
				goto IL_0342;
			}
			bool flag3 = value == null;
			num = clientDataPointer;
			obj9 = (object)(&value);
			if (!flag3)
			{
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v217 @ X0_v33 (Il2CppClass<Epic.OnlineServices.Helper+<>c__3`3<TCallbackInfoInternal, TCallback, TCallbackInfo>>)+98]
				object CS_0024_003C_003E8__locals0 = 0;
				// not recovered: Unmanaged memory load: [v221 @ X8_v24+8]
				Func<System.__Canon, bool> func = (Func<System.__Canon, bool>)0;
				// not recovered: Unmanaged memory load: [v221 @ X8_v24+8]
				bool flag4 = (nint)0 == 0;
				object obj10 = !flag4;
				if (obj10 == null)
				{
					object obj11 = 64323584 + 368;
					Func<System.__Canon, bool> func2 = [Token(Token = "0x6000085")] [Address(RVA = "0x210252C", Offset = "0x20FE52C", Length = "0x24")] (Delegate d) =>
					{
						if ((object)d == null)
						{
							NullReferenceException ex7 = new NullReferenceException();
							return (byte)(int)ex7 != 0;
						}
						nint num5 = 0;
						// not recovered: Unmanaged memory load: [v2 @ X8_v1 (Il2CppMethodRgctx<Epic.OnlineServices.Helper+<>c__3`3::<TryGetCallback>b__3_0>)+18]
						object obj22 = 0 - d;
						return obj22 == null;
					};
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v307 @ X8_v33 (Il2CppClass<Epic.OnlineServices.Helper+<>c__3`3<TCallbackInfoInternal, TCallback, TCallbackInfo>>)+98]
					object obj12 = 0;
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [v310 @ X8_v36 (Il2CppClass<Epic.OnlineServices.Helper+<>c__3`3<TCallbackInfoInternal, TCallback, TCallbackInfo>>)+98]
					_003C_003Ec__3<TCallbackInfoInternal, TCallback, TCallbackInfo> obj13 = (_003C_003Ec__3<TCallbackInfoInternal, TCallback, TCallbackInfo>)((nint)0 + (nint)8);
					bool flag5 = obj13._003CTryGetCallback_003Eb__3_0(func2);
					obj7 = 0;
					func = func2;
				}
				object obj14 = 64466944 + 1240;
				obj9 = obj14;
				// not recovered: Method not found @1E72B88
				// not recovered: Method not found @1833984
				object obj15 = default;
				reference = ref *(TCallback*)obj15;
				// not recovered: Method not found @1833984
				// not recovered: Method not found @1833880
				bool flag6 = callback == null;
				bool flag7 = !flag6;
				obj8 = 0;
				ex = null;
				IntPtr intPtr = default;
				num = intPtr;
				result = flag7;
				goto IL_044b;
			}
		}
		else
		{
			NullReferenceException ex2 = new NullReferenceException();
			object obj7 = 0;
			num = (nint)(&lockTaken);
			object obj9 = 0;
		}
		NullReferenceException ex3 = new NullReferenceException();
		NullReferenceException ex4;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = 1;
			ex = null;
		}
		else
		{
			bool flag8 = num != 1;
			ex4 = ex3;
			if (flag8)
			{
				goto IL_0470;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = 0;
			object obj16 = default;
			ex = (OutOfMemoryException)obj16;
		}
		goto IL_0342;
		IL_0470:
		// not recovered: Method not found @15D5390
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_044b:
		object obj17 = (object)(&lockTaken);
		if (obj17 != null)
		{
			object obj19 = default;
			object obj18 = (object)(&obj19);
			Monitor.Exit(obj18);
			num = 0;
		}
		bool flag9 = ex == null;
		object obj20 = !flag9;
		if (obj20 == null)
		{
			bool flag10 = obj8 == null;
			object obj21 = !flag10;
			OutOfMemoryException ex5 = ex;
			if (obj21 == null)
			{
				return result;
			}
		}
		else
		{
			OutOfMemoryException ex5 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex6 = default;
		ex4 = ex6;
		goto IL_0470;
		IL_0342:
		result = false;
		goto IL_044b;
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x1EB6090", Offset = "0x1EB2090", Length = "0x32C")]
	internal unsafe static bool TryGetAndRemoveCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct, ICallbackInfo
	{
		// not recovered: Unmanaged memory load: [3CDBA00]
		object obj = 0;
		// not recovered: Method not found @1EA4F84
		ref TCallback reference = ref *(TCallback*)null;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v73 @ X8_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v76 @ X8_v5+10]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v86 @ X8_v6+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v87 @ X8_v7+10]
		IntPtr intPtr = default;
		object obj8;
		OutOfMemoryException ex;
		object obj17;
		nint num;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CDBA58]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v87 @ X8_v7+10]
			bool flag = ((Dictionary<IntPtr, System.__Canon>)0).TryGetValue(intPtr, out var value);
			bool flag2 = !flag;
			obj8 = 0;
			ex = null;
			num = intPtr;
			object obj9 = (object)(&value);
			if (flag2)
			{
				goto IL_0379;
			}
			bool flag3 = value == null;
			num = intPtr;
			obj9 = (object)(&value);
			if (!flag3)
			{
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v236 @ X0_v44 (Il2CppClass<Epic.OnlineServices.Helper+<>c__4`3<TCallbackInfoInternal, TCallback, TCallbackInfo>>)+98]
				object CS_0024_003C_003E8__locals0 = 0;
				// not recovered: Unmanaged memory load: [v240 @ X8_v28+8]
				Func<System.__Canon, bool> func = (Func<System.__Canon, bool>)0;
				// not recovered: Unmanaged memory load: [v240 @ X8_v28+8]
				bool flag4 = (nint)0 == 0;
				object obj10 = !flag4;
				if (obj10 == null)
				{
					// not recovered: Unmanaged memory load: [3CDBA40]
					object obj11 = 0;
					Func<System.__Canon, bool> func2 = [Token(Token = "0x6000088")] [Address(RVA = "0x2104498", Offset = "0x2100498", Length = "0x24")] (Delegate d) =>
					{
						if ((object)d == null)
						{
							NullReferenceException ex8 = new NullReferenceException();
							return (byte)(int)ex8 != 0;
						}
						nint num5 = 0;
						// not recovered: Unmanaged memory load: [v2 @ X8_v1 (Il2CppMethodRgctx<Epic.OnlineServices.Helper+<>c__4`3::<TryGetAndRemoveCallback>b__4_0>)+18]
						object obj30 = 0 - d;
						return obj30 == null;
					};
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v331 @ X8_v38 (Il2CppClass<Epic.OnlineServices.Helper+<>c__4`3<TCallbackInfoInternal, TCallback, TCallbackInfo>>)+98]
					object obj12 = 0;
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [v334 @ X8_v41 (Il2CppClass<Epic.OnlineServices.Helper+<>c__4`3<TCallbackInfoInternal, TCallback, TCallbackInfo>>)+98]
					_003C_003Ec__4<TCallbackInfoInternal, TCallback, TCallbackInfo> obj13 = (_003C_003Ec__4<TCallbackInfoInternal, TCallback, TCallbackInfo>)((nint)0 + (nint)8);
					bool flag5 = obj13._003CTryGetAndRemoveCallback_003Eb__4_0(func2);
					obj7 = 0;
					func = func2;
				}
				// not recovered: Unmanaged memory load: [3CE5F08]
				object obj14 = 0;
				obj9 = obj14;
				// not recovered: Method not found @1E72B88
				// not recovered: Method not found @1833984
				object obj15 = default;
				reference = ref *(TCallback*)obj15;
				// not recovered: Method not found @1833984
				// not recovered: Method not found @1833880
				bool flag6 = value == null;
				IntPtr intPtr2 = default;
				num = intPtr2;
				if (flag6)
				{
					goto IL_02cd;
				}
				// not recovered: Unmanaged memory load: [v96 @ stack_-58_v7 (System.__Canon)+18]
				bool flag7 = (nint)0 == 0;
				object obj16 = !flag7;
				obj8 = 0;
				ex = null;
				num = intPtr2;
				obj17 = obj16;
				goto IL_0579;
			}
		}
		else
		{
			NullReferenceException ex2 = new NullReferenceException();
			object obj7 = 0;
			num = (nint)(&lockTaken);
			object obj9 = 0;
		}
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_02cd;
		IL_059e:
		// not recovered: Method not found @15D5390
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_0379:
		obj17 = 0;
		goto IL_0579;
		IL_02cd:
		NullReferenceException ex4 = new NullReferenceException();
		NullReferenceException ex5;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = 1;
			ex = null;
		}
		else
		{
			bool flag8 = num != 1;
			ex5 = ex4;
			if (flag8)
			{
				goto IL_059e;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = 0;
			object obj18 = default;
			ex = (OutOfMemoryException)obj18;
		}
		goto IL_0379;
		IL_0579:
		object obj19 = (object)(&lockTaken);
		if (obj19 != null)
		{
			object obj21 = default;
			object obj20 = (object)(&obj21);
			Monitor.Exit(obj20);
			num = 0;
		}
		bool flag9 = ex == null;
		object obj22 = !flag9;
		if (obj22 == null)
		{
			bool flag10 = obj8 == null;
			object obj23 = !flag10;
			OutOfMemoryException ex6 = ex;
			if (obj23 == null)
			{
				bool flag11 = callback == null;
				object obj24 = !flag11;
				object obj25 = ~obj24;
				object obj26 = ((obj25 != null) ? ((object)1) : obj17);
				object obj27 = obj26 & 1;
				bool flag12 = obj27 == null;
				object obj28 = !flag12;
				if (obj28 == null)
				{
					Result? resultCode = System.Runtime.CompilerServices.Unsafe.As<TCallbackInfo, AcceptInviteCallbackInfo>(ref callbackInfo).GetResultCode();
					object obj29 = (Nullable)resultCode & 0xFF;
					if (obj29 != null)
					{
						Result? resultCode2 = System.Runtime.CompilerServices.Unsafe.As<TCallbackInfo, AcceptInviteCallbackInfo>(ref callbackInfo).GetResultCode();
						Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum = default;
						Unity.IL2CPP.Metadata.__Il2CppInt32Enum value2 = _Il2CppInt32Enum.Value;
						if (Common.IsOperationComplete((Result)value2))
						{
							RemoveCallback(intPtr);
						}
					}
				}
				bool flag13 = callback == null;
				return !flag13;
			}
		}
		else
		{
			OutOfMemoryException ex6 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex7 = default;
		ex5 = ex7;
		goto IL_059e;
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x1ED98B8", Offset = "0x1ED58B8", Length = "0x2B4")]
	internal unsafe static bool TryGetStructCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct
	{
		object obj = 64352256 + 2040;
		Get<FileTransferProgressCallbackInfoInternal, FileTransferProgressCallbackInfo>(ref System.Runtime.CompilerServices.Unsafe.As<TCallbackInfoInternal, FileTransferProgressCallbackInfoInternal>(ref callbackInfoInternal), out System.Runtime.CompilerServices.Unsafe.As<TCallbackInfo, FileTransferProgressCallbackInfo>(ref callbackInfo), out var clientDataPointer);
		ref TCallback reference = ref *(TCallback*)null;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X8_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v73 @ X8_v5+10]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v83 @ X8_v6+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v84 @ X8_v7+10]
		object obj8;
		OutOfMemoryException ex;
		bool result;
		object obj7;
		object obj9;
		nint num;
		if ((nint)0 != 0)
		{
			object obj6 = 64409600 + 3160;
			obj7 = obj6;
			// not recovered: Unmanaged memory load: [v84 @ X8_v7+10]
			bool flag = ((Dictionary<IntPtr, System.__Canon>)0).TryGetValue(clientDataPointer, out var value);
			bool flag2 = !flag;
			obj8 = 0;
			ex = null;
			num = clientDataPointer;
			obj9 = (object)(&value);
			if (!flag2)
			{
				bool flag3 = value == null;
				num = clientDataPointer;
				obj9 = (object)(&value);
				if (flag3)
				{
					goto IL_02b0;
				}
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v212 @ X0_v33 (Il2CppClass<Epic.OnlineServices.Helper+<>c__5`3<TCallbackInfoInternal, TCallback, TCallbackInfo>>)+98]
				object CS_0024_003C_003E8__locals0 = 0;
				// not recovered: Unmanaged memory load: [v216 @ X8_v24+8]
				Func<System.__Canon, bool> func = (Func<System.__Canon, bool>)0;
				// not recovered: Unmanaged memory load: [v216 @ X8_v24+8]
				bool flag4 = (nint)0 == 0;
				object obj10 = !flag4;
				if (obj10 == null)
				{
					object obj11 = 64323584 + 368;
					Func<System.__Canon, bool> func2 = [Token(Token = "0x600008B")] [Address(RVA = "0x2108550", Offset = "0x2104550", Length = "0x24")] (Delegate d) =>
					{
						if ((object)d == null)
						{
							NullReferenceException ex7 = new NullReferenceException();
							return (byte)(int)ex7 != 0;
						}
						nint num5 = 0;
						// not recovered: Unmanaged memory load: [v2 @ X8_v1 (Il2CppMethodRgctx<Epic.OnlineServices.Helper+<>c__5`3::<TryGetStructCallback>b__5_0>)+18]
						object obj22 = 0 - d;
						return obj22 == null;
					};
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v303 @ X8_v33 (Il2CppClass<Epic.OnlineServices.Helper+<>c__5`3<TCallbackInfoInternal, TCallback, TCallbackInfo>>)+98]
					object obj12 = 0;
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [v306 @ X8_v36 (Il2CppClass<Epic.OnlineServices.Helper+<>c__5`3<TCallbackInfoInternal, TCallback, TCallbackInfo>>)+98]
					_003C_003Ec__5<TCallbackInfoInternal, TCallback, TCallbackInfo> obj13 = (_003C_003Ec__5<TCallbackInfoInternal, TCallback, TCallbackInfo>)((nint)0 + (nint)8);
					bool flag5 = obj13._003CTryGetStructCallback_003Eb__5_0(func2);
					obj7 = 0;
					func = func2;
				}
				object obj14 = 64466944 + 1240;
				obj9 = obj14;
				// not recovered: Method not found @1E72B88
				// not recovered: Method not found @1833984
				object obj15 = default;
				reference = ref *(TCallback*)obj15;
				// not recovered: Method not found @1833984
				// not recovered: Method not found @1833880
				bool flag6 = callback == null;
				obj8 = 0;
				ex = null;
				IntPtr intPtr = default;
				num = intPtr;
				if (!flag6)
				{
					obj8 = 0;
					ex = null;
					num = intPtr;
					result = true;
					goto IL_0465;
				}
			}
			goto IL_035c;
		}
		NullReferenceException ex2 = new NullReferenceException();
		obj7 = 0;
		num = (nint)(&lockTaken);
		obj9 = 0;
		goto IL_02b0;
		IL_048a:
		// not recovered: Method not found @15D5390
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_0465:
		object obj16 = (object)(&lockTaken);
		if (obj16 != null)
		{
			object obj18 = default;
			object obj17 = (object)(&obj18);
			Monitor.Exit(obj17);
			num = 0;
		}
		bool flag7 = ex == null;
		object obj19 = !flag7;
		if (obj19 == null)
		{
			bool flag8 = obj8 == null;
			object obj20 = !flag8;
			OutOfMemoryException ex3 = ex;
			if (obj20 == null)
			{
				return result;
			}
		}
		else
		{
			OutOfMemoryException ex3 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex5 = default;
		NullReferenceException ex4 = ex5;
		goto IL_048a;
		IL_035c:
		result = false;
		goto IL_0465;
		IL_02b0:
		NullReferenceException ex6 = new NullReferenceException();
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = 1;
			ex = null;
		}
		else
		{
			bool flag9 = num != 1;
			ex4 = ex6;
			if (flag9)
			{
				goto IL_048a;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = 0;
			object obj21 = default;
			ex = (OutOfMemoryException)obj21;
		}
		goto IL_035c;
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x1B2C848", Offset = "0x1B28848", Length = "0x1E0")]
	internal unsafe static void RemoveCallbackByNotificationId(ulong notificationId)
	{
		// not recovered: Unmanaged memory load: [3CDBA80]
		Func<KeyValuePair<IntPtr, System.__Canon>, bool> func = (Func<KeyValuePair<IntPtr, System.__Canon>, bool>)0;
		object obj = new object();
		object obj11 = default;
		object obj12 = default;
		OutOfMemoryException ex = default;
		object obj13 = default;
		Func<KeyValuePair<IntPtr, System.__Canon>, bool> func3;
		nint clientDataPointer;
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [3CDBA00]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v63 @ X0_v27+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v65 @ X8_v15+10]
			bool lockTaken = default;
			Monitor.Enter(0, ref lockTaken);
			object obj5 = obj2;
			// not recovered: Unmanaged memory load: [3CDBA90]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v147 @ X8_v16+98]
			object obj7 = 0;
			object obj8 = default;
			Func<KeyValuePair<IntPtr, System.__Canon>, bool> func2 = new Func<KeyValuePair<IntPtr, System.__Canon>, bool>(obj, (IntPtr)obj8);
			// not recovered: Unmanaged memory load: [3CDBA98]
			obj8 = 0;
			// not recovered: Unmanaged memory load: [3CDBA88]
			object obj9 = 0;
			// not recovered: Method not found @1E7D338
			// not recovered: Unmanaged memory load: [v65 @ X8_v15+10]
			object obj10 = 0;
			obj11 = (object)(&obj10);
			obj12 = (object)(&lockTaken);
			lockTaken = false;
			ex = null;
			obj13 = 0;
			func3 = func2;
			IntPtr intPtr = default;
			clientDataPointer = intPtr;
			goto IL_0298;
		}
		NullReferenceException ex2 = new NullReferenceException();
		func3 = null;
		goto IL_0126;
		IL_0134:
		// not recovered: Method not found @186C100
		if ((nint)func3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj13 = 1;
		}
		else
		{
			if ((nint)func3 != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj14 = default;
			ex = (OutOfMemoryException)obj14;
		}
		clientDataPointer = 0;
		goto IL_0298;
		IL_0126:
		OutOfMemoryException ex3 = new OutOfMemoryException();
		goto IL_0134;
		IL_0298:
		if (obj12 != null)
		{
			Monitor.Exit(obj11);
			func3 = null;
		}
		bool flag = ex == null;
		object obj15 = !flag;
		if (obj15 != null)
		{
			goto IL_0126;
		}
		bool flag2 = obj13 == null;
		object obj16 = !flag2;
		ex3 = ex;
		if (obj16 == null)
		{
			RemoveCallback(clientDataPointer);
			return;
		}
		goto IL_0134;
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x1B2CA30", Offset = "0x1B28A30", Length = "0x1D0")]
	internal unsafe static void AddStaticCallback(string key, params Delegate[] delegates)
	{
		// not recovered: Unmanaged memory load: [3CDBA00]
		Dictionary<System.__Canon, System.__Canon> dictionary = (Dictionary<System.__Canon, System.__Canon>)0;
		nint num = (nint)dictionary;
		// not recovered: Unmanaged memory load: [v50 @ X0_v3 (Il2CppClass<System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>>)+98]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v4+18]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		nint num2 = (nint)dictionary;
		// not recovered: Unmanaged memory load: [v69 @ X8_v5 (Il2CppClass<System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>>)+98]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [v70 @ X8_v6+18]
		bool flag = (nint)0 == 0;
		NullReferenceException ex = null;
		object obj3 = 0;
		object obj4 = (object)(&lockTaken);
		System.__Canon _Canon = (System.__Canon)(&lockTaken);
		System.__Canon _Canon2 = null;
		if (flag)
		{
			goto IL_01b7;
		}
		// not recovered: Unmanaged memory load: [3CDBAA8]
		object obj5 = 0;
		_Canon2 = (System.__Canon)obj5;
		// not recovered: Unmanaged memory load: [v70 @ X8_v6+18]
		bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)key);
		nint num3 = (nint)dictionary;
		// not recovered: Unmanaged memory load: [3CDBA08]
		obj4 = 0;
		// not recovered: Unmanaged memory load: [v132 @ X8_v20 (Il2CppClass<System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>>)+98]
		object obj6 = 0;
		DelegateHolder delegateHolder = new DelegateHolder(delegates);
		// not recovered: Unmanaged memory load: [v135 @ X8_v21+18]
		bool flag3 = (nint)0 == 0;
		ex = null;
		obj3 = 0;
		Delegate[] array = delegates;
		if (!flag3)
		{
			// not recovered: Unmanaged memory load: [3CDBAA0]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v135 @ X8_v21+18]
			((Dictionary<System.__Canon, System.__Canon>)0).Add((System.__Canon)(object)key, (System.__Canon)(object)delegateHolder);
			ex = null;
			obj3 = 0;
			_Canon = (System.__Canon)(object)key;
			_Canon2 = (System.__Canon)(object)delegateHolder;
			goto IL_0108;
		}
		goto IL_01dc;
		IL_01cd:
		// not recovered: Method not found @186C100
		goto IL_01dc;
		IL_01b7:
		NullReferenceException ex2 = new NullReferenceException();
		array = (Delegate[])(object)_Canon;
		goto IL_01cd;
		IL_0108:
		object obj8 = (object)(&lockTaken);
		if (obj8 != null)
		{
			object obj10 = default;
			object obj9 = (object)(&obj10);
			Monitor.Exit(obj9);
			_Canon = null;
		}
		bool flag4 = ex == null;
		object obj11 = !flag4;
		if (obj11 == null)
		{
			bool flag5 = obj3 == null;
			object obj12 = !flag5;
			array = (Delegate[])(object)_Canon;
			ex2 = ex;
			if (obj12 == null)
			{
				return;
			}
			goto IL_01cd;
		}
		OutOfMemoryException ex3 = new OutOfMemoryException();
		goto IL_01b7;
		IL_01dc:
		NullReferenceException ex4 = new NullReferenceException();
		if ((nint)array == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = 1;
			_Canon = (System.__Canon)(object)array;
		}
		else
		{
			if ((nint)array != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj13 = default;
			ex = (NullReferenceException)obj13;
			_Canon = (System.__Canon)(object)array;
		}
		goto IL_0108;
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x1ED9624", Offset = "0x1ED5624", Length = "0x294")]
	internal unsafe static bool TryGetStaticCallback<TCallback>(string key, out TCallback callback) where TCallback : class
	{
		object obj = 64352256 + 2040;
		ref TCallback reference = ref *(TCallback*)null;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v55 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v57 @ X8_v4+18]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v74 @ X8_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v75 @ X8_v6+18]
		OutOfMemoryException ex;
		object obj8;
		bool result;
		object obj9;
		System.__Canon _Canon;
		if ((nint)0 != 0)
		{
			object obj6 = 64413696 + 2808;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v75 @ X8_v6+18]
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)key, out var value);
			bool flag2 = !flag;
			ex = null;
			obj8 = 0;
			_Canon = (System.__Canon)(object)key;
			obj9 = (object)(&value);
			if (!flag2)
			{
				bool flag3 = value == null;
				_Canon = (System.__Canon)(object)key;
				obj9 = (object)(&value);
				if (flag3)
				{
					goto IL_022f;
				}
				nint num = 0;
				// not recovered: Unmanaged memory load: [v205 @ X0_v32 (Il2CppClass<Epic.OnlineServices.Helper+<>c__8`1<TCallback>>)+98]
				object CS_0024_003C_003E8__locals0 = 0;
				// not recovered: Unmanaged memory load: [v209 @ X8_v23+8]
				Func<System.__Canon, bool> func = (Func<System.__Canon, bool>)0;
				// not recovered: Unmanaged memory load: [v209 @ X8_v23+8]
				bool flag4 = (nint)0 == 0;
				object obj10 = !flag4;
				if (obj10 == null)
				{
					object obj11 = 64323584 + 368;
					Func<System.__Canon, bool> func2 = [Token(Token = "0x600008E")] [Address(RVA = "0x2108C20", Offset = "0x2104C20", Length = "0x24")] (Delegate d) =>
					{
						if ((object)d == null)
						{
							NullReferenceException ex7 = new NullReferenceException();
							return (byte)(int)ex7 != 0;
						}
						nint num4 = 0;
						// not recovered: Unmanaged memory load: [v2 @ X8_v1 (Il2CppMethodRgctx<Epic.OnlineServices.Helper+<>c__8`1::<TryGetStaticCallback>b__8_0>)+18]
						object obj22 = 0 - d;
						return obj22 == null;
					};
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [v296 @ X8_v32 (Il2CppClass<Epic.OnlineServices.Helper+<>c__8`1<TCallback>>)+98]
					object obj12 = 0;
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v299 @ X8_v35 (Il2CppClass<Epic.OnlineServices.Helper+<>c__8`1<TCallback>>)+98]
					_003C_003Ec__8<TCallback> obj13 = (_003C_003Ec__8<TCallback>)((nint)0 + (nint)8);
					bool flag5 = obj13._003CTryGetStaticCallback_003Eb__8_0(func2);
					obj7 = 0;
					func = func2;
				}
				object obj14 = 64466944 + 1240;
				obj9 = obj14;
				// not recovered: Method not found @1E72B88
				// not recovered: Method not found @1833984
				object obj15 = default;
				reference = ref *(TCallback*)obj15;
				// not recovered: Method not found @1833984
				// not recovered: Method not found @1833880
				bool flag6 = callback == null;
				ex = null;
				obj8 = 0;
				System.__Canon _Canon2 = default;
				_Canon = _Canon2;
				if (!flag6)
				{
					ex = null;
					obj8 = 0;
					_Canon = _Canon2;
					result = true;
					goto IL_0442;
				}
			}
			goto IL_02db;
		}
		NullReferenceException ex2 = new NullReferenceException();
		_Canon = (System.__Canon)(&lockTaken);
		obj9 = 0;
		goto IL_022f;
		IL_0467:
		// not recovered: Method not found @15D5390
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_0442:
		object obj16 = (object)(&lockTaken);
		if (obj16 != null)
		{
			object obj18 = default;
			object obj17 = (object)(&obj18);
			Monitor.Exit(obj17);
			_Canon = null;
		}
		bool flag7 = ex == null;
		object obj19 = !flag7;
		if (obj19 == null)
		{
			bool flag8 = obj8 == null;
			object obj20 = !flag8;
			OutOfMemoryException ex3 = ex;
			if (obj20 == null)
			{
				return result;
			}
		}
		else
		{
			OutOfMemoryException ex3 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex5 = default;
		NullReferenceException ex4 = ex5;
		goto IL_0467;
		IL_02db:
		result = false;
		goto IL_0442;
		IL_022f:
		NullReferenceException ex6 = new NullReferenceException();
		if ((nint)_Canon == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			ex = null;
			obj8 = 1;
		}
		else
		{
			bool flag9 = (nint)_Canon != 1;
			ex4 = ex6;
			if (flag9)
			{
				goto IL_0467;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj21 = default;
			ex = (OutOfMemoryException)obj21;
			obj8 = 0;
		}
		goto IL_02db;
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x1B2CC00", Offset = "0x1B28C00", Length = "0x1C4")]
	internal unsafe static void AssignNotificationIdToCallback(IntPtr clientDataPointer, ulong notificationId)
	{
		// not recovered: Unmanaged memory load: [3CDBA00]
		object obj = 0;
		object obj2 = obj;
		ulong num = default;
		if (num == 0)
		{
			RemoveCallback(clientDataPointer);
			return;
		}
		// not recovered: Unmanaged memory load: [v53 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v55 @ X8_v4+10]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v77 @ X8_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v78 @ X8_v6+10]
		bool flag = (nint)0 == 0;
		NullReferenceException ex = null;
		object obj6 = 0;
		ulong num2 = (ulong)(nint)(&lockTaken);
		System.__Canon value = null;
		object obj7 = 0;
		if (flag)
		{
			goto IL_0183;
		}
		// not recovered: Unmanaged memory load: [3CDBA58]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v78 @ X8_v6+10]
		bool flag2 = ((Dictionary<IntPtr, System.__Canon>)0).TryGetValue(clientDataPointer, out value);
		bool flag3 = !flag2;
		ex = null;
		obj6 = 0;
		num2 = (ulong)(nint)clientDataPointer;
		obj7 = (object)(&value);
		if (!flag3)
		{
			ulong? num3 = num;
			bool flag4 = value == null;
			ex = null;
			obj6 = 0;
			obj7 = 0;
			if (flag4)
			{
				goto IL_01a0;
			}
			ex = null;
			obj6 = 0;
			num2 = num;
			obj7 = 0;
		}
		goto IL_02f7;
		IL_02f7:
		object obj9 = (object)(&lockTaken);
		if (obj9 != null)
		{
			object obj11 = default;
			object obj10 = (object)(&obj11);
			Monitor.Exit(obj10);
			num2 = 0uL;
		}
		bool flag5 = ex == null;
		object obj12 = !flag5;
		NullReferenceException ex2;
		if (obj12 == null)
		{
			bool flag6 = obj6 == null;
			object obj13 = !flag6;
			ex2 = ex;
			if (obj13 == null)
			{
				return;
			}
			goto IL_0191;
		}
		OutOfMemoryException ex3 = new OutOfMemoryException();
		goto IL_0183;
		IL_0183:
		ex2 = new NullReferenceException();
		goto IL_0191;
		IL_01a0:
		NullReferenceException ex4 = new NullReferenceException();
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = 1;
			num2 = num2;
		}
		else
		{
			if (num2 != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj14 = default;
			ex = (NullReferenceException)obj14;
			num2 = num2;
		}
		goto IL_02f7;
		IL_0191:
		// not recovered: Method not found @186C100
		goto IL_01a0;
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x1B2BFF4", Offset = "0x1B27FF4", Length = "0x190")]
	private unsafe static IntPtr AddClientData(object clientData)
	{
		// not recovered: Unmanaged memory load: [3CDBA00]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v4+28]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v63 @ X8_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v64 @ X8_v6+20]
		long num = (nint)0 + (nint)1;
		IntPtr intPtr = new IntPtr(num);
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X8_v7+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v71 @ X8_v8+28]
		bool flag = (nint)0 == 0;
		OutOfMemoryException ex = null;
		object obj8 = 0;
		System.__Canon _Canon = null;
		if (flag)
		{
			goto IL_0102;
		}
		// not recovered: Unmanaged memory load: [3CDBA18]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v71 @ X8_v8+28]
		((Dictionary<IntPtr, System.__Canon>)0).Add(intPtr, (System.__Canon)clientData);
		ex = null;
		obj8 = 0;
		_Canon = (System.__Canon)clientData;
		nint num2 = intPtr;
		nint result = intPtr;
		goto IL_01e3;
		IL_0102:
		NullReferenceException ex2 = new NullReferenceException();
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = 1;
		}
		else
		{
			if (num != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				IntPtr result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj10 = default;
			ex = (OutOfMemoryException)obj10;
		}
		num2 = (nint)num;
		result = 0;
		goto IL_01e3;
		IL_01e3:
		object obj11 = (object)(&lockTaken);
		bool flag2 = obj11 == null;
		num = num2;
		if (!flag2)
		{
			object obj13 = default;
			object obj12 = (object)(&obj13);
			Monitor.Exit(obj12);
			num = 0L;
		}
		bool flag3 = ex == null;
		object obj14 = !flag3;
		if (obj14 == null)
		{
			bool flag4 = obj8 == null;
			object obj15 = !flag4;
			OutOfMemoryException ex3 = ex;
			if (obj15 == null)
			{
				return result;
			}
		}
		else
		{
			OutOfMemoryException ex3 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		goto IL_0102;
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x1B2C6EC", Offset = "0x1B286EC", Length = "0x15C")]
	private unsafe static void RemoveClientData(IntPtr clientDataPointer)
	{
		// not recovered: Unmanaged memory load: [3CDBA00]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v4+28]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X8_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v63 @ X8_v6+28]
		bool flag = (nint)0 == 0;
		NullReferenceException ex = null;
		object obj6 = 0;
		nint num = (nint)(&lockTaken);
		object obj7 = 0;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CDBA78]
			object obj8 = 0;
			obj7 = obj8;
			// not recovered: Unmanaged memory load: [v63 @ X8_v6+28]
			bool flag2 = ((Dictionary<IntPtr, System.__Canon>)0).Remove(clientDataPointer);
			ex = null;
			obj6 = 0;
			num = clientDataPointer;
			goto IL_0061;
		}
		goto IL_010c;
		IL_010c:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_011a;
		IL_0061:
		object obj9 = (object)(&lockTaken);
		if (obj9 != null)
		{
			object obj11 = default;
			object obj10 = (object)(&obj11);
			Monitor.Exit(obj10);
			num = 0;
		}
		bool flag3 = ex == null;
		object obj12 = !flag3;
		if (obj12 == null)
		{
			bool flag4 = obj6 == null;
			object obj13 = !flag4;
			ex2 = ex;
			if (obj13 == null)
			{
				return;
			}
			goto IL_011a;
		}
		OutOfMemoryException ex3 = new OutOfMemoryException();
		goto IL_010c;
		IL_011a:
		// not recovered: Method not found @186C100
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = 1;
		}
		else
		{
			if (num != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj14 = default;
			ex = (NullReferenceException)obj14;
		}
		goto IL_0061;
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x1B2CDC4", Offset = "0x1B28DC4", Length = "0x170")]
	private unsafe static object GetClientData(IntPtr clientDataPointer)
	{
		// not recovered: Unmanaged memory load: [3CDBA00]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v4+28]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v63 @ X8_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v64 @ X8_v6+28]
		bool flag = (nint)0 == 0;
		NullReferenceException ex = null;
		object obj6 = 0;
		nint num = (nint)(&lockTaken);
		System.__Canon value = null;
		object obj7 = 0;
		if (flag)
		{
			goto IL_00f7;
		}
		// not recovered: Unmanaged memory load: [3CDBAB0]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v64 @ X8_v6+28]
		bool flag2 = ((Dictionary<IntPtr, System.__Canon>)0).TryGetValue(clientDataPointer, out value);
		ex = null;
		obj6 = 0;
		num = clientDataPointer;
		obj7 = (object)(&value);
		System.__Canon result = value;
		goto IL_01db;
		IL_00f7:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0105;
		IL_01db:
		object obj9 = (object)(&lockTaken);
		if (obj9 != null)
		{
			object obj11 = default;
			object obj10 = (object)(&obj11);
			Monitor.Exit(obj10);
			num = 0;
		}
		bool flag3 = ex == null;
		object obj12 = !flag3;
		if (obj12 == null)
		{
			bool flag4 = obj6 == null;
			object obj13 = !flag4;
			ex2 = ex;
			if (obj13 == null)
			{
				return result;
			}
			goto IL_0105;
		}
		OutOfMemoryException ex3 = new OutOfMemoryException();
		goto IL_00f7;
		IL_0105:
		// not recovered: Method not found @186C100
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = 1;
		}
		else
		{
			if (num != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				object result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj14 = default;
			ex = (NullReferenceException)obj14;
		}
		result = null;
		goto IL_01db;
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x1E9C5C4", Offset = "0x1E985C4", Length = "0x64")]
	private unsafe static void Convert<THandle>(IntPtr from, out THandle to) where THandle : Handle, new()
	{
		ref THandle reference = ref *(THandle*)null;
		if (from != (IntPtr)0)
		{
			System.__Canon _Canon = Activator.CreateInstance<System.__Canon>();
			reference = ref *(THandle*)_Canon;
			// not recovered: Method not found @1833880
			THandle val = to;
		}
	}

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x1B2CF34", Offset = "0x1B28F34", Length = "0x14")]
	private unsafe static void Convert(Handle from, out IntPtr to)
	{
		to.m_value = (void*)unchecked((nint)null);
		if ((object)from != null)
		{
			to.m_value = (void*)from.InnerHandle__BackingField;
		}
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x1B2CF70", Offset = "0x1B28F70", Length = "0x100")]
	private unsafe static void Convert(byte[] from, out Utf8String to)
	{
		ref Utf8String reference = ref *(Utf8String*)null;
		// not recovered: Method not found @1833880
		if (from != null)
		{
			Encoding aSCII = Encoding.ASCII;
			int ansiStringLength = GetAnsiStringLength(from);
			nint num = (nint)aSCII;
			// not recovered: Indirect call: [v94 @ X8_v4 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
			string text = default;
			Utf8String utf8String = text;
			reference = ref *(Utf8String*)utf8String;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x1B2D138", Offset = "0x1B29138", Length = "0xF0")]
	private unsafe static void Convert(string from, out byte[] to, int fromLength)
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj2 = 0;
		string text = (string)((from != null) ? from : obj);
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj3 = default;
		ref byte[] reference = ref *(byte[]*)obj3;
		// not recovered: Method not found @1833880
		Encoding aSCII = Encoding.ASCII;
		if (text != null && aSCII != null)
		{
			nint num = (nint)aSCII;
			// not recovered: Indirect call: [v97 @ X8_v6 (Il2CppClass<System.Text.Encoding>)+250] (should have been resolved before IL gen)
			byte[] array = to;
			if (to != null)
			{
				bool flag = text._stringLength < array.Length;
				object obj4 = !flag;
				if (obj4 == null)
				{
					object obj5 = to + text._stringLength;
					_ = 0;
					return;
				}
				goto IL_0108;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0108;
		IL_0108:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x1E9C6F8", Offset = "0x1E986F8", Length = "0x14")]
	private static void Convert<TArray>(TArray[] from, out int to)
	{
		to.m_value = 0;
		if (from != null)
		{
			to.m_value = from.Length;
		}
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0x1E9C70C", Offset = "0x1E9870C", Length = "0x14")]
	private static void Convert<TArray>(TArray[] from, out uint to)
	{
		to.m_value = 0u;
		if (from != null)
		{
			to.m_value = (uint)from.Length;
		}
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0x1E9C628", Offset = "0x1E98628", Length = "0x68")]
	private static void Convert<TArray>(ArraySegment<TArray> from, out int to)
	{
		// not recovered: Unmanaged memory load: [v9 @ X3+38]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v9 @ X3+38]
		bool flag = (nint)0 == 0;
		object obj2 = !flag;
		if (obj2 == null)
		{
			throw new ArgumentNullException();
		}
		object obj3 = obj;
		// not recovered: Indirect call: [v42 @ X8_v4] (should have been resolved before IL gen)
		object obj4 = default;
		nint num = (nint)obj4;
	}

	[Token(Token = "0x6000015")]
	[Address(RVA = "0x1E9C578", Offset = "0x1E98578", Length = "0x4C")]
	private unsafe static void Convert<T>(ArraySegment<T> from, out uint to)
	{
		// not recovered: Unmanaged memory load: [v9 @ X3+38]
		bool flag = (nint)0 == 0;
		object obj = !flag;
		if (obj == null)
		{
			throw new ArgumentNullException();
		}
		object obj2 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref to) >> 32;
		nint num = (nint)obj2;
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x1B2D228", Offset = "0x1B29228", Length = "0x10")]
	private static void Convert(int from, out bool to)
	{
		bool flag = from == 0;
		bool value = !flag;
		to.m_value = value;
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x1B2D238", Offset = "0x1B29238", Length = "0xC")]
	private static void Convert(bool from, out int to)
	{
		to.m_value = (from ? 1 : 0);
	}

	[Token(Token = "0x6000018")]
	[Address(RVA = "0x1B2D244", Offset = "0x1B29244", Length = "0x140")]
	private unsafe static void Convert(DateTimeOffset? from, out long to)
	{
		to.m_value = -1L;
		if ((DateTimeOffset)from != (DateTimeOffset)(object)0)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			DateTimeOffset value = ((DateTimeOffset?*)from)->Value;
			DateTimeOffset dateTimeOffset = default;
			DateTime utcDateTime = dateTimeOffset.UtcDateTime;
			TimeSpan timeSpan = utcDateTime - dateTime;
			// not recovered: Not implemented instruction: "Instruction SMULH not yet implemented."
			object obj = -2972493582642298179L + timeSpan;
			object obj2 = obj >> 23;
			long value2 = (long)(obj2 + obj);
			to.m_value = value2;
		}
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x1B2D384", Offset = "0x1B29384", Length = "0x130")]
	private unsafe static void Convert(long from, out DateTimeOffset? to)
	{
		_ = 0;
		_ = 0;
		ref DateTimeOffset? reference = ref *(DateTimeOffset?*)null;
		long num = from & -9223372036854775808L;
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD7770]
			object obj2 = 0;
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
			object obj3 = from * 10000000;
			long ticks = dateTime.Ticks;
			object obj4 = obj2;
			// not recovered: Unmanaged memory load: [v127 @ X8_v11+98]
			object obj5 = 0;
			long ticks2 = ticks + obj3;
			DateTimeOffset dateTimeOffset = new DateTimeOffset(ticks2, (TimeSpan)obj5);
			DateTimeOffset? dateTimeOffset2 = (DateTimeOffset)0;
			reference = ref *(DateTimeOffset?*)null;
			_ = 0;
		}
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x1E9F774", Offset = "0x1E9B774", Length = "0x6C")]
	internal static void Get<TArray>(TArray[] from, out int to)
	{
		to.m_value = 0;
		if (from != null)
		{
			to.m_value = from.Length;
		}
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x1EA0058", Offset = "0x1E9C058", Length = "0x6C")]
	internal static void Get<TArray>(TArray[] from, out uint to)
	{
		to.m_value = 0u;
		if (from != null)
		{
			to.m_value = (uint)from.Length;
		}
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x1B2D4B4", Offset = "0x1B294B4", Length = "0x84")]
	internal static void Get(ArraySegment<byte> from, out uint to)
	{
		// not recovered: Method not found @1E9C578
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x1EA210C", Offset = "0x1E9E10C", Length = "0x8")]
	internal static void Get<TInternal, TPublic>(ref TInternal from, out TPublic to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		System.Runtime.CompilerServices.Unsafe.As<TInternal, DesktopCrossplayStatusInfoInternal>(ref from).Get(out System.Runtime.CompilerServices.Unsafe.As<TPublic, DesktopCrossplayStatusInfo>(ref to));
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x1EA47E4", Offset = "0x1EA07E4", Length = "0x180")]
	internal unsafe static void Get<TInternal, TPublic>(ref TInternal from, out TPublic? to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v27 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		nint num2 = 0;
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v55 @ X26_v1 (Il2CppClass<Epic.OnlineServices.IGettable`1<TPublic>>)+F4]
		object obj3 = (nint)0 + (nint)16;
		object obj4 = obj3 + 15;
		object obj5 = obj4 & 0x1FFFFFFF0L;
		object obj7 = default;
		object obj6 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj5);
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v56 @ X8_v3 (Il2CppClass<TPublic>)+F4]
		object obj8 = (nint)0 + (nint)15;
		object obj9 = obj8 & 0x1FFFFFFF0L;
		Unity.IL2CPP.Metadata.__Il2CppFullySharedGenericStructType value = (Unity.IL2CPP.Metadata.__Il2CppFullySharedGenericStructType)((ref *(byte*)(&obj7)) - (ref *(byte*)obj9));
		// not recovered: Unmanaged memory load: [v66 @ X8_v7 (Il2CppClass<TInternal>)+F4]
		object obj10 = (nint)0 + (nint)15;
		object obj11 = obj10 & 0x1FFFFFFF0L;
		Unity.IL2CPP.Metadata.__Il2CppFullySharedGenericStructType? _Il2CppFullySharedGenericStructType = (Unity.IL2CPP.Metadata.__Il2CppFullySharedGenericStructType?)(object)((ref *(byte*)(&obj7)) - (ref *(byte*)obj11));
		object obj12 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj9);
		// not recovered: Method not found @3AE3E90
		object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
		// not recovered: Method not found @1834654
		// not recovered: Indirect call: v93 @ X0_v5 (should have been resolved before IL gen)
		// not recovered: Method not found @3AE3E90
		// not recovered: Method not found @3AE3D60
		*(Unity.IL2CPP.Metadata.__Il2CppFullySharedGenericStructType?*)(nint)_Il2CppFullySharedGenericStructType = value;
		// not recovered: Method not found @3AE3D60
		// not recovered: Method not found @1833884
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-20]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v122 @ X8_v14+28]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num5 != 0)
		{
			// not recovered: Method not found @3AE3E30
		}
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x1E9FBF0", Offset = "0x1E9BBF0", Length = "0x30")]
	internal static void Get<T>(T from, out T? to) where T : struct
	{
		double value = default;
		double? num = value;
		T val = (T)0;
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x1B2D538", Offset = "0x1B29538", Length = "0x80")]
	internal static void Get(Utf8String from, out uint to)
	{
		to.m_value = 0u;
		if (from != null)
		{
			to.m_value = (uint)from.Length__BackingField;
		}
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x1B2D644", Offset = "0x1B29644", Length = "0x68")]
	internal static void Get(int from, out bool to)
	{
		bool flag = from == 0;
		bool value = !flag;
		to.m_value = value;
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x1B2D6AC", Offset = "0x1B296AC", Length = "0x7C")]
	internal unsafe static void Get(int from, out bool? to)
	{
		bool flag = from == 0;
		bool value = !flag;
		bool? flag2 = value;
		ref bool? reference = ref *(bool?*)null;
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x1B2D728", Offset = "0x1B29728", Length = "0x64")]
	internal static void Get(bool from, out int to)
	{
		to.m_value = (from ? 1 : 0);
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0x1B2D78C", Offset = "0x1B2978C", Length = "0x64")]
	internal static void Get(long from, out DateTimeOffset? to)
	{
		Convert(from, out to);
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0x1B2D7F0", Offset = "0x1B297F0", Length = "0xCC")]
	internal unsafe static void Get(IntPtr from, out ArraySegment<byte> to, uint arrayLength)
	{
		ref ArraySegment<byte> reference = ref *(ArraySegment<byte>*)null;
		_ = 0;
		if (arrayLength != 0)
		{
			// not recovered: Unmanaged memory load: [3CD48C8]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			byte[] destination = default;
			Marshal.Copy(from, destination, 0, (int)arrayLength);
			// not recovered: Method not found @2724808
			reference = ref *(ArraySegment<byte>*)null;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0x1B2D8BC", Offset = "0x1B298BC", Length = "0x94")]
	internal static void Get(IntPtr from, out Utf8String[] to, int arrayLength, bool isArrayItemAllocated)
	{
		GetAllocation<System.__Canon>(from, out System.Runtime.CompilerServices.Unsafe.As<Utf8String[], System.__Canon[]>(ref to), arrayLength, isArrayItemAllocated);
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0x1B2D950", Offset = "0x1B29950", Length = "0x94")]
	internal static void Get(IntPtr from, out Utf8String[] to, uint arrayLength, bool isArrayItemAllocated)
	{
		GetAllocation<System.__Canon>(from, out System.Runtime.CompilerServices.Unsafe.As<Utf8String[], System.__Canon[]>(ref to), (int)arrayLength, isArrayItemAllocated);
	}

	[Token(Token = "0x6000028")]
	[Address(RVA = "0x1EA71A0", Offset = "0x1EA31A0", Length = "0x84")]
	internal static void Get<T>(IntPtr from, out T[] to, uint arrayLength, bool isArrayItemAllocated) where T : struct
	{
		GetAllocation<short>(from, out System.Runtime.CompilerServices.Unsafe.As<T[], short[]>(ref to), (int)arrayLength, isArrayItemAllocated);
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x1EA711C", Offset = "0x1EA311C", Length = "0x84")]
	internal static void Get<T>(IntPtr from, out T[] to, int arrayLength, bool isArrayItemAllocated) where T : struct
	{
		GetAllocation<T>(from, out to, arrayLength, isArrayItemAllocated);
	}

	[Token(Token = "0x600002A")]
	[Address(RVA = "0x1EA0CC8", Offset = "0x1E9CCC8", Length = "0x6C")]
	internal static void Get<THandle>(IntPtr from, out THandle to) where THandle : Handle, new()
	{
		Convert<THandle>(from, out to);
	}

	[Token(Token = "0x600002B")]
	[Address(RVA = "0x1EA4F08", Offset = "0x1EA0F08", Length = "0x7C")]
	internal static void Get<THandle>(IntPtr from, out THandle[] to, uint arrayLength) where THandle : Handle, new()
	{
		GetAllocation<THandle>(from, out to, (int)arrayLength);
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x1B2D9E4", Offset = "0x1B299E4", Length = "0x88")]
	internal static void Get(IntPtr from, out IntPtr[] to, uint arrayLength)
	{
		GetAllocation<IntPtr>(from, out to, (int)arrayLength, isArrayItemAllocated: false);
	}

	[Token(Token = "0x600002D")]
	[Address(RVA = "0x1EA1C98", Offset = "0x1E9DC98", Length = "0xD4")]
	internal unsafe static void Get<TInternal, TPublic>(TInternal[] from, out TPublic[] to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		ref TPublic[] reference = ref *(TPublic[]*)null;
		// not recovered: Method not found @1833880
		if (from == null)
		{
			return;
		}
		nint num = unchecked((nint)null);
		reference = ref *(TPublic[]*)num;
		// not recovered: Method not found @1833880
		if (from.Length < 1)
		{
			return;
		}
		object obj = from.Length & 0xFFFFFFFFL;
		DataRecordInternal dataRecordInternal = (DataRecordInternal)(from + 32);
		object obj2 = 32;
		object obj3 = 0;
		while (true)
		{
			TPublic[] array = to;
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj4 = !flag;
			if (obj4 != null)
			{
				break;
			}
			bool flag2 = (nint)obj3 < array.Length;
			object obj5 = !flag2;
			if (obj5 != null)
			{
				break;
			}
			((DataRecordInternal*)dataRecordInternal)->Get(out *(DataRecord*)((object)array + obj2));
			obj = from.Length;
			obj3++;
			dataRecordInternal = (DataRecordInternal)(dataRecordInternal + 24);
			obj2 += 16;
			if ((nint)obj3 >= from.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x600002E")]
	[Address(RVA = "0x1EA7754", Offset = "0x1EA3754", Length = "0xA8")]
	internal static void Get<TInternal, TPublic>(IntPtr from, out TPublic[] to, int arrayLength, bool isArrayItemAllocated) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		Get(from, out TInternal[] to2, arrayLength, isArrayItemAllocated);
		Get(to2, out to);
	}

	[Token(Token = "0x600002F")]
	[Address(RVA = "0x1EA78A4", Offset = "0x1EA38A4", Length = "0x84")]
	internal static void Get<TInternal, TPublic>(IntPtr from, out TPublic[] to, uint arrayLength, bool isArrayItemAllocated) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		Get<ItemOwnershipInternal, ItemOwnership>(from, out System.Runtime.CompilerServices.Unsafe.As<TPublic[], ItemOwnership[]>(ref to), (int)arrayLength, isArrayItemAllocated);
	}

	[Token(Token = "0x6000030")]
	[Address(RVA = "0x1E9D658", Offset = "0x1E99658", Length = "0x6C")]
	internal static void Get<T>(IntPtr from, out T? to) where T : struct
	{
		GetAllocation(from, out to);
	}

	[Token(Token = "0x6000031")]
	[Address(RVA = "0x1B2DA6C", Offset = "0x1B29A6C", Length = "0x64")]
	internal static void Get(byte[] from, out Utf8String to)
	{
		Convert(from, out to);
	}

	[Token(Token = "0x6000032")]
	[Address(RVA = "0x1B2DAD0", Offset = "0x1B29AD0", Length = "0x70")]
	internal unsafe static void Get(IntPtr from, out object to)
	{
		object clientData = GetClientData(from);
		ref object reference = ref *(object*)clientData;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000033")]
	[Address(RVA = "0x1B2DB40", Offset = "0x1B29B40", Length = "0x64")]
	internal static void Get(IntPtr from, out Utf8String to)
	{
		GetAllocation(from, out to);
	}

	[Token(Token = "0x6000034")]
	[Address(RVA = "0x1EA4AE4", Offset = "0x1EA0AE4", Length = "0x1BC")]
	internal unsafe static void Get<TInternal, TPublic>(IntPtr from, out TPublic to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v27 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		nint num2 = 0;
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v61 @ X9_v1 (Il2CppClass<TInternal>)+F4]
		object obj3 = (nint)0 + (nint)16;
		object obj4 = obj3 + 15;
		object obj5 = obj4 & 0x1FFFFFFF0L;
		object obj7 = default;
		object obj6 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj5);
		// not recovered: Unmanaged memory load: [v61 @ X9_v1 (Il2CppClass<TInternal>)+F4]
		object obj8 = (nint)0 + (nint)15;
		object obj9 = obj8 & 0x1FFFFFFF0L;
		object obj10 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj9);
		// not recovered: Unmanaged memory load: [v62 @ X10_v1 (Il2CppClass<Epic.OnlineServices.IGettable`1<TPublic>>)+F4]
		object obj11 = (nint)0 + (nint)15;
		object obj12 = obj11 & 0x1FFFFFFF0L;
		object obj13 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj12);
		// not recovered: Method not found @3AE3E90
		object obj14 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj9);
		// not recovered: Method not found @3AE3E90
		nint num4 = 0;
		// not recovered: Indirect call: [v110 @ X2_v3 (Il2CppMethodInfo)] (should have been resolved before IL gen)
		nint num5 = 0;
		// not recovered: Indirect call: [v115 @ X1_v4 (Il2CppMethodInfo)] (should have been resolved before IL gen)
		nint num6 = default;
		object obj15 = num6 & 1;
		bool flag = obj15 == null;
		ref TPublic to2 = ref *(TPublic*)null;
		if (!flag)
		{
			object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
			nint num7 = 0;
			// not recovered: Indirect call: [v124 @ X1_v6 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)
			// not recovered: Method not found @3AE3D60
			nint num8 = 0;
			object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
			// not recovered: Method not found @1834654
			// not recovered: Indirect call: v162 @ X0_v20 (should have been resolved before IL gen)
			to2 = ref to;
		}
		// not recovered: Unmanaged memory load: [v27 @ SYSREG+28]
		nint num9 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num9 != 0)
		{
			Get((IntPtr)num6, out System.Runtime.CompilerServices.Unsafe.As<TPublic, TInternal?>(ref to2));
		}
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0x1EA0F94", Offset = "0x1E9CF94", Length = "0xD8")]
	internal unsafe static void Get<TInternal, TPublic>(IntPtr from, out TPublic? to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		to.hasValue = false;
		to.value = (TPublic)null;
		AccountFeatureRestrictedInfoInternal? to2;
		Get(from, out *(TInternal?*)(&to2));
		if ((AccountFeatureRestrictedInfoInternal)to2 != (AccountFeatureRestrictedInfoInternal)(object)0)
		{
			AccountFeatureRestrictedInfoInternal value = to2.Value;
			AccountFeatureRestrictedInfoInternal accountFeatureRestrictedInfoInternal = default;
			accountFeatureRestrictedInfoInternal.Get(out var other);
			AccountFeatureRestrictedInfo? accountFeatureRestrictedInfo = other;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref to, 8));
			to.hasValue = false;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000036")]
	[Address(RVA = "0x1EA4F84", Offset = "0x1EA0F84", Length = "0x2C")]
	internal unsafe static void Get<TInternal, TPublic>(ref TInternal from, out TPublic to, out IntPtr clientDataPointer) where TInternal : struct, ICallbackInfoInternal, IGettable<TPublic> where TPublic : struct
	{
		System.Runtime.CompilerServices.Unsafe.As<TInternal, AcceptInviteCallbackInfoInternal>(ref from).Get(out System.Runtime.CompilerServices.Unsafe.As<TPublic, AcceptInviteCallbackInfo>(ref to));
		// not recovered: Unmanaged memory load: [from @ X0 (TInternal&)+8]
		clientDataPointer.m_value = null;
	}

	[Token(Token = "0x6000037")]
	[Address(RVA = "0x1B2DCC0", Offset = "0x1B29CC0", Length = "0x198")]
	public static int GetAllocationCount()
	{
		// not recovered: Unmanaged memory load: [3CDBA00]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X0_v3+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CDBA68]
			object obj4 = 0;
			// not recovered: Method not found @26BEC84
			object obj5 = obj;
			object obj6 = obj4;
			// not recovered: Unmanaged memory load: [v104 @ X9_v2+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v114 @ X8_v7+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v116 @ X8_v8+10]
			Func<int, KeyValuePair<ulong, PinnedBuffer>, int> func = (Func<int, KeyValuePair<ulong, PinnedBuffer>, int>)0;
			// not recovered: Unmanaged memory load: [3CDBAD0]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v116 @ X8_v8+10]
			bool flag = (nint)0 == 0;
			object obj10 = !flag;
			if (obj10 == null)
			{
				// not recovered: Unmanaged memory load: [3CDBAD8]
				object obj11 = 0;
				object obj12 = default;
				Func<int, KeyValuePair<ulong, PinnedBuffer>, int> func2 = new Func<int, KeyValuePair<ulong, PinnedBuffer>, int>(obj8, (IntPtr)obj12);
				// not recovered: Unmanaged memory load: [3CDBAE0]
				obj12 = 0;
				object obj13 = obj4;
				// not recovered: Unmanaged memory load: [v172 @ X8_v19+98]
				object obj14 = 0;
				// not recovered: Unmanaged memory load: [v172 @ X8_v19+98]
				object obj15 = (nint)0 + (nint)16;
				// not recovered: Method not found @1833880
				func = func2;
			}
			// not recovered: Method not found @1E67954
			object obj16 = obj;
			// not recovered: Unmanaged memory load: [v170 @ X8_v10+98]
			object obj17 = 0;
			// not recovered: Unmanaged memory load: [v171 @ X8_v11+10]
			if ((nint)0 != 0)
			{
				// not recovered: Method not found @26BEC84
				object obj18 = obj;
				// not recovered: Unmanaged memory load: [v175 @ X8_v13+98]
				object obj19 = 0;
				// not recovered: Unmanaged memory load: [v176 @ X8_v14+28]
				if ((nint)0 != 0)
				{
					// not recovered: Method not found @26BEC84
					object obj21 = default;
					object obj22 = default;
					object obj20 = obj21 + obj22;
					object obj24 = default;
					object obj25 = default;
					object obj23 = obj24 + obj25;
					return (int)(obj20 + obj23);
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x6000038")]
	[Address(RVA = "0x1B2DE58", Offset = "0x1B29E58", Length = "0x60")]
	internal static void Copy(byte[] from, IntPtr to)
	{
		if (from != null && to != (IntPtr)0)
		{
			Marshal.Copy(from, 0, to, from.Length);
		}
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0x1B2DEB8", Offset = "0x1B29EB8", Length = "0xB0")]
	internal static void Copy(ArraySegment<byte> from, IntPtr to)
	{
		// not recovered: Unmanaged memory load: [3CD9ED8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v44 @ X0_v2+DC]
		IntPtr intPtr = default;
		if ((nint)0 != 0)
		{
			bool flag = intPtr == (IntPtr)0;
			object obj3 = !flag;
			if (obj3 == null)
			{
				return;
			}
		}
		else if (intPtr == (IntPtr)0)
		{
			return;
		}
		int num = (int)((nint)to >> 32);
		if (num != 0)
		{
			Marshal.Copy((byte[])from, (int)(nint)to, intPtr, num);
		}
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x1B2DF68", Offset = "0x1B29F68", Length = "0xBC")]
	internal static void Copy(Utf8String from, IntPtr to)
	{
		bool flag = from != null;
		if (to != (IntPtr)0 && flag)
		{
			Marshal.Copy(from.Bytes__BackingField, 0, to, from.Length__BackingField);
		}
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x1B2E024", Offset = "0x1B2A024", Length = "0x64")]
	internal unsafe static void Dispose(ref IntPtr value)
	{
		RemoveAllocation(ref value);
		RemovePinnedBuffer(ref value);
		value.m_value = (void*)unchecked((nint)null);
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x1B2E808", Offset = "0x1B2A808", Length = "0xA8")]
	internal static void Dispose(ref IDisposable disposable)
	{
		IDisposable disposable2 = disposable;
		if (disposable == null)
		{
			return;
		}
		nint num = (nint)disposable2;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<System.IDisposable>)+126]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<System.IDisposable>)+126]
		if ((nint)0 == 0)
		{
			goto IL_00a9;
		}
		// not recovered: Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<System.IDisposable>)+90]
		object obj3 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v136 @ X10_v7-8]
			if (0 == (nint)obj)
			{
				break;
			}
			obj2--;
			obj3 += 16;
			if ((nint)obj2 != 1)
			{
				continue;
			}
			goto IL_00a9;
		}
		object obj4 = num + obj3;
		object obj5 = obj4 + 304;
		goto IL_0124;
		IL_0124:
		// not recovered: Indirect jump: [v151 @ X0_v2] (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
		IL_00a9:
		// not recovered: Method not found @186D9C8
		goto IL_0124;
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x1E9C720", Offset = "0x1E98720", Length = "0x8")]
	internal static void Dispose<TDisposable>(ref TDisposable disposable) where TDisposable : struct, IDisposable
	{
		System.Runtime.CompilerServices.Unsafe.As<TDisposable, AcceptConnectionOptionsInternal>(ref disposable).Dispose();
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x1B2D070", Offset = "0x1B29070", Length = "0x58")]
	private static int GetAnsiStringLength(byte[] bytes)
	{
		int num;
		if (bytes != null)
		{
			object obj = ~bytes.Length;
			num = bytes.Length & obj;
			if (bytes.Length < 1)
			{
				goto IL_00f1;
			}
			int num2 = 0;
			while (bytes.Length != num2)
			{
				object obj2 = bytes + num2;
				// not recovered: Unmanaged memory load: [v129 @ X11_v4+20]
				if ((nint)0 != 0)
				{
					num2++;
					if (num != num2)
					{
						continue;
					}
				}
				else
				{
					num = num2;
				}
				goto IL_00f1;
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (int)ex2;
		IL_00f1:
		return num;
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x1B2E8B0", Offset = "0x1B2A8B0", Length = "0x68")]
	private static int GetAnsiStringLength(IntPtr pointer)
	{
		int num = -1;
		object obj = 0;
		object obj3;
		do
		{
			bool flag = obj == null;
			object obj2 = !flag;
			if (obj2 == null)
			{
				obj = 1;
			}
			num++;
			byte b = Marshal.ReadByte(pointer, num);
			int num2 = b & 0xFF;
			bool flag2 = num2 == 0;
			obj3 = !flag2;
		}
		while (obj3 != null);
		return num;
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x1EA8060", Offset = "0x1EA4060", Length = "0x1BC")]
	private unsafe static void GetAllocation<T>(IntPtr source, out T target)
	{
		_ = 0;
		_ = 0;
		ref T reference = ref *(T*)null;
		if (source == (IntPtr)0)
		{
			return;
		}
		object obj;
		if (TryGetAllocationCache(source, out var cache) && cache != null)
		{
			bool flag = (object)cache.GetType() == null;
			obj = cache;
			if (!flag)
			{
				// not recovered: Method not found @16023F8
				// not recovered: Method not found @1833738
				Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
				// not recovered: Method not found @18338E0
				ref T reference2 = default;
				CachedTypeAllocationException ex = new CachedTypeAllocationException(source, (Type)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2), typeFromHandle);
				throw new ArgumentNullException();
			}
			goto IL_019c;
		}
		Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		obj = Marshal.PtrToStructure(source, typeFromHandle2);
		if (obj != null)
		{
			nint num = 0;
			nint num2 = (nint)obj;
			// not recovered: Unmanaged memory load: [v265 @ X8_v18 (Il2CppClass<System.Object>)+40]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v237 @ X1_v8 (Il2CppClass<T>)+40]
			if (num3 == 0)
			{
				goto IL_019c;
			}
		}
		else
		{
			NullReferenceException ex2 = new NullReferenceException();
		}
		throw new InvalidCastException();
		IL_019c:
		// not recovered: Unmanaged memory load: [v102 @ X0_v7 (System.Object)+20]
		_ = 0;
		// not recovered: Unmanaged memory load: [v102 @ X0_v7 (System.Object)+10]
		ref T reference3 = ref *(T*)null;
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x1E9D6C4", Offset = "0x1E996C4", Length = "0x254")]
	private unsafe static void GetAllocation<T>(IntPtr source, out T? target) where T : struct
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		_ = 0;
		ArgumentNullException ex = (ArgumentNullException)(nint)source;
		_ = 0;
		ref T? reference = default;
		reference.value = (T)null;
		_ = 0;
		reference.hasValue = false;
		nint num3 = default;
		ref T? reference2 = default;
		nint num4;
		nint num6;
		Type type;
		nint num2;
		InvalidCastException ex2;
		if (source != (IntPtr)0)
		{
			object obj3 = default;
			if (TryGetAllocationCache(source, out System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 16)))
			{
				// not recovered: Unmanaged memory load: [v16 @ X29_v1-10]
				ex2 = (InvalidCastException)0;
				// not recovered: Unmanaged memory load: [v16 @ X29_v1-10]
				if ((nint)0 != 0)
				{
					if ((object)((object)ex2).GetType() == null)
					{
						nint num = 0;
						// not recovered: Unmanaged memory load: [v291 @ X8_v29 (Il2CppClass<System.Nullable`1<T>>)+40]
						num2 = 0;
						InvalidCastException ex3 = ex2;
						// not recovered: Unmanaged memory load: [v291 @ X8_v29 (Il2CppClass<System.Nullable`1<T>>)+40]
						bool flag = ex3 != null;
						type = null;
						if (!flag)
						{
							// not recovered: Method not found @183398C
							num3 = (nint)(&obj3);
							reference2 = ref *(T?*)null;
							num4 = (nint)(&obj3);
							goto IL_023d;
						}
					}
					else
					{
						// not recovered: Method not found @16023F8
						// not recovered: Method not found @1833738
						Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
						// not recovered: Method not found @18338E0
						Type type2 = default;
						CachedTypeAllocationException ex4 = new CachedTypeAllocationException(source, type2, typeFromHandle);
						// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
						nint num5 = 0;
						// not recovered: Unmanaged memory load: [v16 @ X29_v1-8]
						bool flag2 = num5 != 0;
						object obj4 = 0;
						Type type3 = typeFromHandle;
						type = type2;
						num2 = source;
						ex2 = (InvalidCastException)(object)ex4;
						if (flag2)
						{
							goto IL_03d1;
						}
						ArgumentNullException ex5 = new ArgumentNullException();
						obj4 = 0;
						type3 = typeFromHandle;
						type = type2;
						num2 = num3;
						ex2 = (InvalidCastException)(object)ex5;
					}
					// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
					num6 = 0;
					// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
					nint num7 = 0;
					// not recovered: Unmanaged memory load: [v16 @ X29_v1-8]
					if (num7 == 0)
					{
						ex2 = new InvalidCastException();
						goto IL_038c;
					}
					goto IL_03d1;
				}
			}
			Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			object obj5 = Marshal.PtrToStructure(source, typeFromHandle2);
			nint num8 = 0;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v347 @ X1_v9 (Il2CppClass<System.Nullable`1<T>>)+40]
				num6 = 0;
				// not recovered: Unmanaged memory load: [v347 @ X1_v9 (Il2CppClass<System.Nullable`1<T>>)+40]
				bool flag3 = obj5 != null;
				type = null;
				num2 = 0;
				ex2 = (InvalidCastException)obj5;
				if (flag3)
				{
					goto IL_038c;
				}
			}
			// not recovered: Method not found @183398C
			num3 = (nint)(&obj3);
			reference2 = ref *(T?*)null;
			num4 = (nint)(&obj3);
			goto IL_023d;
		}
		goto IL_03dc;
		IL_023d:
		reference.hasValue = (byte)num4 != 0;
		// not recovered: Unmanaged memory load: [v105 @ X22_v6 (Il2CppMethodInfo)+10]
		_ = 0;
		goto IL_03dc;
		IL_038c:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num9 = 0;
		// not recovered: Unmanaged memory load: [v16 @ X29_v1-8]
		if (num9 == 0)
		{
			ex2 = new InvalidCastException();
			num2 = num6;
		}
		goto IL_03d1;
		IL_03d1:
		// not recovered: Method not found @3AE3E30
		return;
		IL_03dc:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num10 = 0;
		// not recovered: Unmanaged memory load: [v16 @ X29_v1-8]
		bool flag4 = num10 != 0;
		type = (Type)num3;
		num2 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
		ex2 = (InvalidCastException)(object)ex;
		if (!flag4)
		{
			return;
		}
		goto IL_03d1;
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0x1EAE63C", Offset = "0x1EAA63C", Length = "0x34C")]
	private unsafe static void GetAllocation<THandle>(IntPtr source, out THandle[] target, int arrayLength) where THandle : Handle, new()
	{
		ref THandle[] reference = ref *(THandle[]*)null;
		// not recovered: Method not found @1833880
		if (source == (IntPtr)0)
		{
			return;
		}
		nint num3;
		System.__Canon[] array;
		object obj;
		nint pointer;
		if (TryGetAllocationCache(source, out var cache) && cache != null)
		{
			nint num = (nint)cache;
			bool flag = (object)cache.GetType() != null;
			obj = cache;
			nint num2 = unchecked((nint)null);
			pointer = source;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [3CDBB10]
				object obj2 = 0;
				num3 = (nint)obj2;
				// not recovered: Unmanaged memory load: [v272 @ X1_v7 (Il2CppClass<System.Object>)+128]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v283 @ X8_v13 (Il2CppClass<System.Object>)+128]
				bool flag2 = num4 < 0;
				object obj3 = !flag2;
				object obj4 = ~obj3;
				obj = cache;
				num2 = unchecked((nint)null);
				pointer = source;
				if (obj4 == null)
				{
					// not recovered: Unmanaged memory load: [v272 @ X1_v7 (Il2CppClass<System.Object>)+A8]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [v283 @ X8_v13 (Il2CppClass<System.Object>)+128]
					object obj5 = num5 + 0;
					// not recovered: Unmanaged memory load: [v294 @ X9_v19-8]
					bool flag3 = 0 != num3;
					obj = cache;
					num2 = unchecked((nint)null);
					pointer = source;
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [v107 @ stack_-48_v3 (System.Object)+18]
						if ((nint)0 == arrayLength)
						{
							// not recovered: Method not found @1833984
							object obj6 = default;
							reference = ref *(THandle[]*)obj6;
							// not recovered: Method not found @1833984
							nint num6 = unchecked((nint)null);
							System.__Canon[] array2 = default;
							array = array2;
							goto IL_0579;
						}
						// not recovered: Method not found @16023F8
						// not recovered: Method not found @18338E0
						// not recovered: Unmanaged memory load: [v107 @ stack_-48_v3 (System.Object)+18]
						CachedArrayAllocationException ex = new CachedArrayAllocationException(source, 0, arrayLength);
						goto IL_0572;
					}
				}
				num = num3;
				throw new InvalidCastException();
			}
			// not recovered: Method not found @16023F8
			// not recovered: Method not found @1833738
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			// not recovered: Method not found @18338E0
			Type foundType = default;
			CachedTypeAllocationException ex2 = new CachedTypeAllocationException(pointer, foundType, typeFromHandle);
			goto IL_0572;
		}
		// not recovered: Unmanaged memory load: [3CDBB00]
		object obj7 = 0;
		Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj7);
		int num7 = Marshal.SizeOf(typeFromHandle2);
		List<System.__Canon> list = new List<System.__Canon>();
		nint num11;
		if (arrayLength >= 1)
		{
			object obj8 = 0;
			int num8 = arrayLength;
			IntPtr intPtr = default;
			while (true)
			{
				long num9 = intPtr.ToInt64();
				long value = num9 + obj8;
				nint num10 = new IntPtr(value);
				IntPtr intPtr2 = Marshal.ReadIntPtr((IntPtr)0);
				System.__Canon to;
				Convert<THandle>(intPtr2, out *(THandle*)(&to));
				bool flag4 = list == null;
				nint num2 = 0;
				num11 = 0;
				if (flag4)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v364 @ X0_v40 (System.Collections.Generic.List`1<System.__Canon>)+10]
				num11 = 0;
				nint num12 = 0;
				// not recovered: Unmanaged memory load: [v364 @ X0_v40 (System.Collections.Generic.List`1<System.__Canon>)+1C]
				object obj9 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v364 @ X0_v40 (System.Collections.Generic.List`1<System.__Canon>)+10]
				bool flag5 = (nint)0 == 0;
				num2 = 0;
				if (flag5)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v364 @ X0_v40 (System.Collections.Generic.List`1<System.__Canon>)+18]
				bool flag6 = (nint)0 < (nint)0;
				object obj10 = !flag6;
				if (obj10 == null)
				{
					// not recovered: Unmanaged memory load: [v364 @ X0_v40 (System.Collections.Generic.List`1<System.__Canon>)+18]
					object obj11 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v364 @ X0_v40 (System.Collections.Generic.List`1<System.__Canon>)+18]
					bool flag7 = (nint)0 < (nint)0;
					object obj12 = !flag7;
					num2 = 0;
					// not recovered: Unmanaged memory load: [v364 @ X0_v40 (System.Collections.Generic.List`1<System.__Canon>)+10]
					num3 = 0;
					if (obj12 != null)
					{
						goto IL_04b0;
					}
					// not recovered: Unmanaged memory load: [v364 @ X0_v40 (System.Collections.Generic.List`1<System.__Canon>)+10]
					nint num13 = 0;
					// not recovered: Unmanaged memory load: [v364 @ X0_v40 (System.Collections.Generic.List`1<System.__Canon>)+18]
					object obj13 = num13 + 0;
					object obj14 = obj13 + 32;
					obj14 = to;
					// not recovered: Method not found @1833880
					nint num6 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [v491 @ X9_v14 (Il2CppMethodInfo)+38]
					object obj15 = 0;
					// not recovered: Unmanaged memory load: [v548 @ X8_v32+58]
					nint num6 = 0;
					list.AddWithResize(to);
				}
				num8--;
				obj8 += num7;
				bool flag8 = num8 != 1;
				num10 = 0;
				if (flag8)
				{
					continue;
				}
				goto IL_0477;
			}
		}
		else
		{
			bool flag9 = list == null;
			nint num6 = unchecked((nint)null);
			nint num2 = unchecked((nint)null);
			num11 = 0;
			if (!flag9)
			{
				goto IL_0477;
			}
		}
		NullReferenceException ex3 = new NullReferenceException();
		num3 = num11;
		goto IL_04b0;
		IL_0477:
		System.__Canon[] array3 = list.ToArray();
		reference = ref *(THandle[]*)array3;
		array = array3;
		goto IL_0579;
		IL_0579:
		// not recovered: Method not found @1833880
		return;
		IL_04b0:
		obj = list;
		pointer = num7;
		throw new IndexOutOfRangeException();
		IL_0572:
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000043")]
	[Address(RVA = "0x1EAE988", Offset = "0x1EAA988", Length = "0x398")]
	private unsafe static void GetAllocation<T>(IntPtr from, out T[] to, int arrayLength, bool isArrayItemAllocated)
	{
		ref T[] reference = ref *(T[]*)null;
		// not recovered: Method not found @1833880
		if (from == (IntPtr)0)
		{
			return;
		}
		object obj;
		nint pointer;
		DataRecordInternal[] array;
		if (TryGetAllocationCache(from, out var cache) && cache != null)
		{
			nint num = (nint)cache;
			bool flag = (object)cache.GetType() != null;
			obj = cache;
			nint num2 = unchecked((nint)null);
			nint num3 = (nint)(&cache);
			pointer = from;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [3CDBB10]
				object obj2 = 0;
				num3 = (nint)obj2;
				// not recovered: Unmanaged memory load: [v234 @ X8_v37 (Il2CppClass<System.Object>)+128]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v316 @ X1_v7 (Il2CppMethodInfo)+128]
				bool flag2 = num4 < 0;
				object obj3 = !flag2;
				object obj4 = ~obj3;
				obj = cache;
				num2 = unchecked((nint)null);
				pointer = from;
				if (obj4 == null)
				{
					// not recovered: Unmanaged memory load: [v234 @ X8_v37 (Il2CppClass<System.Object>)+A8]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [v316 @ X1_v7 (Il2CppMethodInfo)+128]
					object obj5 = num5 + 0;
					// not recovered: Unmanaged memory load: [v345 @ X8_v39-8]
					bool flag3 = 0 != num3;
					obj = cache;
					num2 = unchecked((nint)null);
					pointer = from;
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [v127 @ stack_-78_v3 (System.Object)+18]
						if ((nint)0 == arrayLength)
						{
							reference = ref *(T[]*)cache;
							object obj6 = (((object)cache.GetType() != null) ? null : cache);
							nint num6 = unchecked((nint)null);
							array = (DataRecordInternal[])obj6;
							goto IL_06f4;
						}
						// not recovered: Method not found @16023F8
						// not recovered: Method not found @18338E0
						// not recovered: Unmanaged memory load: [v127 @ stack_-78_v3 (System.Object)+18]
						CachedArrayAllocationException ex = new CachedArrayAllocationException(from, 0, arrayLength);
						goto IL_06ed;
					}
				}
				throw new InvalidCastException();
			}
			// not recovered: Method not found @16023F8
			// not recovered: Method not found @1833738
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			// not recovered: Method not found @18338E0
			Type foundType = default;
			CachedTypeAllocationException ex2 = new CachedTypeAllocationException(pointer, foundType, typeFromHandle);
			goto IL_06ed;
		}
		// not recovered: Unmanaged memory load: [3CDBAF8]
		object obj7 = 0;
		RuntimeTypeHandle handle;
		RuntimeTypeHandle runtimeTypeHandle;
		if (isArrayItemAllocated)
		{
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [3CDBB00]
			object obj9 = 0;
			handle = (RuntimeTypeHandle)obj9;
			// not recovered: Unmanaged memory load: [v246 @ X0_v61+DC]
			bool flag4 = (nint)0 == 0;
			object obj10 = !flag4;
			if (obj10 == null)
			{
				runtimeTypeHandle = (RuntimeTypeHandle)obj9;
				goto IL_02d8;
			}
		}
		else
		{
			object obj11 = obj7;
			// not recovered: Unmanaged memory load: [v253 @ X0_v60+DC]
			bool flag5 = (nint)0 == 0;
			object obj12 = !flag5;
			runtimeTypeHandle = (RuntimeTypeHandle)0;
			handle = (RuntimeTypeHandle)0;
			if (obj12 == null)
			{
				goto IL_02d8;
			}
		}
		goto IL_02e5;
		IL_02d8:
		handle = runtimeTypeHandle;
		goto IL_02e5;
		IL_058d:
		T val2;
		T val = val2;
		List<DataRecordInternal> list;
		obj = list;
		int num7;
		pointer = num7;
		throw new IndexOutOfRangeException();
		IL_02e5:
		Type typeFromHandle2 = Type.GetTypeFromHandle(handle);
		num7 = Marshal.SizeOf(typeFromHandle2);
		list = new List<DataRecordInternal>();
		if (arrayLength >= 1)
		{
			object obj13 = 0;
			int num8 = arrayLength;
			IntPtr intPtr = default;
			T val3 = default;
			while (true)
			{
				long num9 = intPtr.ToInt64();
				long value = num9 + obj13;
				IntPtr intPtr2 = new IntPtr(value);
				bool flag6 = !isArrayItemAllocated;
				IntPtr source = intPtr2;
				if (!flag6)
				{
					source = Marshal.ReadIntPtr(intPtr2);
				}
				GetAllocation(source, out T target);
				bool flag7 = list == null;
				val2 = val;
				nint num2 = 0;
				nint num3 = (nint)(&target);
				if (flag7)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v445 @ X0_v39 (System.Collections.Generic.List`1<Epic.OnlineServices.Presence.DataRecordInternal>)+10]
				object obj14 = 0;
				nint num10 = 0;
				// not recovered: Unmanaged memory load: [v445 @ X0_v39 (System.Collections.Generic.List`1<Epic.OnlineServices.Presence.DataRecordInternal>)+1C]
				object obj15 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v445 @ X0_v39 (System.Collections.Generic.List`1<Epic.OnlineServices.Presence.DataRecordInternal>)+10]
				bool flag8 = (nint)0 == 0;
				val2 = val;
				num2 = 0;
				num3 = (nint)(&target);
				if (flag8)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v445 @ X0_v39 (System.Collections.Generic.List`1<Epic.OnlineServices.Presence.DataRecordInternal>)+18]
				nint num11 = 0;
				// not recovered: Unmanaged memory load: [v604 @ X8_v29+18]
				bool flag9 = num11 < 0;
				object obj16 = !flag9;
				if (obj16 == null)
				{
					// not recovered: Unmanaged memory load: [v445 @ X0_v39 (System.Collections.Generic.List`1<Epic.OnlineServices.Presence.DataRecordInternal>)+18]
					object obj17 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v445 @ X0_v39 (System.Collections.Generic.List`1<Epic.OnlineServices.Presence.DataRecordInternal>)+18]
					nint num12 = 0;
					// not recovered: Unmanaged memory load: [v604 @ X8_v29+18]
					bool flag10 = num12 < 0;
					object obj18 = !flag10;
					val2 = val;
					num2 = 0;
					num3 = (nint)(&target);
					if (obj18 != null)
					{
						goto IL_058d;
					}
					// not recovered: Unmanaged memory load: [v445 @ X0_v39 (System.Collections.Generic.List`1<Epic.OnlineServices.Presence.DataRecordInternal>)+18]
					object obj19 = (nint)0 * (nint)24;
					// not recovered: Unmanaged memory load: [v445 @ X0_v39 (System.Collections.Generic.List`1<Epic.OnlineServices.Presence.DataRecordInternal>)+10]
					object obj20 = 0 + obj19;
					_ = 0;
					val = target;
					nint num6 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [v589 @ X9_v14 (Il2CppMethodInfo)+38]
					object obj21 = 0;
					// not recovered: Unmanaged memory load: [v645 @ X9_v16+58]
					nint num6 = 0;
					list.AddWithResize((DataRecordInternal)(&val3));
					val = target;
				}
				num8--;
				obj13 += num7;
				if (num8 != 1)
				{
					continue;
				}
				goto IL_055c;
			}
		}
		else
		{
			bool flag11 = list == null;
			nint num6 = unchecked((nint)null);
			val2 = val;
			nint num2 = unchecked((nint)null);
			nint num3 = 0;
			if (!flag11)
			{
				goto IL_055c;
			}
		}
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_058d;
		IL_055c:
		DataRecordInternal[] array2 = list.ToArray();
		reference = ref *(T[]*)array2;
		array = array2;
		goto IL_06f4;
		IL_06f4:
		// not recovered: Method not found @1833880
		return;
		IL_06ed:
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0x1B2DBA4", Offset = "0x1B29BA4", Length = "0x11C")]
	private unsafe static void GetAllocation(IntPtr source, out Utf8String target)
	{
		ref Utf8String reference = ref *(Utf8String*)null;
		// not recovered: Method not found @1833880
		if (source != (IntPtr)0)
		{
			// not recovered: Unmanaged memory load: [3CD48C8]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD87A0]
			object obj2 = 0;
			int ansiStringLength = GetAnsiStringLength(source);
			object obj3 = ansiStringLength + 1;
			// not recovered: Unknown call target operand: "SzArrayNew"
			int length = ansiStringLength + 1;
			byte[] array = default;
			Marshal.Copy(source, array, 0, length);
			Utf8String utf8String = new Utf8String(array);
			reference = ref *(Utf8String*)utf8String;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0x1B2EA1C", Offset = "0x1B2AA1C", Length = "0x1F0")]
	internal unsafe static IntPtr AddAllocation(int size)
	{
		if (size == 0)
		{
			goto IL_0191;
		}
		// not recovered: Unmanaged memory load: [3CDBA00]
		object obj = 0;
		IntPtr intPtr = Marshal.AllocHGlobal(size);
		Marshal.WriteByte(intPtr, 0, 0);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v248 @ X0_v10+98]
		object obj3 = 0;
		bool lockTaken = default;
		Monitor.Enter(obj3, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v257 @ X8_v10+98]
		object obj5 = 0;
		long num = (long)intPtr;
		object obj7 = default;
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 8));
		// not recovered: Method not found @1833880
		bool flag = obj5 == null;
		object obj8 = 0;
		object obj9 = 0;
		object obj10 = 0;
		Allocation allocation = (Allocation)0;
		ulong num2 = 0uL;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CDBB50]
			object obj11 = 0;
			obj10 = obj11;
			int num3 = default;
			((Dictionary<ulong, Allocation>)obj5).Add((ulong)num, (Allocation)(&num3));
			obj8 = 0;
			obj9 = 0;
			num3 = size;
			allocation = (Allocation)(&num3);
			num2 = (ulong)num;
			goto IL_00f1;
		}
		goto IL_01ad;
		IL_01ad:
		NullReferenceException ex = new NullReferenceException();
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj9 = 1;
		}
		else
		{
			if (num2 != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				IntPtr result = default;
				return result;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj12 = default;
			obj8 = obj12;
		}
		goto IL_00f1;
		IL_0191:
		nint result2 = 0;
		goto IL_02c9;
		IL_00f1:
		object obj13 = (object)(&lockTaken);
		if (obj13 != null)
		{
			object obj15 = default;
			object obj14 = (object)(&obj15);
			Monitor.Exit(obj14);
			num2 = 0uL;
		}
		bool flag2 = obj8 == null;
		object obj16 = !flag2;
		if (obj16 == null)
		{
			bool flag3 = obj9 == null;
			result2 = intPtr;
			if (!flag3)
			{
				// not recovered: Method not found @186C100
				goto IL_0191;
			}
			goto IL_02c9;
		}
		OutOfMemoryException ex2 = new OutOfMemoryException();
		goto IL_01ad;
		IL_02c9:
		return result2;
	}

	[Token(Token = "0x6000046")]
	[Address(RVA = "0x1B2EC3C", Offset = "0x1B2AC3C", Length = "0x54")]
	internal static IntPtr AddAllocation(uint size)
	{
		return AddAllocation((int)size);
	}

	[Token(Token = "0x6000047")]
	[Address(RVA = "0x1E9477C", Offset = "0x1E9077C", Length = "0x230")]
	private unsafe static IntPtr AddAllocation<T>(int size, T cache)
	{
		// not recovered: Unmanaged memory load: [v17 @ X3+38]
		bool flag = (nint)0 == 0;
		object obj = !flag;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [v17 @ X3+38]
			bool flag2 = (nint)0 == 0;
			object obj2 = !flag2;
			if (obj2 == null)
			{
				throw new ArgumentNullException();
			}
		}
		bool flag3 = size == 0;
		nint result = 0;
		IntPtr intPtr;
		bool lockTaken = default;
		OutOfMemoryException ex;
		object obj12;
		int num2;
		ulong num3;
		if (!flag3)
		{
			object obj3 = cache & 1;
			bool flag4 = obj3 == null;
			result = 0;
			if (!flag4)
			{
				intPtr = Marshal.AllocHGlobal(size);
				// not recovered: Unmanaged memory load: [v17 @ X3+38]
				object obj4 = 0;
				// not recovered: Method not found @1F2C28C
				// not recovered: Unmanaged memory load: [3CDBA00]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v248 @ X0_v10+98]
				object obj7 = 0;
				Monitor.Enter(obj7, ref lockTaken);
				object obj8 = obj5;
				// not recovered: Unmanaged memory load: [v257 @ X8_v10+98]
				object obj9 = 0;
				long num = (long)intPtr;
				// not recovered: Unmanaged memory load: [v17 @ X3+38]
				object obj10 = 0;
				// not recovered: Method not found @1833988
				object obj11 = default;
				Allocation allocation = new Allocation(size, obj11, (bool?)(object)0);
				bool flag5 = obj9 == null;
				ex = null;
				obj12 = 0;
				bool? flag6 = (bool?)(object)0;
				object obj13 = obj11;
				num2 = size;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [3CDBB50]
					object obj14 = 0;
					flag6 = (bool?)obj14;
					Allocation allocation2 = default;
					((Dictionary<ulong, Allocation>)obj9).Add((ulong)num, (Allocation)(&allocation2));
					ex = null;
					obj12 = 0;
					allocation2 = allocation;
					obj13 = (object)(&allocation2);
					num3 = (ulong)num;
					goto IL_01c4;
				}
				goto IL_0292;
			}
		}
		goto IL_0270;
		IL_01c4:
		object obj15 = (object)(&lockTaken);
		bool flag7 = obj15 == null;
		num2 = (int)num3;
		if (!flag7)
		{
			object obj17 = default;
			object obj16 = (object)(&obj17);
			Monitor.Exit(obj16);
			num2 = 0;
		}
		bool flag8 = ex == null;
		object obj18 = !flag8;
		if (obj18 == null)
		{
			bool flag9 = obj12 == null;
			object obj19 = !flag9;
			result = intPtr;
			OutOfMemoryException ex2 = ex;
			if (obj19 == null)
			{
				goto IL_0270;
			}
		}
		else
		{
			OutOfMemoryException ex2 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		goto IL_0292;
		IL_0270:
		return result;
		IL_0292:
		NullReferenceException ex3 = new NullReferenceException();
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj12 = 1;
			num3 = (ulong)num2;
		}
		else
		{
			if (num2 != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				IntPtr result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj20 = default;
			ex = (OutOfMemoryException)obj20;
			num3 = (ulong)num2;
		}
		goto IL_01c4;
	}

	[Token(Token = "0x6000048")]
	[Address(RVA = "0x1E9C374", Offset = "0x1E98374", Length = "0x204")]
	private unsafe static IntPtr AddAllocation<T>(int size, T[] cache, bool? isArrayItemAllocated)
	{
		bool flag = size == 0;
		nint result = 0;
		IntPtr intPtr;
		bool lockTaken = default;
		OutOfMemoryException ex;
		object obj6;
		int num2;
		ulong num3;
		if (!flag)
		{
			bool flag2 = cache == null;
			result = 0;
			if (!flag2)
			{
				intPtr = Marshal.AllocHGlobal(size);
				Marshal.WriteByte(intPtr, 0, 0);
				// not recovered: Unmanaged memory load: [3CDBA00]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v228 @ X0_v9+98]
				object obj3 = 0;
				Monitor.Enter(obj3, ref lockTaken);
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v237 @ X8_v9+98]
				object obj5 = 0;
				long num = (long)intPtr;
				bool? isArrayItemAllocated2 = (bool?)(object)((Nullable)isArrayItemAllocated & 0xFFFF);
				Allocation allocation = new Allocation(size, cache, isArrayItemAllocated2);
				bool flag3 = obj5 == null;
				ex = null;
				obj6 = 0;
				object obj7 = cache;
				num2 = size;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CDBB50]
					object obj8 = 0;
					isArrayItemAllocated2 = (bool?)obj8;
					Allocation allocation2 = default;
					((Dictionary<ulong, Allocation>)obj5).Add((ulong)num, (Allocation)(&allocation2));
					ex = null;
					obj6 = 0;
					allocation2 = allocation;
					obj7 = (object)(&allocation2);
					num3 = (ulong)num;
					goto IL_0104;
				}
				goto IL_01d2;
			}
		}
		goto IL_01b0;
		IL_0104:
		object obj9 = (object)(&lockTaken);
		bool flag4 = obj9 == null;
		num2 = (int)num3;
		if (!flag4)
		{
			object obj11 = default;
			object obj10 = (object)(&obj11);
			Monitor.Exit(obj10);
			num2 = 0;
		}
		bool flag5 = ex == null;
		object obj12 = !flag5;
		if (obj12 == null)
		{
			bool flag6 = obj6 == null;
			object obj13 = !flag6;
			result = intPtr;
			OutOfMemoryException ex2 = ex;
			if (obj13 == null)
			{
				goto IL_01b0;
			}
		}
		else
		{
			OutOfMemoryException ex2 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		goto IL_01d2;
		IL_01d2:
		NullReferenceException ex3 = new NullReferenceException();
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = 1;
			num3 = (ulong)num2;
		}
		else
		{
			if (num2 != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				IntPtr result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj14 = default;
			ex = (OutOfMemoryException)obj14;
			num3 = (ulong)num2;
		}
		goto IL_0104;
		IL_01b0:
		return result;
	}

	[Token(Token = "0x6000049")]
	[Address(RVA = "0x1E95920", Offset = "0x1E91920", Length = "0x380")]
	private static IntPtr AddAllocation<T>(T[] array, bool isArrayItemAllocated)
	{
		object obj;
		RuntimeTypeHandle handle;
		if (array != null)
		{
			// not recovered: Unmanaged memory load: [3CDBB08]
			obj = 0;
			RuntimeTypeHandle runtimeTypeHandle;
			if (isArrayItemAllocated)
			{
				// not recovered: Unmanaged memory load: [3CDBB00]
				object obj2 = 0;
				runtimeTypeHandle = (RuntimeTypeHandle)obj2;
			}
			else
			{
				Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
				if ((object)typeFromHandle == null)
				{
					goto IL_04b1;
				}
				nint num = (nint)typeFromHandle;
				// not recovered: Indirect call: [v301 @ X8_v36 (Il2CppClass<System.Type>)+860] (should have been resolved before IL gen)
				Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
				Type type = default;
				if (!(type == typeFromHandle2))
				{
					handle = (RuntimeTypeHandle)0;
					goto IL_0524;
				}
				// not recovered: Unmanaged memory load: [3CDBB00]
				object obj3 = 0;
				runtimeTypeHandle = (RuntimeTypeHandle)obj3;
			}
			handle = runtimeTypeHandle;
			goto IL_0524;
		}
		return (IntPtr)0;
		IL_04bf:
		InvalidCastException ex = new InvalidCastException();
		return (IntPtr)ex;
		IL_0524:
		Type typeFromHandle3 = Type.GetTypeFromHandle(handle);
		int num2 = Marshal.SizeOf(typeFromHandle3);
		bool? flag = isArrayItemAllocated;
		object obj4 = num2 * array.Length;
		// not recovered: Method not found @1E9C374
		if (array.Length >= 1)
		{
			// not recovered: Unmanaged memory load: [3CE5EF0]
			object obj5 = 0;
			object obj6 = 0;
			int num3 = 0;
			nint to = 0;
			nint num4 = 0;
			nint num5 = 0;
			IntPtr result = default;
			Type type2 = default;
			Handle handle2 = default;
			while (true)
			{
				object value = array.GetValue(num3);
				if (value == null)
				{
					break;
				}
				nint num6 = (nint)value;
				nint num7 = 0;
				// not recovered: Unmanaged memory load: [v451 @ X9_v5 (Il2CppClass<System.Object>)+40]
				nint num8 = 0;
				// not recovered: Unmanaged memory load: [v418 @ X1_v9 (Il2CppClass<T>)+40]
				IntPtr structure;
				IntPtr ptr;
				object obj7;
				if (num8 == 0)
				{
					if (isArrayItemAllocated)
					{
						Type typeFromHandle4 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
						int size = Marshal.SizeOf(typeFromHandle4);
						// not recovered: Unmanaged memory load: [v379 @ X0_v16 (System.Object)+10]
						structure = AddAllocation(size, (CheckoutEntryInternal)0);
						long num9 = result.ToInt64();
						long value2 = num9 + obj6;
						num4 = new IntPtr(value2);
						obj7 = obj5;
						ptr = num4;
						goto IL_04df;
					}
					long num10 = result.ToInt64();
					long value3 = num10 + obj6;
					num5 = new IntPtr(value3);
					Type typeFromHandle5 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
					if ((object)typeFromHandle5 == null)
					{
						break;
					}
					nint num11 = (nint)typeFromHandle5;
					// not recovered: Indirect call: [v480 @ X8_v20 (Il2CppClass<System.Type>)+860] (should have been resolved before IL gen)
					Type typeFromHandle6 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
					if (!(type2 == typeFromHandle6))
					{
						// not recovered: Unmanaged memory load: [v379 @ X0_v16 (System.Object)+10]
						nint num12 = 0;
						// not recovered: Unmanaged memory load: [v379 @ X0_v16 (System.Object)+18]
						Marshal.StructureToPtr((CheckoutEntryInternal)num12, (IntPtr)0, (byte)num5 != 0);
						obj7 = 0;
						goto IL_046b;
					}
					// not recovered: Method not found @1833988
					if ((object)handle2 == null)
					{
						goto IL_0412;
					}
					// not recovered: Unmanaged memory load: [3CDBBE8]
					object obj8 = 0;
					object obj9 = obj8;
					nint num13 = (nint)handle2;
					// not recovered: Unmanaged memory load: [v425 @ X8_v27 (Il2CppClass<Epic.OnlineServices.Handle>)+128]
					nint num14 = 0;
					// not recovered: Unmanaged memory load: [v419 @ X1_v23+128]
					bool flag2 = num14 < 0;
					object obj10 = !flag2;
					object obj11 = ~obj10;
					if (obj11 == null)
					{
						// not recovered: Unmanaged memory load: [v425 @ X8_v27 (Il2CppClass<Epic.OnlineServices.Handle>)+A8]
						nint num15 = 0;
						// not recovered: Unmanaged memory load: [v419 @ X1_v23+128]
						object obj12 = num15 + 0;
						// not recovered: Unmanaged memory load: [v566 @ X8_v29-8]
						if (0 == (nint)obj9)
						{
							goto IL_0412;
						}
					}
				}
				goto IL_04bf;
				IL_04df:
				Marshal.StructureToPtr(structure, ptr, fDeleteOld: false);
				goto IL_046b;
				IL_046b:
				num3++;
				obj6 += num2;
				if (num3 >= array.Length)
				{
					return result;
				}
				continue;
				IL_0412:
				Convert(handle2, out to);
				obj7 = obj5;
				ptr = num5;
				structure = to;
				goto IL_04df;
			}
			goto IL_04b1;
		}
		IntPtr result2 = default;
		return result2;
		IL_04b1:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_04bf;
	}

	[Token(Token = "0x600004A")]
	[Address(RVA = "0x1B2E088", Offset = "0x1B2A088", Length = "0x548")]
	private unsafe static void RemoveAllocation(ref IntPtr pointer)
	{
		if (pointer.m_value == null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CDBA00]
		RuntimeTypeHandle runtimeTypeHandle = (RuntimeTypeHandle)0;
		IntPtr value = runtimeTypeHandle.value;
		// not recovered: Unmanaged memory load: [v182 @ X0_v4 (System.IntPtr)+98]
		object obj = 0;
		bool lockTaken = default;
		Monitor.Enter(obj, ref lockTaken);
		IntPtr value2 = runtimeTypeHandle.value;
		// not recovered: Unmanaged memory load: [v254 @ X8_v7 (System.IntPtr)+98]
		object obj2 = 0;
		long num = (long)(IntPtr)(nint)pointer.m_value;
		bool flag = obj2 == null;
		OutOfMemoryException ex = null;
		object obj3 = 0;
		object obj5 = default;
		object obj4 = (object)(&obj5);
		nint num2 = (nint)(&lockTaken);
		bool? flag2 = (bool?)(object)0;
		object obj6 = 0;
		ulong num3 = (ulong)num;
		if (flag)
		{
			goto IL_08f6;
		}
		// not recovered: Unmanaged memory load: [3CDBAF0]
		object obj7 = 0;
		object obj10;
		if (((Dictionary<ulong, Allocation>)obj2).TryGetValue((ulong)num, out Allocation value3))
		{
			IntPtr value4 = runtimeTypeHandle.value;
			// not recovered: Unmanaged memory load: [v335 @ X8_v61 (System.IntPtr)+98]
			object obj8 = 0;
			long num4 = (long)(IntPtr)(nint)pointer.m_value;
			bool flag3 = obj8 == null;
			ex = null;
			obj3 = 0;
			obj4 = (object)(&obj5);
			num2 = (nint)(&lockTaken);
			flag2 = (bool?)(object)0;
			obj6 = (object)(&value3);
			num3 = (ulong)num4;
			if (flag3)
			{
				goto IL_0904;
			}
			// not recovered: Unmanaged memory load: [3CDBAE8]
			object obj9 = 0;
			obj6 = obj9;
			bool flag4 = ((Dictionary<ulong, Allocation>)obj8).Remove((ulong)num4);
			ex = null;
			obj3 = 0;
			obj4 = (object)(&obj5);
			num2 = (nint)(&lockTaken);
			flag2 = (bool?)(object)0;
			num3 = (ulong)num4;
			obj10 = 5;
		}
		else
		{
			ex = null;
			obj3 = 0;
			obj4 = (object)(&obj5);
			num2 = (nint)(&lockTaken);
			flag2 = (bool?)(object)0;
			obj6 = (object)(&value3);
			num3 = (ulong)num;
			obj10 = 4;
		}
		goto IL_0a6c;
		IL_08f6:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0904;
		IL_0904:
		NullReferenceException ex3 = new NullReferenceException();
		if (num3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = 1;
		}
		else
		{
			if (num3 != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj11 = default;
			ex = (OutOfMemoryException)obj11;
		}
		obj10 = 0;
		goto IL_0a6c;
		IL_08a4:
		Marshal.FreeHGlobal((nint)pointer.m_value);
		pointer.m_value = (void*)unchecked((nint)null);
		return;
		IL_0b58:
		// not recovered: Indirect call: [v730 @ X0_v25] (should have been resolved before IL gen)
		goto IL_08a4;
		IL_0867:
		// not recovered: Method not found @186D9C8
		obj6 = 0;
		goto IL_0b58;
		IL_0a6c:
		nint num5 = (nint)(&lockTaken);
		if (num5 != 0)
		{
			object obj12 = (object)(&obj5);
			Monitor.Exit(obj12);
			num3 = 0uL;
		}
		bool flag5 = ex == null;
		object obj13 = !flag5;
		if (obj13 == null)
		{
			bool flag6 = obj3 == null;
			object obj14 = !flag6;
			OutOfMemoryException ex4 = ex;
			if (obj14 == null)
			{
				if ((nint)obj10 != 5)
				{
					bool flag7 = obj10 == null;
					object obj15 = !flag7;
					if (obj15 != null)
					{
						return;
					}
				}
				// not recovered: Unmanaged memory load: [3CD9298]
				object obj16 = 0;
				// not recovered: Unmanaged memory load: [3CD4D08]
				object obj17 = 0;
				// not recovered: Method not found @1833984
				object obj18 = default;
				if (obj18 != null)
				{
					// not recovered: Method not found @1833984
					object obj19 = default;
					if (obj19 != null)
					{
						object obj20 = obj19;
						// not recovered: Unmanaged memory load: [v641 @ X8_v20+126]
						object obj21 = 0;
						// not recovered: Unmanaged memory load: [v641 @ X8_v20+126]
						if ((nint)0 == 0)
						{
							goto IL_0867;
						}
						// not recovered: Unmanaged memory load: [v641 @ X8_v20+90]
						object obj22 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v701 @ X10_v12-8]
							if (0 == (nint)obj17)
							{
								break;
							}
							obj21--;
							obj22 += 16;
							if ((nint)obj21 != 1)
							{
								continue;
							}
							goto IL_0867;
						}
						object obj23 = obj20 + obj22;
						object obj24 = obj23 + 304;
						goto IL_0b58;
					}
				}
				goto IL_08a4;
			}
		}
		else
		{
			OutOfMemoryException ex4 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		goto IL_08f6;
	}

	[Token(Token = "0x600004B")]
	[Address(RVA = "0x1B2EC90", Offset = "0x1B2AC90", Length = "0x1B8")]
	private unsafe static bool TryGetAllocationCache(IntPtr pointer, out object cache)
	{
		// not recovered: Unmanaged memory load: [3CDBA00]
		object obj = 0;
		ref object reference = ref *(object*)null;
		// not recovered: Method not found @1833880
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v55 @ X0_v5+98]
		object obj3 = 0;
		bool lockTaken = default;
		Monitor.Enter(obj3, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v71 @ X8_v5+98]
		object obj5 = 0;
		long num = (long)pointer;
		OutOfMemoryException ex;
		object obj7;
		bool result;
		ulong num2;
		NullReferenceException ex3;
		if (obj5 != null)
		{
			// not recovered: Unmanaged memory load: [3CDBAF0]
			object obj6 = 0;
			bool flag = ((Dictionary<ulong, Allocation>)obj5).TryGetValue((ulong)num, out Allocation value);
			bool flag2 = !flag;
			ex = null;
			obj7 = 0;
			object obj8 = (object)(&value);
			if (!flag2)
			{
				reference = ref *(object*)null;
				// not recovered: Method not found @1833880
				ex = null;
				obj7 = 0;
				obj8 = (object)(&value);
				num2 = 0uL;
				result = true;
				goto IL_02bc;
			}
		}
		else
		{
			NullReferenceException ex2 = new NullReferenceException();
			if (num == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				ex = null;
				obj7 = 1;
				object obj8 = 0;
			}
			else
			{
				bool flag3 = num != 1;
				object obj8 = 0;
				num2 = (ulong)num;
				ex3 = ex2;
				if (flag3)
				{
					goto IL_02e1;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj9 = default;
				ex = (OutOfMemoryException)obj9;
				obj7 = 0;
				obj8 = 0;
			}
		}
		num2 = (ulong)num;
		result = false;
		goto IL_02bc;
		IL_02e1:
		// not recovered: Method not found @15D5390
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_02bc:
		object obj10 = (object)(&lockTaken);
		if (obj10 != null)
		{
			object obj12 = default;
			object obj11 = (object)(&obj12);
			Monitor.Exit(obj11);
			num2 = 0uL;
		}
		bool flag4 = ex == null;
		object obj13 = !flag4;
		if (obj13 == null)
		{
			bool flag5 = obj7 == null;
			object obj14 = !flag5;
			OutOfMemoryException ex4 = ex;
			if (obj14 == null)
			{
				return result;
			}
		}
		else
		{
			OutOfMemoryException ex4 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex5 = default;
		ex3 = ex5;
		goto IL_02e1;
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x1B2EE48", Offset = "0x1B2AE48", Length = "0x2A4")]
	private unsafe static IntPtr AddPinnedBuffer(byte[] buffer, int offset)
	{
		bool lockTaken = default;
		NullReferenceException ex;
		object obj6;
		ulong num2;
		nint result;
		if (buffer != null)
		{
			// not recovered: Unmanaged memory load: [3CDBA00]
			object obj = 0;
			GCHandle gCHandle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
			// not recovered: Method not found @1F2D7EC
			IntPtr intPtr = default;
			long num = (long)intPtr;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v207 @ X8_v8+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v209 @ X8_v9+8]
			Monitor.Enter(0, ref lockTaken);
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v216 @ X8_v10+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v217 @ X8_v11+8]
			bool flag = (nint)0 == 0;
			ex = null;
			obj6 = 0;
			object obj7 = (object)(&lockTaken);
			PinnedBuffer pinnedBuffer = (PinnedBuffer)0;
			num2 = (ulong)(nint)(&lockTaken);
			if (flag)
			{
				goto IL_0321;
			}
			// not recovered: Unmanaged memory load: [3CDBB60]
			object obj8 = 0;
			pinnedBuffer = (PinnedBuffer)obj8;
			// not recovered: Unmanaged memory load: [v217 @ X8_v11+8]
			bool flag2 = ((Dictionary<ulong, PinnedBuffer>)0).ContainsKey((ulong)num);
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v249 @ X9_v11+98]
			obj7 = 0;
			if (flag2)
			{
				// not recovered: Unmanaged memory load: [v114 @ X9_v5+8]
				bool flag3 = (nint)0 == 0;
				ex = null;
				obj6 = 0;
				num2 = (ulong)num;
				if (flag3)
				{
					goto IL_033e;
				}
				// not recovered: Unmanaged memory load: [v114 @ X9_v5+8]
				PinnedBuffer pinnedBuffer2 = ((Dictionary<ulong, PinnedBuffer>)0)[(ulong)num];
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v331 @ X8_v34+98]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v333 @ X8_v35+8]
				bool flag4 = (nint)0 == 0;
				ex = null;
				obj6 = 0;
				pinnedBuffer = pinnedBuffer2;
				num2 = (ulong)num;
				if (flag4)
				{
					goto IL_035a;
				}
				obj7 = num + 1;
				// not recovered: Unmanaged memory load: [3CDBB28]
				object obj12 = 0;
				object obj13 = obj12;
				long num3 = num & -4294967296L;
				long num4 = obj7 | num3;
				// not recovered: Unmanaged memory load: [v333 @ X8_v35+8]
				((Dictionary<ulong, PinnedBuffer>)0)[(ulong)num] = pinnedBuffer2;
				pinnedBuffer = pinnedBuffer2;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v114 @ X9_v5+8]
				bool flag5 = (nint)0 == 0;
				ex = null;
				obj6 = 0;
				num2 = (ulong)num;
				if (flag5)
				{
					goto IL_034c;
				}
				// not recovered: Unmanaged memory load: [3CDBB58]
				object obj14 = 0;
				object obj13 = obj14;
				// not recovered: Unmanaged memory load: [v114 @ X9_v5+8]
				((Dictionary<ulong, PinnedBuffer>)0).Add((ulong)num, (PinnedBuffer)gCHandle);
				long num4 = 1L;
				pinnedBuffer = (PinnedBuffer)gCHandle;
			}
			IntPtr intPtr2 = (IntPtr)num;
			ex = null;
			obj6 = 0;
			num2 = 0uL;
			result = intPtr2;
			goto IL_04cc;
		}
		result = 0;
		goto IL_030e;
		IL_034c:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_035a;
		IL_033e:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_034c;
		IL_04cc:
		object obj15 = (object)(&lockTaken);
		if (obj15 != null)
		{
			object obj17 = default;
			object obj16 = (object)(&obj17);
			Monitor.Exit(obj16);
			num2 = 0uL;
		}
		bool flag6 = ex == null;
		object obj18 = !flag6;
		NullReferenceException ex4;
		if (obj18 == null)
		{
			bool flag7 = obj6 == null;
			object obj19 = !flag7;
			ex4 = ex;
			if (obj19 == null)
			{
				goto IL_030e;
			}
			goto IL_032f;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		goto IL_0321;
		IL_030e:
		return result;
		IL_032f:
		// not recovered: Method not found @186C100
		goto IL_033e;
		IL_035a:
		NullReferenceException ex6 = new NullReferenceException();
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = 1;
		}
		else
		{
			if (num2 != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				IntPtr result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj20 = default;
			ex = (NullReferenceException)obj20;
		}
		result = 0;
		goto IL_04cc;
		IL_0321:
		ex4 = new NullReferenceException();
		goto IL_032f;
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x1B2F0FC", Offset = "0x1B2B0FC", Length = "0xB8")]
	private static IntPtr AddPinnedBuffer(Utf8String str)
	{
		// not recovered: Unmanaged memory load: [3CD87A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v39 @ X0_v2+DC]
		if ((nint)0 != 0)
		{
			bool flag = (object)str == null;
			object obj3 = !flag;
			if (obj3 != null)
			{
				goto IL_005f;
			}
		}
		else if ((object)str != null)
		{
			goto IL_005f;
		}
		goto IL_00ea;
		IL_00ea:
		return (IntPtr)0;
		IL_005f:
		nint num = (nint)str;
		// not recovered: Indirect call: [v50 @ X8_v5 (Il2CppClass<Epic.OnlineServices.Utf8String>)+130] (should have been resolved before IL gen)
		object obj5 = default;
		object obj4 = obj5 & 1;
		bool flag2 = obj4 == null;
		object obj6 = !flag2;
		if (obj6 == null && str.Bytes__BackingField != null)
		{
			return AddPinnedBuffer(str.Bytes__BackingField, 0);
		}
		goto IL_00ea;
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x1B2F1D0", Offset = "0x1B2B1D0", Length = "0xD8")]
	internal static IntPtr AddPinnedBuffer(ArraySegment<byte> array)
	{
		// not recovered: Method not found @2724C48
		// not recovered: Method not found @2723B84
		object obj2 = default;
		object obj = obj2 & 1;
		if (obj != null)
		{
			return (IntPtr)0;
		}
		IntPtr intPtr = default;
		return AddPinnedBuffer((byte[])array, (int)(nint)intPtr);
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0x1B2F2A8", Offset = "0x1B2B2A8", Length = "0x6C")]
	internal static IntPtr AddPinnedBuffer(byte[] array)
	{
		if (array != null)
		{
			return AddPinnedBuffer(array, 0);
		}
		return (IntPtr)0;
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0x1B2E5D0", Offset = "0x1B2A5D0", Length = "0x238")]
	private unsafe static void RemovePinnedBuffer(ref IntPtr pointer)
	{
		if (pointer.m_value == null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CDBA00]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v134 @ X0_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v136 @ X8_v6+8]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		long num = (long)(IntPtr)(nint)pointer.m_value;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v202 @ X8_v7+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v204 @ X8_v8+8]
		bool flag = (nint)0 == 0;
		OutOfMemoryException ex = null;
		object obj6 = 0;
		GCHandle gCHandle = (GCHandle)0;
		object obj7 = (object)(&lockTaken);
		PinnedBuffer value = (PinnedBuffer)0;
		PinnedBuffer pinnedBuffer = (PinnedBuffer)0;
		ulong num2 = 0uL;
		if (flag)
		{
			goto IL_030d;
		}
		// not recovered: Unmanaged memory load: [3CDBB20]
		object obj8 = 0;
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [v204 @ X8_v8+8]
		bool flag2 = ((Dictionary<ulong, PinnedBuffer>)0).TryGetValue((ulong)num, out value);
		bool flag3 = !flag2;
		gCHandle = (GCHandle)0;
		obj7 = (object)(&lockTaken);
		pinnedBuffer = (PinnedBuffer)(&value);
		num2 = (ulong)num;
		if (!flag3)
		{
			object obj10 = obj;
			object obj11 = -1;
			bool flag4 = (nint)obj11 == 1;
			// not recovered: Unmanaged memory load: [v289 @ X9_v8+98]
			obj7 = 0;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [v106 @ X9_v3+8]
				bool flag5 = (nint)0 == 0;
				ex = null;
				obj6 = 0;
				gCHandle = (GCHandle)0;
				pinnedBuffer = (PinnedBuffer)(&value);
				num2 = (ulong)num;
				if (flag5)
				{
					goto IL_031b;
				}
				// not recovered: Unmanaged memory load: [3CDBB28]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v106 @ X9_v3+8]
				((Dictionary<ulong, PinnedBuffer>)0)[(ulong)num] = value;
				gCHandle = (GCHandle)0;
				pinnedBuffer = value;
				obj9 = obj11;
				num2 = (ulong)num;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v106 @ X9_v3+8]
				bool flag6 = (nint)0 == 0;
				ex = null;
				obj6 = 0;
				gCHandle = (GCHandle)0;
				pinnedBuffer = (PinnedBuffer)(&value);
				num2 = (ulong)num;
				if (flag6)
				{
					goto IL_0329;
				}
				// not recovered: Unmanaged memory load: [3CDBB18]
				object obj13 = 0;
				pinnedBuffer = (PinnedBuffer)obj13;
				// not recovered: Unmanaged memory load: [v106 @ X9_v3+8]
				bool flag7 = ((Dictionary<ulong, PinnedBuffer>)0).Remove((ulong)num);
				gCHandle.Free();
				num2 = 0uL;
			}
		}
		ex = null;
		obj6 = 0;
		object obj14 = 5;
		goto IL_04c3;
		IL_031b:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0329;
		IL_04c3:
		object obj15 = (object)(&lockTaken);
		if (obj15 != null)
		{
			object obj17 = default;
			object obj16 = (object)(&obj17);
			Monitor.Exit(obj16);
			num2 = 0uL;
		}
		bool flag8 = ex == null;
		object obj18 = !flag8;
		if (obj18 == null)
		{
			bool flag9 = obj6 == null;
			object obj19 = !flag9;
			OutOfMemoryException ex3 = ex;
			if (obj19 == null)
			{
				if ((nint)obj14 != 5)
				{
					bool flag10 = obj14 == null;
					object obj20 = !flag10;
					if (obj20 != null)
					{
						return;
					}
				}
				pointer.m_value = (void*)unchecked((nint)null);
				return;
			}
		}
		else
		{
			OutOfMemoryException ex3 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		goto IL_030d;
		IL_030d:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_031b;
		IL_0329:
		NullReferenceException ex5 = new NullReferenceException();
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = 1;
		}
		else
		{
			if (num2 != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj21 = default;
			ex = (OutOfMemoryException)obj21;
		}
		obj14 = 0;
		goto IL_04c3;
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0x1EB1CB4", Offset = "0x1EADCB4", Length = "0x108")]
	internal unsafe static void Set<T>(T from, ref T? to) where T : struct
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v2 (Il2CppClass<T>)+F4]
		object obj3 = (nint)0 + (nint)15;
		object obj4 = obj3 & 0x1FFFFFFF0L;
		object obj5 = default;
		Unity.IL2CPP.Metadata.__Il2CppFullySharedGenericStructType value = (Unity.IL2CPP.Metadata.__Il2CppFullySharedGenericStructType)((ref *(byte*)(&obj5)) - (ref *(byte*)obj4));
		// not recovered: Unmanaged memory load: [v55 @ X9_v1 (Il2CppClass<System.Nullable`1<T>>)+F4]
		object obj6 = (nint)0 + (nint)15;
		object obj7 = obj6 & 0x1FFFFFFF0L;
		Unity.IL2CPP.Metadata.__Il2CppFullySharedGenericStructType? _Il2CppFullySharedGenericStructType = (Unity.IL2CPP.Metadata.__Il2CppFullySharedGenericStructType?)(object)((ref *(byte*)(&obj5)) - (ref *(byte*)obj7));
		// not recovered: Method not found @3AE3E90
		// not recovered: Method not found @3AE3D60
		*(Unity.IL2CPP.Metadata.__Il2CppFullySharedGenericStructType?*)(nint)_Il2CppFullySharedGenericStructType = value;
		// not recovered: Method not found @3AE3D60
		// not recovered: Method not found @1833884
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-8]
		if (num3 != 0)
		{
			// not recovered: Method not found @3AE3E30
		}
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0x1EB1934", Offset = "0x1EAD934", Length = "0x38")]
	internal static void Set<T>(T? from, ref T to) where T : struct
	{
		object obj = (Nullable)from & 0xFF;
		bool flag = obj == null;
		nint num = 0;
		if (!flag)
		{
			double? num2 = default;
			double value = num2.Value;
			num = (nint)value;
		}
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0x1EB2078", Offset = "0x1EAE078", Length = "0xC0")]
	internal unsafe static void Set<T>(T? from, ref T? to) where T : struct
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v4 (Il2CppClass<System.Nullable`1<T>>)+F4]
		object obj3 = (nint)0 + (nint)15;
		object obj4 = obj3 & 0x1FFFFFFF0L;
		object obj6 = default;
		object obj5 = (ref *(byte*)(&obj6)) - (ref *(byte*)obj4);
		// not recovered: Method not found @3AE3D60
		// not recovered: Method not found @3AE3E70
		// not recovered: Method not found @1833884
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v16 @ X29_v1-8]
		if (num2 != 0)
		{
			// not recovered: Method not found @3AE3E30
		}
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0x1B2F314", Offset = "0x1B2B314", Length = "0x88")]
	internal static void Set(bool? from, ref int to)
	{
		object obj = (Nullable)from & 0xFF;
		bool flag = obj == null;
		to.m_value = 0;
		if (!flag)
		{
			bool? flag2 = default;
			bool value = flag2.Value;
			to.m_value = (value ? 1 : 0);
		}
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0x1EB1DBC", Offset = "0x1EADDBC", Length = "0x1C0")]
	internal unsafe static void Set<T>(T from, ref IntPtr to) where T : struct
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		// not recovered: Unmanaged memory load: [v59 @ X8_v4 (Il2CppClass<T>)+F4]
		object obj3 = (nint)0 + (nint)15;
		object obj4 = obj3 & 0x1FFFFFFF0L;
		object obj6 = default;
		object obj5 = (ref *(byte*)(&obj6)) - (ref *(byte*)obj4);
		object obj7 = (ref *(byte*)(&obj6)) - (ref *(byte*)obj4);
		Dispose(ref to);
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		int num2 = Marshal.SizeOf(typeFromHandle);
		// not recovered: Method not found @3AE3D60
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 44));
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 40));
		object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 16));
		nint num3 = 0;
		object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 16));
		// not recovered: Indirect call: [v119 @ X1_v5 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-10]
		to.m_value = null;
		// not recovered: Method not found @3AE3D60
		object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 40));
		object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 44));
		_ = 0;
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-10]
		_ = 0;
		// not recovered: Indirect call: [v133 @ X1_v7 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-8]
		if (num5 != 0)
		{
			// not recovered: Method not found @3AE3E30
		}
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0x1EB196C", Offset = "0x1EAD96C", Length = "0x118")]
	internal unsafe static void Set<T>(T? from, ref IntPtr to) where T : struct
	{
		// not recovered: Unmanaged memory load: [v13 @ X3+38]
		bool flag = (nint)0 == 0;
		object obj = !flag;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [v13 @ X3+38]
			bool flag2 = (nint)0 == 0;
			object obj2 = !flag2;
			if (obj2 == null)
			{
				throw new ArgumentNullException();
			}
		}
		nint num = default;
		Dispose(ref *(IntPtr*)num);
		object obj3 = (Nullable)from & 0xFF;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v13 @ X3+38]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v66 @ X8_v9+10]
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			int num2 = Marshal.SizeOf(typeFromHandle);
			// not recovered: Method not found @1E9477C
			object obj5 = default;
			num = (nint)obj5;
			double? num3 = default;
			double value = num3.Value;
			Marshal.StructureToPtr(value, num, fDeleteOld: false);
		}
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0x1B2F39C", Offset = "0x1B2B39C", Length = "0xB8")]
	internal static void Set(object from, ref IntPtr to)
	{
		// not recovered: Unmanaged memory load: [3CDBB78]
		object obj = 0;
		Dispose(ref to);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X21_v5+38]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X21_v5+38]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			throw new ArgumentNullException();
		}
		object obj5 = obj3;
		// not recovered: Unmanaged memory load: [v67 @ X0_v7+98]
		object delegates = 0;
		AddCallback(out to, from, (Delegate[])delegates);
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0x1B2F454", Offset = "0x1B2B454", Length = "0x70")]
	internal unsafe static void Set(Utf8String from, ref IntPtr to)
	{
		Dispose(ref to);
		IntPtr value = AddPinnedBuffer(from);
		to.m_value = (void*)value;
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x1B2F4C4", Offset = "0x1B2B4C4", Length = "0x6C")]
	internal unsafe static void Set(Handle from, ref IntPtr to)
	{
		to.m_value = (void*)unchecked((nint)null);
		if ((object)from != null)
		{
			to.m_value = (void*)from.InnerHandle__BackingField;
		}
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x1EB48A4", Offset = "0x1EB08A4", Length = "0x8C")]
	internal unsafe static void Set<T>(T[] from, ref IntPtr to, bool isArrayItemAllocated)
	{
		Dispose(ref to);
		void* value = (void*)AddAllocation(from, isArrayItemAllocated);
		to.m_value = value;
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0x1B2F530", Offset = "0x1B2B530", Length = "0x94")]
	internal static void Set(ArraySegment<byte> from, ref IntPtr to, out uint arrayLength)
	{
		Dispose(ref System.Runtime.CompilerServices.Unsafe.As<uint, IntPtr>(ref arrayLength));
		IntPtr intPtr = AddPinnedBuffer(from);
		arrayLength.m_value = (uint)(nint)intPtr;
		Get(from, out System.Runtime.CompilerServices.Unsafe.As<IntPtr, uint>(ref to));
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0x1EB50E8", Offset = "0x1EB10E8", Length = "0x9C")]
	internal static void Set<T>(T[] from, ref IntPtr to, out int arrayLength, bool isArrayItemAllocated)
	{
		nint num = 0;
		// not recovered: Indirect call: [v58 @ X3_v1 (Il2CppMethodInfo)] (should have been resolved before IL gen)
		nint num2 = 0;
		object obj = num2;
		// not recovered: Indirect jump: v69 @ X3_v2 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x1EB4F38", Offset = "0x1EB0F38", Length = "0x90")]
	internal static void Set<T>(T[] from, ref IntPtr to, out uint arrayLength, bool isArrayItemAllocated)
	{
		Set((short[])(object)from, ref to, isArrayItemAllocated);
		// not recovered: Method not found @1EA0058
	}

	[Token(Token = "0x600005E")]
	[Address(RVA = "0x1B2F5C4", Offset = "0x1B2B5C4", Length = "0x90")]
	internal unsafe static void Set(DateTimeOffset? from, ref long to)
	{
		object obj = default;
		Convert((DateTimeOffset?)(object)(&obj), out to);
	}

	[Token(Token = "0x600005F")]
	[Address(RVA = "0x1B2F654", Offset = "0x1B2B654", Length = "0x64")]
	internal static void Set(bool from, ref int to)
	{
		to.m_value = (from ? 1 : 0);
	}

	[Token(Token = "0x6000060")]
	[Address(RVA = "0x1B2F6B8", Offset = "0x1B2B6B8", Length = "0xA0")]
	internal static void Set(Utf8String from, ref byte[] to, int stringLength)
	{
		string text = from;
		Convert(text, out to, stringLength);
	}

	[Token(Token = "0x6000061")]
	[Address(RVA = "0x1EB47F8", Offset = "0x1EB07F8", Length = "0xAC")]
	internal unsafe static void Set<TPublic, TInternal>(ref TPublic from, ref TInternal to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v15 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v45 @ X0_v2 (Il2CppClass<Epic.OnlineServices.ISettable`1<TPublic>>)+F4]
		object obj3 = (nint)0 + (nint)16;
		object obj4 = obj3 + 15;
		object obj5 = obj4 & 0x1FFFFFFF0L;
		object obj7 = default;
		object obj6 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj5);
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
		// not recovered: Method not found @1834654
		// not recovered: Indirect call: v57 @ X0_v3 (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [v15 @ SYSREG+28]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v12 @ X29_v1-8]
		if (num3 != 0)
		{
			// not recovered: Method not found @3AE3E30
		}
	}

	[Token(Token = "0x6000062")]
	[Address(RVA = "0x1EB2330", Offset = "0x1EAE330", Length = "0x134")]
	internal unsafe static void Set<TPublic, TInternal>(TPublic? from, ref IntPtr to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		Dispose(ref to);
		to.m_value = (void*)unchecked((nint)null);
		if (~(from.hasValue ? 1u : 0u) == 0)
		{
			AndroidCredentials value = ((AndroidCredentials?*)from)->Value;
			AndroidCredentialsInternal androidCredentialsInternal = default;
			AndroidCredentials other = default;
			androidCredentialsInternal.Set(ref other);
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			int size = Marshal.SizeOf(typeFromHandle);
			object obj = default;
			IntPtr value2 = AddAllocation(size, (AndroidCredentialsInternal)(&obj));
			to.m_value = (void*)value2;
		}
	}

	[Token(Token = "0x6000063")]
	[Address(RVA = "0x1EB28EC", Offset = "0x1EAE8EC", Length = "0xB8")]
	internal unsafe static void Set<TPublic, TInternal>(TPublic? from, ref TInternal to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		Dispose(ref System.Runtime.CompilerServices.Unsafe.As<TInternal, AttributeDataValueInternal>(ref to));
		ref TInternal reference = ref *(TInternal*)null;
		if (~(from.hasValue ? 1u : 0u) == 0)
		{
			AttributeDataValue value = ((AttributeDataValue?*)from)->Value;
			AttributeDataValue other = default;
			System.Runtime.CompilerServices.Unsafe.As<TInternal, AttributeDataValueInternal>(ref to).Set(ref other);
		}
	}

	[Token(Token = "0x6000064")]
	[Address(RVA = "0x1B2F7E8", Offset = "0x1B2B7E8", Length = "0xAC")]
	internal unsafe static void Set(Utf8String[] from, ref IntPtr to, out int arrayLength, bool isArrayItemAllocated)
	{
		Dispose(ref to);
		IntPtr value = AddAllocation((System.__Canon[])(object)from, isArrayItemAllocated);
		to.m_value = (void*)value;
		Get((System.__Canon[])(object)from, out arrayLength);
	}

	[Token(Token = "0x6000065")]
	[Address(RVA = "0x1B2F894", Offset = "0x1B2B894", Length = "0x8C")]
	internal static void Set(Utf8String[] from, ref IntPtr to, out uint arrayLength, bool isArrayItemAllocated)
	{
		Set(from, ref to, out int arrayLength2, isArrayItemAllocated);
		arrayLength.m_value = (uint)arrayLength2;
	}

	[Token(Token = "0x6000066")]
	[Address(RVA = "0x1EB422C", Offset = "0x1EB022C", Length = "0x1D0")]
	internal unsafe static void Set<TPublic, TInternal>(TPublic from, ref IntPtr to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v23 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		// not recovered: Unmanaged memory load: [v57 @ X8_v4 (Il2CppClass<TInternal>)+F4]
		object obj3 = (nint)0 + (nint)16;
		object obj4 = obj3 + 15;
		object obj5 = obj4 & 0x1FFFFFFF0L;
		object obj7 = default;
		object obj6 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj5);
		// not recovered: Unmanaged memory load: [v57 @ X8_v4 (Il2CppClass<TInternal>)+F4]
		object obj8 = (nint)0 + (nint)15;
		object obj9 = obj8 & 0x1FFFFFFF0L;
		object obj10 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj9);
		object obj11 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj9);
		Dispose(ref to);
		// not recovered: Method not found @3AE3E90
		nint num2 = 0;
		object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 56));
		// not recovered: Method not found @1834654
		// not recovered: Indirect call: v98 @ X0_v8 (should have been resolved before IL gen)
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		int num3 = Marshal.SizeOf(typeFromHandle);
		// not recovered: Method not found @3AE3D60
		object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 40));
		object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
		nint num4 = 0;
		object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 12));
		// not recovered: Indirect call: [v140 @ X1_v8 (Il2CppClass<TInternal>)+10] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [v20 @ X29_v1-18]
		to.m_value = null;
		// not recovered: Unmanaged memory load: [v23 @ SYSREG+28]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [v20 @ X29_v1-8]
		if (num5 != 0)
		{
			// not recovered: Method not found @3AE3E30
		}
	}

	[Token(Token = "0x6000067")]
	[Address(RVA = "0x1EB5220", Offset = "0x1EB1220", Length = "0x144")]
	internal unsafe static void Set<TPublic, TInternal>(TPublic[] from, ref IntPtr to, out int arrayLength, bool isArrayItemAllocated) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		Dispose(ref to);
		arrayLength.m_value = 0;
		if (from == null)
		{
			return;
		}
		nint num = unchecked((nint)null);
		if (from.Length >= 1)
		{
			object obj = from.Length & 0xFFFFFFFFL;
			CheckoutEntryInternal checkoutEntryInternal = (CheckoutEntryInternal)(num + 32);
			ref CheckoutEntry reference = ref *(CheckoutEntry*)(from + 32);
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v69 @ X0_v6 (Il2CppClass<TInternal[]>)+18]
				bool flag = (nint)obj3 < 0;
				object obj4 = !flag;
				if (obj4 == null)
				{
					bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
					object obj5 = !flag2;
					if (obj5 == null)
					{
						((CheckoutEntryInternal*)checkoutEntryInternal)->Set(ref reference);
						obj = from.Length;
						obj2++;
						checkoutEntryInternal = (CheckoutEntryInternal)(checkoutEntryInternal + 16);
						reference = ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 8);
						if ((nint)obj2 >= from.Length)
						{
							break;
						}
						continue;
					}
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				throw new NullReferenceException();
			}
		}
		// not recovered: Method not found @1EB48A4
		// not recovered: Method not found @1E9F774
	}

	[Token(Token = "0x6000068")]
	[Address(RVA = "0x1EB5364", Offset = "0x1EB1364", Length = "0x9C")]
	internal static void Set<TPublic, TInternal>(TPublic[] from, ref IntPtr to, out uint arrayLength, bool isArrayItemAllocated) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		Helper.Set<TPublic, TInternal>(from, ref to, out int arrayLength2, isArrayItemAllocated);
		arrayLength.m_value = (uint)arrayLength2;
	}

	[Token(Token = "0x6000069")]
	[Address(RVA = "0x1B2F920", Offset = "0x1B2B920", Length = "0x8")]
	public Helper()
	{
	}

	[Token(Token = "0x600006A")]
	[Address(RVA = "0x1B2F928", Offset = "0x1B2B928", Length = "0x21C")]
	static Helper()
	{
		// not recovered: Unmanaged memory load: [3CDBB88]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDBA00]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDBB98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDBBA8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDBBB8]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CDBBC8]
		object obj6 = 0;
		Dictionary<ulong, Allocation> dictionary = new Dictionary<ulong, Allocation>();
		object obj7 = obj2;
		// not recovered: Unmanaged memory load: [v82 @ X8_v3+98]
		object obj8 = 0;
		obj8 = dictionary;
		object obj9 = obj2;
		// not recovered: Method not found @1833880
		Dictionary<ulong, PinnedBuffer> dictionary2 = new Dictionary<ulong, PinnedBuffer>();
		object obj10 = obj2;
		// not recovered: Unmanaged memory load: [v101 @ X8_v6+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v101 @ X8_v6+98]
		object obj12 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		Dictionary<IntPtr, System.__Canon> dictionary3 = new Dictionary<IntPtr, System.__Canon>();
		object obj13 = obj2;
		// not recovered: Unmanaged memory load: [v120 @ X8_v8+98]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v120 @ X8_v8+98]
		object obj15 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary4 = new Dictionary<System.__Canon, System.__Canon>();
		object obj16 = obj2;
		// not recovered: Unmanaged memory load: [v135 @ X8_v10+98]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v135 @ X8_v10+98]
		object obj18 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
		object obj19 = obj2;
		// not recovered: Unmanaged memory load: [v141 @ X8_v12+98]
		object obj20 = 0;
		_ = 0;
		Dictionary<IntPtr, System.__Canon> dictionary5 = new Dictionary<IntPtr, System.__Canon>();
		object obj21 = obj2;
		// not recovered: Unmanaged memory load: [v149 @ X8_v16+98]
		object obj22 = 0;
		// not recovered: Unmanaged memory load: [v149 @ X8_v16+98]
		object obj23 = (nint)0 + (nint)40;
		// not recovered: Method not found @1833880
	}
}
