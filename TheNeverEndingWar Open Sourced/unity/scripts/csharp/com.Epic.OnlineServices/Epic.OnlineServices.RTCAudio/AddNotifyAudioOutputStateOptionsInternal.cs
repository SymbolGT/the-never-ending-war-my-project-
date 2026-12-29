using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000210")]
internal struct AddNotifyAudioOutputStateOptionsInternal : ISettable<AddNotifyAudioOutputStateOptions>, IDisposable
{
	[Token(Token = "0x4000686")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000687")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000688")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x6000A63")]
	[Address(RVA = "0x1B654D0", Offset = "0x1B614D0", Length = "0x8C")]
	public void Set(ref AddNotifyAudioOutputStateOptions other)
	{
	}

	[Token(Token = "0x6000A64")]
	[Address(RVA = "0x1B6555C", Offset = "0x1B6155C", Length = "0x64")]
	public void Dispose()
	{
	}
}
