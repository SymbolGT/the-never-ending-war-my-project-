using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200040F")]
internal struct JoinLobbyAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinLobbyAcceptedCallbackInfo>
{
	[Token(Token = "0x4000B9A")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000B9B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000B9C")]
	[FieldOffset(Offset = "0x10")]
	private ulong m_UiEventId;

	[Token(Token = "0x17000417")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001209")]
		[Address(RVA = "0x1B85A08", Offset = "0x1B81A08", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600120A")]
	[Address(RVA = "0x1B85A10", Offset = "0x1B81A10", Length = "0xD4")]
	public void Get(out JoinLobbyAcceptedCallbackInfo other)
	{
		other = default;
	}
}
