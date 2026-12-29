using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007C1")]
internal struct CancelLoginCallbackInfoInternal : ICallbackInfoInternal, IGettable<CancelLoginCallbackInfo>
{
	[Token(Token = "0x40015AA")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40015AB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x170007FA")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002059")]
		[Address(RVA = "0x1BC4274", Offset = "0x1BC0274", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600205A")]
	[Address(RVA = "0x1BC427C", Offset = "0x1BC027C", Length = "0x90")]
	public void Get(out CancelLoginCallbackInfo other)
	{
		other = default;
	}
}
