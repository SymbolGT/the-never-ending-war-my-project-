using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000222")]
internal struct AudioOutputStateCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioOutputStateCallbackInfo>
{
	[Token(Token = "0x40006C4")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40006C5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40006C6")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40006C7")]
	[FieldOffset(Offset = "0x18")]
	private RTCAudioOutputStatus m_Status;

	[Token(Token = "0x17000211")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000AB8")]
		[Address(RVA = "0x1B660B8", Offset = "0x1B620B8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000AB9")]
	[Address(RVA = "0x1B660C0", Offset = "0x1B620C0", Length = "0xF4")]
	public void Get(out AudioOutputStateCallbackInfo other)
	{
		other = default;
	}
}
