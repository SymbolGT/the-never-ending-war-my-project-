using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002CF")]
internal struct DisconnectedCallbackInfoInternal : ICallbackInfoInternal, IGettable<DisconnectedCallbackInfo>
{
	[Token(Token = "0x4000852")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000853")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000854")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000855")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_RoomName;

	[Token(Token = "0x170002C3")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000D52")]
		[Address(RVA = "0x1B71BE4", Offset = "0x1B6DBE4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000D53")]
	[Address(RVA = "0x1B71BEC", Offset = "0x1B6DBEC", Length = "0xF4")]
	public void Get(out DisconnectedCallbackInfo other)
	{
		other = default;
	}
}
