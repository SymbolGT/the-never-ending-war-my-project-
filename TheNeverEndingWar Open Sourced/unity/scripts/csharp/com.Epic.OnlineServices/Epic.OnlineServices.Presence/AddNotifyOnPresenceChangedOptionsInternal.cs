using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000316")]
internal struct AddNotifyOnPresenceChangedOptionsInternal : ISettable<AddNotifyOnPresenceChangedOptions>, IDisposable
{
	[Token(Token = "0x40008FB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6000E68")]
	[Address(RVA = "0x1B76E24", Offset = "0x1B72E24", Length = "0xC")]
	public void Set(ref AddNotifyOnPresenceChangedOptions other)
	{
	}

	[Token(Token = "0x6000E69")]
	[Address(RVA = "0x1B76E30", Offset = "0x1B72E30", Length = "0x4")]
	public void Dispose()
	{
	}
}
