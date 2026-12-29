using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200020E")]
internal struct AddNotifyAudioInputStateOptionsInternal : ISettable<AddNotifyAudioInputStateOptions>, IDisposable
{
	[Token(Token = "0x4000681")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000682")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000683")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x6000A5D")]
	[Address(RVA = "0x1B653C0", Offset = "0x1B613C0", Length = "0x8C")]
	public void Set(ref AddNotifyAudioInputStateOptions other)
	{
	}

	[Token(Token = "0x6000A5E")]
	[Address(RVA = "0x1B6544C", Offset = "0x1B6144C", Length = "0x64")]
	public void Dispose()
	{
	}
}
