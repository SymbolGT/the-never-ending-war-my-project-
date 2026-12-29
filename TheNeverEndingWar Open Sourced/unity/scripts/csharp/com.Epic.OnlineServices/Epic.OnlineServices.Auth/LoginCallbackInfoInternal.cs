using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007D6")]
internal struct LoginCallbackInfoInternal : ICallbackInfoInternal, IGettable<LoginCallbackInfo>
{
	[Token(Token = "0x40015E3")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40015E4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40015E5")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40015E6")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_PinGrantInfo;

	[Token(Token = "0x40015E7")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ContinuanceToken;

	[Token(Token = "0x40015E8")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_AccountFeatureRestrictedInfo_DEPRECATED;

	[Token(Token = "0x40015E9")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_SelectedAccountId_DEPRECATED;

	[Token(Token = "0x17000817")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60020A8")]
		[Address(RVA = "0x1BC4B6C", Offset = "0x1BC0B6C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60020A9")]
	[Address(RVA = "0x1BC4B74", Offset = "0x1BC0B74", Length = "0x1C4")]
	public void Get(out LoginCallbackInfo other)
	{
		other = default;
	}
}
