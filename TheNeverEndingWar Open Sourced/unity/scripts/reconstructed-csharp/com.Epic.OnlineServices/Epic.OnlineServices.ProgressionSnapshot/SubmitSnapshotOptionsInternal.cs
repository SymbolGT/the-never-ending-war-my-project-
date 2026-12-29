using System;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x2000312")]
internal struct SubmitSnapshotOptionsInternal : ISettable<SubmitSnapshotOptions>, IDisposable
{
	[Token(Token = "0x40008F8")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40008F9")]
	[FieldOffset(Offset = "0x4")]
	private uint m_SnapshotId;

	[Token(Token = "0x6000E64")]
	[Address(RVA = "0x1B76CF4", Offset = "0x1B72CF4", Length = "0x14")]
	public void Set(ref SubmitSnapshotOptions other)
	{
		m_ApiVersion = 1;
		m_SnapshotId = other.SnapshotId__BackingField;
	}

	[Token(Token = "0x6000E65")]
	[Address(RVA = "0x1B76E10", Offset = "0x1B72E10", Length = "0x4")]
	public void Dispose()
	{
	}
}
