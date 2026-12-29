using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000B4")]
internal struct DeleteCacheCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeleteCacheCallbackInfo>
{
	[Token(Token = "0x400034A")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400034B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400034C")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x1700009E")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000568")]
		[Address(RVA = "0x1B4F8BC", Offset = "0x1B4B8BC", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000569")]
	[Address(RVA = "0x1B4F8C4", Offset = "0x1B4B8C4", Length = "0xD0")]
	public void Get(out DeleteCacheCallbackInfo other)
	{
		other = default;
	}
}
