using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200024B")]
internal struct OnQueryInputDevicesInformationCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryInputDevicesInformationCallbackInfo>
{
	[Token(Token = "0x40006E8")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40006E9")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000222")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000B25")]
		[Address(RVA = "0x1B68374", Offset = "0x1B64374", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000B26")]
	[Address(RVA = "0x1B6837C", Offset = "0x1B6437C", Length = "0x90")]
	public void Get(out OnQueryInputDevicesInformationCallbackInfo other)
	{
		other = default;
	}
}
