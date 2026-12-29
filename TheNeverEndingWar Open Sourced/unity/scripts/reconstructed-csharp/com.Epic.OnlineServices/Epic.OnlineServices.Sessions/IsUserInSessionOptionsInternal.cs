using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200012D")]
internal struct IsUserInSessionOptionsInternal : ISettable<IsUserInSessionOptions>, IDisposable
{
	[Token(Token = "0x4000464")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000465")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x4000466")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x600070F")]
	[Address(RVA = "0x1B55DC4", Offset = "0x1B51DC4", Length = "0x84")]
	public void Set(ref IsUserInSessionOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.SessionName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<IsUserInSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.TargetUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<IsUserInSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6000710")]
	[Address(RVA = "0x1B55E48", Offset = "0x1B51E48", Length = "0x5C")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<IsUserInSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<IsUserInSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
