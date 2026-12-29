using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000131")]
internal struct JoinSessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinSessionCallbackInfo>
{
	[Token(Token = "0x400046F")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000470")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x1700011B")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000721")]
		[Address(RVA = "0x1B56004", Offset = "0x1B52004", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000722")]
	[Address(RVA = "0x1B5600C", Offset = "0x1B5200C", Length = "0x8C")]
	public void Get(out JoinSessionCallbackInfo other)
	{
		other = default;
	}
}
