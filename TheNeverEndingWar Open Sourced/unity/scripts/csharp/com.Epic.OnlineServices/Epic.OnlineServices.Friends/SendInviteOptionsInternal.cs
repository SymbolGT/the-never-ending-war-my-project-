using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200059D")]
internal struct SendInviteOptionsInternal : ISettable<SendInviteOptions>, IDisposable
{
	[Token(Token = "0x4000F26")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000F27")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000F28")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x60017D4")]
	[Address(RVA = "0x1B9E634", Offset = "0x1B9A634", Length = "0x8C")]
	public void Set(ref SendInviteOptions other)
	{
	}

	[Token(Token = "0x60017D5")]
	[Address(RVA = "0x1BA0868", Offset = "0x1B9C868", Length = "0x64")]
	public void Dispose()
	{
	}
}
