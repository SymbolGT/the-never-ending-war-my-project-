using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007B4")]
internal struct AndroidCredentialsInternal : ISettable<AndroidCredentials>, IDisposable
{
	[Token(Token = "0x4001578")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001579")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Id;

	[Token(Token = "0x400157A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Token;

	[Token(Token = "0x400157B")]
	[FieldOffset(Offset = "0x18")]
	private LoginCredentialType m_Type;

	[Token(Token = "0x400157C")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_SystemAuthCredentialsOptions;

	[Token(Token = "0x400157D")]
	[FieldOffset(Offset = "0x28")]
	private ExternalCredentialType m_ExternalType;

	[Token(Token = "0x600202B")]
	[Address(RVA = "0x1BC2598", Offset = "0x1BBE598", Length = "0xC4")]
	public unsafe void Set(ref AndroidCredentials other)
	{
		Dispose();
		m_ApiVersion = 4;
		Helper.Set(other.Id__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AndroidCredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.Token__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AndroidCredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		m_Type = other.Type__BackingField;
		AndroidCredentialsSystemAuthCredentialsOptions? androidCredentialsSystemAuthCredentialsOptions = other.SystemAuthCredentialsOptions__BackingField;
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.Auth.AndroidCredentials&)+20]
		Helper.Set<AndroidCredentialsSystemAuthCredentialsOptions, AndroidCredentialsSystemAuthCredentialsOptionsInternal>(androidCredentialsSystemAuthCredentialsOptions, ref *(IntPtr*)null);
		m_ExternalType = other.ExternalType__BackingField;
	}

	[Token(Token = "0x600202C")]
	[Address(RVA = "0x1BC265C", Offset = "0x1BBE65C", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AndroidCredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AndroidCredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AndroidCredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}
}
