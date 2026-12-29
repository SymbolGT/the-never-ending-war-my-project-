using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x20006F8")]
internal struct BeginSessionOptionsInternal : ISettable<BeginSessionOptions>, IDisposable
{
	[Token(Token = "0x40012AC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40012AD")]
	[FieldOffset(Offset = "0x4")]
	private uint m_RegisterTimeoutSeconds;

	[Token(Token = "0x40012AE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ServerName;

	[Token(Token = "0x40012AF")]
	[FieldOffset(Offset = "0x10")]
	private int m_EnableGameplayData;

	[Token(Token = "0x40012B0")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6001D3A")]
	[Address(RVA = "0x1BB77A8", Offset = "0x1BB37A8", Length = "0xA4")]
	public void Set(ref BeginSessionOptions other)
	{
		Dispose();
		m_ApiVersion = 3;
		m_RegisterTimeoutSeconds = other.RegisterTimeoutSeconds__BackingField;
		Helper.Set(other.ServerName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<BeginSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.EnableGameplayData__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<BeginSessionOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<BeginSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}

	[Token(Token = "0x6001D3B")]
	[Address(RVA = "0x1BB91D4", Offset = "0x1BB51D4", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<BeginSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<BeginSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
