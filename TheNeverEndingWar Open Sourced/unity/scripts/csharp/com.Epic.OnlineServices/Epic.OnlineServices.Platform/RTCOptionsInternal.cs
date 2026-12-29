using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007B0")]
internal struct RTCOptionsInternal : ISettable<RTCOptions>, IDisposable
{
	[Token(Token = "0x400156F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001570")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PlatformSpecificOptions;

	[Token(Token = "0x4001571")]
	[FieldOffset(Offset = "0x10")]
	private RTCBackgroundMode m_BackgroundMode;

	[Token(Token = "0x4001572")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Reserved;

	[Token(Token = "0x6002017")]
	[Address(RVA = "0x1BC21C0", Offset = "0x1BBE1C0", Length = "0x40")]
	public void Set(ref RTCOptions other)
	{
	}

	[Token(Token = "0x6002018")]
	[Address(RVA = "0x1BC2200", Offset = "0x1BBE200", Length = "0x64")]
	public void Dispose()
	{
	}
}
