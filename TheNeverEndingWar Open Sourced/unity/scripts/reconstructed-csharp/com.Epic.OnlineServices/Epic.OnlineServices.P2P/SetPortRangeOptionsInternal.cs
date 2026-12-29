using System;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200089F")]
internal struct SetPortRangeOptionsInternal : ISettable<SetPortRangeOptions>, IDisposable
{
	[Token(Token = "0x4001820")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001821")]
	[FieldOffset(Offset = "0x4")]
	private ushort m_Port;

	[Token(Token = "0x4001822")]
	[FieldOffset(Offset = "0x6")]
	private ushort m_MaxAdditionalPortsToTry;

	[Token(Token = "0x60023CE")]
	[Address(RVA = "0x1BCEFF4", Offset = "0x1BCAFF4", Length = "0x1C")]
	public void Set(ref SetPortRangeOptions other)
	{
		m_ApiVersion = 1;
		m_Port = other.Port__BackingField;
		m_MaxAdditionalPortsToTry = other.MaxAdditionalPortsToTry__BackingField;
	}

	[Token(Token = "0x60023CF")]
	[Address(RVA = "0x1BD224C", Offset = "0x1BCE24C", Length = "0x4")]
	public void Dispose()
	{
	}
}
