using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004D0")]
internal struct QueryInvitesCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryInvitesCallbackInfo>
{
	[Token(Token = "0x4000D3E")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000D3F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000D40")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x170004C0")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60014E4")]
		[Address(RVA = "0x1B94A7C", Offset = "0x1B90A7C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60014E5")]
	[Address(RVA = "0x1B94A84", Offset = "0x1B90A84", Length = "0xD4")]
	public void Get(out QueryInvitesCallbackInfo other)
	{
		other = default;
	}
}
