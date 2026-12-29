using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200025F")]
internal struct OnSetOutputDeviceSettingsCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnSetOutputDeviceSettingsCallbackInfo>
{
	[Token(Token = "0x4000701")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000702")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000703")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RealDeviceId;

	[Token(Token = "0x17000235")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000B73")]
		[Address(RVA = "0x1B6999C", Offset = "0x1B6599C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000B74")]
	[Address(RVA = "0x1B699A4", Offset = "0x1B659A4", Length = "0xC0")]
	public void Get(out OnSetOutputDeviceSettingsCallbackInfo other)
	{
		other = default;
	}
}
