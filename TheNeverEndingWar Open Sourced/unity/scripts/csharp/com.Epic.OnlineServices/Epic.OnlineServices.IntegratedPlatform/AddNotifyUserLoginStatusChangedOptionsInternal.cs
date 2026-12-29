using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x200054B")]
internal struct AddNotifyUserLoginStatusChangedOptionsInternal : ISettable<AddNotifyUserLoginStatusChangedOptions>, IDisposable
{
	[Token(Token = "0x4000E70")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60016AA")]
	[Address(RVA = "0x1B9B6BC", Offset = "0x1B976BC", Length = "0xC")]
	public void Set(ref AddNotifyUserLoginStatusChangedOptions other)
	{
	}

	[Token(Token = "0x60016AB")]
	[Address(RVA = "0x1B9B6C8", Offset = "0x1B976C8", Length = "0x4")]
	public void Dispose()
	{
	}
}
