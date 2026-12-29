using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200020C")]
internal struct AddNotifyAudioDevicesChangedOptionsInternal : ISettable<AddNotifyAudioDevicesChangedOptions>, IDisposable
{
	[Token(Token = "0x400067E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6000A57")]
	[Address(RVA = "0x1B65390", Offset = "0x1B61390", Length = "0xC")]
	public void Set(ref AddNotifyAudioDevicesChangedOptions other)
	{
	}

	[Token(Token = "0x6000A58")]
	[Address(RVA = "0x1B6539C", Offset = "0x1B6139C", Length = "0x4")]
	public void Dispose()
	{
	}
}
