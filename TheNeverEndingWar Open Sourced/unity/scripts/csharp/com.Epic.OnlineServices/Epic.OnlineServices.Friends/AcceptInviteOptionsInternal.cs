using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200056B")]
internal struct AcceptInviteOptionsInternal : ISettable<AcceptInviteOptions>, IDisposable
{
	[Token(Token = "0x4000EC4")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000EC5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000EC6")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x600171F")]
	[Address(RVA = "0x1B9D094", Offset = "0x1B99094", Length = "0x8C")]
	public void Set(ref AcceptInviteOptions other)
	{
	}

	[Token(Token = "0x6001720")]
	[Address(RVA = "0x1B9D120", Offset = "0x1B99120", Length = "0x64")]
	public void Dispose()
	{
	}
}
