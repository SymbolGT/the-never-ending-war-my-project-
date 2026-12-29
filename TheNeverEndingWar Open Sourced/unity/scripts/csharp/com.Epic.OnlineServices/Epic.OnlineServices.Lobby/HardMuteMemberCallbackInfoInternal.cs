using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000409")]
internal struct HardMuteMemberCallbackInfoInternal : ICallbackInfoInternal, IGettable<HardMuteMemberCallbackInfo>
{
	[Token(Token = "0x4000B85")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000B86")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000B87")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000B88")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x1700040D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60011EF")]
		[Address(RVA = "0x1B85660", Offset = "0x1B81660", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60011F0")]
	[Address(RVA = "0x1B85668", Offset = "0x1B81668", Length = "0xF4")]
	public void Get(out HardMuteMemberCallbackInfo other)
	{
		other = default;
	}
}
