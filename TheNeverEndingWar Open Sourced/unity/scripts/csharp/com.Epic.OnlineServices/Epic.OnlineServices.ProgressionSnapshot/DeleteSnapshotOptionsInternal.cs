using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x2000305")]
internal struct DeleteSnapshotOptionsInternal : ISettable<DeleteSnapshotOptions>, IDisposable
{
	[Token(Token = "0x40008E4")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40008E5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6000E37")]
	[Address(RVA = "0x1B75E04", Offset = "0x1B71E04", Length = "0x7C")]
	public void Set(ref DeleteSnapshotOptions other)
	{
	}

	[Token(Token = "0x6000E38")]
	[Address(RVA = "0x1B75E80", Offset = "0x1B71E80", Length = "0x58")]
	public void Dispose()
	{
	}
}
