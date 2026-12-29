using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200027B")]
internal struct QueryOutputDevicesInformationOptionsInternal : ISettable<QueryOutputDevicesInformationOptions>, IDisposable
{
	[Token(Token = "0x4000724")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6000BD4")]
	[Address(RVA = "0x1B6B968", Offset = "0x1B67968", Length = "0xC")]
	public void Set(ref QueryOutputDevicesInformationOptions other)
	{
	}

	[Token(Token = "0x6000BD5")]
	[Address(RVA = "0x1B6B974", Offset = "0x1B67974", Length = "0x4")]
	public void Dispose()
	{
	}
}
