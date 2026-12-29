using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006AA")]
internal struct LoginCallbackInfoInternal : ICallbackInfoInternal, IGettable<LoginCallbackInfo>
{
	[Token(Token = "0x400121D")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400121E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400121F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001220")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ContinuanceToken;

	[Token(Token = "0x170006CA")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001C00")]
		[Address(RVA = "0x1BB2088", Offset = "0x1BAE088", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001C01")]
	[Address(RVA = "0x1BB2090", Offset = "0x1BAE090", Length = "0x108")]
	public void Get(out LoginCallbackInfo other)
	{
		other = default;
	}
}
