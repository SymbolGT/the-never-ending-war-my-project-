using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000D2")]
internal struct QueryFileListCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryFileListCallbackInfo>
{
	[Token(Token = "0x4000376")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000377")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000378")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000379")]
	[FieldOffset(Offset = "0x18")]
	private uint m_FileCount;

	[Token(Token = "0x170000B9")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60005D9")]
		[Address(RVA = "0x1B51A84", Offset = "0x1B4DA84", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60005DA")]
	[Address(RVA = "0x1B51A8C", Offset = "0x1B4DA8C", Length = "0xD8")]
	public void Get(out QueryFileListCallbackInfo other)
	{
		other = default;
	}
}
