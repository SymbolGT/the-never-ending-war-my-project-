using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006AC")]
internal struct LoginOptionsInternal : ISettable<LoginOptions>, IDisposable
{
	[Token(Token = "0x4001223")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001224")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Credentials;

	[Token(Token = "0x4001225")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_UserLoginInfo;

	[Token(Token = "0x6001C06")]
	[Address(RVA = "0x1BB2208", Offset = "0x1BAE208", Length = "0xEC")]
	public unsafe void Set(ref LoginOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		object obj = default;
		Helper.Set<Credentials, CredentialsInternal>((Credentials?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<LoginOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		object obj2 = default;
		Helper.Set<UserLoginInfo, UserLoginInfoInternal>((UserLoginInfo?)(object)(&obj2), ref System.Runtime.CompilerServices.Unsafe.As<LoginOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6001C07")]
	[Address(RVA = "0x1BB22F4", Offset = "0x1BAE2F4", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LoginOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LoginOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
