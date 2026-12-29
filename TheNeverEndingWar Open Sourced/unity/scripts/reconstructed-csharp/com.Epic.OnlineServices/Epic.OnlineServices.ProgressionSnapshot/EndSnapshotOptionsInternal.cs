using System;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x2000307")]
internal struct EndSnapshotOptionsInternal : ISettable<EndSnapshotOptions>, IDisposable
{
	[Token(Token = "0x40008E7")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40008E8")]
	[FieldOffset(Offset = "0x4")]
	private uint m_SnapshotId;

	[Token(Token = "0x6000E3B")]
	[Address(RVA = "0x1B75EE8", Offset = "0x1B71EE8", Length = "0x14")]
	public void Set(ref EndSnapshotOptions other)
	{
		m_ApiVersion = 1;
		m_SnapshotId = other.SnapshotId__BackingField;
	}

	[Token(Token = "0x6000E3C")]
	[Address(RVA = "0x1B75EFC", Offset = "0x1B71EFC", Length = "0x4")]
	public void Dispose()
	{
	}
}
