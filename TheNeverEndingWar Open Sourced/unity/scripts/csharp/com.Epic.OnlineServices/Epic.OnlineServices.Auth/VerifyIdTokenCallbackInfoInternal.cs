using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000805")]
internal struct VerifyIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyIdTokenCallbackInfo>
{
	[Token(Token = "0x4001650")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001651")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001652")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ApplicationId;

	[Token(Token = "0x4001653")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ClientId;

	[Token(Token = "0x4001654")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ProductId;

	[Token(Token = "0x4001655")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_SandboxId;

	[Token(Token = "0x4001656")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_DeploymentId;

	[Token(Token = "0x4001657")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x4001658")]
	[FieldOffset(Offset = "0x40")]
	private int m_IsExternalAccountInfoPresent;

	[Token(Token = "0x4001659")]
	[FieldOffset(Offset = "0x44")]
	private ExternalAccountType m_ExternalAccountIdType;

	[Token(Token = "0x400165A")]
	[FieldOffset(Offset = "0x48")]
	private IntPtr m_ExternalAccountId;

	[Token(Token = "0x400165B")]
	[FieldOffset(Offset = "0x50")]
	private IntPtr m_ExternalAccountDisplayName;

	[Token(Token = "0x400165C")]
	[FieldOffset(Offset = "0x58")]
	private IntPtr m_Platform;

	[Token(Token = "0x17000850")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002174")]
		[Address(RVA = "0x1BC805C", Offset = "0x1BC405C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6002175")]
	[Address(RVA = "0x1BC8064", Offset = "0x1BC4064", Length = "0x1FC")]
	public void Get(out VerifyIdTokenCallbackInfo other)
	{
		other = default;
	}
}
