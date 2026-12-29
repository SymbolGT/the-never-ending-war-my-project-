using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200088F")]
internal struct OnQueryNATTypeCompleteInfoInternal : ICallbackInfoInternal, IGettable<OnQueryNATTypeCompleteInfo>
{
	[Token(Token = "0x40017EE")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40017EF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40017F0")]
	[FieldOffset(Offset = "0x10")]
	private NATType m_NATType;

	[Token(Token = "0x170008EC")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600238B")]
		[Address(RVA = "0x1BD1A5C", Offset = "0x1BCDA5C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600238C")]
	[Address(RVA = "0x1BD1A64", Offset = "0x1BCDA64", Length = "0x9C")]
	public void Get(out OnQueryNATTypeCompleteInfo other)
	{
		other = default;
	}
}
