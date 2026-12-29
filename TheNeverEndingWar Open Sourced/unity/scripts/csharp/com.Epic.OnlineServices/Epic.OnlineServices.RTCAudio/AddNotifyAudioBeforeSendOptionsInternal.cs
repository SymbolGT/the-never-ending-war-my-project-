using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200020A")]
internal struct AddNotifyAudioBeforeSendOptionsInternal : ISettable<AddNotifyAudioBeforeSendOptions>, IDisposable
{
	[Token(Token = "0x400067B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400067C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400067D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x6000A55")]
	[Address(RVA = "0x1B652A0", Offset = "0x1B612A0", Length = "0x8C")]
	public void Set(ref AddNotifyAudioBeforeSendOptions other)
	{
	}

	[Token(Token = "0x6000A56")]
	[Address(RVA = "0x1B6532C", Offset = "0x1B6132C", Length = "0x64")]
	public void Dispose()
	{
	}
}
