using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200005E")]
internal struct ConfigureOnScreenKeyboardOptionsInternal : ISettable<ConfigureOnScreenKeyboardOptions>, IDisposable
{
	[Token(Token = "0x4000202")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000203")]
	[FieldOffset(Offset = "0x4")]
	private OnScreenKeyboardBehavior m_Behavior;

	[Token(Token = "0x4000204")]
	[FieldOffset(Offset = "0x8")]
	private int m_IsDeviceChecksEnabled;

	[Token(Token = "0x6000433")]
	[Address(RVA = "0x1B4A844", Offset = "0x1B46844", Length = "0x7C")]
	public void Set(ref ConfigureOnScreenKeyboardOptions other)
	{
	}

	[Token(Token = "0x6000434")]
	[Address(RVA = "0x1B4A8C0", Offset = "0x1B468C0", Length = "0x4")]
	public void Dispose()
	{
	}
}
