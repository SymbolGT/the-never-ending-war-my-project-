using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200041D")]
internal struct KickMemberCallbackInfoInternal : ICallbackInfoInternal, IGettable<KickMemberCallbackInfo>
{
	[Token(Token = "0x4000BD3")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000BD4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000BD5")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x17000436")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001255")]
		[Address(RVA = "0x1B863D8", Offset = "0x1B823D8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001256")]
	[Address(RVA = "0x1B863E0", Offset = "0x1B823E0", Length = "0xC0")]
	public void Get(out KickMemberCallbackInfo other)
	{
		other = default;
	}
}
