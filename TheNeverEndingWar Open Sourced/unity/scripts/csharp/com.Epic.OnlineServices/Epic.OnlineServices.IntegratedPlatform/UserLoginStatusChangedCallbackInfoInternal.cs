using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000565")]
internal struct UserLoginStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<UserLoginStatusChangedCallbackInfo>
{
	[Token(Token = "0x4000EA9")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000EAA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PlatformType;

	[Token(Token = "0x4000EAB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalPlatformUserId;

	[Token(Token = "0x4000EAC")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_AccountId;

	[Token(Token = "0x4000EAD")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ProductUserId;

	[Token(Token = "0x4000EAE")]
	[FieldOffset(Offset = "0x28")]
	private LoginStatus m_PreviousLoginStatus;

	[Token(Token = "0x4000EAF")]
	[FieldOffset(Offset = "0x2C")]
	private LoginStatus m_CurrentLoginStatus;

	[Token(Token = "0x1700055A")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60016FF")]
		[Address(RVA = "0x1B9CC00", Offset = "0x1B98C00", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001700")]
	[Address(RVA = "0x1B9CC08", Offset = "0x1B98C08", Length = "0x158")]
	public void Get(out UserLoginStatusChangedCallbackInfo other)
	{
		other = default;
	}
}
