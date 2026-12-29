using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000281")]
internal struct RegisterPlatformAudioUserOptionsInternal : ISettable<RegisterPlatformAudioUserOptions>, IDisposable
{
	[Token(Token = "0x4000759")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400075A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x6000BFE")]
	[Address(RVA = "0x1B6CC2C", Offset = "0x1B68C2C", Length = "0x7C")]
	public void Set(ref RegisterPlatformAudioUserOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.UserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<RegisterPlatformAudioUserOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6000BFF")]
	[Address(RVA = "0x1B6E01C", Offset = "0x1B6A01C", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RegisterPlatformAudioUserOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
