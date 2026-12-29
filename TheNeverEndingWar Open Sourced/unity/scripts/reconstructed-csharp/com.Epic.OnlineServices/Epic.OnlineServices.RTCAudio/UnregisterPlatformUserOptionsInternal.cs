using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000291")]
internal struct UnregisterPlatformUserOptionsInternal : ISettable<UnregisterPlatformUserOptions>, IDisposable
{
	[Token(Token = "0x4000785")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000786")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PlatformUserId;

	[Token(Token = "0x6000C32")]
	[Address(RVA = "0x1B6E818", Offset = "0x1B6A818", Length = "0x7C")]
	public void Set(ref UnregisterPlatformUserOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.PlatformUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UnregisterPlatformUserOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6000C33")]
	[Address(RVA = "0x1B6E894", Offset = "0x1B6A894", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UnregisterPlatformUserOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
