using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000621")]
internal struct AcceptRequestToJoinCallbackInfoInternal : ICallbackInfoInternal, IGettable<AcceptRequestToJoinCallbackInfo>
{
	[Token(Token = "0x40010ED")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40010EE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40010EF")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40010F0")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x17000645")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60019FF")]
		[Address(RVA = "0x1BA88C4", Offset = "0x1BA48C4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001A00")]
	[Address(RVA = "0x1BA88CC", Offset = "0x1BA48CC", Length = "0xF4")]
	public void Get(out AcceptRequestToJoinCallbackInfo other)
	{
		other = default;
	}
}
