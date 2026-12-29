using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001C3")]
internal struct UpdateSessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateSessionCallbackInfo>
{
	[Token(Token = "0x40005B9")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40005BA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40005BB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SessionName;

	[Token(Token = "0x40005BC")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SessionId;

	[Token(Token = "0x17000199")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600093C")]
		[Address(RVA = "0x1B60B64", Offset = "0x1B5CB64", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600093D")]
	[Address(RVA = "0x1B60B6C", Offset = "0x1B5CB6C", Length = "0xE0")]
	public void Get(out UpdateSessionCallbackInfo other)
	{
		other = default;
	}
}
