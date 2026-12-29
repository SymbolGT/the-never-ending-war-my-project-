using System;
using Cpp2ILInjected;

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
	}

	[Token(Token = "0x600072C")]
	[Address(RVA = "0x1B56174", Offset = "0x1B52174", Length = "0x64")]
	public void Dispose()
	{
	}
}
