using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004CC")]
internal struct PromoteMemberCallbackInfoInternal : ICallbackInfoInternal, IGettable<PromoteMemberCallbackInfo>
{
	[Token(Token = "0x4000D31")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000D32")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000D33")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x170004B9")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60014D2")]
		[Address(RVA = "0x1B948BC", Offset = "0x1B908BC", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60014D3")]
	[Address(RVA = "0x1B948C4", Offset = "0x1B908C4", Length = "0xC0")]
	public void Get(out PromoteMemberCallbackInfo other)
	{
		other = default;
	}
}
