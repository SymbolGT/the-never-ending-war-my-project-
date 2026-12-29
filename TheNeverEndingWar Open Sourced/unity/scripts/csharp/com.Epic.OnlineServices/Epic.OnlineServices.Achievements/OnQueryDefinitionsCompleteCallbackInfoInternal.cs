using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000839")]
internal struct OnQueryDefinitionsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryDefinitionsCompleteCallbackInfo>
{
	[Token(Token = "0x40016F0")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40016F1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000889")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002239")]
		[Address(RVA = "0x1BCB864", Offset = "0x1BC7864", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600223A")]
	[Address(RVA = "0x1BCB86C", Offset = "0x1BC786C", Length = "0x90")]
	public void Get(out OnQueryDefinitionsCompleteCallbackInfo other)
	{
		other = default;
	}
}
