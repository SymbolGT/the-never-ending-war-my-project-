using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000082")]
internal struct OnScreenKeyboardRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnScreenKeyboardRequestedCallbackInfo>
{
	[Token(Token = "0x40002B3")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40002B4")]
	[FieldOffset(Offset = "0x8")]
	private OnScreenKeyboardType m_Type;

	[Token(Token = "0x17000063")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000491")]
		[Address(RVA = "0x1B4C0B8", Offset = "0x1B480B8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000492")]
	[Address(RVA = "0x1B4C0C0", Offset = "0x1B480C0", Length = "0x8C")]
	public void Get(out OnScreenKeyboardRequestedCallbackInfo other)
	{
		other = default;
	}
}
