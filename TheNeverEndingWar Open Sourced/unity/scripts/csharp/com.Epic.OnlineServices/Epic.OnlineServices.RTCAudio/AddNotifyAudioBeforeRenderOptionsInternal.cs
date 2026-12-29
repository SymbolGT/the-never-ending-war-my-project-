using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000208")]
internal struct AddNotifyAudioBeforeRenderOptionsInternal : ISettable<AddNotifyAudioBeforeRenderOptions>, IDisposable
{
	[Token(Token = "0x4000675")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000676")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000677")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000678")]
	[FieldOffset(Offset = "0x18")]
	private int m_UnmixedAudio;

	[Token(Token = "0x6000A4F")]
	[Address(RVA = "0x1B65180", Offset = "0x1B61180", Length = "0x9C")]
	public void Set(ref AddNotifyAudioBeforeRenderOptions other)
	{
	}

	[Token(Token = "0x6000A50")]
	[Address(RVA = "0x1B6521C", Offset = "0x1B6121C", Length = "0x64")]
	public void Dispose()
	{
	}
}
