using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007D4")]
internal struct LinkAccountOptionsInternal : ISettable<LinkAccountOptions>, IDisposable
{
	[Token(Token = "0x40015D8")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40015D9")]
	[FieldOffset(Offset = "0x4")]
	private LinkAccountFlags m_LinkAccountFlags;

	[Token(Token = "0x40015DA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ContinuanceToken;

	[Token(Token = "0x40015DB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6002096")]
	[Address(RVA = "0x1BC37AC", Offset = "0x1BBF7AC", Length = "0x94")]
	public void Set(ref LinkAccountOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		m_LinkAccountFlags = other.LinkAccountFlags__BackingField;
		Helper.Set((Handle)other.ContinuanceToken__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LinkAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LinkAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6002097")]
	[Address(RVA = "0x1BC4A30", Offset = "0x1BC0A30", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LinkAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LinkAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
