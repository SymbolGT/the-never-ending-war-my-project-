using System;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x20008A1")]
internal struct SetRelayControlOptionsInternal : ISettable<SetRelayControlOptions>, IDisposable
{
	[Token(Token = "0x4001824")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001825")]
	[FieldOffset(Offset = "0x4")]
	private RelayControl m_RelayControl;

	[Token(Token = "0x60023D2")]
	[Address(RVA = "0x1BCF0AC", Offset = "0x1BCB0AC", Length = "0x14")]
	public void Set(ref SetRelayControlOptions other)
	{
		m_ApiVersion = 1;
		m_RelayControl = other.RelayControl__BackingField;
	}

	[Token(Token = "0x60023D3")]
	[Address(RVA = "0x1BD2260", Offset = "0x1BCE260", Length = "0x4")]
	public void Dispose()
	{
	}
}
