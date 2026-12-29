using System;
using Cpp2ILInjected;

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
	public void Set(ref QueryStatsOptions other)
	{
	}

	[Token(Token = "0x6000673")]
	[Address(RVA = "0x1B53F10", Offset = "0x1B4FF10", Length = "0x64")]
	public void Dispose()
	{
	}
}
