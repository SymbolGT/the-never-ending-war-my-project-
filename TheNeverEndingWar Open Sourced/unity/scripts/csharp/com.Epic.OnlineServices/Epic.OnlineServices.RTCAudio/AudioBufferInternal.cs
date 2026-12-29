using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000218")]
internal struct AudioBufferInternal : IGettable<AudioBuffer>, ISettable<AudioBuffer>, IDisposable
{
	[Token(Token = "0x40006A3")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40006A4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Frames;

	[Token(Token = "0x40006A5")]
	[FieldOffset(Offset = "0x10")]
	private uint m_FramesCount;

	[Token(Token = "0x40006A6")]
	[FieldOffset(Offset = "0x14")]
	private uint m_SampleRate;

	[Token(Token = "0x40006A7")]
	[FieldOffset(Offset = "0x18")]
	private uint m_Channels;

	[Token(Token = "0x6000A8B")]
	[Address(RVA = "0x1B65AA8", Offset = "0x1B61AA8", Length = "0xC0")]
	public void Get(out AudioBuffer other)
	{
		other = default;
	}

	[Token(Token = "0x6000A8C")]
	[Address(RVA = "0x1B65B68", Offset = "0x1B61B68", Length = "0xAC")]
	public void Set(ref AudioBuffer other)
	{
	}

	[Token(Token = "0x6000A8D")]
	[Address(RVA = "0x1B65C14", Offset = "0x1B61C14", Length = "0x58")]
	public void Dispose()
	{
	}
}
