using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200044F")]
internal struct LobbyMemberStatusReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyMemberStatusReceivedCallbackInfo>
{
	[Token(Token = "0x4000CB4")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000CB5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000CB6")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000CB7")]
	[FieldOffset(Offset = "0x18")]
	private LobbyMemberStatus m_CurrentStatus;

	[Token(Token = "0x17000478")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001343")]
		[Address(RVA = "0x1B8CA04", Offset = "0x1B88A04", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001344")]
	[Address(RVA = "0x1B8CA0C", Offset = "0x1B88A0C", Length = "0xF4")]
	public void Get(out LobbyMemberStatusReceivedCallbackInfo other)
	{
		other = default;
	}
}
