using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200034A")]
internal struct QueryPresenceOptionsInternal : ISettable<QueryPresenceOptions>, IDisposable
{
	[Token(Token = "0x4000989")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400098A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400098B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6000F28")]
	[Address(RVA = "0x1B79038", Offset = "0x1B75038", Length = "0x8C")]
	public void Set(ref QueryPresenceOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryPresenceOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.TargetUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryPresenceOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6000F29")]
	[Address(RVA = "0x1B7A4C4", Offset = "0x1B764C4", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryPresenceOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryPresenceOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
