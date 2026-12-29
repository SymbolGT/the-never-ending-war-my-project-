using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006EB")]
internal struct UserLoginInfoInternal : ISettable<UserLoginInfo>, IDisposable
{
	[Token(Token = "0x4001278")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001279")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x400127A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_NsaIdToken;

	[Token(Token = "0x6001CEC")]
	[Address(RVA = "0x1BB6AF8", Offset = "0x1BB2AF8", Length = "0x8C")]
	public void Set(ref UserLoginInfo other)
	{
		Dispose();
		m_ApiVersion = 2;
		Helper.Set(other.DisplayName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UserLoginInfoInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.NsaIdToken__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UserLoginInfoInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6001CED")]
	[Address(RVA = "0x1BB6B84", Offset = "0x1BB2B84", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UserLoginInfoInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UserLoginInfoInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
