using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004D6")]
internal struct RejectInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<RejectInviteCallbackInfo>
{
	[Token(Token = "0x4000D51")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000D52")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000D53")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_InviteId;

	[Token(Token = "0x170004CB")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001500")]
		[Address(RVA = "0x1B94D90", Offset = "0x1B90D90", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001501")]
	[Address(RVA = "0x1B94D98", Offset = "0x1B90D98", Length = "0xC0")]
	public void Get(out RejectInviteCallbackInfo other)
	{
		other = default;
	}
}
