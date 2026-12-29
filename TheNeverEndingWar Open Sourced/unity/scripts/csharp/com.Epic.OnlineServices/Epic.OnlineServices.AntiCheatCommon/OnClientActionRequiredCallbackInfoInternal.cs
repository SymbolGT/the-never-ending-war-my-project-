using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200073E")]
internal struct OnClientActionRequiredCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientActionRequiredCallbackInfo>
{
	[Token(Token = "0x40013EC")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40013ED")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientHandle;

	[Token(Token = "0x40013EE")]
	[FieldOffset(Offset = "0x10")]
	private AntiCheatCommonClientAction m_ClientAction;

	[Token(Token = "0x40013EF")]
	[FieldOffset(Offset = "0x14")]
	private AntiCheatCommonClientActionReason m_ActionReasonCode;

	[Token(Token = "0x40013F0")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ActionReasonDetailsString;

	[Token(Token = "0x1700076D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001E40")]
		[Address(RVA = "0x1BBB20C", Offset = "0x1BB720C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001E41")]
	[Address(RVA = "0x1BBB214", Offset = "0x1BB7214", Length = "0xD0")]
	public void Get(out OnClientActionRequiredCallbackInfo other)
	{
		other = default;
	}
}
