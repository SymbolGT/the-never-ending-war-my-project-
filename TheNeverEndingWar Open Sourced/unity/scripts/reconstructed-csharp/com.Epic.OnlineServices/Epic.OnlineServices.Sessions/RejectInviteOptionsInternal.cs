using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000173")]
internal struct RejectInviteOptionsInternal : ISettable<RejectInviteOptions>, IDisposable
{
	[Token(Token = "0x40004BC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40004BD")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40004BE")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_InviteId;

	[Token(Token = "0x6000803")]
	[Address(RVA = "0x1B5B0F8", Offset = "0x1B570F8", Length = "0x8C")]
	public void Set(ref RejectInviteOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<RejectInviteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.InviteId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<RejectInviteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6000804")]
	[Address(RVA = "0x1B5B184", Offset = "0x1B57184", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RejectInviteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RejectInviteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
