using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006DF")]
internal struct QueryProductUserIdMappingsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryProductUserIdMappingsCallbackInfo>
{
	[Token(Token = "0x4001255")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001256")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001257")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x170006EE")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001CBE")]
		[Address(RVA = "0x1BB6430", Offset = "0x1BB2430", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001CBF")]
	[Address(RVA = "0x1BB6438", Offset = "0x1BB2438", Length = "0xD4")]
	public void Get(out QueryProductUserIdMappingsCallbackInfo other)
	{
		other = default;
	}
}
