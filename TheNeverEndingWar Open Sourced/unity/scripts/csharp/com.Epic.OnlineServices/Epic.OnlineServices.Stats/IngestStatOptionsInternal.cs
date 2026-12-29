using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000EB")]
internal struct IngestStatOptionsInternal : ISettable<IngestStatOptions>, IDisposable
{
	[Token(Token = "0x40003D6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40003D7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40003D8")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Stats;

	[Token(Token = "0x40003D9")]
	[FieldOffset(Offset = "0x18")]
	private uint m_StatsCount;

	[Token(Token = "0x40003DA")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6000646")]
	[Address(RVA = "0x1B5323C", Offset = "0x1B4F23C", Length = "0xB0")]
	public void Set(ref IngestStatOptions other)
	{
	}

	[Token(Token = "0x6000647")]
	[Address(RVA = "0x1B532EC", Offset = "0x1B4F2EC", Length = "0x64")]
	public void Dispose()
	{
	}
}
