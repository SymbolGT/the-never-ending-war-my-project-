using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000051")]
internal struct QueryUserInfoOptionsInternal : ISettable<QueryUserInfoOptions>, IDisposable
{
	[Token(Token = "0x40001D9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40001DA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40001DB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6000407")]
	[Address(RVA = "0x1B49A30", Offset = "0x1B45A30", Length = "0x84")]
	public void Set(ref QueryUserInfoOptions other)
	{
	}

	[Token(Token = "0x6000408")]
	[Address(RVA = "0x1B49AB4", Offset = "0x1B45AB4", Length = "0x5C")]
	public void Dispose()
	{
	}
}
