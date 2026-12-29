using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000F5")]
internal struct QueryStatsOptionsInternal : ISettable<QueryStatsOptions>, IDisposable
{
	[Token(Token = "0x40003EA")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40003EB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40003EC")]
	[FieldOffset(Offset = "0x10")]
	private long m_StartTime;

	[Token(Token = "0x40003ED")]
	[FieldOffset(Offset = "0x18")]
	private long m_EndTime;

	[Token(Token = "0x40003EE")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_StatNames;

	[Token(Token = "0x40003EF")]
	[FieldOffset(Offset = "0x28")]
	private uint m_StatNamesCount;

	[Token(Token = "0x40003F0")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6000672")]
	[Address(RVA = "0x1B53E38", Offset = "0x1B4FE38", Length = "0xD8")]
	public unsafe void Set(ref QueryStatsOptions other)
	{
		Dispose();
		m_ApiVersion = 3;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryStatsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		object obj = default;
		Helper.Set((DateTimeOffset?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<QueryStatsOptionsInternal, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		object obj2 = default;
		Helper.Set((DateTimeOffset?)(object)(&obj2), ref System.Runtime.CompilerServices.Unsafe.As<QueryStatsOptionsInternal, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Set(other.StatNames__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryStatsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)), out System.Runtime.CompilerServices.Unsafe.As<QueryStatsOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)), true);
		Helper.Set((Handle)other.TargetUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryStatsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
	}

	[Token(Token = "0x6000673")]
	[Address(RVA = "0x1B53F10", Offset = "0x1B4FF10", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryStatsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryStatsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryStatsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
	}
}
