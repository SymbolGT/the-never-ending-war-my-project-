using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006E7")]
internal struct UnlinkAccountCallbackInfoInternal : ICallbackInfoInternal, IGettable<UnlinkAccountCallbackInfo>
{
	[Token(Token = "0x4001270")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001271")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001272")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x170006FC")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001CE2")]
		[Address(RVA = "0x1BB6918", Offset = "0x1BB2918", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001CE3")]
	[Address(RVA = "0x1BB6920", Offset = "0x1BB2920", Length = "0xD4")]
	public void Get(out UnlinkAccountCallbackInfo other)
	{
		other = default;
	}
}
