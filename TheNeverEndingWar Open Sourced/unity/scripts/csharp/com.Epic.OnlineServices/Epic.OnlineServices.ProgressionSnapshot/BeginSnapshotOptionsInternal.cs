using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x2000301")]
internal struct BeginSnapshotOptionsInternal : ISettable<BeginSnapshotOptions>, IDisposable
{
	[Token(Token = "0x40008DB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40008DC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6000E29")]
	[Address(RVA = "0x1B75BEC", Offset = "0x1B71BEC", Length = "0x7C")]
	public void Set(ref BeginSnapshotOptions other)
	{
	}

	[Token(Token = "0x6000E2A")]
	[Address(RVA = "0x1B75C68", Offset = "0x1B71C68", Length = "0x58")]
	public void Dispose()
	{
	}
}
