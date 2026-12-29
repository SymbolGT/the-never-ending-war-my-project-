using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A6")]
internal struct LinkAccountCallbackInfoInternal : ICallbackInfoInternal, IGettable<LinkAccountCallbackInfo>
{
	[Token(Token = "0x4001211")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001212")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001213")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x170006C3")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001BEE")]
		[Address(RVA = "0x1BB1E34", Offset = "0x1BADE34", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001BEF")]
	[Address(RVA = "0x1BB1E3C", Offset = "0x1BADE3C", Length = "0xD4")]
	public void Get(out LinkAccountCallbackInfo other)
	{
		other = default;
	}
}
