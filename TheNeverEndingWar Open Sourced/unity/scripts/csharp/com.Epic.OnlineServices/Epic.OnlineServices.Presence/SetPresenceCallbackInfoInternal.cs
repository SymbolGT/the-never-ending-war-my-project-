using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200034C")]
internal struct SetPresenceCallbackInfoInternal : ICallbackInfoInternal, IGettable<SetPresenceCallbackInfo>
{
	[Token(Token = "0x4000990")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000991")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000992")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000993")]
	[FieldOffset(Offset = "0x18")]
	private Result m_RichPresenceResultCode;

	[Token(Token = "0x17000343")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000F34")]
		[Address(RVA = "0x1B7A590", Offset = "0x1B76590", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000F35")]
	[Address(RVA = "0x1B7A598", Offset = "0x1B76598", Length = "0xDC")]
	public void Get(out SetPresenceCallbackInfo other)
	{
		other = default;
	}
}
