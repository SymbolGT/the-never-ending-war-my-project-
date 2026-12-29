using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000250")]
internal struct OnQueryOutputDevicesInformationCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryOutputDevicesInformationCallbackInfo>
{
	[Token(Token = "0x40006ED")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40006EE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000226")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000B37")]
		[Address(RVA = "0x1B688D4", Offset = "0x1B648D4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000B38")]
	[Address(RVA = "0x1B688DC", Offset = "0x1B648DC", Length = "0x90")]
	public void Get(out OnQueryOutputDevicesInformationCallbackInfo other)
	{
		other = default;
	}
}
