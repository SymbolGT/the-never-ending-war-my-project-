using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000803")]
internal struct TokenInternal : IGettable<Token>, ISettable<Token>, IDisposable
{
	[Token(Token = "0x4001638")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001639")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_App;

	[Token(Token = "0x400163A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ClientId;

	[Token(Token = "0x400163B")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_AccountId;

	[Token(Token = "0x400163C")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_AccessToken;

	[Token(Token = "0x400163D")]
	[FieldOffset(Offset = "0x28")]
	private double m_ExpiresIn;

	[Token(Token = "0x400163E")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_ExpiresAt;

	[Token(Token = "0x400163F")]
	[FieldOffset(Offset = "0x38")]
	private AuthTokenType m_AuthType;

	[Token(Token = "0x4001640")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_RefreshToken;

	[Token(Token = "0x4001641")]
	[FieldOffset(Offset = "0x48")]
	private double m_RefreshExpiresIn;

	[Token(Token = "0x4001642")]
	[FieldOffset(Offset = "0x50")]
	private IntPtr m_RefreshExpiresAt;

	[Token(Token = "0x6002155")]
	[Address(RVA = "0x1BC7C3C", Offset = "0x1BC3C3C", Length = "0x194")]
	public unsafe void Get(out Token other)
	{
		other.App__BackingField = null;
		other.AccountId__BackingField = null;
		other.ExpiresIn__BackingField = 0.0;
		other.AuthType__BackingField = AuthTokenType.Client;
		other.RefreshExpiresIn__BackingField = 0.0;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		Helper.Get(m_App, out Utf8String to);
		other.App__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_ClientId, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to2;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		Helper.Get(m_AccessToken, out Utf8String to3);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj5 = to3;
		// not recovered: Method not found @1833880
		other.ExpiresIn__BackingField = m_ExpiresIn;
		Helper.Get(m_ExpiresAt, out Utf8String to4);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj6 = to4;
		// not recovered: Method not found @1833880
		other.AuthType__BackingField = m_AuthType;
		Helper.Get(m_RefreshToken, out Utf8String to5);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 56));
		obj7 = to5;
		// not recovered: Method not found @1833880
		other.RefreshExpiresIn__BackingField = m_RefreshExpiresIn;
		Helper.Get(m_RefreshExpiresAt, out Utf8String to6);
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 72));
		obj8 = to6;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6002156")]
	[Address(RVA = "0x1BC7DD0", Offset = "0x1BC3DD0", Length = "0xF4")]
	public void Set(ref Token other)
	{
		Dispose();
		m_ApiVersion = 2;
		Helper.Set(other.App__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.ClientId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set((Handle)other.AccountId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Set(other.AccessToken__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		ref IntPtr to = ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
		m_ExpiresIn = other.ExpiresIn__BackingField;
		Helper.Set(other.ExpiresAt__BackingField, ref to);
		ref IntPtr to2 = ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
		m_AuthType = other.AuthType__BackingField;
		Helper.Set(other.RefreshToken__BackingField, ref to2);
		ref IntPtr to3 = ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
		m_RefreshExpiresIn = other.RefreshExpiresIn__BackingField;
		Helper.Set(other.RefreshExpiresAt__BackingField, ref to3);
	}

	[Token(Token = "0x6002157")]
	[Address(RVA = "0x1BC7EC4", Offset = "0x1BC3EC4", Length = "0xA0")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<TokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80)));
	}
}
