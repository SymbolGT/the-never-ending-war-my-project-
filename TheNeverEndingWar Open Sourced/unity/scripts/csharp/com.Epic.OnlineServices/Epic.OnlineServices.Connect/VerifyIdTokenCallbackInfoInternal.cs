using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006ED")]
internal struct VerifyIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyIdTokenCallbackInfo>
{
	[Token(Token = "0x4001287")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001288")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001289")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ProductUserId;

	[Token(Token = "0x400128A")]
	[FieldOffset(Offset = "0x18")]
	private int m_IsAccountInfoPresent;

	[Token(Token = "0x400128B")]
	[FieldOffset(Offset = "0x1C")]
	private ExternalAccountType m_AccountIdType;

	[Token(Token = "0x400128C")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_AccountId;

	[Token(Token = "0x400128D")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_Platform;

	[Token(Token = "0x400128E")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_DeviceType;

	[Token(Token = "0x400128F")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_ClientId;

	[Token(Token = "0x4001290")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_ProductId;

	[Token(Token = "0x4001291")]
	[FieldOffset(Offset = "0x48")]
	private IntPtr m_SandboxId;

	[Token(Token = "0x4001292")]
	[FieldOffset(Offset = "0x50")]
	private IntPtr m_DeploymentId;

	[Token(Token = "0x1700070C")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001D08")]
		[Address(RVA = "0x1BB6CD0", Offset = "0x1BB2CD0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001D09")]
	[Address(RVA = "0x1BB6CD8", Offset = "0x1BB2CD8", Length = "0x1F4")]
	public void Get(out VerifyIdTokenCallbackInfo other)
	{
		other = default;
	}
}
