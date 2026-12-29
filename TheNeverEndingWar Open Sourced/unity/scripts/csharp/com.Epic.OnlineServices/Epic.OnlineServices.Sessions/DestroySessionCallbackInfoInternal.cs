using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200011F")]
internal struct DestroySessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<DestroySessionCallbackInfo>
{
	[Token(Token = "0x400044B")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400044C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000109")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60006EB")]
		[Address(RVA = "0x1B557CC", Offset = "0x1B517CC", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60006EC")]
	[Address(RVA = "0x1B557D4", Offset = "0x1B517D4", Length = "0x8C")]
	public void Get(out DestroySessionCallbackInfo other)
	{
		other = default;
	}
}
