using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003C0")]
internal struct UpdateModCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateModCallbackInfo>
{
	[Token(Token = "0x4000AAF")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000AB0")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000AB1")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000AB2")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Mod;

	[Token(Token = "0x170003C6")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600110A")]
		[Address(RVA = "0x1B82BEC", Offset = "0x1B7EBEC", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600110B")]
	[Address(RVA = "0x1B82BF4", Offset = "0x1B7EBF4", Length = "0x128")]
	public void Get(out UpdateModCallbackInfo other)
	{
		other = default;
	}
}
