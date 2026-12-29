using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000760")]
internal struct BeginSessionOptionsInternal : ISettable<BeginSessionOptions>, IDisposable
{
	[Token(Token = "0x4001462")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001463")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001464")]
	[FieldOffset(Offset = "0x10")]
	private AntiCheatClientMode m_Mode;

	[Token(Token = "0x6001EB4")]
	[Address(RVA = "0x1BBC57C", Offset = "0x1BB857C", Length = "0x88")]
	public void Set(ref BeginSessionOptions other)
	{
		Dispose();
		m_ApiVersion = 3;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<BeginSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_Mode = other.Mode__BackingField;
	}

	[Token(Token = "0x6001EB5")]
	[Address(RVA = "0x1BBD820", Offset = "0x1BB9820", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<BeginSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
