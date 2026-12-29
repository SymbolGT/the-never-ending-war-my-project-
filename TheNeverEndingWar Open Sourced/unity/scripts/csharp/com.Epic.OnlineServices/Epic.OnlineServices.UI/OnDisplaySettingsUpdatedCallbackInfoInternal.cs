using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000076")]
internal struct OnDisplaySettingsUpdatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnDisplaySettingsUpdatedCallbackInfo>
{
	[Token(Token = "0x40002A7")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40002A8")]
	[FieldOffset(Offset = "0x8")]
	private int m_IsVisible;

	[Token(Token = "0x40002A9")]
	[FieldOffset(Offset = "0xC")]
	private int m_IsExclusiveInput;

	[Token(Token = "0x1700005D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600046B")]
		[Address(RVA = "0x1B4B23C", Offset = "0x1B4723C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600046C")]
	[Address(RVA = "0x1B4B244", Offset = "0x1B47244", Length = "0xBC")]
	public void Get(out OnDisplaySettingsUpdatedCallbackInfo other)
	{
		other = default;
	}
}
