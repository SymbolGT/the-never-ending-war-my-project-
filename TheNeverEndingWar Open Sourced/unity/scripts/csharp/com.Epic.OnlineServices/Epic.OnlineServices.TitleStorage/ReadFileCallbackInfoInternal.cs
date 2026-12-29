using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000D8")]
internal struct ReadFileCallbackInfoInternal : ICallbackInfoInternal, IGettable<ReadFileCallbackInfo>
{
	[Token(Token = "0x4000389")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400038A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400038B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400038C")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Filename;

	[Token(Token = "0x170000C2")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60005F1")]
		[Address(RVA = "0x1B51DD4", Offset = "0x1B4DDD4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60005F2")]
	[Address(RVA = "0x1B51DDC", Offset = "0x1B4DDDC", Length = "0xEC")]
	public void Get(out ReadFileCallbackInfo other)
	{
		other = default;
	}
}
