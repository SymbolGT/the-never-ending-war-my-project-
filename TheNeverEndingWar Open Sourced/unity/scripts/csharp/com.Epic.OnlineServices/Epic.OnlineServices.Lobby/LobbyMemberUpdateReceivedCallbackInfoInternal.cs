using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000451")]
internal struct LobbyMemberUpdateReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyMemberUpdateReceivedCallbackInfo>
{
	[Token(Token = "0x4000CBB")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000CBC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000CBD")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x1700047C")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600134D")]
		[Address(RVA = "0x1B8CB40", Offset = "0x1B88B40", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600134E")]
	[Address(RVA = "0x1B8CB48", Offset = "0x1B88B48", Length = "0xEC")]
	public void Get(out LobbyMemberUpdateReceivedCallbackInfo other)
	{
		other = default;
	}
}
