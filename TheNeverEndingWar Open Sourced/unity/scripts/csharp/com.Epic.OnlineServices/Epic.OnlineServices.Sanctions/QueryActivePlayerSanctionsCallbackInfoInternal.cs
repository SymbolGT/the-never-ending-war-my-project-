using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001D9")]
internal struct QueryActivePlayerSanctionsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryActivePlayerSanctionsCallbackInfo>
{
	[Token(Token = "0x40005E7")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40005E8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40005E9")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x40005EA")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x170001B0")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000989")]
		[Address(RVA = "0x1B61BC4", Offset = "0x1B5DBC4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600098A")]
	[Address(RVA = "0x1B61BCC", Offset = "0x1B5DBCC", Length = "0xF4")]
	public void Get(out QueryActivePlayerSanctionsCallbackInfo other)
	{
		other = default;
	}
}
