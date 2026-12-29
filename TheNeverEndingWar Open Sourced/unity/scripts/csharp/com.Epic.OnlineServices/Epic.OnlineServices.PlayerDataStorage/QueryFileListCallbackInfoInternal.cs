using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200038C")]
internal struct QueryFileListCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryFileListCallbackInfo>
{
	[Token(Token = "0x4000A0E")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000A0F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000A10")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A11")]
	[FieldOffset(Offset = "0x18")]
	private uint m_FileCount;

	[Token(Token = "0x1700037B")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001029")]
		[Address(RVA = "0x1B7FAF4", Offset = "0x1B7BAF4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600102A")]
	[Address(RVA = "0x1B7FAFC", Offset = "0x1B7BAFC", Length = "0xDC")]
	public void Get(out QueryFileListCallbackInfo other)
	{
		other = default;
	}
}
