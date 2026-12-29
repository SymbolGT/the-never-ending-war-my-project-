using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006E3")]
internal struct TransferDeviceIdAccountCallbackInfoInternal : ICallbackInfoInternal, IGettable<TransferDeviceIdAccountCallbackInfo>
{
	[Token(Token = "0x4001263")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001264")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001265")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x170006F5")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001CD0")]
		[Address(RVA = "0x1BB66A8", Offset = "0x1BB26A8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001CD1")]
	[Address(RVA = "0x1BB66B0", Offset = "0x1BB26B0", Length = "0xD4")]
	public void Get(out TransferDeviceIdAccountCallbackInfo other)
	{
		other = default;
	}
}
