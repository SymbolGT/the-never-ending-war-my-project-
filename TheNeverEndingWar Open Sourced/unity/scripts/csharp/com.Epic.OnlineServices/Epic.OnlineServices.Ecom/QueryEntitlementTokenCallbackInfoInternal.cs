using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005FD")]
internal struct QueryEntitlementTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryEntitlementTokenCallbackInfo>
{
	[Token(Token = "0x4001075")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001076")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001077")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001078")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_EntitlementToken;

	[Token(Token = "0x1700060D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001968")]
		[Address(RVA = "0x1BA77AC", Offset = "0x1BA37AC", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001969")]
	[Address(RVA = "0x1BA77B4", Offset = "0x1BA37B4", Length = "0xF4")]
	public void Get(out QueryEntitlementTokenCallbackInfo other)
	{
		other = default;
	}
}
