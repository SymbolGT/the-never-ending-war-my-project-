using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000279")]
internal struct QueryInputDevicesInformationOptionsInternal : ISettable<QueryInputDevicesInformationOptions>, IDisposable
{
	[Token(Token = "0x4000723")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6000BD2")]
	[Address(RVA = "0x1B6B958", Offset = "0x1B67958", Length = "0xC")]
	public void Set(ref QueryInputDevicesInformationOptions other)
	{
	}

	[Token(Token = "0x6000BD3")]
	[Address(RVA = "0x1B6B964", Offset = "0x1B67964", Length = "0x4")]
	public void Dispose()
	{
	}
}
