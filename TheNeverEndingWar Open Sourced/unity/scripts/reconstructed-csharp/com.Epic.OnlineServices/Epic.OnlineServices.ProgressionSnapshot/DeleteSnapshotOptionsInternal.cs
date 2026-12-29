using System;
using System.Runtime.CompilerServices;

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
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<DeleteSnapshotOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6000E38")]
	[Address(RVA = "0x1B75E80", Offset = "0x1B71E80", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<DeleteSnapshotOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
