using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000549")]
internal struct UpdateParentEmailOptionsInternal : ISettable<UpdateParentEmailOptions>, IDisposable
{
	[Token(Token = "0x4000E6D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000E6E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000E6F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ParentEmail;

	[Token(Token = "0x60016A8")]
	[Address(RVA = "0x1B9B5CC", Offset = "0x1B975CC", Length = "0x8C")]
	public void Set(ref UpdateParentEmailOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UpdateParentEmailOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.ParentEmail__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UpdateParentEmailOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x60016A9")]
	[Address(RVA = "0x1B9B658", Offset = "0x1B97658", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UpdateParentEmailOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UpdateParentEmailOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
