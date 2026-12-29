using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000125")]
internal struct EndSessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<EndSessionCallbackInfo>
{
	[Token(Token = "0x4000455")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000456")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x1700010E")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60006FB")]
		[Address(RVA = "0x1B55A60", Offset = "0x1B51A60", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60006FC")]
	[Address(RVA = "0x1B55A68", Offset = "0x1B51A68", Length = "0x8C")]
	public void Get(out EndSessionCallbackInfo other)
	{
		other = default;
	}
}
