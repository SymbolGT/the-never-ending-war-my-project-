using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001E8")]
internal struct AddNotifyDataReceivedOptionsInternal : ISettable<AddNotifyDataReceivedOptions>, IDisposable
{
	[Token(Token = "0x4000619")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400061A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400061B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x60009BC")]
	[Address(RVA = "0x1B62AFC", Offset = "0x1B5EAFC", Length = "0x8C")]
	public void Set(ref AddNotifyDataReceivedOptions other)
	{
	}

	[Token(Token = "0x60009BD")]
	[Address(RVA = "0x1B62B88", Offset = "0x1B5EB88", Length = "0x64")]
	public void Dispose()
	{
	}
}
