using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000133")]
internal struct JoinSessionOptionsInternal : ISettable<JoinSessionOptions>, IDisposable
{
	[Token(Token = "0x4000475")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000476")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x4000477")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SessionHandle;

	[Token(Token = "0x4000478")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000479")]
	[FieldOffset(Offset = "0x20")]
	private int m_PresenceEnabled;

	[Token(Token = "0x600072B")]
	[Address(RVA = "0x1B560D8", Offset = "0x1B520D8", Length = "0x9C")]
	public void Set(ref JoinSessionOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		Helper.Set(other.SessionName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.SessionHandle__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Set(other.PresenceEnabled__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinSessionOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}

	[Token(Token = "0x600072C")]
	[Address(RVA = "0x1B56174", Offset = "0x1B52174", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
