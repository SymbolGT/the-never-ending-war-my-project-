using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200066C")]
internal struct RequestToJoinReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RequestToJoinReceivedCallbackInfo>
{
	[Token(Token = "0x400115E")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400115F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_FromUserId;

	[Token(Token = "0x4001160")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ToUserId;

	[Token(Token = "0x1700067C")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001B0C")]
		[Address(RVA = "0x1BAE670", Offset = "0x1BAA670", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001B0D")]
	[Address(RVA = "0x1BAE678", Offset = "0x1BAA678", Length = "0xEC")]
	public void Get(out RequestToJoinReceivedCallbackInfo other)
	{
		other = default;
	}
}
