using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001CE")]
internal struct CreatePlayerSanctionAppealCallbackInfoInternal : ICallbackInfoInternal, IGettable<CreatePlayerSanctionAppealCallbackInfo>
{
	[Token(Token = "0x40005CC")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40005CD")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40005CE")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ReferenceId;

	[Token(Token = "0x170001A2")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600095E")]
		[Address(RVA = "0x1B612FC", Offset = "0x1B5D2FC", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600095F")]
	[Address(RVA = "0x1B61304", Offset = "0x1B5D304", Length = "0xC0")]
	public void Get(out CreatePlayerSanctionAppealCallbackInfo other)
	{
		other = default;
	}
}
