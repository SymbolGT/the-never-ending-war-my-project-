using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200056B")]
internal struct AcceptInviteOptionsInternal : ISettable<AcceptInviteOptions>, IDisposable
{
	[Token(Token = "0x4000EC4")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000EC5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000EC6")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x600171F")]
	[Address(RVA = "0x1B9D094", Offset = "0x1B99094", Length = "0x8C")]
	public void Set(ref AcceptInviteOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AcceptInviteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.TargetUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AcceptInviteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6001720")]
	[Address(RVA = "0x1B9D120", Offset = "0x1B99120", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AcceptInviteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AcceptInviteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
