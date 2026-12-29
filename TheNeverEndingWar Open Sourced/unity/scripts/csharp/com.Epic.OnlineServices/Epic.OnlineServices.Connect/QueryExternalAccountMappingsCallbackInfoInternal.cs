using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006DB")]
internal struct QueryExternalAccountMappingsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryExternalAccountMappingsCallbackInfo>
{
	[Token(Token = "0x4001247")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001248")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001249")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x170006E7")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001CAC")]
		[Address(RVA = "0x1BB61CC", Offset = "0x1BB21CC", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001CAD")]
	[Address(RVA = "0x1BB61D4", Offset = "0x1BB21D4", Length = "0xD4")]
	public void Get(out QueryExternalAccountMappingsCallbackInfo other)
	{
		other = default;
	}
}
