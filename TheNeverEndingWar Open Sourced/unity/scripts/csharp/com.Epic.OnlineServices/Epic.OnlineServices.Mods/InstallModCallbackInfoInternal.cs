using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003A6")]
internal struct InstallModCallbackInfoInternal : ICallbackInfoInternal, IGettable<InstallModCallbackInfo>
{
	[Token(Token = "0x4000A74")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000A75")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A76")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000A77")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Mod;

	[Token(Token = "0x170003AC")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60010A3")]
		[Address(RVA = "0x1B807E8", Offset = "0x1B7C7E8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60010A4")]
	[Address(RVA = "0x1B807F0", Offset = "0x1B7C7F0", Length = "0x128")]
	public void Get(out InstallModCallbackInfo other)
	{
		other = default;
	}
}
