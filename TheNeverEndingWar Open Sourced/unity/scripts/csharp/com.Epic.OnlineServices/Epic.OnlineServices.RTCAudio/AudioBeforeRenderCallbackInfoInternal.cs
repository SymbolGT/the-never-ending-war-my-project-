using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000214")]
internal struct AudioBeforeRenderCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioBeforeRenderCallbackInfo>
{
	[Token(Token = "0x4000693")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000694")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000695")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000696")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Buffer;

	[Token(Token = "0x4000697")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x170001F7")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000A77")]
		[Address(RVA = "0x1B65758", Offset = "0x1B61758", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000A78")]
	[Address(RVA = "0x1B65760", Offset = "0x1B61760", Length = "0x160")]
	public void Get(out AudioBeforeRenderCallbackInfo other)
	{
		other = default;
	}
}
