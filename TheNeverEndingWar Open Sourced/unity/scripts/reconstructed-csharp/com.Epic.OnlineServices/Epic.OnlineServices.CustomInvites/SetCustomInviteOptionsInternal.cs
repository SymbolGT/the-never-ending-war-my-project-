using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200067B")]
internal struct SetCustomInviteOptionsInternal : ISettable<SetCustomInviteOptions>, IDisposable
{
	[Token(Token = "0x4001196")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001197")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001198")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Payload;

	[Token(Token = "0x6001B52")]
	[Address(RVA = "0x1BAAF98", Offset = "0x1BA6F98", Length = "0x8C")]
	public void Set(ref SetCustomInviteOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SetCustomInviteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.Payload__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SetCustomInviteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6001B53")]
	[Address(RVA = "0x1BAEE6C", Offset = "0x1BAAE6C", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SetCustomInviteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SetCustomInviteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
