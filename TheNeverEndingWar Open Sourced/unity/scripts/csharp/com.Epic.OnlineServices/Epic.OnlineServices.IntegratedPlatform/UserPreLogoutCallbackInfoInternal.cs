using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000567")]
internal struct UserPreLogoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<UserPreLogoutCallbackInfo>
{
	[Token(Token = "0x4000EB5")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000EB6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PlatformType;

	[Token(Token = "0x4000EB7")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalPlatformUserId;

	[Token(Token = "0x4000EB8")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_AccountId;

	[Token(Token = "0x4000EB9")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ProductUserId;

	[Token(Token = "0x17000560")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600170D")]
		[Address(RVA = "0x1B9CDC0", Offset = "0x1B98DC0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600170E")]
	[Address(RVA = "0x1B9CDC8", Offset = "0x1B98DC8", Length = "0x148")]
	public void Get(out UserPreLogoutCallbackInfo other)
	{
		other = default;
	}
}
