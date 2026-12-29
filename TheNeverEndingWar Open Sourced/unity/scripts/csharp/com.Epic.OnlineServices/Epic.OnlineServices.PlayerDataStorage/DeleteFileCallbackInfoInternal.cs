using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200035C")]
internal struct DeleteFileCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeleteFileCallbackInfo>
{
	[Token(Token = "0x40009B6")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40009B7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40009B8")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x17000353")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000F68")]
		[Address(RVA = "0x1B7AF48", Offset = "0x1B76F48", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000F69")]
	[Address(RVA = "0x1B7AF50", Offset = "0x1B76F50", Length = "0xD4")]
	public void Get(out DeleteFileCallbackInfo other)
	{
		other = default;
	}
}
