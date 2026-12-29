using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200065A")]
internal struct OnRequestToJoinRejectedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnRequestToJoinRejectedCallbackInfo>
{
	[Token(Token = "0x4001147")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001148")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4001149")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x1700066D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001AC8")]
		[Address(RVA = "0x1BAD410", Offset = "0x1BA9410", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001AC9")]
	[Address(RVA = "0x1BAD418", Offset = "0x1BA9418", Length = "0xEC")]
	public void Get(out OnRequestToJoinRejectedCallbackInfo other)
	{
		other = default;
	}
}
