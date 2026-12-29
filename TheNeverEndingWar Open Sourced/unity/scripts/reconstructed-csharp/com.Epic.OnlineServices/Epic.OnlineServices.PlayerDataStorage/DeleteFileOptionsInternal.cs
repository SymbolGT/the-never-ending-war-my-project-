using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200035E")]
internal struct DeleteFileOptionsInternal : ISettable<DeleteFileOptions>, IDisposable
{
	[Token(Token = "0x40009BB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40009BC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40009BD")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x6000F6E")]
	[Address(RVA = "0x1B7B044", Offset = "0x1B77044", Length = "0x8C")]
	public void Set(ref DeleteFileOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<DeleteFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.Filename__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<DeleteFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6000F6F")]
	[Address(RVA = "0x1B7B0D0", Offset = "0x1B770D0", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<DeleteFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<DeleteFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
