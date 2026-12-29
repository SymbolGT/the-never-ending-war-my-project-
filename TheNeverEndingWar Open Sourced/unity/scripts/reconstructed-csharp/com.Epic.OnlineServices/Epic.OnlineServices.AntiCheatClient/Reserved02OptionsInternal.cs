using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200078F")]
internal struct Reserved02OptionsInternal : ISettable<Reserved02Options>, IDisposable
{
	[Token(Token = "0x40014B7")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40014B8")]
	[FieldOffset(Offset = "0x8")]
	private long m_Reserved1;

	[Token(Token = "0x40014B9")]
	[FieldOffset(Offset = "0x10")]
	private uint m_Reserved2;

	[Token(Token = "0x40014BA")]
	[FieldOffset(Offset = "0x14")]
	private uint m_Reserved3;

	[Token(Token = "0x40014BB")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Reserved4;

	[Token(Token = "0x6001F4D")]
	[Address(RVA = "0x1BBD3D0", Offset = "0x1BB93D0", Length = "0x48")]
	public void Set(ref Reserved02Options other)
	{
		Dispose();
		m_ApiVersion = 1;
		m_Reserved1 = other.Reserved1__BackingField;
		m_Reserved2 = other.Reserved2__BackingField;
		m_Reserved3 = other.Reserved3__BackingField;
		m_Reserved4 = other.Reserved4__BackingField;
	}

	[Token(Token = "0x6001F4E")]
	[Address(RVA = "0x1BBF4BC", Offset = "0x1BBB4BC", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<Reserved02OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
