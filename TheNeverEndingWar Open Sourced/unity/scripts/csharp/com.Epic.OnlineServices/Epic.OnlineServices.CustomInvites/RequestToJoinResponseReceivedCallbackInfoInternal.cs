using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200066F")]
internal struct RequestToJoinResponseReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RequestToJoinResponseReceivedCallbackInfo>
{
	[Token(Token = "0x4001168")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001169")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_FromUserId;

	[Token(Token = "0x400116A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ToUserId;

	[Token(Token = "0x400116B")]
	[FieldOffset(Offset = "0x18")]
	private RequestToJoinResponse m_Response;

	[Token(Token = "0x17000681")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001B18")]
		[Address(RVA = "0x1BAE7B4", Offset = "0x1BAA7B4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001B19")]
	[Address(RVA = "0x1BAE7BC", Offset = "0x1BAA7BC", Length = "0xF4")]
	public void Get(out RequestToJoinResponseReceivedCallbackInfo other)
	{
		other = default;
	}
}
