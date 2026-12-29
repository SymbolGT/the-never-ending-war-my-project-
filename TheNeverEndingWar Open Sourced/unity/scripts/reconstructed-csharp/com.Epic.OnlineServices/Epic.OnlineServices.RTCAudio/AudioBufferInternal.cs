using System;
using System.Runtime.CompilerServices;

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
		other.Frames__BackingField = null;
		other.SampleRate__BackingField = 0u;
		// not recovered: Unmanaged memory load: [3CDCE58]
		object obj = 0;
		// not recovered: Method not found @1EA71A0
		short[] array = default;
		other.Frames__BackingField = array;
		// not recovered: Method not found @1833880
		other.SampleRate__BackingField = m_SampleRate;
		other.Channels__BackingField = m_Channels;
	}

	[Token(Token = "0x6000A8C")]
	[Address(RVA = "0x1B65B68", Offset = "0x1B61B68", Length = "0xAC")]
	public unsafe void Set(ref AudioBuffer other)
	{
		// not recovered: Unmanaged memory load: [3CDCE60]
		object obj = 0;
		Dispose();
		m_ApiVersion = 1;
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
		// not recovered: Method not found @1EB4F38
		m_SampleRate = other.SampleRate__BackingField;
		m_Channels = other.Channels__BackingField;
	}

	[Token(Token = "0x6000A8D")]
	[Address(RVA = "0x1B65C14", Offset = "0x1B61C14", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AudioBufferInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
