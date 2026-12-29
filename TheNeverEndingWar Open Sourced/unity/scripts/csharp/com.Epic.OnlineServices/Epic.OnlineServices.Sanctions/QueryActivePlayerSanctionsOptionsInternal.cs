using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001DB")]
internal struct QueryActivePlayerSanctionsOptionsInternal : ISettable<QueryActivePlayerSanctionsOptions>, IDisposable
{
	[Token(Token = "0x40005ED")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40005EE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x40005EF")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x600098F")]
	[Address(RVA = "0x1B61CE0", Offset = "0x1B5DCE0", Length = "0x8C")]
	public void Set(ref QueryActivePlayerSanctionsOptions other)
	{
	}

	[Token(Token = "0x6000990")]
	[Address(RVA = "0x1B61D6C", Offset = "0x1B5DD6C", Length = "0x64")]
	public void Dispose()
	{
	}
}
