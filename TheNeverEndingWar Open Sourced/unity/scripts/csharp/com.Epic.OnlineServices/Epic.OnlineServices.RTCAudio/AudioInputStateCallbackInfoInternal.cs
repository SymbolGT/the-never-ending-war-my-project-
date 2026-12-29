using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200021E")]
internal struct AudioInputStateCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioInputStateCallbackInfo>
{
	[Token(Token = "0x40006B5")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40006B6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40006B7")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40006B8")]
	[FieldOffset(Offset = "0x18")]
	private RTCAudioInputStatus m_Status;

	[Token(Token = "0x17000209")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000AA5")]
		[Address(RVA = "0x1B65E6C", Offset = "0x1B61E6C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000AA6")]
	[Address(RVA = "0x1B65E74", Offset = "0x1B61E74", Length = "0xF4")]
	public void Get(out AudioInputStateCallbackInfo other)
	{
		other = default;
	}
}
