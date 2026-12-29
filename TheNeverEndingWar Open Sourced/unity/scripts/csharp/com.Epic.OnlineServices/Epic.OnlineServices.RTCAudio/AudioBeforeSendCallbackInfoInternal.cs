using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000216")]
internal struct AudioBeforeSendCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioBeforeSendCallbackInfo>
{
	[Token(Token = "0x400069C")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400069D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400069E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x400069F")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Buffer;

	[Token(Token = "0x170001FC")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000A83")]
		[Address(RVA = "0x1B65938", Offset = "0x1B61938", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000A84")]
	[Address(RVA = "0x1B65940", Offset = "0x1B61940", Length = "0x138")]
	public void Get(out AudioBeforeSendCallbackInfo other)
	{
		other = default;
	}
}
