using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200028F")]
internal struct UnregisterPlatformAudioUserOptionsInternal : ISettable<UnregisterPlatformAudioUserOptions>, IDisposable
{
	[Token(Token = "0x4000782")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000783")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x6000C2E")]
	[Address(RVA = "0x1B6E734", Offset = "0x1B6A734", Length = "0x7C")]
	public void Set(ref UnregisterPlatformAudioUserOptions other)
	{
	}

	[Token(Token = "0x6000C2F")]
	[Address(RVA = "0x1B6E7B0", Offset = "0x1B6A7B0", Length = "0x58")]
	public void Dispose()
	{
	}
}
