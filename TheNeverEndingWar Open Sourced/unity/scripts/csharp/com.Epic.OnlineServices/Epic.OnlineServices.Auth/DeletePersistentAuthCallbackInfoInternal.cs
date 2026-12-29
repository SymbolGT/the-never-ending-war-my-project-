using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007CB")]
internal struct DeletePersistentAuthCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeletePersistentAuthCallbackInfo>
{
	[Token(Token = "0x40015BE")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40015BF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000803")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002075")]
		[Address(RVA = "0x1BC452C", Offset = "0x1BC052C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6002076")]
	[Address(RVA = "0x1BC4534", Offset = "0x1BC0534", Length = "0x90")]
	public void Get(out DeletePersistentAuthCallbackInfo other)
	{
		other = default;
	}
}
