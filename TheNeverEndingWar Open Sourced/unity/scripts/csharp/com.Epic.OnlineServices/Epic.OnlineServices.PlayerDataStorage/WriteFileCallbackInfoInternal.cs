using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000399")]
internal struct WriteFileCallbackInfoInternal : ICallbackInfoInternal, IGettable<WriteFileCallbackInfo>
{
	[Token(Token = "0x4000A42")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000A43")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000A44")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A45")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Filename;

	[Token(Token = "0x17000394")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001067")]
		[Address(RVA = "0x1B80108", Offset = "0x1B7C108", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001068")]
	[Address(RVA = "0x1B80110", Offset = "0x1B7C110", Length = "0xF4")]
	public void Get(out WriteFileCallbackInfo other)
	{
		other = default;
	}
}
