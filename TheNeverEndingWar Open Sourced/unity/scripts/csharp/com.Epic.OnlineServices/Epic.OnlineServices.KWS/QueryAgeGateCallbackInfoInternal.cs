using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200053B")]
internal struct QueryAgeGateCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryAgeGateCallbackInfo>
{
	[Token(Token = "0x4000E43")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000E44")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000E45")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_CountryCode;

	[Token(Token = "0x4000E46")]
	[FieldOffset(Offset = "0x18")]
	private uint m_AgeOfConsent;

	[Token(Token = "0x17000531")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001670")]
		[Address(RVA = "0x1B9AE68", Offset = "0x1B96E68", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001671")]
	[Address(RVA = "0x1B9AE70", Offset = "0x1B96E70", Length = "0xC8")]
	public void Get(out QueryAgeGateCallbackInfo other)
	{
		other = default;
	}
}
