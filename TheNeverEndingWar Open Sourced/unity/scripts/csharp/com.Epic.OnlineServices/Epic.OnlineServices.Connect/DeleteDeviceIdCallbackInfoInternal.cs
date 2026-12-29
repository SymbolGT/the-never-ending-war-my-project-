using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000698")]
internal struct DeleteDeviceIdCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeleteDeviceIdCallbackInfo>
{
	[Token(Token = "0x40011EA")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40011EB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x170006B1")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001BBC")]
		[Address(RVA = "0x1BB169C", Offset = "0x1BAD69C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001BBD")]
	[Address(RVA = "0x1BB16A4", Offset = "0x1BAD6A4", Length = "0x90")]
	public void Get(out DeleteDeviceIdCallbackInfo other)
	{
		other = default;
	}
}
