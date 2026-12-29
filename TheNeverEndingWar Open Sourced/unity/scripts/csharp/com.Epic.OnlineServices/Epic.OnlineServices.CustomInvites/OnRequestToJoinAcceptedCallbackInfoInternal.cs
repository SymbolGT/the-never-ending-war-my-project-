using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000652")]
internal struct OnRequestToJoinAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnRequestToJoinAcceptedCallbackInfo>
{
	[Token(Token = "0x400113F")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001140")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4001141")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x17000667")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001AAA")]
		[Address(RVA = "0x1BACB34", Offset = "0x1BA8B34", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001AAB")]
	[Address(RVA = "0x1BACB3C", Offset = "0x1BA8B3C", Length = "0xEC")]
	public void Get(out OnRequestToJoinAcceptedCallbackInfo other)
	{
		other = default;
	}
}
