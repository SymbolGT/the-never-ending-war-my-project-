using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000543")]
internal struct RequestPermissionsCallbackInfoInternal : ICallbackInfoInternal, IGettable<RequestPermissionsCallbackInfo>
{
	[Token(Token = "0x4000E5C")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000E5D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000E5E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x1700053E")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001692")]
		[Address(RVA = "0x1B9B284", Offset = "0x1B97284", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001693")]
	[Address(RVA = "0x1B9B28C", Offset = "0x1B9728C", Length = "0xD4")]
	public void Get(out RequestPermissionsCallbackInfo other)
	{
		other = default;
	}
}
