using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000F3")]
internal struct OnQueryStatsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryStatsCompleteCallbackInfo>
{
	[Token(Token = "0x40003E1")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40003E2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40003E3")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40003E4")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x170000E4")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000666")]
		[Address(RVA = "0x1B53CC0", Offset = "0x1B4FCC0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000667")]
	[Address(RVA = "0x1B53CC8", Offset = "0x1B4FCC8", Length = "0xF0")]
	public void Get(out OnQueryStatsCompleteCallbackInfo other)
	{
		other = default;
	}
}
