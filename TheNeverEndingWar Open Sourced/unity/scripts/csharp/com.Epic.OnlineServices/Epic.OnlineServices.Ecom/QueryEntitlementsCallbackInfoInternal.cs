using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000601")]
internal struct QueryEntitlementsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryEntitlementsCallbackInfo>
{
	[Token(Token = "0x4001082")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001083")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001084")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x17000613")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001978")]
		[Address(RVA = "0x1BA7984", Offset = "0x1BA3984", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001979")]
	[Address(RVA = "0x1BA798C", Offset = "0x1BA398C", Length = "0xD4")]
	public void Get(out QueryEntitlementsCallbackInfo other)
	{
		other = default;
	}
}
