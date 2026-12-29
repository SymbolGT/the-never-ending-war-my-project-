using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200057B")]
internal struct GetStatusOptionsInternal : ISettable<GetStatusOptions>, IDisposable
{
	[Token(Token = "0x4000EEB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000EEC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000EED")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x600174C")]
	[Address(RVA = "0x1B9DDCC", Offset = "0x1B99DCC", Length = "0x8C")]
	public void Set(ref GetStatusOptions other)
	{
	}

	[Token(Token = "0x600174D")]
	[Address(RVA = "0x1B9E954", Offset = "0x1B9A954", Length = "0x64")]
	public void Dispose()
	{
	}
}
