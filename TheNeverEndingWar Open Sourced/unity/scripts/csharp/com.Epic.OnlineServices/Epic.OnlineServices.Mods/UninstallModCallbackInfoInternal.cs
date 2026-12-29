using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003BC")]
internal struct UninstallModCallbackInfoInternal : ICallbackInfoInternal, IGettable<UninstallModCallbackInfo>
{
	[Token(Token = "0x4000AA2")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000AA3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000AA4")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000AA5")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Mod;

	[Token(Token = "0x170003BF")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60010F8")]
		[Address(RVA = "0x1B82970", Offset = "0x1B7E970", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60010F9")]
	[Address(RVA = "0x1B82978", Offset = "0x1B7E978", Length = "0x128")]
	public void Get(out UninstallModCallbackInfo other)
	{
		other = default;
	}
}
