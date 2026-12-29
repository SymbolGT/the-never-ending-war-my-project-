using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001D0")]
internal struct CreatePlayerSanctionAppealOptionsInternal : ISettable<CreatePlayerSanctionAppealOptions>, IDisposable
{
	[Token(Token = "0x40005D2")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40005D3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40005D4")]
	[FieldOffset(Offset = "0x10")]
	private SanctionAppealReason m_Reason;

	[Token(Token = "0x40005D5")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ReferenceId;

	[Token(Token = "0x6000966")]
	[Address(RVA = "0x1B613F4", Offset = "0x1B5D3F4", Length = "0x94")]
	public void Set(ref CreatePlayerSanctionAppealOptions other)
	{
	}

	[Token(Token = "0x6000967")]
	[Address(RVA = "0x1B61488", Offset = "0x1B5D488", Length = "0x64")]
	public void Dispose()
	{
	}
}
