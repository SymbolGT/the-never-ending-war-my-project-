using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000360")]
internal struct DuplicateFileCallbackInfoInternal : ICallbackInfoInternal, IGettable<DuplicateFileCallbackInfo>
{
	[Token(Token = "0x40009C1")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40009C2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40009C3")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x17000359")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000F78")]
		[Address(RVA = "0x1B7B18C", Offset = "0x1B7718C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000F79")]
	[Address(RVA = "0x1B7B194", Offset = "0x1B77194", Length = "0xD4")]
	public void Get(out DuplicateFileCallbackInfo other)
	{
		other = default;
	}
}
