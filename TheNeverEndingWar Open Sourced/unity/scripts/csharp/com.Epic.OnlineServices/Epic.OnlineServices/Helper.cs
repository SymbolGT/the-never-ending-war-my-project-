using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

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
		} = 0;

		[Token(Token = "0x17000002")]
		[field: Token(Token = "0x4000008")]
		[field: Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public object Cache
		{
			[Token(Token = "0x600006D")]
			[Address(RVA = "0x1B2FB54", Offset = "0x1B2BB54", Length = "0x8")]
			get;
			[Token(Token = "0x600006E")]
			[Address(RVA = "0x1B2FB5C", Offset = "0x1B2BB5C", Length = "0x8")]
			private set;
		} = null;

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
		} = null;

		[Token(Token = "0x6000071")]
		[Address(RVA = "0x1B2EC0C", Offset = "0x1B2AC0C", Length = "0x30")]
		public Allocation(int size, object cache, bool? isArrayItemAllocated = null)
		{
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
		} = default;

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
		} = 0;

		[Token(Token = "0x6000076")]
		[Address(RVA = "0x1B2F0EC", Offset = "0x1B2B0EC", Length = "0x10")]
		public PinnedBuffer(GCHandle handle)
		{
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
			[Token(Token = "0x6000078")]
			[Address(RVA = "0x1B2FB9C", Offset = "0x1B2BB9C", Length = "0x8")]
			private set;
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
	internal static void AddCallback(out IntPtr clientDataPointer, object clientData, params Delegate[] delegates)
	{
		clientDataPointer = default;
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x1B2C308", Offset = "0x1B28308", Length = "0x280")]
	internal static void AddCallback(IntPtr clientDataPointer, params Delegate[] delegates)
	{
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x1B2C588", Offset = "0x1B28588", Length = "0x164")]
	internal static void RemoveCallback(IntPtr clientDataPointer)
	{
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x1ECF138", Offset = "0x1ECB138", Length = "0x2B4")]
	internal static bool TryGetCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct, ICallbackInfo
	{
		callback = null;
		callbackInfo = default;
		return false;
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x1EB6090", Offset = "0x1EB2090", Length = "0x32C")]
	internal static bool TryGetAndRemoveCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct, ICallbackInfo
	{
		callback = null;
		callbackInfo = default;
		return false;
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x1ED98B8", Offset = "0x1ED58B8", Length = "0x2B4")]
	internal static bool TryGetStructCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct
	{
		callback = null;
		callbackInfo = default;
		return false;
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x1B2C848", Offset = "0x1B28848", Length = "0x1E0")]
	internal static void RemoveCallbackByNotificationId(ulong notificationId)
	{
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x1B2CA30", Offset = "0x1B28A30", Length = "0x1D0")]
	internal static void AddStaticCallback(string key, params Delegate[] delegates)
	{
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x1ED9624", Offset = "0x1ED5624", Length = "0x294")]
	internal static bool TryGetStaticCallback<TCallback>(string key, out TCallback callback) where TCallback : class
	{
		callback = null;
		return false;
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x1B2CC00", Offset = "0x1B28C00", Length = "0x1C4")]
	internal static void AssignNotificationIdToCallback(IntPtr clientDataPointer, ulong notificationId)
	{
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x1B2BFF4", Offset = "0x1B27FF4", Length = "0x190")]
	private static IntPtr AddClientData(object clientData)
	{
		return (IntPtr)0;
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x1B2C6EC", Offset = "0x1B286EC", Length = "0x15C")]
	private static void RemoveClientData(IntPtr clientDataPointer)
	{
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x1B2CDC4", Offset = "0x1B28DC4", Length = "0x170")]
	private static object GetClientData(IntPtr clientDataPointer)
	{
		return null;
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x1E9C5C4", Offset = "0x1E985C4", Length = "0x64")]
	private static void Convert<THandle>(IntPtr from, out THandle to) where THandle : Handle, new()
	{
		to = null;
	}

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x1B2CF34", Offset = "0x1B28F34", Length = "0x14")]
	private static void Convert(Handle from, out IntPtr to)
	{
		to = default;
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x1B2CF70", Offset = "0x1B28F70", Length = "0x100")]
	private static void Convert(byte[] from, out Utf8String to)
	{
		to = null;
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x1B2D138", Offset = "0x1B29138", Length = "0xF0")]
	private static void Convert(string from, out byte[] to, int fromLength)
	{
		to = null;
	}

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x1E9C6F8", Offset = "0x1E986F8", Length = "0x14")]
	private static void Convert<TArray>(TArray[] from, out int to)
	{
		to = default;
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0x1E9C70C", Offset = "0x1E9870C", Length = "0x14")]
	private static void Convert<TArray>(TArray[] from, out uint to)
	{
		to = default;
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0x1E9C628", Offset = "0x1E98628", Length = "0x68")]
	private static void Convert<TArray>(ArraySegment<TArray> from, out int to)
	{
		to = default;
	}

	[Token(Token = "0x6000015")]
	[Address(RVA = "0x1E9C578", Offset = "0x1E98578", Length = "0x4C")]
	private static void Convert<T>(ArraySegment<T> from, out uint to)
	{
		to = default;
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x1B2D228", Offset = "0x1B29228", Length = "0x10")]
	private static void Convert(int from, out bool to)
	{
		to = default;
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x1B2D238", Offset = "0x1B29238", Length = "0xC")]
	private static void Convert(bool from, out int to)
	{
		to = default;
	}

	[Token(Token = "0x6000018")]
	[Address(RVA = "0x1B2D244", Offset = "0x1B29244", Length = "0x140")]
	private static void Convert(DateTimeOffset? from, out long to)
	{
		to = default;
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x1B2D384", Offset = "0x1B29384", Length = "0x130")]
	private static void Convert(long from, out DateTimeOffset? to)
	{
		to = null;
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x1E9F774", Offset = "0x1E9B774", Length = "0x6C")]
	internal static void Get<TArray>(TArray[] from, out int to)
	{
		to = default;
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x1EA0058", Offset = "0x1E9C058", Length = "0x6C")]
	internal static void Get<TArray>(TArray[] from, out uint to)
	{
		to = default;
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x1B2D4B4", Offset = "0x1B294B4", Length = "0x84")]
	internal static void Get(ArraySegment<byte> from, out uint to)
	{
		to = default;
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x1EA210C", Offset = "0x1E9E10C", Length = "0x8")]
	internal static void Get<TInternal, TPublic>(ref TInternal from, out TPublic to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		to = default;
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x1EA47E4", Offset = "0x1EA07E4", Length = "0x180")]
	internal static void Get<TInternal, TPublic>(ref TInternal from, out TPublic? to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		to = null;
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x1E9FBF0", Offset = "0x1E9BBF0", Length = "0x30")]
	internal static void Get<T>(T from, out T? to) where T : struct
	{
		to = null;
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x1B2D538", Offset = "0x1B29538", Length = "0x80")]
	internal static void Get(Utf8String from, out uint to)
	{
		to = default;
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x1B2D644", Offset = "0x1B29644", Length = "0x68")]
	internal static void Get(int from, out bool to)
	{
		to = default;
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x1B2D6AC", Offset = "0x1B296AC", Length = "0x7C")]
	internal static void Get(int from, out bool? to)
	{
		to = null;
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x1B2D728", Offset = "0x1B29728", Length = "0x64")]
	internal static void Get(bool from, out int to)
	{
		to = default;
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0x1B2D78C", Offset = "0x1B2978C", Length = "0x64")]
	internal static void Get(long from, out DateTimeOffset? to)
	{
		to = null;
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0x1B2D7F0", Offset = "0x1B297F0", Length = "0xCC")]
	internal static void Get(IntPtr from, out ArraySegment<byte> to, uint arrayLength)
	{
		to = default;
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0x1B2D8BC", Offset = "0x1B298BC", Length = "0x94")]
	internal static void Get(IntPtr from, out Utf8String[] to, int arrayLength, bool isArrayItemAllocated)
	{
		to = null;
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0x1B2D950", Offset = "0x1B29950", Length = "0x94")]
	internal static void Get(IntPtr from, out Utf8String[] to, uint arrayLength, bool isArrayItemAllocated)
	{
		to = null;
	}

	[Token(Token = "0x6000028")]
	[Address(RVA = "0x1EA71A0", Offset = "0x1EA31A0", Length = "0x84")]
	internal static void Get<T>(IntPtr from, out T[] to, uint arrayLength, bool isArrayItemAllocated) where T : struct
	{
		to = null;
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x1EA711C", Offset = "0x1EA311C", Length = "0x84")]
	internal static void Get<T>(IntPtr from, out T[] to, int arrayLength, bool isArrayItemAllocated) where T : struct
	{
		to = null;
	}

	[Token(Token = "0x600002A")]
	[Address(RVA = "0x1EA0CC8", Offset = "0x1E9CCC8", Length = "0x6C")]
	internal static void Get<THandle>(IntPtr from, out THandle to) where THandle : Handle, new()
	{
		to = null;
	}

	[Token(Token = "0x600002B")]
	[Address(RVA = "0x1EA4F08", Offset = "0x1EA0F08", Length = "0x7C")]
	internal static void Get<THandle>(IntPtr from, out THandle[] to, uint arrayLength) where THandle : Handle, new()
	{
		to = null;
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x1B2D9E4", Offset = "0x1B299E4", Length = "0x88")]
	internal static void Get(IntPtr from, out IntPtr[] to, uint arrayLength)
	{
		to = null;
	}

	[Token(Token = "0x600002D")]
	[Address(RVA = "0x1EA1C98", Offset = "0x1E9DC98", Length = "0xD4")]
	internal static void Get<TInternal, TPublic>(TInternal[] from, out TPublic[] to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		to = null;
	}

	[Token(Token = "0x600002E")]
	[Address(RVA = "0x1EA7754", Offset = "0x1EA3754", Length = "0xA8")]
	internal static void Get<TInternal, TPublic>(IntPtr from, out TPublic[] to, int arrayLength, bool isArrayItemAllocated) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		to = null;
	}

	[Token(Token = "0x600002F")]
	[Address(RVA = "0x1EA78A4", Offset = "0x1EA38A4", Length = "0x84")]
	internal static void Get<TInternal, TPublic>(IntPtr from, out TPublic[] to, uint arrayLength, bool isArrayItemAllocated) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		to = null;
	}

	[Token(Token = "0x6000030")]
	[Address(RVA = "0x1E9D658", Offset = "0x1E99658", Length = "0x6C")]
	internal static void Get<T>(IntPtr from, out T? to) where T : struct
	{
		to = null;
	}

	[Token(Token = "0x6000031")]
	[Address(RVA = "0x1B2DA6C", Offset = "0x1B29A6C", Length = "0x64")]
	internal static void Get(byte[] from, out Utf8String to)
	{
		to = null;
	}

	[Token(Token = "0x6000032")]
	[Address(RVA = "0x1B2DAD0", Offset = "0x1B29AD0", Length = "0x70")]
	internal static void Get(IntPtr from, out object to)
	{
		to = null;
	}

	[Token(Token = "0x6000033")]
	[Address(RVA = "0x1B2DB40", Offset = "0x1B29B40", Length = "0x64")]
	internal static void Get(IntPtr from, out Utf8String to)
	{
		to = null;
	}

	[Token(Token = "0x6000034")]
	[Address(RVA = "0x1EA4AE4", Offset = "0x1EA0AE4", Length = "0x1BC")]
	internal static void Get<TInternal, TPublic>(IntPtr from, out TPublic to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		to = default;
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0x1EA0F94", Offset = "0x1E9CF94", Length = "0xD8")]
	internal static void Get<TInternal, TPublic>(IntPtr from, out TPublic? to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		to = null;
	}

	[Token(Token = "0x6000036")]
	[Address(RVA = "0x1EA4F84", Offset = "0x1EA0F84", Length = "0x2C")]
	internal static void Get<TInternal, TPublic>(ref TInternal from, out TPublic to, out IntPtr clientDataPointer) where TInternal : struct, ICallbackInfoInternal, IGettable<TPublic> where TPublic : struct
	{
		to = default;
		clientDataPointer = default;
	}

	[Token(Token = "0x6000037")]
	[Address(RVA = "0x1B2DCC0", Offset = "0x1B29CC0", Length = "0x198")]
	public static int GetAllocationCount()
	{
		return 0;
	}

	[Token(Token = "0x6000038")]
	[Address(RVA = "0x1B2DE58", Offset = "0x1B29E58", Length = "0x60")]
	internal static void Copy(byte[] from, IntPtr to)
	{
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0x1B2DEB8", Offset = "0x1B29EB8", Length = "0xB0")]
	internal static void Copy(ArraySegment<byte> from, IntPtr to)
	{
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x1B2DF68", Offset = "0x1B29F68", Length = "0xBC")]
	internal static void Copy(Utf8String from, IntPtr to)
	{
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x1B2E024", Offset = "0x1B2A024", Length = "0x64")]
	internal static void Dispose(ref IntPtr value)
	{
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x1B2E808", Offset = "0x1B2A808", Length = "0xA8")]
	internal static void Dispose(ref IDisposable disposable)
	{
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x1E9C720", Offset = "0x1E98720", Length = "0x8")]
	internal static void Dispose<TDisposable>(ref TDisposable disposable) where TDisposable : struct, IDisposable
	{
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x1B2D070", Offset = "0x1B29070", Length = "0x58")]
	private static int GetAnsiStringLength(byte[] bytes)
	{
		return 0;
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x1B2E8B0", Offset = "0x1B2A8B0", Length = "0x68")]
	private static int GetAnsiStringLength(IntPtr pointer)
	{
		return 0;
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x1EA8060", Offset = "0x1EA4060", Length = "0x1BC")]
	private static void GetAllocation<T>(IntPtr source, out T target)
	{
		target = default;
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x1E9D6C4", Offset = "0x1E996C4", Length = "0x254")]
	private static void GetAllocation<T>(IntPtr source, out T? target) where T : struct
	{
		target = null;
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0x1EAE63C", Offset = "0x1EAA63C", Length = "0x34C")]
	private static void GetAllocation<THandle>(IntPtr source, out THandle[] target, int arrayLength) where THandle : Handle, new()
	{
		target = null;
	}

	[Token(Token = "0x6000043")]
	[Address(RVA = "0x1EAE988", Offset = "0x1EAA988", Length = "0x398")]
	private static void GetAllocation<T>(IntPtr from, out T[] to, int arrayLength, bool isArrayItemAllocated)
	{
		to = null;
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0x1B2DBA4", Offset = "0x1B29BA4", Length = "0x11C")]
	private static void GetAllocation(IntPtr source, out Utf8String target)
	{
		target = null;
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0x1B2EA1C", Offset = "0x1B2AA1C", Length = "0x1F0")]
	internal static IntPtr AddAllocation(int size)
	{
		return (IntPtr)0;
	}

	[Token(Token = "0x6000046")]
	[Address(RVA = "0x1B2EC3C", Offset = "0x1B2AC3C", Length = "0x54")]
	internal static IntPtr AddAllocation(uint size)
	{
		return (IntPtr)0;
	}

	[Token(Token = "0x6000047")]
	[Address(RVA = "0x1E9477C", Offset = "0x1E9077C", Length = "0x230")]
	private static IntPtr AddAllocation<T>(int size, T cache)
	{
		return (IntPtr)0;
	}

	[Token(Token = "0x6000048")]
	[Address(RVA = "0x1E9C374", Offset = "0x1E98374", Length = "0x204")]
	private static IntPtr AddAllocation<T>(int size, T[] cache, bool? isArrayItemAllocated)
	{
		return (IntPtr)0;
	}

	[Token(Token = "0x6000049")]
	[Address(RVA = "0x1E95920", Offset = "0x1E91920", Length = "0x380")]
	private static IntPtr AddAllocation<T>(T[] array, bool isArrayItemAllocated)
	{
		return (IntPtr)0;
	}

	[Token(Token = "0x600004A")]
	[Address(RVA = "0x1B2E088", Offset = "0x1B2A088", Length = "0x548")]
	private static void RemoveAllocation(ref IntPtr pointer)
	{
	}

	[Token(Token = "0x600004B")]
	[Address(RVA = "0x1B2EC90", Offset = "0x1B2AC90", Length = "0x1B8")]
	private static bool TryGetAllocationCache(IntPtr pointer, out object cache)
	{
		cache = null;
		return false;
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x1B2EE48", Offset = "0x1B2AE48", Length = "0x2A4")]
	private static IntPtr AddPinnedBuffer(byte[] buffer, int offset)
	{
		return (IntPtr)0;
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x1B2F0FC", Offset = "0x1B2B0FC", Length = "0xB8")]
	private static IntPtr AddPinnedBuffer(Utf8String str)
	{
		return (IntPtr)0;
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x1B2F1D0", Offset = "0x1B2B1D0", Length = "0xD8")]
	internal static IntPtr AddPinnedBuffer(ArraySegment<byte> array)
	{
		return (IntPtr)0;
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0x1B2F2A8", Offset = "0x1B2B2A8", Length = "0x6C")]
	internal static IntPtr AddPinnedBuffer(byte[] array)
	{
		return (IntPtr)0;
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0x1B2E5D0", Offset = "0x1B2A5D0", Length = "0x238")]
	private static void RemovePinnedBuffer(ref IntPtr pointer)
	{
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0x1EB1CB4", Offset = "0x1EADCB4", Length = "0x108")]
	internal static void Set<T>(T from, ref T? to) where T : struct
	{
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0x1EB1934", Offset = "0x1EAD934", Length = "0x38")]
	internal static void Set<T>(T? from, ref T to) where T : struct
	{
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0x1EB2078", Offset = "0x1EAE078", Length = "0xC0")]
	internal static void Set<T>(T? from, ref T? to) where T : struct
	{
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0x1B2F314", Offset = "0x1B2B314", Length = "0x88")]
	internal static void Set(bool? from, ref int to)
	{
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0x1EB1DBC", Offset = "0x1EADDBC", Length = "0x1C0")]
	internal static void Set<T>(T from, ref IntPtr to) where T : struct
	{
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0x1EB196C", Offset = "0x1EAD96C", Length = "0x118")]
	internal static void Set<T>(T? from, ref IntPtr to) where T : struct
	{
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0x1B2F39C", Offset = "0x1B2B39C", Length = "0xB8")]
	internal static void Set(object from, ref IntPtr to)
	{
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0x1B2F454", Offset = "0x1B2B454", Length = "0x70")]
	internal static void Set(Utf8String from, ref IntPtr to)
	{
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x1B2F4C4", Offset = "0x1B2B4C4", Length = "0x6C")]
	internal static void Set(Handle from, ref IntPtr to)
	{
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x1EB48A4", Offset = "0x1EB08A4", Length = "0x8C")]
	internal static void Set<T>(T[] from, ref IntPtr to, bool isArrayItemAllocated)
	{
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0x1B2F530", Offset = "0x1B2B530", Length = "0x94")]
	internal static void Set(ArraySegment<byte> from, ref IntPtr to, out uint arrayLength)
	{
		arrayLength = default;
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0x1EB50E8", Offset = "0x1EB10E8", Length = "0x9C")]
	internal static void Set<T>(T[] from, ref IntPtr to, out int arrayLength, bool isArrayItemAllocated)
	{
		arrayLength = default;
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x1EB4F38", Offset = "0x1EB0F38", Length = "0x90")]
	internal static void Set<T>(T[] from, ref IntPtr to, out uint arrayLength, bool isArrayItemAllocated)
	{
		arrayLength = default;
	}

	[Token(Token = "0x600005E")]
	[Address(RVA = "0x1B2F5C4", Offset = "0x1B2B5C4", Length = "0x90")]
	internal static void Set(DateTimeOffset? from, ref long to)
	{
	}

	[Token(Token = "0x600005F")]
	[Address(RVA = "0x1B2F654", Offset = "0x1B2B654", Length = "0x64")]
	internal static void Set(bool from, ref int to)
	{
	}

	[Token(Token = "0x6000060")]
	[Address(RVA = "0x1B2F6B8", Offset = "0x1B2B6B8", Length = "0xA0")]
	internal static void Set(Utf8String from, ref byte[] to, int stringLength)
	{
	}

	[Token(Token = "0x6000061")]
	[Address(RVA = "0x1EB47F8", Offset = "0x1EB07F8", Length = "0xAC")]
	internal static void Set<TPublic, TInternal>(ref TPublic from, ref TInternal to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
	}

	[Token(Token = "0x6000062")]
	[Address(RVA = "0x1EB2330", Offset = "0x1EAE330", Length = "0x134")]
	internal static void Set<TPublic, TInternal>(TPublic? from, ref IntPtr to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
	}

	[Token(Token = "0x6000063")]
	[Address(RVA = "0x1EB28EC", Offset = "0x1EAE8EC", Length = "0xB8")]
	internal static void Set<TPublic, TInternal>(TPublic? from, ref TInternal to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
	}

	[Token(Token = "0x6000064")]
	[Address(RVA = "0x1B2F7E8", Offset = "0x1B2B7E8", Length = "0xAC")]
	internal static void Set(Utf8String[] from, ref IntPtr to, out int arrayLength, bool isArrayItemAllocated)
	{
		arrayLength = default;
	}

	[Token(Token = "0x6000065")]
	[Address(RVA = "0x1B2F894", Offset = "0x1B2B894", Length = "0x8C")]
	internal static void Set(Utf8String[] from, ref IntPtr to, out uint arrayLength, bool isArrayItemAllocated)
	{
		arrayLength = default;
	}

	[Token(Token = "0x6000066")]
	[Address(RVA = "0x1EB422C", Offset = "0x1EB022C", Length = "0x1D0")]
	internal static void Set<TPublic, TInternal>(TPublic from, ref IntPtr to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
	}

	[Token(Token = "0x6000067")]
	[Address(RVA = "0x1EB5220", Offset = "0x1EB1220", Length = "0x144")]
	internal static void Set<TPublic, TInternal>(TPublic[] from, ref IntPtr to, out int arrayLength, bool isArrayItemAllocated) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		arrayLength = default;
	}

	[Token(Token = "0x6000068")]
	[Address(RVA = "0x1EB5364", Offset = "0x1EB1364", Length = "0x9C")]
	internal static void Set<TPublic, TInternal>(TPublic[] from, ref IntPtr to, out uint arrayLength, bool isArrayItemAllocated) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		arrayLength = default;
	}

	[Token(Token = "0x6000069")]
	[Address(RVA = "0x1B2F920", Offset = "0x1B2B920", Length = "0x8")]
	public Helper()
	{
	}
}
