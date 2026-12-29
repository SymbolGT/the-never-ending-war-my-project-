using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000326")]
internal struct JoinGameAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinGameAcceptedCallbackInfo>
{
	[Token(Token = "0x400092F")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000930")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_JoinInfo;

	[Token(Token = "0x4000931")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000932")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000933")]
	[FieldOffset(Offset = "0x20")]
	private ulong m_UiEventId;

	[Token(Token = "0x17000324")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000EAA")]
		[Address(RVA = "0x1B777A4", Offset = "0x1B737A4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000EAB")]
	[Address(RVA = "0x1B777AC", Offset = "0x1B737AC", Length = "0x11C")]
	public void Get(out JoinGameAcceptedCallbackInfo other)
	{
		other = default;
	}
}
