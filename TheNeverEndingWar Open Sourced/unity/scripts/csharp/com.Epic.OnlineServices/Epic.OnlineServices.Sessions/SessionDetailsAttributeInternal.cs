using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200017D")]
internal struct SessionDetailsAttributeInternal : IGettable<SessionDetailsAttribute>
{
	[Token(Token = "0x40004DB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40004DC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Data;

	[Token(Token = "0x40004DD")]
	[FieldOffset(Offset = "0x10")]
	private SessionAttributeAdvertisementType m_AdvertisementType;

	[Token(Token = "0x6000830")]
	[Address(RVA = "0x1B5B9F0", Offset = "0x1B579F0", Length = "0xCC")]
	public void Get(out SessionDetailsAttribute other)
	{
		other = default;
	}
}
