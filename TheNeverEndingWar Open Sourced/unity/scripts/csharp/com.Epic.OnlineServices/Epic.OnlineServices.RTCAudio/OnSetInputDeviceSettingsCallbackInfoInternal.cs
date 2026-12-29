using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200025A")]
internal struct OnSetInputDeviceSettingsCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnSetInputDeviceSettingsCallbackInfo>
{
	[Token(Token = "0x40006FA")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40006FB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40006FC")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RealDeviceId;

	[Token(Token = "0x17000230")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000B5F")]
		[Address(RVA = "0x1B693F4", Offset = "0x1B653F4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000B60")]
	[Address(RVA = "0x1B693FC", Offset = "0x1B653FC", Length = "0xC0")]
	public void Get(out OnSetInputDeviceSettingsCallbackInfo other)
	{
		other = default;
	}
}
