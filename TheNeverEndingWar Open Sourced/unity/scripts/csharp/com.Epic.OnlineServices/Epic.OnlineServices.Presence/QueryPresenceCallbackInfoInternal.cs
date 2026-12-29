using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000348")]
internal struct QueryPresenceCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryPresenceCallbackInfo>
{
	[Token(Token = "0x4000983")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000984")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000985")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000986")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x1700033C")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000F22")]
		[Address(RVA = "0x1B7A3A8", Offset = "0x1B763A8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000F23")]
	[Address(RVA = "0x1B7A3B0", Offset = "0x1B763B0", Length = "0xF4")]
	public void Get(out QueryPresenceCallbackInfo other)
	{
		other = default;
	}
}
