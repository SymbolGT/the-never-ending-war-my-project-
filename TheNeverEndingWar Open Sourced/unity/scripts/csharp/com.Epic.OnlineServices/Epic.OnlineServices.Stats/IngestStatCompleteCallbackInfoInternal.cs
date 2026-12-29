using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000E9")]
internal struct IngestStatCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<IngestStatCompleteCallbackInfo>
{
	[Token(Token = "0x40003CF")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40003D0")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40003D1")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40003D2")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x170000DA")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600063E")]
		[Address(RVA = "0x1B53114", Offset = "0x1B4F114", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600063F")]
	[Address(RVA = "0x1B5311C", Offset = "0x1B4F11C", Length = "0xF0")]
	public void Get(out IngestStatCompleteCallbackInfo other)
	{
		other = default;
	}
}
