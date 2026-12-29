using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000547")]
internal struct UpdateParentEmailCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateParentEmailCallbackInfo>
{
	[Token(Token = "0x4000E68")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000E69")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000E6A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x17000544")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60016A2")]
		[Address(RVA = "0x1B9B4D0", Offset = "0x1B974D0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60016A3")]
	[Address(RVA = "0x1B9B4D8", Offset = "0x1B974D8", Length = "0xD4")]
	public void Get(out UpdateParentEmailCallbackInfo other)
	{
		other = default;
	}
}
